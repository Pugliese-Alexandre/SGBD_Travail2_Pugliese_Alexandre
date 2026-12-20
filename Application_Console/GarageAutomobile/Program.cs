using GarageAutomobile.Presentation;

namespace GarageAutomobile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MenuClient menuClient = new MenuClient();
            string? choix;

            do
            {
                Console.WriteLine("\n=== GESTION DU GARAGE AUTOMOBILE ===");
                Console.WriteLine("1. Ajouter un client");
                Console.WriteLine("2. Modifier un client");
                Console.WriteLine("3. Supprimer un client");
                Console.WriteLine("4. Consulter un client");
                Console.WriteLine("5. Rechercher un client");
                Console.WriteLine("0. Quitter");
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
                        Console.WriteLine("Au revoir !");
                        break;

                    default:
                        Console.WriteLine("Choix incorrect.");
                        break;
                }

            } while (choix != "0" && choix != null);
        }
    }
}