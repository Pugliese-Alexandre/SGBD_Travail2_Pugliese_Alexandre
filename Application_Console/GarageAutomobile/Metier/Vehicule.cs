namespace GarageAutomobile.Metier
{
    public class Vehicule
    {
        public string Immatriculation { get; set; } = string.Empty;

        public DateTime DateMiseCirculation { get; set; }

        public int Kilometrage { get; set; }

        public string Carburant { get; set; } = string.Empty;

        public string? Couleur { get; set; }

        public string Marque { get; set; } = string.Empty;

        public string Modele { get; set; } = string.Empty;

        public int IdentifiantClient { get; set; }
    }
}