using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailGUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageModificationActivite : Page
    {
        private SingletonActivite singleton = SingletonActivite.Instance;

        public PageModificationActivite()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (!singleton.EstAdmin)
            {
                Frame.Navigate(typeof(PageActivites));
                return;
            }

            Activite? activite = e.Parameter as Activite;

            if (activite == null)
            {
                txtMessage.Text = "Aucune activité sélectionnée.";
                btnEnregistrer.IsEnabled = false;
                return;
            }

            try
            {
                txtNumero.Text = activite.NumActivite.ToString();
                txtNom.Text = activite.Nom;
                txtImage.Text = activite.Image;
                txtCout.Text = activite.CoutOrganisation.ToString("0.00");
                txtPrix.Text = activite.PrixVente.ToString("0.00");

                List<TypeActivite> types = singleton.ObtenirTypes();
                cmbType.ItemsSource = types;

                foreach (TypeActivite type in types)
                {
                    if (type.IdType == activite.IdType)
                    {
                        cmbType.SelectedItem = type;
                        break;
                    }
                }

                if (types.Count == 0)
                {
                    txtMessage.Text = "Aucune catégorie disponible.";
                    btnEnregistrer.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
                btnEnregistrer.IsEnabled = false;
            }
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            errNom.Text = "";
            errType.Text = "";
            errImage.Text = "";
            errCout.Text = "";
            errPrix.Text = "";
            txtMessage.Text = "";

            bool valide = true;
            decimal cout;
            decimal prix;

            if (txtNom.Text.Trim() == "" || txtNom.Text.Length > 255)
            {
                errNom.Text = "Entrez un nom valide.";
                valide = false;
            }

            TypeActivite? type = cmbType.SelectedItem as TypeActivite;

            if (type == null)
            {
                errType.Text = "Sélectionnez une catégorie.";
                valide = false;
            }

            if (txtImage.Text.Trim() == "" || txtImage.Text.Length > 2000)
            {
                errImage.Text = "Entrez une adresse d'image valide.";
                valide = false;
            }
            else if (!Uri.IsWellFormedUriString(txtImage.Text.Trim(), UriKind.Absolute))
            {
                errImage.Text = "L'adresse de l'image est invalide.";
                valide = false;
            }
            else if (!txtImage.Text.Trim().StartsWith("https://") && !txtImage.Text.Trim().StartsWith("http://"))
            {
                errImage.Text = "Entrez une adresse HTTP ou HTTPS.";
                valide = false;
            }

            if (!decimal.TryParse(txtCout.Text, out cout) || cout < 0 || cout > 99999999.99m)
            {
                errCout.Text = "Entrez un coût valide.";
                valide = false;
            }
            else if (decimal.Round(cout, 2) != cout)
            {
                errCout.Text = "Maximum deux décimales.";
                valide = false;
            }

            if (!decimal.TryParse(txtPrix.Text, out prix) || prix < 0 || prix > 99999999.99m)
            {
                errPrix.Text = "Entrez un prix valide.";
                valide = false;
            }
            else if (decimal.Round(prix, 2) != prix)
            {
                errPrix.Text = "Maximum deux décimales.";
                valide = false;
            }

            if (!valide || type == null)
                return;

            try
            {
                Activite activite = new Activite();
                activite.NumActivite = int.Parse(txtNumero.Text);
                activite.Nom = txtNom.Text.Trim();
                activite.IdType = type.IdType;
                activite.Image = txtImage.Text.Trim();
                activite.CoutOrganisation = cout;
                activite.PrixVente = prix;

                singleton.ModifierActivite(activite);
                Frame.Navigate(typeof(PageActivites));
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageActivites));
        }
    }
}
