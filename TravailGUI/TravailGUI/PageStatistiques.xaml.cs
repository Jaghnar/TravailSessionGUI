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
    public sealed partial class PageStatistiques : Page
    {
        private SingletonStatistiques singleton = SingletonStatistiques.Instance;

        public PageStatistiques()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
            {
                Frame.Navigate(typeof(PageActivites));
                return;
            }

            ChargerStatistiques();
        }

        private void ChargerStatistiques()
        {
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            txtMessage.Text = "";

            try
            {
                listeMaximumSeances.ItemsSource = singleton.ObtenirMaximumSeances();
                listePrixMoyens.ItemsSource = singleton.ObtenirPrixMoyens();
                listeNotesActivites.ItemsSource = singleton.ObtenirNotesActivites();
                txtMoyenneGenerale.Text = singleton.ObtenirMoyenneGenerale()[0];
                listeParticipantsActivites.ItemsSource = singleton.ObtenirParticipantsActivites();
                listeParticipantsMois.ItemsSource = singleton.ObtenirParticipantsMois();
            }
            catch (Exception ex)
            {
                txtMessage.Text = "Impossible de charger les statistiques : " + ex.Message;
            }
        }

        private void Actualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerStatistiques();
        }
    }
}
