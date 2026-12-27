using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class InterventionDAO
    {
        public void Ajouter(Intervention intervention)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            string sqlVerification = @"SELECT etat
                FROM reparation
                WHERE numero = @numero
                FOR UPDATE";

            using var verification = new NpgsqlCommand(
                sqlVerification, connexion, transaction);

            verification.Parameters.AddWithValue(
                "numero", intervention.NumeroReparation);

            string? etat = verification.ExecuteScalar() as string;

            if (etat != "ouvert" && etat != "en cours")
            {
                throw new InvalidOperationException(
                    "Cette reparation ne peut pas recevoir d'intervention.");
            }

            string sql = @"INSERT INTO intervention
                (identifiant, description, temps_prevu,
                 temps_reel, cout_horaire,
                 numero_reparation, matriculeMecanicien)
                VALUES
                (@identifiant, @description, @tempsPrevu,
                 @tempsReel, @coutHoraire,
                 @numeroReparation, @matricule)";

            using var commande = new NpgsqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "identifiant", intervention.Identifiant);

            commande.Parameters.AddWithValue(
                "description", intervention.Description);

            commande.Parameters.AddWithValue(
                "tempsPrevu", intervention.TempsPrevu);

            commande.Parameters.Add(
                "tempsReel", NpgsqlDbType.Numeric).Value =
                (object?)intervention.TempsReel ?? DBNull.Value;

            commande.Parameters.AddWithValue(
                "coutHoraire", intervention.CoutHoraire);

            commande.Parameters.AddWithValue(
                "numeroReparation", intervention.NumeroReparation);

            commande.Parameters.AddWithValue(
                "matricule", intervention.MatriculeMecanicien);

            commande.ExecuteNonQuery();

            string sqlEtat = @"UPDATE reparation
                SET etat = 'en cours'
                WHERE numero = @numero
                AND etat = 'ouvert'";

            using var commandeEtat = new NpgsqlCommand(
                sqlEtat, connexion, transaction);

            commandeEtat.Parameters.AddWithValue(
                "numero", intervention.NumeroReparation);

            commandeEtat.ExecuteNonQuery();

            transaction.Commit();
        }

        public Intervention? Consulter(int identifiant)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT identifiant, description,
                temps_prevu, temps_reel, cout_horaire,
                numero_reparation, matriculeMecanicien
                FROM intervention
                WHERE identifiant = @identifiant";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "identifiant", identifiant);

            using var lecteur = commande.ExecuteReader();

            return lecteur.Read()
                ? LireIntervention(lecteur)
                : null;
        }

        public bool AffecterMecanicien(
            int identifiant,
            string matricule)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            string sqlVerrou = @"SELECT r.etat
                FROM reparation r
                JOIN intervention i
                ON i.numero_reparation = r.numero
                WHERE i.identifiant = @identifiant
                FOR UPDATE OF r";

            using var verrou = new NpgsqlCommand(
                sqlVerrou, connexion, transaction);

            verrou.Parameters.AddWithValue(
                "identifiant", identifiant);

            string? etat = verrou.ExecuteScalar() as string;

            if (etat != "ouvert" && etat != "en cours")
            {
                return false;
            }

            string sql = @"UPDATE intervention
                SET matriculeMecanicien = @matricule
                WHERE identifiant = @identifiant";

            using var commande = new NpgsqlCommand(
                sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "matricule", matricule);

            commande.Parameters.AddWithValue(
                "identifiant", identifiant);

            bool resultat = commande.ExecuteNonQuery() > 0;

            transaction.Commit();

            return resultat;
        }

        public List<Intervention> ListerParReparation(
            int numeroReparation)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT identifiant, description,
                temps_prevu, temps_reel, cout_horaire,
                numero_reparation, matriculeMecanicien
                FROM intervention
                WHERE numero_reparation = @numeroReparation
                ORDER BY identifiant";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "numeroReparation", numeroReparation);

            List<Intervention> interventions =
                new List<Intervention>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                interventions.Add(LireIntervention(lecteur));
            }

            return interventions;
        }

        private Intervention LireIntervention(
            NpgsqlDataReader lecteur)
        {
            return new Intervention
            {
                Identifiant = lecteur.GetInt32(0),
                Description = lecteur.GetString(1),
                TempsPrevu = lecteur.GetDecimal(2),
                TempsReel = lecteur.IsDBNull(3)
                    ? null : lecteur.GetDecimal(3),
                CoutHoraire = lecteur.GetDecimal(4),
                NumeroReparation = lecteur.GetInt32(5),
                MatriculeMecanicien = lecteur.GetString(6)
            };
        }
    }
}