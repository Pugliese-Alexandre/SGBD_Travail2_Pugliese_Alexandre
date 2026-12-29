using Npgsql;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class PieceDetacheeDAO
    {
        public void Ajouter(PieceDetachee piece)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"INSERT INTO piecedetachee
                (reference, designation, prix_achat,
                 prix_vente, quantite_stock, seuil_min)
                VALUES
                (@reference, @designation, @prixAchat,
                 @prixVente, 0, @seuilMin)";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "reference", piece.Reference);

            commande.Parameters.AddWithValue(
                "designation", piece.Designation);

            commande.Parameters.AddWithValue(
                "prixAchat", piece.PrixAchat);

            commande.Parameters.AddWithValue(
                "prixVente", piece.PrixVente);

            commande.Parameters.AddWithValue(
                "seuilMin", piece.SeuilMin);

            commande.ExecuteNonQuery();
        }

        public PieceDetachee? Consulter(string reference)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT reference, designation,
                prix_achat, prix_vente, quantite_stock, seuil_min
                FROM piecedetachee
                WHERE reference = @reference";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "reference", reference);

            using var lecteur = commande.ExecuteReader();

            return lecteur.Read()
                ? LirePiece(lecteur)
                : null;
        }

        public bool Modifier(PieceDetachee piece)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE piecedetachee
                SET designation = @designation,
                    prix_achat = @prixAchat,
                    prix_vente = @prixVente,
                    seuil_min = @seuilMin
                WHERE reference = @reference";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "reference", piece.Reference);

            commande.Parameters.AddWithValue(
                "designation", piece.Designation);

            commande.Parameters.AddWithValue(
                "prixAchat", piece.PrixAchat);

            commande.Parameters.AddWithValue(
                "prixVente", piece.PrixVente);

            commande.Parameters.AddWithValue(
                "seuilMin", piece.SeuilMin);

            return commande.ExecuteNonQuery() > 0;
        }

        public bool Supprimer(string reference)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"DELETE FROM piecedetachee
                WHERE reference = @reference
                AND quantite_stock = 0";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "reference", reference);

            return commande.ExecuteNonQuery() > 0;
        }

        public List<PieceDetachee> ListerSousSeuil()
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT reference, designation,
                prix_achat, prix_vente, quantite_stock, seuil_min
                FROM piecedetachee
                WHERE quantite_stock < seuil_min
                ORDER BY quantite_stock, reference";

            using var commande = new NpgsqlCommand(sql, connexion);

            List<PieceDetachee> pieces =
                new List<PieceDetachee>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                pieces.Add(LirePiece(lecteur));
            }

            return pieces;
        }

        public List<PieceDetachee> ListerTop10()
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT p.reference, p.designation,
                p.prix_achat, p.prix_vente,
                p.quantite_stock, p.seuil_min,
                SUM(n.quantite) AS quantite_utilisee
                FROM piecedetachee p
                JOIN necessite n
                    ON p.reference = n.referencePiece
                GROUP BY p.reference, p.designation,
                    p.prix_achat, p.prix_vente,
                    p.quantite_stock, p.seuil_min
                ORDER BY quantite_utilisee DESC, p.reference
                LIMIT 10";

            using var commande = new NpgsqlCommand(sql, connexion);

            List<PieceDetachee> pieces =
                new List<PieceDetachee>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                PieceDetachee piece = LirePiece(lecteur);

                piece.QuantiteUtilisee = lecteur.GetInt64(6);

                pieces.Add(piece);
            }

            return pieces;
        }

        private PieceDetachee LirePiece(NpgsqlDataReader lecteur)
        {
            return new PieceDetachee
            {
                Reference = lecteur.GetString(0),
                Designation = lecteur.GetString(1),
                PrixAchat = lecteur.GetDecimal(2),
                PrixVente = lecteur.GetDecimal(3),
                QuantiteStock = lecteur.GetInt32(4),
                SeuilMin = lecteur.GetInt32(5)
            };
        }
    }
}