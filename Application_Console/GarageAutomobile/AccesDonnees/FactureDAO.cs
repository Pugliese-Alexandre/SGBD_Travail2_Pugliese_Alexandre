using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class FactureDAO
    {
        public Facture? Consulter(int numero)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = RequeteFactures() +
                " WHERE f.numero = @numero";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("numero", numero);

            using var lecteur = commande.ExecuteReader();

            return lecteur.Read()
                ? LireFacture(lecteur)
                : null;
        }

        public void Generer(
            Facture facture,
            int numeroReparation,
            decimal mainOeuvreAttendue,
            decimal piecesAttendues)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            string sql = @"SELECT etat, date_cloture, numero_facture
                FROM reparation
                WHERE numero = @numero
                FOR UPDATE";

            using (var commande =
                new NpgsqlCommand(sql, connexion, transaction))
            {
                commande.Parameters.AddWithValue(
                    "numero", numeroReparation);

                using var lecteur = commande.ExecuteReader();

                if (!lecteur.Read())
                {
                    throw new InvalidOperationException(
                        "Reparation introuvable.");
                }

                string etat = lecteur.GetString(0);

                if (etat != "terminé" || lecteur.IsDBNull(1))
                {
                    throw new InvalidOperationException(
                        "La reparation doit etre terminee.");
                }

                DateTime dateCloture = lecteur.GetDateTime(1);

                if (!lecteur.IsDBNull(2))
                {
                    throw new InvalidOperationException(
                        "Cette reparation est deja facturee.");
                }

                if (facture.DateFacture.Date < dateCloture.Date
                    || facture.DateFacture.Date > DateTime.Today)
                {
                    throw new InvalidOperationException(
                        "Date de facturation incorrecte.");
                }
            }

            sql = @"SELECT COUNT(*),
                COUNT(*) FILTER (WHERE temps_reel IS NULL),
                COALESCE(SUM(temps_reel * cout_horaire), 0)
                FROM intervention
                WHERE numero_reparation = @numero";

            decimal mainOeuvre;

            using (var commande =
                new NpgsqlCommand(sql, connexion, transaction))
            {
                commande.Parameters.AddWithValue(
                    "numero", numeroReparation);

                using var lecteur = commande.ExecuteReader();

                lecteur.Read();

                if (lecteur.GetInt64(0) == 0
                    || lecteur.GetInt64(1) > 0)
                {
                    throw new InvalidOperationException(
                        "Les interventions doivent avoir un temps reel.");
                }

                mainOeuvre = lecteur.GetDecimal(2);
            }

            sql = @"SELECT COALESCE(
                SUM(n.quantite * p.prix_vente), 0)
                FROM necessite n
                JOIN intervention i
                    ON n.identifiantIntervention = i.identifiant
                JOIN piecedetachee p
                    ON n.referencePiece = p.reference
                WHERE i.numero_reparation = @numero";

            decimal montantPieces;

            using (var commande =
                new NpgsqlCommand(sql, connexion, transaction))
            {
                commande.Parameters.AddWithValue(
                    "numero", numeroReparation);

                montantPieces =
                    Convert.ToDecimal(commande.ExecuteScalar());
            }

            if (mainOeuvre != mainOeuvreAttendue
                || montantPieces != piecesAttendues)
            {
                throw new InvalidOperationException(
                    "Les montants ont change. Recommencez la facturation.");
            }

            sql = @"INSERT INTO facture
                (numero, date_facture, statut,
                 montantHTVA, montantTVA, montantTVAC)
                VALUES
                (@numero, @date, 'non payée',
                 @htva, @tva, @tvac)";

            using (var commande =
                new NpgsqlCommand(sql, connexion, transaction))
            {
                commande.Parameters.AddWithValue(
                    "numero", facture.Numero);

                commande.Parameters.Add(
                    "date", NpgsqlDbType.Date).Value =
                    facture.DateFacture.Date;

                commande.Parameters.AddWithValue(
                    "htva", facture.MontantHTVA);

                commande.Parameters.AddWithValue(
                    "tva", facture.MontantTVA);

                commande.Parameters.AddWithValue(
                    "tvac", facture.MontantTVAC);

                commande.ExecuteNonQuery();
            }

            sql = @"UPDATE reparation
                SET numero_facture = @facture,
                    etat = 'facturé'
                WHERE numero = @reparation
                AND etat = 'terminé'
                AND numero_facture IS NULL";

            using (var commande =
                new NpgsqlCommand(sql, connexion, transaction))
            {
                commande.Parameters.AddWithValue(
                    "facture", facture.Numero);

                commande.Parameters.AddWithValue(
                    "reparation", numeroReparation);

                if (commande.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Impossible de facturer cette reparation.");
                }
            }

            transaction.Commit();
        }

        public bool EnregistrerPaiement(int numero)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE facture
                SET statut = 'payée'
                WHERE numero = @numero
                AND statut = 'non payée'";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("numero", numero);

            return commande.ExecuteNonQuery() > 0;
        }

        public List<Facture> ListerImpayees()
        {
            using var connexion = Connexion.Ouvrir();

            string sql = RequeteFactures() +
                @" WHERE f.statut = 'non payée'
                ORDER BY f.date_facture, f.numero";

            using var commande = new NpgsqlCommand(sql, connexion);

            List<Facture> factures = new List<Facture>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                factures.Add(LireFacture(lecteur));
            }

            return factures;
        }

        private string RequeteFactures()
        {
            return @"SELECT f.numero, f.date_facture,
                f.statut, f.montantHTVA,
                f.montantTVA, f.montantTVAC,
                r.numero, rv.immatriculation,
                p.nom, p.prenom
                FROM facture f
                LEFT JOIN reparation r
                    ON r.numero_facture = f.numero
                LEFT JOIN rendezvous rv
                    ON rv.numeroReparation = r.numero
                LEFT JOIN vehicule v
                    ON rv.immatriculation = v.immatriculation
                LEFT JOIN personne p
                    ON v.identifiantClient = p.identifiant";
        }

        private Facture LireFacture(NpgsqlDataReader lecteur)
        {
            return new Facture
            {
                Numero = lecteur.GetInt32(0),
                DateFacture = lecteur.GetDateTime(1),
                Statut = lecteur.GetString(2),
                MontantHTVA = lecteur.GetDecimal(3),
                MontantTVA = lecteur.GetDecimal(4),
                MontantTVAC = lecteur.GetDecimal(5),

                NumeroReparation = lecteur.IsDBNull(6)
                    ? null : lecteur.GetInt32(6),

                Immatriculation = lecteur.IsDBNull(7)
                    ? null : lecteur.GetString(7),

                NomClient = lecteur.IsDBNull(8)
                    ? null : lecteur.GetString(8),

                PrenomClient = lecteur.IsDBNull(9)
                    ? null : lecteur.GetString(9)
            };
        }
    }
}