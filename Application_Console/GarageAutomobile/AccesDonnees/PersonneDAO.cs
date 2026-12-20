using Npgsql;
using NpgsqlTypes;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class PersonneDAO
    {
        public void Ajouter(Personne personne)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"INSERT INTO personne
                (identifiant, nom, prenom, gsm, rue, codePostal, localite)
                VALUES
                (@identifiant, @nom, @prenom, @gsm, @rue, @codePostal, @localite)";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("identifiant", personne.Identifiant);
            commande.Parameters.AddWithValue("nom", personne.Nom);
            commande.Parameters.AddWithValue("prenom", personne.Prenom);

            commande.Parameters.Add("gsm", NpgsqlDbType.Varchar).Value =
                (object?)personne.Gsm ?? DBNull.Value;

            commande.Parameters.Add("rue", NpgsqlDbType.Varchar).Value =
                (object?)personne.Rue ?? DBNull.Value;

            commande.Parameters.Add("codePostal", NpgsqlDbType.Varchar).Value =
                (object?)personne.CodePostal ?? DBNull.Value;

            commande.Parameters.Add("localite", NpgsqlDbType.Varchar).Value =
                (object?)personne.Localite ?? DBNull.Value;

            commande.ExecuteNonQuery();
        }
    }
}