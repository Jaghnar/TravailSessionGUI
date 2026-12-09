using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySql.Data.MySqlClient;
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
    public sealed partial class PageAdherents : Page
    {
        public PageAdherents()
        {
            InitializeComponent();
            ActualiserPermission();

            SingletonAdherents adherents = SingletonAdherents.getInstance();

            lvAdherents.ItemsSource = adherents.ListeAdherents;

            AfficherAdherents();
        }
        // 
        SingletonLogin log = SingletonLogin.getInstance();

        //Afficher les adhérents
        private async void AfficherAdherents()
        {
            prRing.Visibility = Visibility.Visible;
            prRing.IsActive = true;

            try
            {
                await SingletonAdherents.getInstance().chargerAdherents();

                txtNombreAdherents.Text =
                    "Affichage de " +
                    SingletonAdherents.getInstance().ListeAdherents.Count +
                    " adhérents";
            }
            catch (MySqlException ex)
            {
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Erreur",
                    Content = "Une erreur est survenue lors du chargement des adhérents.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await dialog.ShowAsync();
            }
            finally
            {
                prRing.IsActive = false;
                prRing.Visibility = Visibility.Collapsed;
            }
        }

        // Méthode pour voir détail ADH
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            // Récupérer l'adhérent sélectionné
            Adherents adherent = (Adherents)((Button)sender).Tag;

            //ContentDialog dialog = new ContentDialog
            //{
            //    Title = "Détails de l'adhérent",

            //    Content =
            //        "Numéro : " + adherent.Num_adherant + "\n\n" +
            //        "Prénom : " + adherent.Prenom + "\n" +
            //        "Nom : " + adherent.Nom + "\n" +
            //        "Adresse : " + adherent.Adresse + "\n" +
            //        "Date de naissance : " + adherent.Date_naissance.ToString("dd/MM/yyyy") + "\n" +
            //        "Âge : " + adherent.Age + " ans",

            //    CloseButtonText = "Fermer",
            //    XamlRoot = this.XamlRoot
            //};

            //await dialog.ShowAsync();

            // Ouvrir la page de détails en transmettant l'adhérent
            Frame.Navigate(typeof(PageDetailsAdherents), adherent);
        }


        // Méthode pour modifier infos ADH
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            SingletonLogin log = SingletonLogin.getInstance();
            if (!log.estConnecte || log.roleUsager != "admin")
                return;

            //Récupérer l'adhérent sélectionné
            Adherents adherent = (Adherents)((Button)sender).Tag;

            //Ouvrir la page de modification en transmettant l'adhérent
            Frame.Navigate(typeof(PageModifAdherents), adherent);

            //###################################################################################################################

        }
        // Méthode pour actualiser la liste selon la recherche
        private void actualiserRecherche()
        {
            string recherche = txtRecherche.Text.Trim();

            if (recherche == "")
            {
                lvAdherents.ItemsSource =
                    SingletonAdherents.getInstance().ListeAdherents;
            }
            else
            {
                lvAdherents.ItemsSource =
                    SingletonAdherents.getInstance().ListeAdherents
                    .Where(a =>
                        a.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                        a.Prenom.Contains(recherche, StringComparison.OrdinalIgnoreCase) ||
                        a.Num_adherant.Contains(recherche, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            txtNombreAdherents.Text =
                lvAdherents.Items.Count + " adhérent(s)";
        }

        private async  void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Adherents adherent = (Adherents)((Button)sender).Tag;
            SingletonLogin log = SingletonLogin.getInstance();
            if (!log.estConnecte || log.roleUsager != "admin")
                return;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Confirmation de suppression",

                Content = "Voulez-vous vraiment supprimer " +
                          adherent.Prenom + " " + adherent.Nom + " ?",

                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    await SingletonAdherents.getInstance().supprimerAdherents(
                        adherent.Num_adherant
                    );

                    // Actualiser la liste
                    await SingletonAdherents.getInstance().chargerAdherents();

                    actualiserRecherche();

                    ContentDialog succes = new ContentDialog
                    {
                        Title = "Suppression réussie",
                        Content = "L'adhérent a été supprimé avec succès.",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };

                    await succes.ShowAsync();
                }
                catch (MySqlException ex)
                {
                    ContentDialog erreur = new ContentDialog
                    {
                        Title = "Erreur",
                        Content = "Une erreur est survenue lors de la suppression de l'adhérent.",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };

                    await erreur.ShowAsync();
                }
            }
        }

        //Rechercher un adhérent
        private void txtRecherche_TextChanged(object sender, TextChangedEventArgs e)
        {
            actualiserRecherche();
        }

        private void btnAjouterAdherent_Click(object sender, RoutedEventArgs e)
        {
            SingletonLogin log = SingletonLogin.getInstance();
            if (!log.estConnecte || log.roleUsager != "admin")
                return;
            Frame.Navigate(typeof(PageAjoutAdherents));
        }

        public Visibility VisibiliteAdmin
        {
            get
            {
                SingletonLogin log = SingletonLogin.getInstance();
                return (log.estConnecte && log.roleUsager == "admin")
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }
        public void ActualiserPermission()
        {
            SingletonLogin log = SingletonLogin.getInstance();
            bool estAdmin = log.estConnecte && log.roleUsager == "admin";

            // Masque ou affiche le bouton d'ajout en haut/bas de page
            btnAjouterAdherent.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;

            // Force le rafraîchissement des boutons Modifier/Supprimer dans la liste
            if (lvAdherents != null && lvAdherents.ItemsSource != null)
            {
                var sourceActuelle = lvAdherents.ItemsSource;
                lvAdherents.ItemsSource = null;
                lvAdherents.ItemsSource = sourceActuelle;
            }

           
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ActualiserPermission();
        }

    }
}
   