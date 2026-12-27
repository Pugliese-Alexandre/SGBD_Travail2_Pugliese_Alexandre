namespace GarageAutomobile.Metier
{
    public class Reparation
    {
        public int Numero { get; set; }
        public DateTime DateOuverture { get; set; }
        public DateTime? DateCloture { get; set; }
        public string Etat { get; set; } = string.Empty;
        public int? NumeroFacture { get; set; }
        public string? Immatriculation { get; set; }
    }
}