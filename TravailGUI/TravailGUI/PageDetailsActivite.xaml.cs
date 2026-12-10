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
    public sealed partial class PageDetailsActivite : Page
    {
        public PageDetailsActivite()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            Activite? activite = e.Parameter as Activite;

            if (activite == null)
            {
                txtNom.Text = "Aucune activité sélectionnée.";
                txtCout.Visibility = Visibility.Collapsed;
                return;
            }

            txtNom.Text = activite.Nom;
            txtNumero.Text = "Numéro : " + activite.NumActivite;
            txtType.Text = "Catégorie : " + activite.NomType;
            txtPrix.Text = "Prix : " + activite.PrixAffiche;
            txtMoyenne.Text = "Moyenne : " + activite.MoyenneAffichee;
            imgActivite.Source = activite.ImageAffichee;

            if (SingletonActivite.Instance.EstAdmin)
            {
                txtCout.Visibility = Visibility.Visible;
                txtCout.Text = "Coût d'organisation : " + activite.CoutOrganisation.ToString("0.00") + " $";
            }
            else
            {
                txtCout.Visibility = Visibility.Collapsed;
            }

            try
            {
                foreach (Activite activiteBD in SingletonActivite.Instance.ObtenirActivites())
                {
                    if (activiteBD.NumActivite == activite.NumActivite)
                    {
                        txtMoyenne.Text = "Moyenne : " + activiteBD.MoyenneAffichee;
                        break;
                    }
                }
                listeSeances.ItemsSource = SingletonSeance.Instance.ObtenirSeances(activite.NumActivite);

                if (listeSeances.Items.Count == 0)
                    txtMessage.Text = "Aucune séance disponible.";
                else
                    txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                if (SingletonActivite.Instance.EstAdmin)
                    txtMessage.Text = ex.Message;
                else
                    txtMessage.Text = "Impossible de charger les séances.";
            }
        }

        private void DetailsSeance_Click(object sender, RoutedEventArgs e)
        {
            Seance? seance = listeSeances.SelectedItem as Seance;

            if (seance == null)
            {
                txtMessage.Text = "Sélectionnez une séance.";
                return;
            }

            Frame.Navigate(typeof(PageDetailsSeance), seance);
        }
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageActivites));
        }
    }
}
