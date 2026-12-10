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
    public sealed partial class PageDetailsSeance : Page
    {
        private SingletonSeance singleton = SingletonSeance.Instance;
        private Seance? seanceActuelle;
        public PageDetailsSeance()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            panneauAdherent.Visibility = Visibility.Collapsed;
            panneauEvaluation.Visibility = Visibility.Collapsed;
            btnInscription.Visibility = Visibility.Collapsed;
            txtEvaluation.Text = "";
            errNote.Text = "";
            panneauParticipants.Visibility = Visibility.Collapsed;
            listeParticipants.ItemsSource = null;
            txtMessage.Text = "";

            Seance? seance = e.Parameter as Seance;
            seanceActuelle = seance;

            if (seance == null)
            {
                txtMessage.Text = "Aucune séance sélectionnée.";
                return;
            }

            txtNomActivite.Text = seance.NomActivite;
            txtNumero.Text = seance.IdSeance.ToString();
            txtDate.Text = seance.DateAffichee;
            txtHeure.Text = seance.HeureAffichee;
            txtPlaces.Text = seance.PlacesDisponibles + " / " + seance.NbPlaces;

            if (SingletonActivite.Instance.EstAdmin)
            {
                panneauParticipants.Visibility = Visibility.Visible;

                try
                {
                    List<ParticipantSeance> participants = singleton.ObtenirParticipants(seance.IdSeance);
                    listeParticipants.ItemsSource = participants;

                    txtParticipants.Text = participants.Count + " participant(s) inscrit(s)";
                }
                catch (Exception ex)
                {
                    txtMessage.Text = ex.Message;
                }
            }

            SingletonLogin log = SingletonLogin.getInstance();

            if (log.estConnecte && log.roleUsager == "adherant")
            {
                try
                {
                    ActualiserParticipation();
                }
                catch (Exception)
                {
                    txtMessage.Text = "Impossible de charger votre participation.";
                }
            }
        }
        private void ActualiserParticipation()
        {
            if (seanceActuelle == null)
                return;

            panneauAdherent.Visibility = Visibility.Collapsed;
            panneauEvaluation.Visibility = Visibility.Collapsed;
            btnInscription.Visibility = Visibility.Collapsed;

            List<Seance> seances = singleton.ObtenirSeances(seanceActuelle.NumActivite);

            bool trouve = false;

            foreach (Seance seance in seances)
            {
                if (seance.IdSeance == seanceActuelle.IdSeance)
                {
                    seanceActuelle = seance;
                    trouve = true;
                    break;
                }
            }

            if (!trouve)
                throw new Exception("Cette séance n'existe plus.");

            txtPlaces.Text = seanceActuelle.PlacesDisponibles + " / " + seanceActuelle.NbPlaces;

            int? inscription = singleton.ObtenirSeanceInscrite(seanceActuelle.NumActivite);

            if (inscription == seanceActuelle.IdSeance)
            {
                txtEtatInscription.Text = "Vous êtes inscrit à cette séance.";
                panneauEvaluation.Visibility = Visibility.Visible;

                int? note = singleton.ObtenirNote(seanceActuelle.IdSeance);

                cmbNote.SelectedIndex = note ?? -1;
            }
            else if (inscription != null)
            {
                txtEtatInscription.Text = "Vous êtes déjà inscrit à une autre séance de cette activité.";
            }
            else if (seanceActuelle.PlacesDisponibles <= 0)
            {
                txtEtatInscription.Text = "Cette séance est complète.";
            }
            else
            {
                txtEtatInscription.Text = "Vous pouvez vous inscrire à cette séance.";
                btnInscription.Visibility = Visibility.Visible;
            }

            panneauAdherent.Visibility = Visibility.Visible;
        }
        private async void Inscription_Click(object sender, RoutedEventArgs e)
        {
            if (seanceActuelle == null)
                return;

            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "adherant")
                return;

            txtMessage.Text = "";

            try
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.XamlRoot = XamlRoot;
                dialogue.Title = "Confirmer l'inscription";
                dialogue.Content = "Voulez-vous vous inscrire à cette séance de " + seanceActuelle.NomActivite + "?";
                dialogue.PrimaryButtonText = "M'inscrire";
                dialogue.CloseButtonText = "Annuler";
                dialogue.DefaultButton = ContentDialogButton.Close;

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    singleton.InscrireSeance(seanceActuelle.IdSeance);
                    ActualiserParticipation();
                }
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                txtMessage.Text = "Impossible d'enregistrer l'inscription.";
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
        private void Evaluation_Click(object sender, RoutedEventArgs e)
        {
            if (seanceActuelle == null)
                return;

            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "adherant")
                return;

            errNote.Text = "";
            txtEvaluation.Text = "";
            txtMessage.Text = "";

            if (cmbNote.SelectedIndex == -1)
            {
                errNote.Text = "Sélectionnez une note.";
                return;
            }

            try
            {
                int note = cmbNote.SelectedIndex;

                singleton.NoterSeance(seanceActuelle.IdSeance, note);

                txtEvaluation.Text = "Évaluation enregistrée.";
            }
            catch (MySql.Data.MySqlClient.MySqlException)
            {
                txtMessage.Text = "Impossible d'enregistrer l'évaluation.";
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
            else
                Frame.Navigate(typeof(PageSeances));
        }
    }
}
