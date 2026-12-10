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
    public sealed partial class PageModificationSeance : Page
    {
        private SingletonSeance singleton = SingletonSeance.Instance;
        public PageModificationSeance()
        {
            InitializeComponent();
        }
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
            {
                Frame.Navigate(typeof(PageSeances));
                return;
            }

            Seance? seance = e.Parameter as Seance;

            if (seance == null)
            {
                txtMessage.Text = "Aucune séance sélectionnée.";
                btnEnregistrer.IsEnabled = false;
                return;
            }

            try
            {
                txtNumero.Text = seance.IdSeance.ToString();
                dpDate.SelectedDate = new DateTimeOffset(seance.Date);
                tpHeure.SelectedTime = seance.Heure;
                txtPlaces.Text = seance.NbPlaces.ToString();

                List<Activite> activites = singleton.ObtenirActivites();
                cmbActivite.ItemsSource = activites;

                foreach (Activite activite in activites)
                {
                    if (activite.NumActivite == seance.NumActivite)
                    {
                        cmbActivite.SelectedItem = activite;
                        break;
                    }
                }

                if (seance.NbInscrits > 0)
                {
                    cmbActivite.IsEnabled = false;
                }

                if (activites.Count == 0)
                {
                    txtMessage.Text = "Aucune activité disponible.";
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
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            errActivite.Text = "";
            errDate.Text = "";
            errHeure.Text = "";
            errPlaces.Text = "";
            txtMessage.Text = "";

            bool valide = true;
            int places;

            Activite? activite = cmbActivite.SelectedItem as Activite;
            DateTimeOffset? date = dpDate.SelectedDate;
            TimeSpan? heure = tpHeure.SelectedTime;

            if (activite == null)
            {
                errActivite.Text = "Sélectionnez une activité.";
                valide = false;
            }

            if (date == null)
            {
                errDate.Text = "Sélectionnez une date.";
                valide = false;
            }

            if (heure == null)
            {
                errHeure.Text = "Sélectionnez une heure.";
                valide = false;
            }

            if (!int.TryParse(txtPlaces.Text, out places) || places <= 0)
            {
                errPlaces.Text = "Entrez un nombre de places valide.";
                valide = false;
            }

            if (!valide || activite == null || date == null || heure == null)
                return;

            try
            {
                Seance seance = new Seance();

                seance.IdSeance = int.Parse(txtNumero.Text);
                seance.NumActivite = activite.NumActivite;
                seance.Date = date.Value.Date;
                seance.Heure = heure.Value;
                seance.NbPlaces = places;

                singleton.ModifierSeance(seance);

                Frame.Navigate(typeof(PageSeances));
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageSeances));
        }
    }
}
