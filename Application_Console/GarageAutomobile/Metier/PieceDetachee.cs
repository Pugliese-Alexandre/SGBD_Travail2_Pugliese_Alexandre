namespace GarageAutomobile.Metier
{
    public class PieceDetachee
    {
        public string Reference { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public decimal PrixAchat { get; set; }
        public decimal PrixVente { get; set; }
        public int QuantiteStock { get; set; }
        public int SeuilMin { get; set; }
        public long QuantiteUtilisee { get; set; }
    }
}