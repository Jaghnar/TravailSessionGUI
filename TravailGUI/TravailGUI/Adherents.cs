using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    internal class Adherents
    {
        public string NumAdherent { get; set; }

        public string NomAdherent { get; set; }

        public string PrenomAdherent { get; set; }

        public string AdrAdherent { get; set; }

        public DateTime DateNaissAdherent { get; set; }

        public int AgeAdherent { get; set; }
        public override string ToString()
        {
            return $"Numéro d'adhérent: {NumAdherent}, Nom : {NomAdherent}, Prénom  : {PrenomAdherent}, Adresse: {AdrAdherent}, Date de naissance : {DateNaissAdherent}, Âge: {AgeAdherent}";
        }
    }
}
}
