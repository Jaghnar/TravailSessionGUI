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
        public PageDetailsSeance()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            panneauParticipants.Visibility = Visibility.Collapsed;
            listeParticipants.ItemsSource = null;
            txtMessage.Text = "";

            Seance? seance = e.Parameter as Seance;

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

            // Relier les inscriptions et les évaluations avec la partie des adhérents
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
