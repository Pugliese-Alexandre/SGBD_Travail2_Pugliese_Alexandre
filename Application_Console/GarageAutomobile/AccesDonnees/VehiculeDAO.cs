using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class VehiculeDAO
    {
        public void Ajouter(Vehicule vehicule)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"INSERT INTO vehicule
                (immatriculation, date_mise_circulation,
                 kilometrage, carburant, couleur,
                 marque, modele, identifiantClient)
                VALUES
                (@immatriculation, @dateMiseCirculation,
                 @kilometrage, @carburant, @couleur,
                 @marque, @modele, @identifiantClient)";

            using var commande = new NpgsqlCommand(sql, connexion);

            AjouterParametres(commande, vehicule);

            commande.ExecuteNonQuery();
        }

        public Vehicule? Consulter(string immatriculation)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT immatriculation,
                                  date_mise_circulation,
                                  kilometrage, carburant,
                                  couleur, marque, modele,
                                  identifiantClient
                           FROM vehicule
                           WHERE immatriculation = @immatriculation";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            using var lecteur = commande.ExecuteReader();

            if (lecteur.Read())
            {
                return LireVehicule(lecteur);
            }

            return null;
        }

        public bool Modifier(Vehicule vehicule)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE vehicule
                           SET date_mise_circulation = @dateMiseCirculation,
                               kilometrage = @kilometrage,
                               carburant = @carburant,
                               couleur = @couleur,
                               marque = @marque,
                               modele = @modele,
                               identifiantClient = @identifiantClient
                           WHERE immatriculation = @immatriculation";

            using var commande = new NpgsqlCommand(sql, connexion);

            AjouterParametres(commande, vehicule);

            return commande.ExecuteNonQuery() > 0;
        }

        public bool Supprimer(string immatriculation)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"DELETE FROM vehicule
                           WHERE immatriculation = @immatriculation";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            return commande.ExecuteNonQuery() > 0;
        }

        public List<HistoriqueVehicule> ConsulterHistorique(
            string immatriculation)
        {
            List<HistoriqueVehicule> historique =
                new List<HistoriqueVehicule>();

            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT rv.date_rendez_vous,
                                  rv.heure,
                                  rv.motif,
                                  rv.statut,
                                  r.numero,
                                  r.date_ouverture,
                                  r.date_cloture,
                                  r.etat,
                                  i.identifiant,
                                  i.description,
                                  i.temps_prevu,
                                  i.temps_reel,
                                  i.matriculeMecanicien
                           FROM rendezvous rv
                           LEFT JOIN reparation r
                               ON rv.numeroReparation = r.numero
                           LEFT JOIN intervention i
                               ON r.numero = i.numero_reparation
                           WHERE rv.immatriculation = @immatriculation
                           ORDER BY rv.date_rendez_vous DESC,
                                    rv.heure DESC,
                                    i.identifiant";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "immatriculation", immatriculation);

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                HistoriqueVehicule element = new HistoriqueVehicule
                {
                    DateRendezVous = lecteur.GetDateTime(0),

                    Heure = lecteur.GetFieldValue<TimeSpan>(1),

                    Motif = lecteur.GetString(2),

                    StatutRendezVous = lecteur.GetString(3),

                    NumeroReparation = lecteur.IsDBNull(4)
                        ? null : lecteur.GetInt32(4),

                    DateOuverture = lecteur.IsDBNull(5)
                        ? null : lecteur.GetDateTime(5),

                    DateCloture = lecteur.IsDBNull(6)
                        ? null : lecteur.GetDateTime(6),

                    EtatReparation = lecteur.IsDBNull(7)
                        ? null : lecteur.GetString(7),

                    IdentifiantIntervention = lecteur.IsDBNull(8)
                        ? null : lecteur.GetInt32(8),

                    DescriptionIntervention = lecteur.IsDBNull(9)
                        ? null : lecteur.GetString(9),

                    TempsPrevu = lecteur.IsDBNull(10)
                        ? null : lecteur.GetDecimal(10),

                    TempsReel = lecteur.IsDBNull(11)
                        ? null : lecteur.GetDecimal(11),

                    MatriculeMecanicien = lecteur.IsDBNull(12)
                        ? null : lecteur.GetString(12)
                };

                historique.Add(element);
            }

            return historique;
        }

        public List<Vehicule> ListerVehiculesClient(int identifiantClient)
        {
            List<Vehicule> vehicules = new List<Vehicule>();

            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT immatriculation,
                                  date_mise_circulation,
                                  kilometrage,
                                  carburant,
                                  couleur,
                                  marque,
                                  modele,
                                  identifiantClient
                           FROM vehicule
                           WHERE identifiantClient = @identifiantClient
                           ORDER BY marque, modele, immatriculation";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "identifiantClient", identifiantClient);

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                vehicules.Add(LireVehicule(lecteur));
            }

            return vehicules;
        }

        private void AjouterParametres(
            NpgsqlCommand commande, Vehicule vehicule)
        {
            commande.Parameters.AddWithValue(
                "immatriculation", vehicule.Immatriculation);

            commande.Parameters.Add(
                "dateMiseCirculation", NpgsqlDbType.Date).Value =
                vehicule.DateMiseCirculation.Date;

            commande.Parameters.AddWithValue(
                "kilometrage", vehicule.Kilometrage);

            commande.Parameters.AddWithValue(
                "carburant", vehicule.Carburant);

            commande.Parameters.Add(
                "couleur", NpgsqlDbType.Varchar).Value =
                (object?)vehicule.Couleur ?? DBNull.Value;

            commande.Parameters.AddWithValue(
                "marque", vehicule.Marque);

            commande.Parameters.AddWithValue(
                "modele", vehicule.Modele);

            commande.Parameters.AddWithValue(
                "identifiantClient", vehicule.IdentifiantClient);
        }

        private Vehicule LireVehicule(NpgsqlDataReader lecteur)
        {
            return new Vehicule
            {
                Immatriculation = lecteur.GetString(0),
                DateMiseCirculation = lecteur.GetDateTime(1),
                Kilometrage = lecteur.GetInt32(2),
                Carburant = lecteur.GetString(3),
                Couleur = lecteur.IsDBNull(4)
                    ? null : lecteur.GetString(4),
                Marque = lecteur.GetString(5),
                Modele = lecteur.GetString(6),
                IdentifiantClient = lecteur.GetInt32(7)
            };
        }
    }
}