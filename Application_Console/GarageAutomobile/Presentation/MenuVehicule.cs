    using Npgsql;
using System.Globalization;
using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuVehicule
    {
        private readonly VehiculeDAO vehiculeDAO = new VehiculeDAO();
        private readonly PersonneDAO personneDAO = new PersonneDAO();

        public void AjouterVehicule()
        {
            Console.WriteLine("\n--- Ajouter un vehicule ---");

            Console.Write("Immatriculation : ");
            string immatriculation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            Console.Write("Date de mise en circulation (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateMiseCirculation)
                || dateMiseCirculation > DateTime.Today)
            {
                Console.WriteLine("Date incorrecte.");
                return;
            }

            Console.Write("Kilometrage : ");

            if (!int.TryParse(Console.ReadLine(), out int kilometrage)
                || kilometrage < 0)
            {
                Console.WriteLine("Kilometrage incorrect.");
                return;
            }

            string? carburant = ChoisirCarburant();

            if (carburant == null)
            {
                Console.WriteLine("Carburant incorrect.");
                return;
            }

            Console.Write("Couleur : ");
            string? couleur = Console.ReadLine()?.Trim();

            Console.Write("Marque : ");
            string marque = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Modele : ");
            string modele = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(marque)
                || string.IsNullOrWhiteSpace(modele))
            {
                Console.WriteLine("La marque et le modele sont obligatoires.");
                return;
            }

            Console.Write("Identifiant du client : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiantClient)
                || identifiantClient < 100000
                || identifiantClient > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            try
            {
                Personne? client = personneDAO.Consulter(identifiantClient);

                if (client == null)
                {
                    Console.WriteLine("Client introuvable.");
                    return;
                }

                Vehicule vehicule = new Vehicule
                {
                    Immatriculation = immatriculation,
                    DateMiseCirculation = dateMiseCirculation,
                    Kilometrage = kilometrage,
                    Carburant = carburant,
                    Couleur = string.IsNullOrWhiteSpace(couleur) ? null : couleur,
                    Marque = marque,
                    Modele = modele,
                    IdentifiantClient = identifiantClient
                };

                vehiculeDAO.Ajouter(vehicule);

                Console.WriteLine("Vehicule ajoute avec succes.");
                Console.WriteLine($"Proprietaire : {client.Prenom} {client.Nom}");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine("Cette immatriculation existe deja.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine("Le client associe n'existe pas.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ModifierVehicule()
        {
            Console.WriteLine("\n--- Modifier un vehicule ---");

            Console.Write("Immatriculation : ");
            string immatriculation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            try
            {
                Vehicule? vehicule = vehiculeDAO.Consulter(immatriculation);

                if (vehicule == null)
                {
                    Console.WriteLine("Vehicule introuvable.");
                    return;
                }

                Console.WriteLine("\nInformations actuelles :");
                AfficherInformations(vehicule);

                Console.WriteLine("\nAppuyez sur Entree pour conserver une valeur.");
                Console.WriteLine("Saisissez - pour effacer la couleur.");

                Console.Write($"Date de mise en circulation [{vehicule.DateMiseCirculation:dd/MM/yyyy}] : ");
                string? saisieDate = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(saisieDate))
                {
                    if (!DateTime.TryParseExact(
                        saisieDate,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime nouvelleDate)
                        || nouvelleDate > DateTime.Today)
                    {
                        Console.WriteLine("Date incorrecte.");
                        return;
                    }

                    vehicule.DateMiseCirculation = nouvelleDate;
                }

                Console.Write($"Kilometrage [{vehicule.Kilometrage}] : ");
                string? saisieKilometrage = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(saisieKilometrage))
                {
                    if (!int.TryParse(saisieKilometrage, out int nouveauKilometrage)
                        || nouveauKilometrage < 0)
                    {
                        Console.WriteLine("Kilometrage incorrect.");
                        return;
                    }

                    if (nouveauKilometrage < vehicule.Kilometrage)
                    {
                        Console.WriteLine("Le kilometrage ne peut pas diminuer.");
                        return;
                    }

                    vehicule.Kilometrage = nouveauKilometrage;
                }

                string? carburant = ChoisirCarburant(vehicule.Carburant);

                if (carburant == null)
                {
                    Console.WriteLine("Carburant incorrect.");
                    return;
                }

                vehicule.Carburant = carburant;

                vehicule.Couleur = ModifierChamp(
                    "Couleur", vehicule.Couleur, true);

                vehicule.Marque = ModifierChamp(
                    "Marque", vehicule.Marque, false)!;

                vehicule.Modele = ModifierChamp(
                    "Modele", vehicule.Modele, false)!;

                Console.Write($"Identifiant du client [{vehicule.IdentifiantClient}] : ");
                string? saisieClient = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(saisieClient))
                {
                    if (!int.TryParse(saisieClient, out int nouvelIdentifiant)
                        || nouvelIdentifiant < 100000
                        || nouvelIdentifiant > 999999)
                    {
                        Console.WriteLine("Identifiant incorrect.");
                        return;
                    }

                    if (personneDAO.Consulter(nouvelIdentifiant) == null)
                    {
                        Console.WriteLine("Client introuvable.");
                        return;
                    }

                    vehicule.IdentifiantClient = nouvelIdentifiant;
                }

                if (vehiculeDAO.Modifier(vehicule))
                {
                    Console.WriteLine("Vehicule modifie avec succes.");
                }
                else
                {
                    Console.WriteLine("Aucune modification effectuee.");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine("Le client associe n'existe pas.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void SupprimerVehicule()
        {
            Console.WriteLine("\n--- Supprimer un vehicule ---");

            Console.Write("Immatriculation : ");
            string immatriculation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            try
            {
                Vehicule? vehicule = vehiculeDAO.Consulter(immatriculation);

                if (vehicule == null)
                {
                    Console.WriteLine("Vehicule introuvable.");
                    return;
                }

                AfficherInformations(vehicule);

                Console.Write("\nConfirmer la suppression (O/N) : ");
                string? confirmation = Console.ReadLine()?.Trim().ToUpperInvariant();

                if (confirmation != "O")
                {
                    Console.WriteLine("Suppression annulee.");
                    return;
                }

                if (vehiculeDAO.Supprimer(immatriculation))
                {
                    Console.WriteLine("Vehicule supprime avec succes.");
                }
                else
                {
                    Console.WriteLine("Vehicule introuvable.");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine("Impossible de supprimer ce vehicule.");
                Console.WriteLine("Il est encore associe a des rendez-vous.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterHistoriqueVehicule()
        {
            Console.WriteLine("\n--- Historique d'un vehicule ---");

            Console.Write("Immatriculation : ");
            string immatriculation = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            try
            {
                Vehicule? vehicule = vehiculeDAO.Consulter(immatriculation);

                if (vehicule == null)
                {
                    Console.WriteLine("Vehicule introuvable.");
                    return;
                }

                Console.WriteLine("\nInformations du vehicule :");
                AfficherInformations(vehicule);

                List<HistoriqueVehicule> historique =
                    vehiculeDAO.ConsulterHistorique(immatriculation);

                if (historique.Count == 0)
                {
                    Console.WriteLine("\nAucun historique pour ce vehicule.");
                    return;
                }

                Console.WriteLine("\n=== HISTORIQUE DU VEHICULE ===");

                var rendezVous = historique.GroupBy(h => new
                {
                    h.DateRendezVous,
                    h.Heure
                });

                foreach (var groupe in rendezVous)
                {
                    HistoriqueVehicule premier = groupe.First();

                    Console.WriteLine("\n----------------------------------------");

                    Console.WriteLine(
                        $"Rendez-vous : {premier.DateRendezVous:dd/MM/yyyy}");

                    Console.WriteLine(
                        $"Heure : {premier.Heure:hh\\:mm}");

                    Console.WriteLine($"Motif : {premier.Motif}");
                    Console.WriteLine($"Statut : {premier.StatutRendezVous}");

                    if (premier.NumeroReparation == null)
                    {
                        Console.WriteLine("Aucune reparation associee.");
                        continue;
                    }

                    Console.WriteLine("\nReparation :");
                    Console.WriteLine($"Numero : {premier.NumeroReparation}");
                    Console.WriteLine($"Etat : {premier.EtatReparation}");

                    Console.WriteLine(
                        $"Date d'ouverture : {premier.DateOuverture:dd/MM/yyyy}");

                    Console.WriteLine(
                        $"Date de cloture : {premier.DateCloture?.ToString("dd/MM/yyyy") ?? "Non cloturee"}");

                    Console.WriteLine("\nInterventions :");

                    bool interventionPresente = false;

                    foreach (HistoriqueVehicule element in groupe)
                    {
                        if (element.IdentifiantIntervention == null)
                        {
                            continue;
                        }

                        interventionPresente = true;

                        Console.WriteLine(
                            $"\nIntervention n° {element.IdentifiantIntervention}");

                        Console.WriteLine(
                            $"Description : {element.DescriptionIntervention}");

                        Console.WriteLine(
                            $"Temps prevu : {element.TempsPrevu} h");

                        Console.WriteLine(
                            $"Temps reel : {element.TempsReel?.ToString() ?? "Non renseigne"}");

                        Console.WriteLine(
                            $"Mecanicien : {element.MatriculeMecanicien}");
                    }

                    if (!interventionPresente)
                    {
                        Console.WriteLine("Aucune intervention.");
                    }
                }

                Console.WriteLine("\n----------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void AfficherVehiculesClient()
        {
            Console.WriteLine("\n--- Vehicules d'un client ---");

            Console.Write("Identifiant du client : ");

            if (!int.TryParse(Console.ReadLine(), out int identifiantClient)
                || identifiantClient < 100000
                || identifiantClient > 999999)
            {
                Console.WriteLine("Identifiant incorrect.");
                return;
            }

            try
            {
                Personne? client = personneDAO.Consulter(identifiantClient);

                if (client == null)
                {
                    Console.WriteLine("Client introuvable.");
                    return;
                }

                Console.WriteLine($"\nClient : {client.Prenom} {client.Nom}");

                List<Vehicule> vehicules =
                    vehiculeDAO.ListerVehiculesClient(identifiantClient);

                if (vehicules.Count == 0)
                {
                    Console.WriteLine("Aucun vehicule associe a ce client.");
                    return;
                }

                Console.WriteLine($"Nombre de vehicules : {vehicules.Count}");

                foreach (Vehicule vehicule in vehicules)
                {
                    Console.WriteLine("\n----------------------------------------");

                    AfficherInformations(vehicule);
                }

                Console.WriteLine("\n----------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private string? ChoisirCarburant(string? carburantActuel = null)
        {
            Console.WriteLine("\nType de carburant :");
            Console.WriteLine("1. Essence");
            Console.WriteLine("2. Diesel");
            Console.WriteLine("3. Biocarburant");
            Console.WriteLine("4. Carburant gazeux");

            if (carburantActuel != null)
            {
                Console.Write($"Votre choix [{carburantActuel}] : ");
            }
            else
            {
                Console.Write("Votre choix : ");
            }

            string? choix = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(choix))
            {
                return carburantActuel;
            }

            return choix switch
            {
                "1" => "essence",
                "2" => "diesel",
                "3" => "biocarburant",
                "4" => "carburant gazeux",
                _ => null
            };
        }

        private string? ModifierChamp(
            string libelle, string? valeurActuelle, bool facultatif)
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

        private void AfficherInformations(Vehicule vehicule)
        {
            Console.WriteLine($"Immatriculation : {vehicule.Immatriculation}");
            Console.WriteLine($"Date de mise en circulation : {vehicule.DateMiseCirculation:dd/MM/yyyy}");
            Console.WriteLine($"Kilometrage : {vehicule.Kilometrage}");
            Console.WriteLine($"Carburant : {vehicule.Carburant}");
            Console.WriteLine($"Couleur : {vehicule.Couleur}");
            Console.WriteLine($"Marque : {vehicule.Marque}");
            Console.WriteLine($"Modele : {vehicule.Modele}");
            Console.WriteLine($"Identifiant du client : {vehicule.IdentifiantClient}");
        }
    }
}