namespace GarageAutomobile.Metier
{
    public class Mecanicien
    {
        public string Matricule { get; set; } = string.Empty;
        public string Specialite { get; set; } = string.Empty;
        public DateTime DateEmbauche { get; set; }
        public int IdentifiantPersonne { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
    }
}