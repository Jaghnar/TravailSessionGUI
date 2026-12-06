using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class Activite
    {
        public string NumActivite { get; set; } = "";
        public string Nom { get; set; } = "";
        public string IdType { get; set; } = "";
        public string Image { get; set; } = "";
        public decimal CoutOrganisation { get; set; }
        public decimal PrixVente { get; set; }
        public string NomType { get; set; } = "";

        public string PrixAffiche
        {
            get
            {
                return PrixVente.ToString("0.00") + " $";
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
