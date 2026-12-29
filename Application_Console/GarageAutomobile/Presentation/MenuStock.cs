using Npgsql;
using System.Globalization;
using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuStock
    {
        private readonly PieceDetacheeDAO pieceDAO =
            new PieceDetacheeDAO();

        private readonly MouvementStockDAO mouvementDAO =
            new MouvementStockDAO();

        public void AjouterPiece()
        {
            Console.WriteLine("\n--- Ajouter une piece detachee ---");

            string reference = LireReference();

            if (reference.Length == 0)
                return;

            try
            {
                if (pieceDAO.Consulter(reference) != null)
                {
                    Console.WriteLine("Cette reference existe deja.");
                    return;
                }

                Console.Write("Designation : ");

                string designation =
                    Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(designation)
                    || designation.Length > 150)
                {
                    Console.WriteLine("Designation incorrecte.");
                    return;
                }

                decimal? prixAchat = LirePrix("Prix d'achat : ");

                if (prixAchat == null)
                    return;

                decimal? prixVente = LirePrix("Prix de vente : ");

                if (prixVente == null)
                    return;

                int? seuilMin = LireEntier("Seuil minimal : ");

                if (seuilMin == null)
                    return;

                PieceDetachee piece = new PieceDetachee
                {
                    Reference = reference,
                    Designation = designation,
                    PrixAchat = prixAchat.Value,
                    PrixVente = prixVente.Value,
                    QuantiteStock = 0,
                    SeuilMin = seuilMin.Value
                };

                pieceDAO.Ajouter(piece);

                Console.WriteLine("\nPiece ajoutee avec succes.");

                AfficherPiece(piece);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine("Cette reference existe deja.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ModifierPiece()
        {
            Console.WriteLine("\n--- Modifier une piece detachee ---");

            string reference = LireReference();

            if (reference.Length == 0)
                return;

            try
            {
                PieceDetachee? piece =
                    pieceDAO.Consulter(reference);

                if (piece == null)
                {
                    Console.WriteLine("Piece introuvable.");
                    return;
                }

                AfficherPiece(piece);

                Console.WriteLine(
                    "\nAppuyez sur Entree pour conserver une valeur.");

                Console.Write(
                    $"Designation [{piece.Designation}] : ");

                string? designation =
                    Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(designation))
                {
                    if (designation.Length > 150)
                    {
                        Console.WriteLine("Designation incorrecte.");
                        return;
                    }

                    piece.Designation = designation;
                }

                decimal? prixAchat = LirePrix(
                    $"Prix d'achat [{piece.PrixAchat}] : ",
                    piece.PrixAchat);

                if (prixAchat == null)
                    return;

                decimal? prixVente = LirePrix(
                    $"Prix de vente [{piece.PrixVente}] : ",
                    piece.PrixVente);

                if (prixVente == null)
                    return;

                int? seuilMin = LireEntier(
                    $"Seuil minimal [{piece.SeuilMin}] : ",
                    piece.SeuilMin);

                if (seuilMin == null)
                    return;

                piece.PrixAchat = prixAchat.Value;
                piece.PrixVente = prixVente.Value;
                piece.SeuilMin = seuilMin.Value;

                if (pieceDAO.Modifier(piece))
                {
                    Console.WriteLine(
                        "\nPiece modifiee avec succes.");

                    AfficherPiece(piece);
                }
                else
                {
                    Console.WriteLine(
                        "Aucune modification effectuee.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void SupprimerPiece()
        {
            Console.WriteLine("\n--- Supprimer une piece detachee ---");

            string reference = LireReference();

            if (reference.Length == 0)
                return;

            try
            {
                PieceDetachee? piece =
                    pieceDAO.Consulter(reference);

                if (piece == null)
                {
                    Console.WriteLine("Piece introuvable.");
                    return;
                }

                AfficherPiece(piece);

                if (piece.QuantiteStock > 0)
                {
                    Console.WriteLine(
                        "Impossible de supprimer une piece encore en stock.");
                    return;
                }

                Console.Write("\nConfirmer la suppression (O/N) : ");

                string? confirmation =
                    Console.ReadLine()?.Trim().ToUpperInvariant();

                if (confirmation != "O")
                {
                    Console.WriteLine("Suppression annulee.");
                    return;
                }

                if (pieceDAO.Supprimer(reference))
                {
                    Console.WriteLine(
                        "Piece supprimee avec succes.");
                }
                else
                {
                    Console.WriteLine(
                        "Impossible de supprimer cette piece.");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine(
                    "Impossible de supprimer cette piece.");

                Console.WriteLine(
                    "Elle est associee a des interventions ou a des mouvements de stock.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ReapprovisionnerStock()
        {
            Console.WriteLine("\n--- Reapprovisionner le stock ---");

            string reference = LireReference();

            if (reference.Length == 0)
                return;

            try
            {
                PieceDetachee? piece =
                    pieceDAO.Consulter(reference);

                if (piece == null)
                {
                    Console.WriteLine("Piece introuvable.");
                    return;
                }

                AfficherPiece(piece);

                int? quantite = LireEntier(
                    "Quantite a ajouter : ");

                if (quantite == null)
                    return;

                if (quantite.Value >
                    int.MaxValue - piece.QuantiteStock)
                {
                    Console.WriteLine("Quantite trop importante.");
                    return;
                }

                Console.Write("\nConfirmer le reapprovisionnement (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine(
                        "Reapprovisionnement annule.");
                    return;
                }

                int ancienStock = piece.QuantiteStock;

                mouvementDAO.Reapprovisionner(
                    reference, quantite.Value);

                PieceDetachee? pieceActualisee =
                    pieceDAO.Consulter(reference);

                Console.WriteLine(
                    "\nReapprovisionnement effectue avec succes.");

                Console.WriteLine(
                    $"Ancien stock : {ancienStock}");

                Console.WriteLine(
                    $"Quantite ajoutee : {quantite.Value}");

                if (pieceActualisee != null)
                {
                    Console.WriteLine(
                        $"Nouveau stock : {pieceActualisee.QuantiteStock}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterMouvementsStock()
        {
            Console.WriteLine("\n--- Consulter les mouvements de stock ---");

            DateTime? dateDebut = LireDate(
                "Date de debut (jj/mm/aaaa) : ");

            if (dateDebut == null)
                return;

            DateTime? dateFin = LireDate(
                "Date de fin (jj/mm/aaaa) : ");

            if (dateFin == null)
                return;

            if (dateFin.Value < dateDebut.Value)
            {
                Console.WriteLine("Periode incorrecte.");
                return;
            }

            Console.Write(
                "Reference de la piece (Entree pour toutes) : ");

            string reference =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            try
            {
                if (reference.Length > 0
                    && pieceDAO.Consulter(reference) == null)
                {
                    Console.WriteLine("Piece introuvable.");
                    return;
                }

                List<MouvementStock> mouvements =
                    mouvementDAO.ConsulterMouvements(
                        dateDebut.Value,
                        dateFin.Value,
                        reference);

                if (mouvements.Count == 0)
                {
                    Console.WriteLine(
                        "Aucun mouvement pour cette periode.");
                    return;
                }

                Console.WriteLine(
                    $"\nNombre de mouvements : {mouvements.Count}");

                foreach (MouvementStock mouvement in mouvements)
                {
                    Console.WriteLine(
                        "\n----------------------------------------");

                    Console.WriteLine(
                        $"Numero : {mouvement.IdMouvement}");

                    Console.WriteLine(
                        $"Date : {mouvement.DateMouvement:dd/MM/yyyy}");

                    Console.WriteLine(
                        $"Reference : {mouvement.ReferencePiece}");

                    Console.WriteLine(
                        $"Designation : {mouvement.Designation}");

                    Console.WriteLine(
                        $"Type : {mouvement.TypeMouvement}");

                    Console.WriteLine(
                        $"Quantite : {mouvement.Quantite}");
                }

                long totalEntrees = mouvements
                    .Where(m => m.TypeMouvement == "entree")
                    .Sum(m => (long)m.Quantite);

                long totalSorties = mouvements
                    .Where(m => m.TypeMouvement == "sortie")
                    .Sum(m => (long)m.Quantite);

                Console.WriteLine("\n--- Resume ---");

                Console.WriteLine(
                    $"Total des entrees : {totalEntrees}");

                Console.WriteLine(
                    $"Total des sorties : {totalSorties}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ListerPiecesSousSeuil()
        {
            Console.WriteLine("\n--- Pieces sous le seuil minimal ---");

            try
            {
                List<PieceDetachee> pieces =
                    pieceDAO.ListerSousSeuil();

                if (pieces.Count == 0)
                {
                    Console.WriteLine(
                        "Aucune piece sous le seuil minimal.");
                    return;
                }

                Console.WriteLine(
                    $"Nombre de pieces concernees : {pieces.Count}");

                foreach (PieceDetachee piece in pieces)
                {
                    AfficherPiece(piece);

                    int quantiteManquante =
                        piece.SeuilMin - piece.QuantiteStock;

                    Console.WriteLine(
                        $"Quantite manquante : {quantiteManquante}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void AfficherTop10()
        {
            Console.WriteLine("\n--- Top 10 des pieces les plus utilisees ---");

            try
            {
                List<PieceDetachee> pieces =
                    pieceDAO.ListerTop10();

                if (pieces.Count == 0)
                {
                    Console.WriteLine(
                        "Aucune utilisation de piece enregistree.");
                    return;
                }

                int position = 1;

                foreach (PieceDetachee piece in pieces)
                {
                    Console.WriteLine(
                        "\n----------------------------------------");

                    Console.WriteLine(
                        $"Position : {position}");

                    Console.WriteLine(
                        $"Reference : {piece.Reference}");

                    Console.WriteLine(
                        $"Designation : {piece.Designation}");

                    Console.WriteLine(
                        $"Quantite utilisee : {piece.QuantiteUtilisee}");

                    Console.WriteLine(
                        $"Stock actuel : {piece.QuantiteStock}");

                    position++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private string LireReference()
        {
            Console.Write("Reference : ");

            string reference =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(reference)
                || reference.Length > 20)
            {
                Console.WriteLine("Reference incorrecte.");
                return "";
            }

            return reference;
        }

        private decimal? LirePrix(
            string message,
            decimal? valeurActuelle = null)
        {
            Console.Write(message);

            string saisie =
                Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(saisie)
                && valeurActuelle.HasValue)
            {
                return valeurActuelle;
            }

            saisie = saisie.Replace(',', '.');

            if (!decimal.TryParse(
                saisie,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal prix)
                || prix <= 0
                || prix > 99999999.99m
                || decimal.Round(prix, 2) != prix)
            {
                Console.WriteLine("Prix incorrect.");
                return null;
            }

            return prix;
        }

        private int? LireEntier(
            string message,
            int? valeurActuelle = null)
        {
            Console.Write(message);

            string saisie =
                Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(saisie)
                && valeurActuelle.HasValue)
            {
                return valeurActuelle;
            }

            if (!int.TryParse(saisie, out int valeur)
                || valeur <= 0)
            {
                Console.WriteLine("Valeur incorrecte.");
                return null;
            }

            return valeur;
        }

        private DateTime? LireDate(string message)
        {
            Console.Write(message);

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                Console.WriteLine("Date incorrecte.");
                return null;
            }

            return date;
        }

        private void AfficherPiece(PieceDetachee piece)
        {
            Console.WriteLine("\n----------------------------------------");

            Console.WriteLine(
                $"Reference : {piece.Reference}");

            Console.WriteLine(
                $"Designation : {piece.Designation}");

            Console.WriteLine(
                $"Prix d'achat : {piece.PrixAchat:F2} EUR");

            Console.WriteLine(
                $"Prix de vente : {piece.PrixVente:F2} EUR");

            Console.WriteLine(
                $"Quantite en stock : {piece.QuantiteStock}");

            Console.WriteLine(
                $"Seuil minimal : {piece.SeuilMin}");

            if (piece.QuantiteStock < piece.SeuilMin)
            {
                Console.WriteLine(
                    "Attention : stock sous le seuil minimal.");
            }
        }
    }
}