using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    internal class Adherents
    {
        public string Num_adherant { get; set; }

        public string Nom { get; set; }

        public string Prenom { get; set; }

        public string Adresse { get; set; }

        public DateTime Date_naissance { get; set; }

        public int Age { get; set; }

        public override string ToString()
        {
            return $"Numéro d'adhérent: {Num_adherant}, Nom : {Nom}, Prénom  : {Prenom}, Adresse: {Adresse}, Date de naissance : {Date_naissance}, Âge: {Age}";
        }
    }
}
}
