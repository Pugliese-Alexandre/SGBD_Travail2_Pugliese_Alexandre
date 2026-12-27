using Npgsql;
using System.Globalization;
using GarageAutomobile.Metier;
using GarageAutomobile.AccesDonnees;

namespace GarageAutomobile.Presentation
{
    public class MenuReparation
    {
        private readonly ReparationDAO reparationDAO =
            new ReparationDAO();

        private readonly RendezVousDAO rendezVousDAO =
            new RendezVousDAO();

        private readonly InterventionDAO interventionDAO =
            new InterventionDAO();

        private readonly MecanicienDAO mecanicienDAO =
            new MecanicienDAO();

        public void OuvrirReparation()
        {
            Console.WriteLine("\n--- Ouvrir une reparation ---");

            Console.Write("Immatriculation : ");
            string immatriculation =
                Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

            if (string.IsNullOrWhiteSpace(immatriculation))
            {
                Console.WriteLine("Immatriculation obligatoire.");
                return;
            }

            DateTime? dateRendezVous = LireDate(
                "Date du rendez-vous (jj/mm/aaaa) : ");

            if (dateRendezVous == null)
                return;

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
                    immatriculation, dateRendezVous.Value, heure);

                if (rendezVous == null)
                {
                    Console.WriteLine("Rendez-vous introuvable.");
                    return;
                }

                if (rendezVous.Statut != "prévu"
                    && rendezVous.Statut != "confirmé")
                {
                    Console.WriteLine("Rendez-vous non valide.");
                    return;
                }

                if (rendezVous.NumeroReparation != null)
                {
                    Console.WriteLine(
                        "Une reparation est deja associee.");
                    return;
                }

                Console.WriteLine($"Motif : {rendezVous.Motif}");
                Console.WriteLine($"Statut : {rendezVous.Statut}");

                int? numero = LireEntier(
                    "Numero de la nouvelle reparation : ");

                if (numero == null)
                    return;

                DateTime? dateOuverture = LireDate(
                    "Date d'ouverture (jj/mm/aaaa) : ");

                if (dateOuverture == null)
                    return;

                if (dateOuverture.Value < dateRendezVous.Value
                    || dateOuverture.Value > DateTime.Today)
                {
                    Console.WriteLine(
                        "Date d'ouverture incorrecte.");
                    return;
                }

                Reparation reparation = new Reparation
                {
                    Numero = numero.Value,
                    DateOuverture = dateOuverture.Value,
                    Etat = "ouvert",
                    Immatriculation = immatriculation
                };

                reparationDAO.Ouvrir(
                    reparation,
                    immatriculation,
                    dateRendezVous.Value,
                    heure);

                Console.WriteLine(
                    "\nReparation ouverte avec succes.");

                AfficherReparation(reparation);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine(
                    "Ce numero de reparation existe deja.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void CloturerReparation()
        {
            Console.WriteLine("\n--- Cloturer une reparation ---");

            int? numero = LireEntier(
                "Numero de la reparation : ");

            if (numero == null)
                return;

            try
            {
                Reparation? reparation =
                    reparationDAO.Consulter(numero.Value);

                if (reparation == null)
                {
                    Console.WriteLine("Reparation introuvable.");
                    return;
                }

                AfficherReparation(reparation);

                if (reparation.Etat != "en cours")
                {
                    Console.WriteLine(
                        "Seule une reparation en cours peut etre cloturee.");
                    return;
                }

                List<Intervention> interventions =
                    interventionDAO.ListerParReparation(numero.Value);

                if (interventions.Count == 0)
                {
                    Console.WriteLine("Aucune intervention.");
                    return;
                }

                DateTime? dateCloture = LireDate(
                    "Date de cloture (jj/mm/aaaa) : ");

                if (dateCloture == null)
                    return;

                if (dateCloture.Value < reparation.DateOuverture
                    || dateCloture.Value > DateTime.Today)
                {
                    Console.WriteLine("Date de cloture incorrecte.");
                    return;
                }

                Dictionary<int, decimal> tempsReels =
                    new Dictionary<int, decimal>();

                foreach (Intervention intervention in interventions)
                {
                    AfficherIntervention(intervention);

                    if (intervention.TempsReel == null)
                    {
                        decimal? tempsReel = LireDecimal(
                            "Temps reel en heures : ", 9999.99m);

                        if (tempsReel == null)
                            return;

                        tempsReels.Add(
                            intervention.Identifiant,
                            tempsReel.Value);
                    }
                }

                Console.Write("\nConfirmer la cloture (O/N) : ");

                if (Console.ReadLine()?.Trim().ToUpperInvariant() != "O")
                {
                    Console.WriteLine("Cloture abandonnee.");
                    return;
                }

                reparationDAO.Cloturer(
                    numero.Value,
                    dateCloture.Value,
                    tempsReels);

                Console.WriteLine(
                    "Reparation cloturee avec succes.");

                Console.WriteLine(
                    "Le rendez-vous est maintenant realise.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void AjouterIntervention()
        {
            Console.WriteLine("\n--- Ajouter une intervention ---");

            int? numero = LireEntier(
                "Numero de la reparation : ");

            if (numero == null)
                return;

            try
            {
                Reparation? reparation =
                    reparationDAO.Consulter(numero.Value);

                if (reparation == null)
                {
                    Console.WriteLine("Reparation introuvable.");
                    return;
                }

                if (reparation.Etat != "ouvert"
                    && reparation.Etat != "en cours")
                {
                    Console.WriteLine(
                        "Impossible d'ajouter une intervention.");
                    return;
                }

                int? identifiant = LireEntier(
                    "Identifiant de l'intervention : ");

                if (identifiant == null)
                    return;

                Console.Write("Description : ");
                string description =
                    Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(description)
                    || description.Length > 255)
                {
                    Console.WriteLine("Description incorrecte.");
                    return;
                }

                decimal? tempsPrevu = LireDecimal(
                    "Temps prevu en heures : ", 9999.99m);

                if (tempsPrevu == null)
                    return;

                decimal? coutHoraire = LireDecimal(
                    "Cout horaire en euros : ", 99999999.99m);

                if (coutHoraire == null)
                    return;

                string? matricule = ChoisirMecanicien();

                if (matricule == null)
                    return;

                Intervention intervention = new Intervention
                {
                    Identifiant = identifiant.Value,
                    Description = description,
                    TempsPrevu = tempsPrevu.Value,
                    TempsReel = null,
                    CoutHoraire = coutHoraire.Value,
                    NumeroReparation = numero.Value,
                    MatriculeMecanicien = matricule
                };

                interventionDAO.Ajouter(intervention);

                Console.WriteLine(
                    "\nIntervention ajoutee avec succes.");

                Console.WriteLine(
                    "La reparation est maintenant en cours.");
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                Console.WriteLine(
                    "Cet identifiant existe deja.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void AffecterMecanicien()
        {
            Console.WriteLine("\n--- Affecter un mecanicien ---");

            int? identifiant = LireEntier(
                "Identifiant de l'intervention : ");

            if (identifiant == null)
                return;

            try
            {
                Intervention? intervention =
                    interventionDAO.Consulter(identifiant.Value);

                if (intervention == null)
                {
                    Console.WriteLine("Intervention introuvable.");
                    return;
                }

                Reparation? reparation =
                    reparationDAO.Consulter(
                        intervention.NumeroReparation);

                if (reparation == null
                    || (reparation.Etat != "ouvert"
                        && reparation.Etat != "en cours"))
                {
                    Console.WriteLine(
                        "Cette intervention ne peut plus etre modifiee.");
                    return;
                }

                AfficherIntervention(intervention);

                string? matricule = ChoisirMecanicien();

                if (matricule == null)
                    return;

                if (interventionDAO.AffecterMecanicien(
                    identifiant.Value, matricule))
                {
                    Console.WriteLine(
                        "Mecanicien affecte avec succes.");
                }
                else
                {
                    Console.WriteLine(
                        "Aucune modification effectuee.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ConsulterInterventions()
        {
            Console.WriteLine("\n--- Consulter les interventions ---");

            int? numero = LireEntier(
                "Numero de la reparation : ");

            if (numero == null)
                return;

            try
            {
                Reparation? reparation =
                    reparationDAO.Consulter(numero.Value);

                if (reparation == null)
                {
                    Console.WriteLine("Reparation introuvable.");
                    return;
                }

                AfficherReparation(reparation);

                List<Intervention> interventions =
                    interventionDAO.ListerParReparation(numero.Value);

                if (interventions.Count == 0)
                {
                    Console.WriteLine("Aucune intervention.");
                    return;
                }

                Console.WriteLine(
                    $"\nNombre d'interventions : {interventions.Count}");

                foreach (Intervention intervention in interventions)
                {
                    AfficherIntervention(intervention);
                }

                decimal totalPrevu =
                    interventions.Sum(i => i.TempsPrevu);

                decimal totalReel =
                    interventions.Sum(i => i.TempsReel ?? 0);

                decimal coutPrevu = interventions.Sum(
                    i => i.TempsPrevu * i.CoutHoraire);

                Console.WriteLine("\n--- Resume ---");
                Console.WriteLine($"Temps prevu : {totalPrevu:F2} h");
                Console.WriteLine(
                    $"Temps reel renseigne : {totalReel:F2} h");

                Console.WriteLine(
                    $"Cout main-d'oeuvre prevu : {coutPrevu:F2} EUR");

                if (interventions.All(i => i.TempsReel.HasValue))
                {
                    decimal coutReel = interventions.Sum(
                        i => i.TempsReel!.Value * i.CoutHoraire);

                    Console.WriteLine(
                        $"Cout main-d'oeuvre reel : {coutReel:F2} EUR");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ListerReparationsEntreDates()
        {
            Console.WriteLine(
                "\n--- Lister les reparations entre deux dates ---");

            DateTime? dateDebut = LireDate(
                "Date de debut (jj/mm/aaaa) : ");

            if (dateDebut == null)
                return;

            DateTime? dateFin = LireDate(
                "Date de fin (jj/mm/aaaa) : ");

            if (dateFin == null)
                return;

            if (dateFin.Value < dateDebut.Value)
            {
                Console.WriteLine("Periode incorrecte.");
                return;
            }

            try
            {
                List<Reparation> reparations =
                    reparationDAO.ListerEntreDates(
                        dateDebut.Value, dateFin.Value);

                AfficherListeReparations(reparations);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        public void ListerReparationsParMecanicien()
        {
            Console.WriteLine(
                "\n--- Lister les reparations par mecanicien ---");

            try
            {
                string? matricule = ChoisirMecanicien();

                if (matricule == null)
                    return;

                List<Reparation> reparations =
                    reparationDAO.ListerParMecanicien(matricule);

                AfficherListeReparations(reparations);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur : " + ex.Message);
            }
        }

        private string? ChoisirMecanicien()
        {
            List<Mecanicien> mecaniciens =
                mecanicienDAO.Lister();

            if (mecaniciens.Count == 0)
            {
                Console.WriteLine("Aucun mecanicien disponible.");
                return null;
            }

            Console.WriteLine("\n--- Liste des mecaniciens ---");

            foreach (Mecanicien mecanicien in mecaniciens)
            {
                Console.WriteLine(
                    $"{mecanicien.Matricule} - " +
                    $"{mecanicien.Prenom} {mecanicien.Nom} - " +
                    $"{mecanicien.Specialite}");
            }

            Console.Write("Matricule du mecanicien : ");

            string matricule =
                Console.ReadLine()?.Trim() ?? "";

            Mecanicien? resultat =
                mecanicienDAO.Consulter(matricule);

            if (resultat == null)
            {
                Console.WriteLine("Mecanicien introuvable.");
                return null;
            }

            return resultat.Matricule;
        }

        private int? LireEntier(string message)
        {
            Console.Write(message);

            if (!int.TryParse(Console.ReadLine(), out int valeur)
                || valeur <= 0)
            {
                Console.WriteLine("Valeur incorrecte.");
                return null;
            }

            return valeur;
        }

        private decimal? LireDecimal(
            string message,
            decimal maximum)
        {
            Console.Write(message);

            string saisie =
                (Console.ReadLine()?.Trim() ?? "").Replace(',', '.');

            if (!decimal.TryParse(
                saisie,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal valeur)
                || valeur <= 0
                || valeur > maximum
                || decimal.Round(valeur, 2) != valeur)
            {
                Console.WriteLine("Valeur incorrecte.");
                return null;
            }

            return valeur;
        }

        private DateTime? LireDate(string message)
        {
            Console.Write(message);

            if (!DateTime.TryParseExact(
                Console.ReadLine(),
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date))
            {
                Console.WriteLine("Date incorrecte.");
                return null;
            }

            return date;
        }

        private void AfficherReparation(Reparation reparation)
        {
            Console.WriteLine("\n----------------------------------------");

            Console.WriteLine(
                $"Numero : {reparation.Numero}");

            Console.WriteLine(
                $"Vehicule : {reparation.Immatriculation ?? "Non renseigne"}");

            Console.WriteLine(
                $"Date d'ouverture : {reparation.DateOuverture:dd/MM/yyyy}");

            Console.WriteLine(
                $"Date de cloture : {reparation.DateCloture?.ToString("dd/MM/yyyy") ?? "Non cloturee"}");

            Console.WriteLine(
                $"Etat : {reparation.Etat}");

            Console.WriteLine(
                $"Facture : {reparation.NumeroFacture?.ToString() ?? "Aucune"}");
        }

        private void AfficherIntervention(Intervention intervention)
        {
            Console.WriteLine("\n----------------------------------------");

            Console.WriteLine(
                $"Intervention : {intervention.Identifiant}");

            Console.WriteLine(
                $"Description : {intervention.Description}");

            Console.WriteLine(
                $"Temps prevu : {intervention.TempsPrevu:F2} h");

            Console.WriteLine(
                $"Temps reel : {intervention.TempsReel?.ToString("F2") ?? "Non renseigne"}");

            Console.WriteLine(
                $"Cout horaire : {intervention.CoutHoraire:F2} EUR");

            Console.WriteLine(
                $"Mecanicien : {intervention.MatriculeMecanicien}");
        }

        private void AfficherListeReparations(
            List<Reparation> reparations)
        {
            if (reparations.Count == 0)
            {
                Console.WriteLine("Aucune reparation trouvee.");
                return;
            }

            Console.WriteLine(
                $"\nNombre de reparations : {reparations.Count}");

            foreach (Reparation reparation in reparations)
            {
                AfficherReparation(reparation);
            }
        }
    }
}