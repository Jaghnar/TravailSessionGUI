using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class Seance
    {
        // Adapter les ID selon la BD
        public string NumSeance { get; set; } = "";
        public string NumActivite { get; set; } = "";
        public string NomActivite { get; set; } = "";
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public int NbPlaces { get; set; }
    }
}
