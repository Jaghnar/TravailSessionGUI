using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class ParticipantSeance
    {
        public string NumAdherent { get; set; } = "";
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public int? Note { get; set; }
        public string NoteAffichee
        {
            get
            {
                if (Note == null)
                    return "Non évalué";

                return Note.ToString();
            }
        }
    }
}
