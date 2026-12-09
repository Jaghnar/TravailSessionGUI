using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class Seance
    {
        public int IdSeance { get; set; }
        public int NumActivite { get; set; }
        public string NomActivite { get; set; } = "";
        public DateTime Date { get; set; }
        public TimeSpan Heure { get; set; }
        public int NbPlaces { get; set; }
        public int NbInscrits { get; set; }
        public int PlacesDisponibles
        {
            get { return NbPlaces - NbInscrits; }
        }

        public string DateAffichee
        {
            get { return Date.ToString("dd/MM/yyyy"); }
        }

        public string HeureAffichee
        {
            get { return Heure.ToString(@"hh\:mm"); }
        }
    }
}
