namespace GarageAutomobile.Metier
{
    public class Facture
    {
        public int Numero { get; set; }
        public DateTime DateFacture { get; set; }
        public string Statut { get; set; } = string.Empty;

        public decimal MontantHTVA { get; set; }
        public decimal MontantTVA { get; set; }
        public decimal MontantTVAC { get; set; }

        public decimal MontantMainOeuvre { get; set; }
        public decimal MontantPieces { get; set; }

        public int? NumeroReparation { get; set; }
        public string? Immatriculation { get; set; }
        public string? NomClient { get; set; }
        public string? PrenomClient { get; set; }
    }
}