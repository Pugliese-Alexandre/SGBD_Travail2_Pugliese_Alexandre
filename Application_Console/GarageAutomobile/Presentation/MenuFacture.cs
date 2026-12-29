using Npgsql;
using System.Globalization;
using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuFacture
    {
        private readonly FactureDAO factureDAO =
            new FactureDAO();

        private readonly ReparationDAO reparationDAO =
            new ReparationDAO();

        private readonly InterventionDAO interventionDAO =
            new InterventionDAO();

        private readonly NecessiteDAO necessiteDAO =
            new NecessiteDAO();

        private const decimal TauxTVA = 0.21m;

        public void GenererFacture()
        {
            Console.WriteLine("\n--- Generer une facture ---");

            try
            {
                int? numeroReparation =
                    LireEntier("Numero de la reparation : ");

                if (numeroReparation == null)
                    return;

                Reparation? reparation =
                    reparationDAO.Consulter(numeroReparation.Value);

                if (reparation == null)
                {
                    Console.WriteLine("Reparation introuvable.");
                    return;
                }

                if (reparation.NumeroFacture != null)
                {
                    Console.WriteLine(
                        "Cette reparation est deja facturee.");
                    return;
                }

                if (reparation.Etat != "terminé"
                    || reparation.DateCloture == null)
                {
                    Console.WriteLine(
                        "La reparation doit etre terminee.");
                    return;
                }

                List<Intervention> interventions =
                    interventionDAO.ListerParReparation(
                        numeroReparation.Value);

                if (interventions.Count == 0
                    || interventions.Any(i => i.TempsReel == null))
                {
                    Console.WriteLine(
                        "Les temps reels doivent etre renseignes.");
                    return;
                }

                decimal montantMainOeuvre = 0;
                decimal montantPieces = 0;

                Console.WriteLine(
                    $"\nReparation : {reparation.Numero}");

                Console.WriteLine(
                    $"Vehicule : {reparation.Immatriculation}");

                foreach (Intervention intervention in interventions)
                {
                    decimal montantIntervention =
                        intervention.TempsReel!.Value
                        * intervention.CoutHoraire;

                    montantMainOeuvre += montantIntervention;

                    Console.WriteLine(
                        "\n----------------------------------------");

                    Console.WriteLine(
                        $"Intervention : {intervention.Description}");

                    Console.WriteLine(
                        $"Temps reel : {intervention.TempsReel} h");

                    Console.WriteLine(
                        $"Cout horaire : {intervention.CoutHoraire:F2} EUR");

                    Console.WriteLine(
                        $"Main-d'oeuvre : {montantIntervention:F2} EUR");

                    List<PieceUtilisee> pieces =
                        necessiteDAO.ListerParIntervention(
                            intervention.Identifiant);

                    foreach (PieceUtilisee piece in pieces)
                    {
                        montantPieces += piece.Montant;

                        Console.WriteLine(
                            $"Piece : {piece.Designation}");

                        Console.WriteLine(
                            $"  {piece.Quantite} x {piece.PrixVente:F2} EUR = {piece.Montant:F2} EUR");
                    }
                }

                decimal montantHTVA = decimal.Round(
                    montantMainOeuvre + montantPieces,
                    2, MidpointRounding.AwayFromZero);

                decimal montantTVA = decimal.Round(
                    montantHTVA * TauxTVA,
                    2, MidpointRounding.AwayFromZero);

                decimal montantTVAC = montantHTVA + montantTVA;

                if (montantHTVA <= 0
                    || montantTVA <= 0
                    || montantTVAC > 99999999.99m)
                {
                    Console.WriteLine("Montant de facture incorrect.");
                    return;
                }

                Console.WriteLine("\n--- Resume de la facture ---");

                Console.WriteLine(
                    $"Main-d'oeuvre : {montantMainOeuvre:F2} EUR");

                Console.WriteLine(
                    $"Pieces : {montantPieces:F2} EUR");

                Console.WriteLine(
                    $"Total HTVA : {montantHTVA:F2} EUR");

                Console.WriteLine(
                    $"TVA (21 %) : {montantTVA:F2} EUR");

                Console.WriteLine(
                    $"Total TVAC : {montantTVAC:F2} EUR");

                int? numeroFacture =
                    LireEntier("\nNumero de la facture : ");

                if (numeroFacture == null)
                    return;

                if (factureDAO.Consulter(numeroFacture.Value) != null)
                {
                    Console.WriteLine(
                        "Ce numero de facture existe deja.");
                    return;
                }

                Console.Write(
                    "Date de facturation (jj/mm/aaaa) : ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dateFacture))
                {
                    Console.WriteLine("Date incorrecte.");
                    return;
                }

                if (dateFacture.Date <
                    reparation.DateCloture.Value.Date
                    || dateFacture.Date > DateTime.Today)
                {
                    Console.WriteLine(
                        "Date de facturation incorrecte.");
                    return;
                }

                Console.Write("Confirmer la facturation (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine("Facturation annulee.");
                    return;
                }

                Facture facture = new Facture
                {
                    Numero = numeroFacture.Value,
                    DateFacture = dateFacture,
                    Statut = "non payée",
                    MontantHTVA = montantHTVA,
                    MontantTVA = montantTVA,
                    MontantTVAC = montantTVAC,
                    MontantMainOeuvre = montantMainOeuvre,
                    MontantPieces = montantPieces,
                    NumeroReparation = numeroReparation.Value
                };

                factureDAO.Generer(
                    facture,
                    numeroReparation.Value,
                    montantMainOeuvre,
                    montantPieces);

                Console.WriteLine(
                    "\nFacture generee avec succes.");

                Console.WriteLine(
                    "La reparation est maintenant facturee.");

                Facture? factureEnregistree =
                    factureDAO.Consulter(numeroFacture.Value);

                if (factureEnregistree != null)
                    AfficherFacture(factureEnregistree);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine(
                    "Le numero de facture existe deja.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void EnregistrerPaiement()
        {
            Console.WriteLine("\n--- Enregistrer un paiement ---");

            try
            {
                int? numero = LireEntier("Numero de la facture : ");

                if (numero == null)
                    return;

                Facture? facture =
                    factureDAO.Consulter(numero.Value);

                if (facture == null)
                {
                    Console.WriteLine("Facture introuvable.");
                    return;
                }

                AfficherFacture(facture);

                if (facture.Statut == "payée")
                {
                    Console.WriteLine(
                        "Cette facture est deja payee.");
                    return;
                }

                Console.Write(
                    "\nConfirmer le paiement integral (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine("Paiement annule.");
                    return;
                }

                if (factureDAO.EnregistrerPaiement(numero.Value))
                {
                    Console.WriteLine(
                        "Paiement enregistre avec succes.");

                    Console.WriteLine("Nouveau statut : payee.");
                }
                else
                {
                    Console.WriteLine(
                        "Impossible d'enregistrer le paiement.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterFacturesImpayees()
        {
            Console.WriteLine("\n--- Factures impayees ---");

            try
            {
                List<Facture> factures =
                    factureDAO.ListerImpayees();

                if (factures.Count == 0)
                {
                    Console.WriteLine("Aucune facture impayee.");
                    return;
                }

                foreach (Facture facture in factures)
                {
                    AfficherFacture(facture);
                }

                decimal total =
                    factures.Sum(f => f.MontantTVAC);

                Console.WriteLine("\n--- Resume ---");

                Console.WriteLine(
                    $"Nombre de factures impayees : {factures.Count}");

                Console.WriteLine(
                    $"Montant total impaye : {total:F2} EUR");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private int? LireEntier(string message)
        {
            Console.Write(message);

            if (!int.TryParse(
                Console.ReadLine(), out int valeur)
                || valeur <= 0)
            {
                Console.WriteLine("Valeur incorrecte.");
                return null;
            }

            return valeur;
        }

        private void AfficherFacture(Facture facture)
        {
            Console.WriteLine(
                "\n----------------------------------------");

            Console.WriteLine(
                $"Numero de facture : {facture.Numero}");

            Console.WriteLine(
                $"Date : {facture.DateFacture:dd/MM/yyyy}");

            Console.WriteLine(
                $"Reparation : {facture.NumeroReparation}");

            Console.WriteLine(
                $"Vehicule : {facture.Immatriculation}");

            Console.WriteLine(
                $"Client : {facture.PrenomClient} {facture.NomClient}");

            Console.WriteLine(
                $"Montant HTVA : {facture.MontantHTVA:F2} EUR");

            Console.WriteLine(
                $"Montant TVA : {facture.MontantTVA:F2} EUR");

            Console.WriteLine(
                $"Montant TVAC : {facture.MontantTVAC:F2} EUR");

            Console.WriteLine(
                $"Statut : {facture.Statut}");
        }
    }
}