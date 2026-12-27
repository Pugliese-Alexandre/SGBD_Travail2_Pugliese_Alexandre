using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class ReparationDAO
    {
        public void Ouvrir(
            Reparation reparation,
            string immatriculation,
            DateTime dateRendezVous,
            TimeSpan heure)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            string sqlInsertion = @"INSERT INTO reparation
                (numero, date_ouverture, date_cloture,
                 etat, numero_facture)
                VALUES
                (@numero, @dateOuverture, NULL,
                 'ouvert', NULL)";

            using var insertion = new NpgsqlCommand(
                sqlInsertion, connexion, transaction);

            insertion.Parameters.AddWithValue(
                "numero", reparation.Numero);

            insertion.Parameters.Add(
                "dateOuverture", NpgsqlDbType.Date).Value =
                reparation.DateOuverture.Date;

            insertion.ExecuteNonQuery();

            string sqlRendezVous = @"UPDATE rendezvous
                SET numeroReparation = @numero
                WHERE immatriculation = @immatriculation
                AND date_rendez_vous = @dateRendezVous
                AND heure = @heure
                AND statut IN ('prévu', 'confirmé')
                AND numeroReparation IS NULL";

            using var commande = new NpgsqlCommand(
                sqlRendezVous, connexion, transaction);

            commande.Parameters.AddWithValue(
                "numero", reparation.Numero);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            commande.Parameters.Add(
                "dateRendezVous", NpgsqlDbType.Date).Value =
                dateRendezVous.Date;

            commande.Parameters.Add(
                "heure", NpgsqlDbType.Time).Value = heure;

            if (commande.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Impossible d'associer la reparation au rendez-vous.");
            }

            transaction.Commit();
        }

        public Reparation? Consulter(int numero)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT r.numero,
                r.date_ouverture, r.date_cloture,
                r.etat, r.numero_facture,
                rv.immatriculation
                FROM reparation r
                LEFT JOIN rendezvous rv
                ON r.numero = rv.numeroReparation
                WHERE r.numero = @numero";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("numero", numero);

            using var lecteur = commande.ExecuteReader();

            return lecteur.Read()
                ? LireReparation(lecteur)
                : null;
        }

        public void Cloturer(
            int numero,
            DateTime dateCloture,
            Dictionary<int, decimal> tempsReels)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            string sqlVerrou = @"SELECT etat
                FROM reparation
                WHERE numero = @numero
                FOR UPDATE";

            using var verrou = new NpgsqlCommand(
                sqlVerrou, connexion, transaction);

            verrou.Parameters.AddWithValue("numero", numero);

            string? etat = verrou.ExecuteScalar() as string;

            if (etat != "en cours")
            {
                throw new InvalidOperationException(
                    "La reparation doit etre en cours.");
            }

            foreach (var element in tempsReels)
            {
                if (element.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "Le temps reel doit etre positif.");
                }

                string sqlTemps = @"UPDATE intervention
                    SET temps_reel = @tempsReel
                    WHERE identifiant = @identifiant
                    AND numero_reparation = @numero";

                using var commandeTemps = new NpgsqlCommand(
                    sqlTemps, connexion, transaction);

                commandeTemps.Parameters.AddWithValue(
                    "tempsReel", element.Value);

                commandeTemps.Parameters.AddWithValue(
                    "identifiant", element.Key);

                commandeTemps.Parameters.AddWithValue(
                    "numero", numero);

                if (commandeTemps.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Intervention introuvable.");
                }
            }

            string sqlVerification = @"SELECT COUNT(*),
                COUNT(*) FILTER (WHERE temps_reel IS NULL)
                FROM intervention
                WHERE numero_reparation = @numero";

            using var verification = new NpgsqlCommand(
                sqlVerification, connexion, transaction);

            verification.Parameters.AddWithValue("numero", numero);

            using (var lecteur = verification.ExecuteReader())
            {
                lecteur.Read();

                if (lecteur.GetInt64(0) == 0)
                {
                    throw new InvalidOperationException(
                        "La reparation ne contient aucune intervention.");
                }

                if (lecteur.GetInt64(1) > 0)
                {
                    throw new InvalidOperationException(
                        "Certains temps reels sont manquants.");
                }
            }

            string sqlCloture = @"UPDATE reparation
                SET date_cloture = @dateCloture,
                    etat = 'terminé'
                WHERE numero = @numero
                AND etat = 'en cours'";

            using var commandeCloture = new NpgsqlCommand(
                sqlCloture, connexion, transaction);

            commandeCloture.Parameters.Add(
                "dateCloture", NpgsqlDbType.Date).Value =
                dateCloture.Date;

            commandeCloture.Parameters.AddWithValue(
                "numero", numero);

            if (commandeCloture.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Impossible de cloturer la reparation.");
            }

            string sqlRendezVous = @"UPDATE rendezvous
                SET statut = 'réalisé'
                WHERE numeroReparation = @numero
                AND statut IN ('prévu', 'confirmé')";

            using var commandeRendezVous = new NpgsqlCommand(
                sqlRendezVous, connexion, transaction);

            commandeRendezVous.Parameters.AddWithValue(
                "numero", numero);

            if (commandeRendezVous.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "Rendez-vous associe introuvable ou invalide.");
            }

            transaction.Commit();
        }

        public List<Reparation> ListerEntreDates(
            DateTime dateDebut,
            DateTime dateFin)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT r.numero,
                r.date_ouverture, r.date_cloture,
                r.etat, r.numero_facture,
                rv.immatriculation
                FROM reparation r
                LEFT JOIN rendezvous rv
                ON r.numero = rv.numeroReparation
                WHERE r.date_ouverture
                BETWEEN @dateDebut AND @dateFin
                ORDER BY r.date_ouverture, r.numero";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.Add(
                "dateDebut", NpgsqlDbType.Date).Value =
                dateDebut.Date;

            commande.Parameters.Add(
                "dateFin", NpgsqlDbType.Date).Value =
                dateFin.Date;

            List<Reparation> reparations = new List<Reparation>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                reparations.Add(LireReparation(lecteur));
            }

            return reparations;
        }

        public List<Reparation> ListerParMecanicien(
            string matricule)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT r.numero,
                r.date_ouverture, r.date_cloture,
                r.etat, r.numero_facture,
                rv.immatriculation
                FROM reparation r
                LEFT JOIN rendezvous rv
                ON r.numero = rv.numeroReparation
                WHERE EXISTS (
                    SELECT 1
                    FROM intervention i
                    WHERE i.numero_reparation = r.numero
                    AND i.matriculeMecanicien = @matricule
                )
                ORDER BY r.date_ouverture, r.numero";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "matricule", matricule);

            List<Reparation> reparations = new List<Reparation>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                reparations.Add(LireReparation(lecteur));
            }

            return reparations;
        }

        private Reparation LireReparation(NpgsqlDataReader lecteur)
        {
            return new Reparation
            {
                Numero = lecteur.GetInt32(0),
                DateOuverture = lecteur.GetDateTime(1),
                DateCloture = lecteur.IsDBNull(2)
                    ? null : lecteur.GetDateTime(2),
                Etat = lecteur.GetString(3),
                NumeroFacture = lecteur.IsDBNull(4)
                    ? null : lecteur.GetInt32(4),
                Immatriculation = lecteur.IsDBNull(5)
                    ? null : lecteur.GetString(5)
            };
        }
    }
}