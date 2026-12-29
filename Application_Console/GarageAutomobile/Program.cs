using GarageAutomobile.Presentation;

namespace GarageAutomobile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuClient menuClient = new MenuClient();
            MenuVehicule menuVehicule = new MenuVehicule();
            MenuRendezVous menuRendezVous = new MenuRendezVous();
            MenuReparation menuReparation = new MenuReparation();
            MenuStock menuStock = new MenuStock();
            MenuFacture menuFacture = new MenuFacture();
            MenuPieceIntervention menuPieceIntervention =
                new MenuPieceIntervention();

            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DU GARAGE AUTOMOBILE ===");
                Console.WriteLine("1. Gestion des clients");
                Console.WriteLine("2. Gestion des vehicules");
                Console.WriteLine("3. Gestion des rendez-vous");
                Console.WriteLine("4. Gestion des reparations");
                Console.WriteLine("5. Gestion du stock");
                Console.WriteLine("6. Gestion des factures");
                Console.WriteLine("0. Quitter");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        GestionClients(menuClient);
                        break;

                    case "2":
                        GestionVehicules(menuVehicule);
                        break;

                    case "3":
                        GestionRendezVous(menuRendezVous);
                        break;

                    case "4":
                        GestionReparations(
                            menuReparation, menuPieceIntervention);
                        break;

                    case "5":
                        GestionStock(menuStock);
                        break;

                    case "6":
                        GestionFactures(menuFacture);
                        break;

                    case "0":
                        Console.WriteLine("Au revoir !");
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionClients(MenuClient menuClient)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DES CLIENTS ===");
                Console.WriteLine("1. Ajouter un client");
                Console.WriteLine("2. Modifier un client");
                Console.WriteLine("3. Supprimer un client");
                Console.WriteLine("4. Consulter un client");
                Console.WriteLine("5. Rechercher un client");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuClient.AjouterClient();
                        break;

                    case "2":
                        menuClient.ModifierClient();
                        break;

                    case "3":
                        menuClient.SupprimerClient();
                        break;

                    case "4":
                        menuClient.ConsulterClient();
                        break;

                    case "5":
                        menuClient.RechercherClient();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionVehicules(MenuVehicule menuVehicule)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DES VEHICULES ===");
                Console.WriteLine("1. Ajouter un vehicule");
                Console.WriteLine("2. Modifier un vehicule");
                Console.WriteLine("3. Supprimer un vehicule");
                Console.WriteLine("4. Consulter l'historique d'un vehicule");
                Console.WriteLine("5. Afficher les vehicules d'un client");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuVehicule.AjouterVehicule();
                        break;

                    case "2":
                        menuVehicule.ModifierVehicule();
                        break;

                    case "3":
                        menuVehicule.SupprimerVehicule();
                        break;

                    case "4":
                        menuVehicule.ConsulterHistoriqueVehicule();
                        break;

                    case "5":
                        menuVehicule.AfficherVehiculesClient();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionRendezVous(MenuRendezVous menuRendezVous)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DES RENDEZ-VOUS ===");
                Console.WriteLine("1. Ajouter un rendez-vous");
                Console.WriteLine("2. Modifier un rendez-vous");
                Console.WriteLine("3. Annuler un rendez-vous");
                Console.WriteLine("4. Consulter le planning");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuRendezVous.AjouterRendezVous();
                        break;

                    case "2":
                        menuRendezVous.ModifierRendezVous();
                        break;

                    case "3":
                        menuRendezVous.AnnulerRendezVous();
                        break;

                    case "4":
                        menuRendezVous.ConsulterPlanning();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionReparations(
            MenuReparation menuReparation,
            MenuPieceIntervention menuPieceIntervention)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DES REPARATIONS ===");
                Console.WriteLine("1. Ouvrir une reparation");
                Console.WriteLine("2. Cloturer une reparation");
                Console.WriteLine("3. Ajouter une intervention");
                Console.WriteLine("4. Affecter un mecanicien");
                Console.WriteLine("5. Consulter les interventions");
                Console.WriteLine("6. Lister les reparations entre deux dates");
                Console.WriteLine("7. Lister les reparations par mecanicien");
                Console.WriteLine("8. Gerer les pieces utilisees");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuReparation.OuvrirReparation();
                        break;

                    case "2":
                        menuReparation.CloturerReparation();
                        break;

                    case "3":
                        menuReparation.AjouterIntervention();
                        break;

                    case "4":
                        menuReparation.AffecterMecanicien();
                        break;

                    case "5":
                        menuReparation.ConsulterInterventions();
                        break;

                    case "6":
                        menuReparation.ListerReparationsEntreDates();
                        break;

                    case "7":
                        menuReparation.ListerReparationsParMecanicien();
                        break;

                    case "8":
                        menuPieceIntervention.AfficherMenu();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionStock(MenuStock menuStock)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DU STOCK ===");
                Console.WriteLine("1. Ajouter une piece detachee");
                Console.WriteLine("2. Modifier une piece detachee");
                Console.WriteLine("3. Supprimer une piece detachee");
                Console.WriteLine("4. Reapprovisionner le stock");
                Console.WriteLine("5. Consulter les mouvements de stock");
                Console.WriteLine("6. Lister les pieces sous le seuil minimal");
                Console.WriteLine("7. Afficher les dix pieces les plus utilisees");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuStock.AjouterPiece();
                        break;

                    case "2":
                        menuStock.ModifierPiece();
                        break;

                    case "3":
                        menuStock.SupprimerPiece();
                        break;

                    case "4":
                        menuStock.ReapprovisionnerStock();
                        break;

                    case "5":
                        menuStock.ConsulterMouvementsStock();
                        break;

                    case "6":
                        menuStock.ListerPiecesSousSeuil();
                        break;

                    case "7":
                        menuStock.AfficherTop10();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }

        static void GestionFactures(MenuFacture menuFacture)
        {
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DES FACTURES ===");
                Console.WriteLine("1. Generer une facture");
                Console.WriteLine("2. Enregistrer un paiement");
                Console.WriteLine("3. Consulter les factures impayees");
                Console.WriteLine("0. Retour au menu principal");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuFacture.GenererFacture();
                        break;

                    case "2":
                        menuFacture.EnregistrerPaiement();
                        break;

                    case "3":
                        menuFacture.ConsulterFacturesImpayees();
                        break;

                    case "0":
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }
    }
}