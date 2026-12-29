using Npgsql;

namespace GarageAutomobile.AccesDonnees
{
    public static class Connexion
    {
        public static NpgsqlConnection Ouvrir()
        {
            string motDePasse =
                Environment.GetEnvironmentVariable("GARAGE_DB_PASSWORD")
                ?? throw new InvalidOperationException("Mot de passe non configure.");

            var configuration = new NpgsqlConnectionStringBuilder
            {
                Host = "localhost",
                Port = 5432,
                Database = Environment.GetEnvironmentVariable("GARAGE_DB_NAME")
                           ?? "garage_automobile_test",
                Username = "postgres",
                Password = motDePasse
            };

            var connexion = new NpgsqlConnection(configuration.ConnectionString);

            connexion.Open();

            return connexion;
        }
    }
}