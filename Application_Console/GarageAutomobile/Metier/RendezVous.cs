namespace GarageAutomobile.Metier
{
    public class RendezVous
    {
        public string Immatriculation { get; set; } = string.Empty;

        public DateTime DateRendezVous { get; set; }

        public TimeSpan Heure { get; set; }

        public string Motif { get; set; } = string.Empty;

        public string Statut { get; set; } = "prévu";

        public int? NumeroReparation { get; set; }
    }
}