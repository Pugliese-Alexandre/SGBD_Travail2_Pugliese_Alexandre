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
                Console.WriteLine("0. Quitter");
                Console.Write("Votre choix : ");

                choix = Console.ReadLine();

                switch (choix)
                {
                    case "1":
                        menuClient.AjouterClient();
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