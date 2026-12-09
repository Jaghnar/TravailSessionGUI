using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Pickers;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailGUI
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageActivites : Page
    {
        private List<Activite> activites = new List<Activite>();
        private SingletonActivite singleton = SingletonActivite.Instance;

        public PageActivites()
        {
            InitializeComponent();
            
        }

        public void ActualiserPermission()
        {
            if (singleton.EstAdmin)
                panneauAdmin.Visibility = Visibility.Visible;
            else
                panneauAdmin.Visibility = Visibility.Collapsed;
        }
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            ActualiserPermission();
            ChargerActivites();
        }

        private bool ChargerActivites()
        {
            try
            {
                activites = singleton.ObtenirActivites();
                Filtrer();
                txtMessage.Text = "";
                return true;
            }
            catch (Exception ex)
            {
                activites.Clear();
                Filtrer();

                if (singleton.EstAdmin)
                    txtMessage.Text = ex.Message;
                else
                    txtMessage.Text = "Impossible de charger les activités.";

                return false;
            }
        }

        private void Filtrer()
        {
            if (listeActivites == null || txtNombre == null || txtRecherche == null)
                return;

            string recherche = txtRecherche.Text.Trim().ToLower();
            List<Activite> resultat = new List<Activite>();

            foreach (Activite activite in activites)
            {
                if (activite.Nom.ToLower().Contains(recherche) || activite.NomType.ToLower().Contains(recherche))
                    resultat.Add(activite);
            }

            listeActivites.ItemsSource = resultat;
            txtNombre.Text = resultat.Count + " activité(s)";
        }

        private void Recherche_Changee(object sender, TextChangedEventArgs e)
        {
            Filtrer();
        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            if (listeActivites.SelectedItem == null)
            {
                txtMessage.Text = "Sélectionnez une activité.";
                return;
            }

            Activite activite = (Activite)listeActivites.SelectedItem;
            Frame.Navigate(typeof(PageDetailsActivite), activite);
        }
        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (singleton.EstAdmin)
                Frame.Navigate(typeof(PageAjoutActivite));
        }

        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            if (listeActivites.SelectedItem == null)
            {
                txtMessage.Text = "Sélectionnez une activité.";
                return;
            }

            Activite activite = (Activite)listeActivites.SelectedItem;
            Frame.Navigate(typeof(PageModificationActivite), activite);
        }

        private void Types_Click(object sender, RoutedEventArgs e)
        {
            if (singleton.EstAdmin)
                Frame.Navigate(typeof(PageTypeActivite));
        }

        private async void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            if (listeActivites.SelectedItem == null)
            {
                txtMessage.Text = "Sélectionnez une activité.";
                return;
            }

            Activite activite = (Activite)listeActivites.SelectedItem;

            try
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.XamlRoot = XamlRoot;
                dialogue.Title = "Supprimer l'activité";
                dialogue.Content = "Voulez-vous supprimer " + activite.Nom + "?";
                dialogue.PrimaryButtonText = "Supprimer";
                dialogue.CloseButtonText = "Annuler";
                dialogue.DefaultButton = ContentDialogButton.Close;

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    singleton.SupprimerActivite(activite.NumActivite);
                    if (ChargerActivites())
                        txtMessage.Text = "Activité supprimée.";
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }

        private async void Exporter_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            try
            {
                if (singleton.Fenetre == null)
                {
                    txtMessage.Text = "La fenêtre principale doit être reliée au singleton.";
                    return;
                }

                FileSavePicker picker = new FileSavePicker();
                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(singleton.Fenetre);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);
                picker.SuggestedFileName = "activites";
                picker.FileTypeChoices.Add("Fichier CSV", new List<string> { ".csv" });

                StorageFile? fichier = await picker.PickSaveFileAsync();

                if (fichier != null)
                {
                    await FileIO.WriteTextAsync(fichier, singleton.ExporterActivites());
                    txtMessage.Text = "Activités exportées.";
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
    }
}
