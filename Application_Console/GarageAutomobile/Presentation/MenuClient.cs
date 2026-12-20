using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuClient
    {
        private readonly PersonneDAO personneDAO = new PersonneDAO();

        public void AjouterClient()
        {
            Console.WriteLine("\n--- Ajouter un client ---");

            Console.Write("Identifiant (6 chiffres) : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiant)
                || identifiant < 100000 || identifiant > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            Console.Write("Nom : ");
            string nom = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Prenom : ");
            string prenom = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nom)
                || string.IsNullOrWhiteSpace(prenom))
            {
                Console.WriteLine("Le nom et le prenom sont obligatoires.");
                return;
            }

            Console.Write("GSM : ");
            string? gsm = Console.ReadLine();

            Console.Write("Rue : ");
            string? rue = Console.ReadLine();

            Console.Write("Code postal : ");
            string? codePostal = Console.ReadLine();

            Console.Write("Localite : ");
            string? localite = Console.ReadLine();

            Personne personne = new Personne
            {
                Identifiant = identifiant,
                Nom = nom,
                Prenom = prenom,
                Gsm = string.IsNullOrWhiteSpace(gsm) ? null : gsm,
                Rue = string.IsNullOrWhiteSpace(rue) ? null : rue,
                CodePostal = string.IsNullOrWhiteSpace(codePostal) ? null : codePostal,
                Localite = string.IsNullOrWhiteSpace(localite) ? null : localite
            };

            try
            {
                personneDAO.Ajouter(personne);
                Console.WriteLine("Client ajoute avec succes.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
    }
}