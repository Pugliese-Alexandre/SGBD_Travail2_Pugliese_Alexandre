using Npgsql;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class NecessiteDAO
    {
        public void EnregistrerPiece(
            int identifiantIntervention,
            string referencePiece,
            int quantite)
        {
            if (quantite <= 0)
                throw new ArgumentException("Quantite incorrecte.");

            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            VerifierReparation(
                connexion, transaction, identifiantIntervention);

            string sql = @"SELECT quantite
                FROM necessite
                WHERE identifiantIntervention = @identifiant
                AND referencePiece = @reference";

            using var verification =
                new NpgsqlCommand(sql, connexion, transaction);

            verification.Parameters.AddWithValue(
                "identifiant", identifiantIntervention);

            verification.Parameters.AddWithValue(
                "reference", referencePiece);

            bool existe = verification.ExecuteScalar() != null;

            if (existe)
            {
                sql = @"UPDATE necessite
                    SET quantite = @quantite
                    WHERE identifiantIntervention = @identifiant
                    AND referencePiece = @reference";
            }
            else
            {
                sql = @"INSERT INTO necessite
                    (identifiantIntervention, referencePiece, quantite)
                    VALUES
                    (@identifiant, @reference, @quantite)";
            }

            using var commande =
                new NpgsqlCommand(sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "identifiant", identifiantIntervention);

            commande.Parameters.AddWithValue(
                "reference", referencePiece);

            commande.Parameters.AddWithValue(
                "quantite", quantite);

            commande.ExecuteNonQuery();

            transaction.Commit();
        }

        public bool SupprimerPiece(
            int identifiantIntervention,
            string referencePiece)
        {
            using var connexion = Connexion.Ouvrir();
            using var transaction = connexion.BeginTransaction();

            VerifierReparation(
                connexion, transaction, identifiantIntervention);

            string sql = @"DELETE FROM necessite
                WHERE identifiantIntervention = @identifiant
                AND referencePiece = @reference";

            using var commande =
                new NpgsqlCommand(sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "identifiant", identifiantIntervention);

            commande.Parameters.AddWithValue(
                "reference", referencePiece);

            bool resultat = commande.ExecuteNonQuery() > 0;

            transaction.Commit();

            return resultat;
        }

        public List<PieceUtilisee> ListerParIntervention(
            int identifiantIntervention)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT n.identifiantIntervention,
                n.referencePiece, p.designation,
                n.quantite, p.prix_vente
                FROM necessite n
                JOIN piecedetachee p
                    ON n.referencePiece = p.reference
                WHERE n.identifiantIntervention = @identifiant
                ORDER BY n.referencePiece";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "identifiant", identifiantIntervention);

            List<PieceUtilisee> pieces =
                new List<PieceUtilisee>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                pieces.Add(new PieceUtilisee
                {
                    IdentifiantIntervention = lecteur.GetInt32(0),
                    ReferencePiece = lecteur.GetString(1),
                    Designation = lecteur.GetString(2),
                    Quantite = lecteur.GetInt32(3),
                    PrixVente = lecteur.GetDecimal(4)
                });
            }

            return pieces;
        }

        private void VerifierReparation(
            NpgsqlConnection connexion,
            NpgsqlTransaction transaction,
            int identifiantIntervention)
        {
            string sql = @"SELECT r.etat
                FROM intervention i
                JOIN reparation r
                    ON i.numero_reparation = r.numero
                WHERE i.identifiant = @identifiant
                FOR UPDATE OF r";

            using var commande =
                new NpgsqlCommand(sql, connexion, transaction);

            commande.Parameters.AddWithValue(
                "identifiant", identifiantIntervention);

            string? etat = commande.ExecuteScalar() as string;

            if (etat == null)
            {
                throw new InvalidOperationException(
                    "Intervention introuvable.");
            }

            if (etat != "ouvert" && etat != "en cours")
            {
                throw new InvalidOperationException(
                    "La reparation est terminee ou facturee.");
            }
        }
    }
}