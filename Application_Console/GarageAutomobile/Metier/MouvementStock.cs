namespace GarageAutomobile.Metier
{
    public class MouvementStock
    {
        public int IdMouvement { get; set; }
        public DateTime DateMouvement { get; set; }
        public string TypeMouvement { get; set; } = string.Empty;
        public int Quantite { get; set; }
        public string ReferencePiece { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
    }
}