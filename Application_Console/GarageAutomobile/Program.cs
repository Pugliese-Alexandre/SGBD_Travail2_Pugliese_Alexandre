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

            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DU GARAGE AUTOMOBILE ===");
                Console.WriteLine("1. Gestion des clients");
                Console.WriteLine("2. Gestion des vehicules");
                Console.WriteLine("3. Gestion des rendez-vous");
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
    }
}