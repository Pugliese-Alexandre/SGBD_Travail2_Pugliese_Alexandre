namespace GarageAutomobile.Metier
{
    public class HistoriqueVehicule
    {
        public DateTime DateRendezVous { get; set; }
        public TimeSpan Heure { get; set; }
        public string Motif { get; set; } = string.Empty;
        public string StatutRendezVous { get; set; } = string.Empty;

        public int? NumeroReparation { get; set; }
        public DateTime? DateOuverture { get; set; }
        public DateTime? DateCloture { get; set; }
        public string? EtatReparation { get; set; }

        public int? IdentifiantIntervention { get; set; }
        public string? DescriptionIntervention { get; set; }
        public decimal? TempsPrevu { get; set; }
        public decimal? TempsReel { get; set; }
        public string? MatriculeMecanicien { get; set; }
    }
}