using Npgsql;
using GarageAutomobile.Metier;

namespace GarageAutomobile.AccesDonnees
{
    public class MecanicienDAO
    {
        public Mecanicien? Consulter(string matricule)
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT m.matricule,
                m.specialite, m.date_embauche,
                m.identifiantPersonne, p.nom, p.prenom
                FROM mecanicien m
                JOIN personne p
                ON m.identifiantPersonne = p.identifiant
                WHERE m.matricule = @matricule";

            using var commande = new NpgsqlCommand(sql, connexion);

            commande.Parameters.AddWithValue(
                "matricule", matricule);

            using var lecteur = commande.ExecuteReader();

            return lecteur.Read()
                ? LireMecanicien(lecteur)
                : null;
        }

        public List<Mecanicien> Lister()
        {
            using var connexion = Connexion.Ouvrir();

            string sql = @"SELECT m.matricule,
                m.specialite, m.date_embauche,
                m.identifiantPersonne, p.nom, p.prenom
                FROM mecanicien m
                JOIN personne p
                ON m.identifiantPersonne = p.identifiant
                ORDER BY p.nom, p.prenom";

            using var commande = new NpgsqlCommand(sql, connexion);

            List<Mecanicien> mecaniciens = new List<Mecanicien>();

            using var lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                mecaniciens.Add(LireMecanicien(lecteur));
            }

            return mecaniciens;
        }

        private Mecanicien LireMecanicien(NpgsqlDataReader lecteur)
        {
            return new Mecanicien
            {
                Matricule = lecteur.GetString(0),
                Specialite = lecteur.GetString(1),
                DateEmbauche = lecteur.GetDateTime(2),
                IdentifiantPersonne = lecteur.GetInt32(3),
                Nom = lecteur.GetString(4),
                Prenom = lecteur.GetString(5)
            };
        }
    }
}