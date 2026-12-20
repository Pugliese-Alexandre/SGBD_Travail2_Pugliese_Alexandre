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

        public Personne? Consulter(int identifiant)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT identifiant, nom, prenom, gsm,
                                  rue, codePostal, localite
                           FROM personne
                           WHERE identifiant = @identifiant";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("identifiant", identifiant);

            using var lecteur = commande.ExecuteReader();

            if (lecteur.Read())
            {
                return LirePersonne(lecteur);
            }

            return null;
        }

        public bool Modifier(Personne personne)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"UPDATE personne
                           SET nom = @nom,
                               prenom = @prenom,
                               gsm = @gsm,
                               rue = @rue,
                               codePostal = @codePostal,
                               localite = @localite
                           WHERE identifiant = @identifiant";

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

            return commande.ExecuteNonQuery() > 0;
        }

        public bool Supprimer(int identifiant)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"DELETE FROM personne
                           WHERE identifiant = @identifiant";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("identifiant", identifiant);

            return commande.ExecuteNonQuery() > 0;
        }

        public List<Personne> Rechercher(string recherche)
        {
            List<Personne> personnes = new List<Personne>();

            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT identifiant, nom, prenom, gsm,
                                  rue, codePostal, localite
                           FROM personne
                           WHERE nom ILIKE @recherche
                              OR prenom ILIKE @recherche
                           ORDER BY nom, prenom";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue("recherche", "%" + recherche + "%");

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                personnes.Add(LirePersonne(lecteur));
            }

            return personnes;
        }

        private Personne LirePersonne(NpgsqlDataReader lecteur)
        {
            return new Personne
            {
                Identifiant = lecteur.GetInt32(0),
                Nom = lecteur.GetString(1),
                Prenom = lecteur.GetString(2),
                Gsm = lecteur.IsDBNull(3) ? null : lecteur.GetString(3),
                Rue = lecteur.IsDBNull(4) ? null : lecteur.GetString(4),
                CodePostal = lecteur.IsDBNull(5) ? null : lecteur.GetString(5),
                Localite = lecteur.IsDBNull(6) ? null : lecteur.GetString(6)
            };
        }
    }
}