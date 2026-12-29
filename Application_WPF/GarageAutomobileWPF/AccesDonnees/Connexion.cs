using Npgsql;
using System;

namespace GarageAutomobileWPF.AccesDonnees
{
    public static class Connexion
    {
        public static NpgsqlConnection Ouvrir()
        {
            string motDePasse =
                Environment.GetEnvironmentVariable("GARAGE_DB_PASSWORD")
                ?? throw new InvalidOperationException(
                    "Mot de passe PostgreSQL non configure.");

            var configuration = new NpgsqlConnectionStringBuilder
            {
                Host = "localhost",
                Port = 5432,
                Database = "garage_automobile_wpf",
                Username = "postgres",
                Password = motDePasse
            };

            var connexion = new NpgsqlConnection(
                configuration.ConnectionString);

            connexion.Open();

            return connexion;
        }
    }
}