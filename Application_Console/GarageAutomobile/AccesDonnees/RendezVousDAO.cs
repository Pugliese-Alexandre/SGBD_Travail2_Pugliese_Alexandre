using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class RendezVousDAO
    {
        public void Ajouter(RendezVous rendezVous)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"INSERT INTO rendezvous
                (immatriculation, date_rendez_vous,
                 heure, motif, statut, numeroReparation)
                VALUES
                (@immatriculation, @dateRendezVous,
                 @heure, @motif, @statut, @numeroReparation)";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", rendezVous.Immatriculation);

            commande.Parameters.Add(
                "dateRendezVous", NpgsqlDbType.Date).Value =
                rendezVous.DateRendezVous.Date;

            commande.Parameters.Add(
                "heure", NpgsqlDbType.Time).Value =
                rendezVous.Heure;

            commande.Parameters.AddWithValue(
                "motif", rendezVous.Motif);

            commande.Parameters.AddWithValue(
                "statut", rendezVous.Statut);

            commande.Parameters.Add(
                "numeroReparation", NpgsqlDbType.Integer).Value =
                (object?)rendezVous.NumeroReparation ?? DBNull.Value;

            commande.ExecuteNonQuery();
        }

        public RendezVous? Consulter(
            string immatriculation,
            DateTime dateRendezVous,
            TimeSpan heure)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT immatriculation,
                date_rendez_vous, heure, motif,
                statut, numeroReparation
                FROM rendezvous
                WHERE immatriculation = @immatriculation
                AND date_rendez_vous = @dateRendezVous
                AND heure = @heure";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            commande.Parameters.Add(
                "dateRendezVous", NpgsqlDbType.Date).Value =
                dateRendezVous.Date;

            commande.Parameters.Add(
                "heure", NpgsqlDbType.Time).Value = heure;

            using var lecteur = commande.ExecuteReader();

            if (lecteur.Read())
            {
                return LireRendezVous(lecteur);
            }

            return null;
        }

        public bool Modifier(
            RendezVous rendezVous,
            DateTime ancienneDate,
            TimeSpan ancienneHeure)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE rendezvous
                SET date_rendez_vous = @nouvelleDate,
                    heure = @nouvelleHeure,
                    motif = @motif,
                    statut = @statut
                WHERE immatriculation = @immatriculation
                AND date_rendez_vous = @ancienneDate
                AND heure = @ancienneHeure
                AND statut IN ('prévu', 'confirmé')
                AND numeroReparation IS NULL";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", rendezVous.Immatriculation);

            commande.Parameters.Add(
                "nouvelleDate", NpgsqlDbType.Date).Value =
                rendezVous.DateRendezVous.Date;

            commande.Parameters.Add(
                "nouvelleHeure", NpgsqlDbType.Time).Value =
                rendezVous.Heure;

            commande.Parameters.AddWithValue(
                "motif", rendezVous.Motif);

            commande.Parameters.AddWithValue(
                "statut", rendezVous.Statut);

            commande.Parameters.Add(
                "ancienneDate", NpgsqlDbType.Date).Value =
                ancienneDate.Date;

            commande.Parameters.Add(
                "ancienneHeure", NpgsqlDbType.Time).Value =
                ancienneHeure;

            return commande.ExecuteNonQuery() > 0;
        }

        public bool Annuler(
            string immatriculation,
            DateTime dateRendezVous,
            TimeSpan heure)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE rendezvous
                SET statut = 'annulé'
                WHERE immatriculation = @immatriculation
                AND date_rendez_vous = @dateRendezVous
                AND heure = @heure
                AND statut IN ('prévu', 'confirmé')
                AND numeroReparation IS NULL";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            commande.Parameters.Add(
                "dateRendezVous", NpgsqlDbType.Date).Value =
                dateRendezVous.Date;

            commande.Parameters.Add(
                "heure", NpgsqlDbType.Time).Value = heure;

            return commande.ExecuteNonQuery() > 0;
        }

        public List<RendezVous> ConsulterPlanning(
    DateTime dateDebut,
    DateTime dateFin)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT immatriculation,
        date_rendez_vous, heure, motif,
        statut, numeroReparation
        FROM rendezvous
        WHERE date_rendez_vous BETWEEN @dateDebut AND @dateFin
        ORDER BY date_rendez_vous, heure, immatriculation";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.Add(
                "dateDebut", NpgsqlDbType.Date).Value =
                dateDebut.Date;

            commande.Parameters.Add(
                "dateFin", NpgsqlDbType.Date).Value =
                dateFin.Date;

            List<RendezVous> rendezVous = new List<RendezVous>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                rendezVous.Add(LireRendezVous(lecteur));
            }

            return rendezVous;
        }

        private RendezVous LireRendezVous(NpgsqlDataReader lecteur)
        {
            return new RendezVous
            {
                Immatriculation = lecteur.GetString(0),
                DateRendezVous = lecteur.GetDateTime(1),
                Heure = lecteur.GetFieldValue<TimeSpan>(2),
                Motif = lecteur.GetString(3),
                Statut = lecteur.GetString(4),
                NumeroReparation = lecteur.IsDBNull(5)
                    ? null
                    : lecteur.GetInt32(5)
            };
        }
    }
}