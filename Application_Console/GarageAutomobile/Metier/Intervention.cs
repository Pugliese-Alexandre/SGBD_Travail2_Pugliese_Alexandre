namespace GarageAutomobile.Metier
{
    public class Intervention
    {
        public int Identifiant { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal TempsPrevu { get; set; }
        public decimal? TempsReel { get; set; }
        public decimal CoutHoraire { get; set; }
        public int NumeroReparation { get; set; }
        public string MatriculeMecanicien { get; set; } = string.Empty;
    }
}