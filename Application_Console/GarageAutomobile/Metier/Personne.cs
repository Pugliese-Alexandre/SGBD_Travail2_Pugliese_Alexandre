namespace GarageAutomobile.Metier
{
    public class Personne
    {
        public int Identifiant { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string? Gsm { get; set; }
        public string? Rue { get; set; }
        public string? CodePostal { get; set; }
        public string? Localite { get; set; }
    }
}