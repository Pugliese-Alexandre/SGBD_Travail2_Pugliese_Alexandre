using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class MouvementStockDAO
    {
        public void Reapprovisionner(
            string reference,
            int quantite)
        {
            if (quantite <= 0)
            {
                throw new ArgumentException(
                    "La quantite doit etre positive.");
            }

            using var connexion = Connexion.Ouvrir();

            string sql = @"INSERT INTO mouvement_stock
                (date_mouvement, type_mouvement,
                 quantite, referencePiece)
                VALUES
                (CURRENT_DATE, 'entree',
                 @quantite, @reference)";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "quantite", quantite);

            commande.Parameters.AddWithValue(
                "reference", reference);

            commande.ExecuteNonQuery();
        }

        public List<MouvementStock> ConsulterMouvements(
            DateTime dateDebut,
            DateTime dateFin,
            string? reference = null)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT m.id_mouvement,
                m.date_mouvement, m.type_mouvement,
                m.quantite, m.referencePiece,
                p.designation
                FROM mouvement_stock m
                JOIN piecedetachee p
                    ON m.referencePiece = p.reference
                WHERE m.date_mouvement
                    BETWEEN @dateDebut AND @dateFin";

            if (!string.IsNullOrWhiteSpace(reference))
            {
                sql += " AND m.referencePiece = @reference";
            }

            sql += @" ORDER BY m.date_mouvement DESC,
                m.id_mouvement DESC";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.Add(
                "dateDebut", NpgsqlDbType.Date).Value =
                dateDebut.Date;

            commande.Parameters.Add(
                "dateFin", NpgsqlDbType.Date).Value =
                dateFin.Date;

            if (!string.IsNullOrWhiteSpace(reference))
            {
                commande.Parameters.AddWithValue(
                    "reference", reference);
            }

            List<MouvementStock> mouvements =
                new List<MouvementStock>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                mouvements.Add(new MouvementStock
                {
                    IdMouvement = lecteur.GetInt32(0),
                    DateMouvement = lecteur.GetDateTime(1),
                    TypeMouvement = lecteur.GetString(2),
                    Quantite = lecteur.GetInt32(3),
                    ReferencePiece = lecteur.GetString(4),
                    Designation = lecteur.GetString(5)
                });
            }

            return mouvements;
        }
    }
}