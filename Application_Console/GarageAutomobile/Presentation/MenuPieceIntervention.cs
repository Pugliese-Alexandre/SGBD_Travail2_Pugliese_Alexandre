using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuPieceIntervention
    {
        private readonly NecessiteDAO necessiteDAO =
            new NecessiteDAO();

        private readonly PieceDetacheeDAO pieceDAO =
            new PieceDetacheeDAO();

        private readonly InterventionDAO interventionDAO =
            new InterventionDAO();

        public void AfficherMenu()
        {
            string? choix;

            do
            {
                Console.WriteLine(
                    "\n=== PIECES UTILISEES DANS LES INTERVENTIONS ===");

                Console.WriteLine("1. Ajouter ou modifier une piece");
                Console.WriteLine("2. Retirer une piece");
                Console.WriteLine("3. Consulter les pieces utilisees");
                Console.WriteLine("0. Retour");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        EnregistrerPiece();
                        break;

                    case "2":
                        RetirerPiece();
                        break;

                    case "3":
                        ConsulterPieces();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        private void EnregistrerPiece()
        {
            Console.WriteLine(
                "\n--- Ajouter ou modifier une piece utilisee ---");

            try
            {
                int? identifiant = LireIntervention();

                if (identifiant == null)
                    return;

                Console.Write("Reference de la piece : ");

                string reference =
                    Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

                PieceDetachee? piece =
                    pieceDAO.Consulter(reference);

                if (piece == null)
                {
                    Console.WriteLine("Piece introuvable.");
                    return;
                }

                List<PieceUtilisee> pieces =
                    necessiteDAO.ListerParIntervention(
                        identifiant.Value);

                PieceUtilisee? pieceExistante =
                    pieces.FirstOrDefault(
                        p => p.ReferencePiece == reference);

                int quantiteActuelle =
                    pieceExistante?.Quantite ?? 0;

                Console.WriteLine(
                    $"Designation : {piece.Designation}");

                Console.WriteLine(
                    $"Stock disponible : {piece.QuantiteStock}");

                Console.WriteLine(
                    $"Quantite deja utilisee : {quantiteActuelle}");

                Console.WriteLine(
                    $"Prix unitaire : {piece.PrixVente:F2} EUR");

                Console.Write("Nouvelle quantite totale : ");

                if (!int.TryParse(
                    Console.ReadLine(), out int quantite)
                    || quantite <= 0)
                {
                    Console.WriteLine("Quantite incorrecte.");
                    return;
                }

                if ((long)quantite >
                    (long)piece.QuantiteStock + quantiteActuelle)
                {
                    Console.WriteLine("Stock insuffisant.");
                    return;
                }

                Console.Write("Confirmer (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine("Operation annulee.");
                    return;
                }

                necessiteDAO.EnregistrerPiece(
                    identifiant.Value, reference, quantite);

                PieceDetachee? pieceActualisee =
                    pieceDAO.Consulter(reference);

                Console.WriteLine(
                    "Piece enregistree avec succes.");

                Console.WriteLine(
                    $"Quantite utilisee : {quantite}");

                Console.WriteLine(
                    $"Stock restant : {pieceActualisee?.QuantiteStock}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private void RetirerPiece()
        {
            Console.WriteLine("\n--- Retirer une piece utilisee ---");

            try
            {
                int? identifiant = LireIntervention();

                if (identifiant == null)
                    return;

                Console.Write("Reference de la piece : ");

                string reference =
                    Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

                Console.Write("Confirmer le retrait (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine("Operation annulee.");
                    return;
                }

                if (necessiteDAO.SupprimerPiece(
                    identifiant.Value, reference))
                {
                    Console.WriteLine(
                        "Piece retiree avec succes.");

                    Console.WriteLine(
                        "La quantite a ete restituee au stock.");
                }
                else
                {
                    Console.WriteLine(
                        "Cette piece n'est pas associee a l'intervention.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private void ConsulterPieces()
        {
            Console.WriteLine("\n--- Consulter les pieces utilisees ---");

            try
            {
                int? identifiant = LireIntervention();

                if (identifiant == null)
                    return;

                List<PieceUtilisee> pieces =
                    necessiteDAO.ListerParIntervention(
                        identifiant.Value);

                if (pieces.Count == 0)
                {
                    Console.WriteLine("Aucune piece utilisee.");
                    return;
                }

                foreach (PieceUtilisee piece in pieces)
                {
                    Console.WriteLine(
                        "\n----------------------------------------");

                    Console.WriteLine(
                        $"Reference : {piece.ReferencePiece}");

                    Console.WriteLine(
                        $"Designation : {piece.Designation}");

                    Console.WriteLine(
                        $"Quantite : {piece.Quantite}");

                    Console.WriteLine(
                        $"Prix unitaire : {piece.PrixVente:F2} EUR");

                    Console.WriteLine(
                        $"Montant : {piece.Montant:F2} EUR");
                }

                Console.WriteLine(
                    $"\nTotal des pieces HTVA : {pieces.Sum(p => p.Montant):F2} EUR");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private int? LireIntervention()
        {
            Console.Write("Identifiant de l'intervention : ");

            if (!int.TryParse(
                Console.ReadLine(), out int identifiant)
                || identifiant <= 0)
            {
                Console.WriteLine("Identifiant incorrect.");
                return null;
            }

            Intervention? intervention =
                interventionDAO.Consulter(identifiant);

            if (intervention == null)
            {
                Console.WriteLine("Intervention introuvable.");
                return null;
            }

            Console.WriteLine(
                $"Intervention : {intervention.Description}");

            return identifiant;
        }
    }
}