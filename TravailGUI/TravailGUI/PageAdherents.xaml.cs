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
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "admin")
            {
                Frame.Navigate(typeof(PageActivites));
                return;
            }

            SingletonAdherents adherents = SingletonAdherents.getInstance();

            lvAdherents.ItemsSource = adherents.ListeAdherents;

            AfficherAdherents();
        }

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
            catch (Exception ex)
            {
                if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                    return;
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
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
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
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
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
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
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
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
            Adherents adherent = (Adherents)((Button)sender).Tag;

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
                catch (Exception ex)
                {
                    if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                        return;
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
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
            Frame.Navigate(typeof(PageAjoutAdherents));
        }

        
        // =============================================
        // GESTION RESPONSIVE DES BOUTONS
        // =============================================

        // Détecte le redimensionnement de la page
        private void RootPage_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ActualiserAffichageResponsive();
        }

        // Met à jour l'affichage des boutons
        private void ActualiserAffichageResponsive()
        {
            // Largeur réelle disponible dans la page
            double largeur = RootPage.ActualWidth;

            // En dessous de 1100 pixels : mode compact
            bool modeCompact = largeur < 1100;

            // Bouton Ajouter
            txtAjouterAdherent.Visibility = modeCompact
                ? Visibility.Collapsed
                : Visibility.Visible;

            btnAjouterAdherent.Padding = modeCompact
                ? new Thickness(14, 10, 14, 10)
                : new Thickness(18, 10, 18, 10);

            // Actualiser les boutons de chaque adhérent affiché
            AppliquerModeResponsive(lvAdherents, modeCompact);
        }

        // Applique le mode aux éléments contenus dans la liste
        private void AppliquerModeResponsive(DependencyObject parent, bool modeCompact)
        {
            int nombreEnfants = VisualTreeHelper.GetChildrenCount(parent);

            for (int i = 0; i < nombreEnfants; i++)
            {
                DependencyObject enfant = VisualTreeHelper.GetChild(parent, i);

                if (enfant is FrameworkElement element)
                {
                    // Textes des boutons
                    switch (element.Name)
                    {
                        case "txtDetails":
                        case "txtModifier":
                        case "txtSupprimer":

                            element.Visibility = modeCompact
                                ? Visibility.Collapsed
                                : Visibility.Visible;

                            break;
                    }

                    // Espacement des boutons
                    if (element is Button bouton)
                    {
                        if (bouton.Name == "btnDetails" ||
                            bouton.Name == "btnModifier" ||
                            bouton.Name == "btnSupprimer")
                        {
                            bouton.Padding = modeCompact
                                ? new Thickness(9)
                                : new Thickness(8, 6, 8, 6);
                        }
                    }
                }

                // Parcourir les éléments enfants
                AppliquerModeResponsive(enfant, modeCompact);
            }
        }

        // Appliquer le mode aux nouveaux adhérents
        private void lvAdherents_ContainerContentChanging(
            ListViewBase sender,
            ContainerContentChangingEventArgs args)
        {
            if (args.InRecycleQueue)
                return;

            bool modeCompact = RootPage.ActualWidth < 1100;

            AppliquerModeResponsive(args.ItemContainer, modeCompact);
        }
    }
}
   