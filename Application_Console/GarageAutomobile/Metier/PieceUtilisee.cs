namespace GarageAutomobile.Metier
{
    public class PieceUtilisee
    {
        public int IdentifiantIntervention { get; set; }
        public string ReferencePiece { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public decimal PrixVente { get; set; }

        public decimal Montant
        {
            get { return Quantite * PrixVente; }
        }
    }
}