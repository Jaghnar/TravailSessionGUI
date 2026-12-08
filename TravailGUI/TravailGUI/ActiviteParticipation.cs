using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    internal class ActiviteParticipation
    {
        public string NomActivite { get; set; }
        public string NomType { get; set; }
        public DateTime DateSeance { get; set; }
        public TimeSpan HeureSeance { get; set; }
        public int? Note { get; set; }
    }
}
