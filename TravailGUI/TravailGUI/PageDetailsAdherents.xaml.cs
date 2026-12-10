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
    public sealed partial class PageDetailsAdherents : Page
    {
        // Adhérent sélectionné dans la page précédente
        private Adherents adherentSelectionne;
        public PageDetailsAdherents()
        {
            InitializeComponent();
        }
        // Méthode appelée lorsque la page est ouverte
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "admin")
            {
                Frame.Navigate(typeof(PageActivites));
                return;
            }

            // Récupérer l'adhérent transmis par la page précédente
            if (e.Parameter is Adherents adherent)
            {
                adherentSelectionne = adherent;

                // Charger les informations de l'adhérent
                await AfficherDetailsAdherent();
            }
        }

        // Méthode pour afficher les informations de l'adhérent
        private async Task AfficherDetailsAdherent()
        {
            try
            {
                // Vérifier qu'un adhérent a bien été sélectionné
                if (adherentSelectionne == null)
                    return;

                // Récupérer le singleton
                SingletonAdherents singleton = SingletonAdherents.getInstance();

                // Récupérer les informations actualisées de l'adhérent
                Adherents adherent = await singleton.obtenirAdherent(
                    adherentSelectionne.Num_adherant);

                // Vérifier si l'adhérent existe toujours
                if (adherent == null)
                {
                    ContentDialog dialog = new ContentDialog
                    {
                        Title = "Adhérent introuvable",
                        Content = "Cet adhérent n'existe plus dans la base de données.",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };

                    await dialog.ShowAsync();

                    //NavigationHelper.Retour(Frame);
                    return;
                }

                // Mettre à jour l'adhérent sélectionné
                adherentSelectionne = adherent;

                // Afficher les informations personnelles
                txtNomComplet.Text = adherent.Prenom + " " + adherent.Nom;
                txtNumeroResume.Text = adherent.Num_adherant;

                txtPrenom.Text = adherent.Prenom;
                txtNom.Text = adherent.Nom;
                txtNumero.Text = adherent.Num_adherant;
                txtAge.Text = adherent.Age.ToString();
                txtDateNaissance.Text =
                    adherent.Date_naissance.ToString("dd/MM/yyyy");
                txtAdresse.Text = adherent.Adresse;


                // Récupérer les activités et participations
                List<ActiviteParticipation> listeParticipations =
                    await singleton.obtenirParticipations(
                        adherent.Num_adherant);

                // Afficher les activités dans le ListView
                lvActivites.ItemsSource = listeParticipations;

                // Afficher le nombre de participations
                txtNombreActivites.Text =
                    listeParticipations.Count.ToString();

                // Vérifier si l'adhérent possède des activités
                if (listeParticipations.Count == 0)
                {
                    lvActivites.Visibility = Visibility.Collapsed;
                    pnlAucuneActivite.Visibility = Visibility.Visible;
                }
                else
                {
                    lvActivites.Visibility = Visibility.Visible;
                    pnlAucuneActivite.Visibility = Visibility.Collapsed;
                }
            }
            catch (MySqlException ex)
            {
                // Erreur liée à la base de données
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Erreur de base de données",
                    Content = "Une erreur est survenue lors du chargement des informations de l'adhérent.\n\n" + ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                // Autre erreur inattendue
                ContentDialog dialog = new ContentDialog
                {
                    Title = "Erreur",
                    Content = "Une erreur inattendue est survenue.\n\n" + ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await dialog.ShowAsync();
            }
        }


        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
            if (adherentSelectionne != null)
            {
                Frame.Navigate(
                    typeof(PageModifAdherents),
                    adherentSelectionne);
            }
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(PageAdherents));
        }
    }
}
