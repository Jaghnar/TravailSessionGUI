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
    public sealed partial class PageSeances : Page
    {
        private SingletonSeance singleton = SingletonSeance.Instance;
        private List<Seance> seances = new List<Seance>();
        public PageSeances()
        {
            InitializeComponent();
        }

        public void ActualiserPermission()
        {
            SingletonLogin log = SingletonLogin.getInstance();
            bool estAdmin = log.estConnecte && log.roleUsager == "admin";

            if (estAdmin)
                panneauAdmin.Visibility = Visibility.Visible;
            else
                panneauAdmin.Visibility = Visibility.Collapsed;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (SingletonActivite.Instance.EstAdmin)
                panneauAdmin.Visibility = Visibility.Visible;
            else
                panneauAdmin.Visibility = Visibility.Collapsed;
            ActualiserPermission();
            ChargerSeances();
        }
        private void ChargerSeances()
        {
            try
            {
                seances = singleton.ObtenirSeances();
                Filtrer();
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                seances.Clear();
                Filtrer();
                txtMessage.Text = ex.Message;
            }
        }
        private void Filtrer()
        {
            if (listeSeances == null || txtNombre == null || txtRecherche == null)
                return;

            string recherche = txtRecherche.Text.Trim().ToLower();
            List<Seance> resultat = new List<Seance>();

            foreach (Seance seance in seances)
            {
                if (seance.NomActivite.ToLower().Contains(recherche) ||
                    seance.IdSeance.ToString().Contains(recherche))
                {
                    resultat.Add(seance);
                }
            }

            listeSeances.ItemsSource = resultat;
            txtNombre.Text = resultat.Count + " séance(s)";
        }
        private void Recherche_Changee(object sender, TextChangedEventArgs e)
        {
            Filtrer();
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            Seance? seance = listeSeances.SelectedItem as Seance;

            if (seance == null)
            {
                txtMessage.Text = "Sélectionnez une séance.";
                return;
            }
            Frame.Navigate(typeof(PageDetailsSeance), seance);
        }

        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (SingletonActivite.Instance.EstAdmin)
                Frame.Navigate(typeof(PageAjoutSeance));
        }

        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            Seance? seance = listeSeances.SelectedItem as Seance;

            if (seance == null)
            {
                txtMessage.Text = "Sélectionnez une séance.";
                return;
            }
            Frame.Navigate(typeof(PageModificationSeance), seance);
        }

        private async void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            Seance? seance = listeSeances.SelectedItem as Seance;

            if (seance == null)
            {
                txtMessage.Text = "Sélectionnez une séance.";
                return;
            }

            try
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.XamlRoot = XamlRoot;
                dialogue.Title = "Supprimer la séance";
                dialogue.Content = "Voulez-vous supprimer cette séance?";
                dialogue.PrimaryButtonText = "Supprimer";
                dialogue.CloseButtonText = "Annuler";
                dialogue.DefaultButton = ContentDialogButton.Close;

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    singleton.SupprimerSeance(seance.IdSeance);
                    ChargerSeances();
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
    }
}
