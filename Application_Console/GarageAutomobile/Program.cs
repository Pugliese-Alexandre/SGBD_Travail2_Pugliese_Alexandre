using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Gestion du garage automobile");

            try
            {
                using var connexion = Connexion.Ouvrir();

                Console.WriteLine("Connexion a PostgreSQL reussie !");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur de connexion : " + ex.Message);
            }
        }
    }
}