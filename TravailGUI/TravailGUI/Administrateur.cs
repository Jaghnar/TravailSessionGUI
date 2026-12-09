using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    internal class Administrateur
    {
        public string nomUtilisateur {  get; set; }
        public string motDePasse {  get; set; }

        public Administrateur(string nom) { 
            nomUtilisateur = nom;       
        }

        public override string ToString()
        {

        }
    }
}
