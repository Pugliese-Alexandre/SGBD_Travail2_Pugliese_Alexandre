using Npgsql;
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

        public void ModifierClient()
        {
            Console.WriteLine("\n--- Modifier un client ---");

            Console.Write("Identifiant du client : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiant)
                || identifiant < 100000 || identifiant > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            try
            {
                Personne? personne = personneDAO.Consulter(identifiant);

                if (personne == null)
                {
                    Console.WriteLine("Client introuvable.");
                    return;
                }

                Console.WriteLine("\nInformations actuelles :");
                AfficherInformations(personne);

                Console.WriteLine("\nAppuyez sur Entree pour conserver une valeur.");
                Console.WriteLine("Saisissez - pour effacer un champ facultatif.");

                personne.Nom = ModifierChamp("Nom", personne.Nom, false)!;
                personne.Prenom = ModifierChamp("Prenom", personne.Prenom, false)!;
                personne.Gsm = ModifierChamp("GSM", personne.Gsm, true);
                personne.Rue = ModifierChamp("Rue", personne.Rue, true);
                personne.CodePostal = ModifierChamp("Code postal", personne.CodePostal, true);
                personne.Localite = ModifierChamp("Localite", personne.Localite, true);

                if (personneDAO.Modifier(personne))
                {
                    Console.WriteLine("Client modifie avec succes.");
                }
                else
                {
                    Console.WriteLine("Aucune modification effectuee.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void SupprimerClient()
        {
            Console.WriteLine("\n--- Supprimer un client ---");

            Console.Write("Identifiant du client : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiant)
                || identifiant < 100000 || identifiant > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            try
            {
                Personne? personne = personneDAO.Consulter(identifiant);

                if (personne == null)
                {
                    Console.WriteLine("Client introuvable.");
                    return;
                }

                AfficherInformations(personne);

                Console.Write("\nConfirmer la suppression (O/N) : ");
                string? confirmation = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (confirmation != "O")
                {
                    Console.WriteLine("Suppression annulee.");
                    return;
                }

                if (personneDAO.Supprimer(identifiant))
                {
                    Console.WriteLine("Client supprime avec succes.");
                }
                else
                {
                    Console.WriteLine("Client introuvable.");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine("Impossible de supprimer ce client.");
                Console.WriteLine("Il est encore associe a un vehicule ou a un mecanicien.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterClient()
        {
            Console.WriteLine("\n--- Consulter un client ---");

            Console.Write("Identifiant du client : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiant)
                || identifiant < 100000 || identifiant > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            try
            {
                Personne? personne = personneDAO.Consulter(identifiant);

                if (personne == null)
                {
                    Console.WriteLine("Client introuvable.");
                    return;
                }

                AfficherInformations(personne);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void RechercherClient()
        {
            Console.WriteLine("\n--- Rechercher un client ---");

            Console.Write("Nom ou prenom : ");
            string recherche = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(recherche))
            {
                Console.WriteLine("Veuillez saisir un nom ou un prenom.");
                return;
            }

            try
            {
                List<Personne> personnes = personneDAO.Rechercher(recherche);

                if (personnes.Count == 0)
                {
                    Console.WriteLine("Aucun client trouve.");
                    return;
                }

                Console.WriteLine($"\nNombre de resultats : {personnes.Count}");

                foreach (Personne personne in personnes)
                {
                    Console.WriteLine("------------------------------");
                    AfficherInformations(personne);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private string? ModifierChamp(string libelle, string? valeurActuelle, bool facultatif)
        {
            Console.Write($"{libelle} [{valeurActuelle}] : ");
            string? saisie = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(saisie))
            {
                return valeurActuelle;
            }

            if (saisie == "-")
            {
                if (facultatif)
                {
                    return null;
                }

                Console.WriteLine("Ce champ est obligatoire.");
                return valeurActuelle;
            }

            return saisie;
        }

        private void AfficherInformations(Personne personne)
        {
            Console.WriteLine($"Identifiant : {personne.Identifiant}");
            Console.WriteLine($"Nom : {personne.Nom}");
            Console.WriteLine($"Prenom : {personne.Prenom}");
            Console.WriteLine($"GSM : {personne.Gsm}");
            Console.WriteLine($"Rue : {personne.Rue}");
            Console.WriteLine($"Code postal : {personne.CodePostal}");
            Console.WriteLine($"Localite : {personne.Localite}");
        }
    }
}