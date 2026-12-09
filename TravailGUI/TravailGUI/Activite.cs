using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class Activite
    {
        public int NumActivite { get; set; }
        public string Nom { get; set; } = "";
        public int IdType { get; set; }
        public string Image { get; set; } = "";
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public string NomType { get; set; } = "";
        public decimal? Moyenne { get; set; }

        public string PrixAffiche
        {
            get
            {
                return PrixVente.ToString("0.00") + " $";
            }
        }

        public string MoyenneAffichee
        {
            get
            {
                if (Moyenne == null)
                    return "Aucune évaluation";

                return Moyenne.Value.ToString("0.00") + " / 5";
            }
        }

        public BitmapImage? ImageAffichee
        {
            get
            {
                try
                {
                    if (Image != "")
                    {
                        return new BitmapImage(new Uri(Image));
                    }
                }
                catch
                {
                    return null;
                }

                return null;
            }
        }
    }
}
