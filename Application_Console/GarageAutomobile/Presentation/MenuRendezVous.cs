using Npgsql;
using System.Globalization;
using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuRendezVous
    {
        private readonly RendezVousDAO rendezVousDAO = new RendezVousDAO();
        private readonly VehiculeDAO vehiculeDAO = new VehiculeDAO();
        private readonly PersonneDAO personneDAO = new PersonneDAO();

        public void AjouterRendezVous()
        {
            Console.WriteLine("\n--- Ajouter un rendez-vous ---");

            Console.Write("Immatriculation : ");
            string immatriculation =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            try
            {
                Vehicule? vehicule =
                    vehiculeDAO.Consulter(immatriculation);

                if (vehicule == null)
                {
                    Console.WriteLine("Vehicule introuvable.");
                    return;
                }

                Console.WriteLine(
                    $"Vehicule : {vehicule.Marque} {vehicule.Modele}");

                Console.Write("Date du rendez-vous (jj/mm/aaaa) : ");

                if (!DateTime.TryParseExact(
                    Console.ReadLine(),
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dateRendezVous)
                    || dateRendezVous < DateTime.Today)
                {
                    Console.WriteLine("Date incorrecte.");
                    return;
                }

                Console.Write("Heure du rendez-vous (hh:mm) : ");

                if (!TimeSpan.TryParseExact(
                    Console.ReadLine(),
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan heure))
                {
                    Console.WriteLine("Heure incorrecte.");
                    return;
                }

                if (dateRendezVous.Date.Add(heure) < DateTime.Now)
                {
                    Console.WriteLine(
                        "Le rendez-vous ne peut pas etre dans le passe.");
                    return;
                }

                Console.Write("Motif du rendez-vous : ");
                string motif = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(motif))
                {
                    Console.WriteLine("Le motif est obligatoire.");
                    return;
                }

                if (motif.Length > 255)
                {
                    Console.WriteLine(
                        "Le motif ne peut pas depasser 255 caracteres.");
                    return;
                }

                string? statut = ChoisirStatut();

                if (statut == null)
                {
                    Console.WriteLine("Statut incorrect.");
                    return;
                }

                RendezVous rendezVous = new RendezVous
                {
                    Immatriculation = immatriculation,
                    DateRendezVous = dateRendezVous,
                    Heure = heure,
                    Motif = motif,
                    Statut = statut,
                    NumeroReparation = null
                };

                rendezVousDAO.Ajouter(rendezVous);

                Console.WriteLine("\nRendez-vous ajoute avec succes.");

                AfficherInformations(rendezVous);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine(
                    "Ce vehicule possede deja un rendez-vous a cette date et heure.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                Console.WriteLine("Le vehicule associe n'existe pas.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ModifierRendezVous()
        {
            Console.WriteLine("\n--- Modifier un rendez-vous ---");

            Console.Write("Immatriculation : ");
            string immatriculation =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            Console.Write("Date actuelle du rendez-vous (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime ancienneDate))
            {
                Console.WriteLine("Date incorrecte.");
                return;
            }

            Console.Write("Heure actuelle du rendez-vous (hh:mm) : ");

            if (!TimeSpan.TryParseExact(
                Console.ReadLine(),
                @"hh\:mm",
                CultureInfo.InvariantCulture,
                out TimeSpan ancienneHeure))
            {
                Console.WriteLine("Heure incorrecte.");
                return;
            }

            try
            {
                RendezVous? rendezVous = rendezVousDAO.Consulter(
                    immatriculation, ancienneDate, ancienneHeure);

                if (rendezVous == null)
                {
                    Console.WriteLine("Rendez-vous introuvable.");
                    return;
                }

                Console.WriteLine("\nInformations actuelles :");
                AfficherInformations(rendezVous);

                if (rendezVous.Statut == "annulé"
                    || rendezVous.Statut == "réalisé")
                {
                    Console.WriteLine(
                        "Ce rendez-vous ne peut plus etre modifie.");
                    return;
                }

                if (rendezVous.NumeroReparation != null)
                {
                    Console.WriteLine(
                        "Une reparation est deja associee a ce rendez-vous.");
                    return;
                }

                Console.WriteLine(
                    "\nAppuyez sur Entree pour conserver une valeur.");

                Console.Write(
                    $"Nouvelle date [{rendezVous.DateRendezVous:dd/MM/yyyy}] : ");

                string? saisieDate = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(saisieDate))
                {
                    if (!DateTime.TryParseExact(
                        saisieDate,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime nouvelleDate)
                        || nouvelleDate < DateTime.Today)
                    {
                        Console.WriteLine("Date incorrecte.");
                        return;
                    }

                    rendezVous.DateRendezVous = nouvelleDate;
                }

                Console.Write(
                    $"Nouvelle heure [{rendezVous.Heure:hh\\:mm}] : ");

                string? saisieHeure = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(saisieHeure))
                {
                    if (!TimeSpan.TryParseExact(
                        saisieHeure,
                        @"hh\:mm",
                        CultureInfo.InvariantCulture,
                        out TimeSpan nouvelleHeure))
                    {
                        Console.WriteLine("Heure incorrecte.");
                        return;
                    }

                    rendezVous.Heure = nouvelleHeure;
                }

                if (rendezVous.DateRendezVous.Date.Add(
                    rendezVous.Heure) < DateTime.Now)
                {
                    Console.WriteLine(
                        "Le rendez-vous ne peut pas etre dans le passe.");
                    return;
                }

                Console.Write($"Nouveau motif [{rendezVous.Motif}] : ");

                string? nouveauMotif = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(nouveauMotif))
                {
                    if (nouveauMotif.Length > 255)
                    {
                        Console.WriteLine(
                            "Le motif ne peut pas depasser 255 caracteres.");
                        return;
                    }

                    rendezVous.Motif = nouveauMotif;
                }

                string? statut = ChoisirStatut(rendezVous.Statut);

                if (statut == null)
                {
                    Console.WriteLine("Statut incorrect.");
                    return;
                }

                rendezVous.Statut = statut;

                if (rendezVousDAO.Modifier(
                    rendezVous, ancienneDate, ancienneHeure))
                {
                    Console.WriteLine(
                        "\nRendez-vous modifie avec succes.");

                    AfficherInformations(rendezVous);
                }
                else
                {
                    Console.WriteLine(
                        "Aucune modification effectuee.");
                }
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine(
                    "Ce vehicule possede deja un rendez-vous a cette date et heure.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void AnnulerRendezVous()
        {
            Console.WriteLine("\n--- Annuler un rendez-vous ---");

            Console.Write("Immatriculation : ");
            string immatriculation =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("L'immatriculation est obligatoire.");
                return;
            }

            Console.Write("Date du rendez-vous (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateRendezVous))
            {
                Console.WriteLine("Date incorrecte.");
                return;
            }

            Console.Write("Heure du rendez-vous (hh:mm) : ");

            if (!TimeSpan.TryParseExact(
                Console.ReadLine(),
                @"hh\:mm",
                CultureInfo.InvariantCulture,
                out TimeSpan heure))
            {
                Console.WriteLine("Heure incorrecte.");
                return;
            }

            try
            {
                RendezVous? rendezVous = rendezVousDAO.Consulter(
                    immatriculation, dateRendezVous, heure);

                if (rendezVous == null)
                {
                    Console.WriteLine("Rendez-vous introuvable.");
                    return;
                }

                Console.WriteLine("\nInformations du rendez-vous :");
                AfficherInformations(rendezVous);

                if (rendezVous.Statut == "annulé")
                {
                    Console.WriteLine("Ce rendez-vous est deja annule.");
                    return;
                }

                if (rendezVous.Statut == "réalisé")
                {
                    Console.WriteLine(
                        "Impossible d'annuler un rendez-vous realise.");
                    return;
                }

                if (rendezVous.NumeroReparation != null)
                {
                    Console.WriteLine(
                        "Une reparation est deja associee a ce rendez-vous.");
                    return;
                }

                Console.Write("\nConfirmer l'annulation (O/N) : ");

                string? confirmation =
                    Console.ReadLine()?.Trim().ToUpperInvariant();

                if (confirmation != "O")
                {
                    Console.WriteLine("Annulation abandonnee.");
                    return;
                }

                if (rendezVousDAO.Annuler(
                    immatriculation, dateRendezVous, heure))
                {
                    Console.WriteLine(
                        "\nRendez-vous annule avec succes.");

                    rendezVous.Statut = "annulé";

                    AfficherInformations(rendezVous);
                }
                else
                {
                    Console.WriteLine(
                        "Impossible d'annuler ce rendez-vous.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterPlanning()
        {
            Console.WriteLine("\n--- Consulter le planning ---");

            Console.Write("Date de debut (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateDebut))
            {
                Console.WriteLine("Date de debut incorrecte.");
                return;
            }

            Console.Write("Date de fin (jj/mm/aaaa) : ");

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime dateFin))
            {
                Console.WriteLine("Date de fin incorrecte.");
                return;
            }

            if (dateFin < dateDebut)
            {
                Console.WriteLine(
                    "La date de fin doit etre superieure ou egale a la date de debut.");
                return;
            }

            try
            {
                List<RendezVous> rendezVous =
                    rendezVousDAO.ConsulterPlanning(dateDebut, dateFin);

                if (rendezVous.Count == 0)
                {
                    Console.WriteLine(
                        "Aucun rendez-vous pour cette periode.");
                    return;
                }

                Console.WriteLine("\n=== PLANNING DES RENDEZ-VOUS ===");

                Console.WriteLine(
                    $"Periode : du {dateDebut:dd/MM/yyyy} au {dateFin:dd/MM/yyyy}");

                Console.WriteLine(
                    $"Nombre de rendez-vous : {rendezVous.Count}");

                var groupes = rendezVous.GroupBy(
                    r => r.DateRendezVous.Date);

                foreach (var groupe in groupes)
                {
                    Console.WriteLine(
                        $"\n========== {groupe.Key:dd/MM/yyyy} ==========");

                    foreach (RendezVous rdv in groupe)
                    {
                        Console.WriteLine(
                            "\n----------------------------------------");

                        Console.WriteLine($"Heure : {rdv.Heure:hh\\:mm}");

                        Console.WriteLine(
                            $"Immatriculation : {rdv.Immatriculation}");

                        Vehicule? vehicule =
                            vehiculeDAO.Consulter(rdv.Immatriculation);

                        if (vehicule != null)
                        {
                            Console.WriteLine(
                                $"Vehicule : {vehicule.Marque} {vehicule.Modele}");

                            Personne? client =
                                personneDAO.Consulter(
                                    vehicule.IdentifiantClient);

                            if (client != null)
                            {
                                Console.WriteLine(
                                    $"Client : {client.Prenom} {client.Nom}");

                                Console.WriteLine(
                                    $"GSM : {client.Gsm ?? "Non renseigne"}");
                            }
                        }

                        Console.WriteLine($"Motif : {rdv.Motif}");
                        Console.WriteLine($"Statut : {rdv.Statut}");

                        Console.WriteLine(
                            $"Reparation : {rdv.NumeroReparation?.ToString() ?? "Aucune"}");
                    }
                }

                Console.WriteLine("\n=== RESUME DU PLANNING ===");

                Console.WriteLine(
                    $"Prevus : {rendezVous.Count(r => r.Statut == "prévu")}");

                Console.WriteLine(
                    $"Confirmes : {rendezVous.Count(r => r.Statut == "confirmé")}");

                Console.WriteLine(
                    $"Annules : {rendezVous.Count(r => r.Statut == "annulé")}");

                Console.WriteLine(
                    $"Realises : {rendezVous.Count(r => r.Statut == "réalisé")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }
        private string? ChoisirStatut(string? statutActuel = null)
        {
            Console.WriteLine("\nStatut du rendez-vous :");
            Console.WriteLine("1. Prevu");
            Console.WriteLine("2. Confirme");

            if (statutActuel != null)
            {
                Console.Write($"Votre choix [{statutActuel}] : ");
            }
            else
            {
                Console.Write("Votre choix : ");
            }

            string? choix = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(choix))
            {
                return statutActuel;
            }

            return choix switch
            {
                "1" => "prévu",
                "2" => "confirmé",
                _ => null
            };
        }

        private void AfficherInformations(RendezVous rendezVous)
        {
            Console.WriteLine(
                $"Immatriculation : {rendezVous.Immatriculation}");

            Console.WriteLine(
                $"Date : {rendezVous.DateRendezVous:dd/MM/yyyy}");

            Console.WriteLine(
                $"Heure : {rendezVous.Heure:hh\\:mm}");

            Console.WriteLine($"Motif : {rendezVous.Motif}");

            Console.WriteLine($"Statut : {rendezVous.Statut}");

            Console.WriteLine(
                $"Reparation : {rendezVous.NumeroReparation?.ToString() ?? "Aucune"}");
        }
    }
}