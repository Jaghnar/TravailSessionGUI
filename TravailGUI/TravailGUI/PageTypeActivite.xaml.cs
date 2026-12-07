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
    public sealed partial class PageTypeActivite : Page
    {
        private SingletonActivite singleton = SingletonActivite.Instance;
        public PageTypeActivite()
        {
            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (!singleton.EstAdmin)
            {
                txtMessage.Text = "Vous devez être administrateur.";
                listeTypes.IsEnabled = false;
                txtId.IsEnabled = false;
                txtNom.IsEnabled = false;
                return;
            }

            try
            {
                ChargerTypes();
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
        private void ChargerTypes()
        {
            listeTypes.ItemsSource = singleton.ObtenirTypes();
            Vider();
        }

        private void Vider()
        {
            listeTypes.SelectedItem = null;
            txtId.IsReadOnly = false;
            txtId.Text = "";
            txtNom.Text = "";
            errId.Text = "";
            errNom.Text = "";
        }
        private void Selection_Changee(object sender, SelectionChangedEventArgs e)
        {
            TypeActivite? type = listeTypes.SelectedItem as TypeActivite;

            if (type != null)
            {
                txtId.Text = type.IdType;
                txtId.IsReadOnly = true;
                txtNom.Text = type.Nom;
                errId.Text = "";
                errNom.Text = "";
                txtMessage.Text = "";
            }
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageActivites));
        }

        private void Nouveau_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            Vider();
            txtMessage.Text = "";
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            errId.Text = "";
            errNom.Text = "";
            txtMessage.Text = "";

            // Enlever la saisie de l'ID quand il sera automatique (avec le auto increment)
            if (txtId.Text.Trim() == "" || txtId.Text.Length > 11)
                errId.Text = "Entrez un identifiant valide.";

            if (txtNom.Text.Trim() == "" || txtNom.Text.Length > 255)
                errNom.Text = "Entrez un nom valide.";

            if (errId.Text != "" || errNom.Text != "")
                return;

            try
            {
                TypeActivite type = new TypeActivite();
                type.IdType = txtId.Text.Trim();
                type.Nom = txtNom.Text.Trim();

                if (listeTypes.SelectedItem == null)
                    singleton.AjouterType(type);
                else
                    singleton.ModifierType(type);

                ChargerTypes();
                txtMessage.Text = "Catégorie enregistrée.";
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }

        private async void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            if (!singleton.EstAdmin)
                return;

            TypeActivite? type = listeTypes.SelectedItem as TypeActivite;

            if (type == null)
            {
                txtMessage.Text = "Sélectionnez une catégorie.";
                return;
            }

            try
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.XamlRoot = XamlRoot;
                dialogue.Title = "Supprimer la catégorie";
                dialogue.Content = "Voulez-vous supprimer " + type.Nom + "?";
                dialogue.PrimaryButtonText = "Supprimer";
                dialogue.CloseButtonText = "Annuler";
                dialogue.DefaultButton = ContentDialogButton.Close;

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    singleton.SupprimerType(type.IdType);
                    ChargerTypes();
                    txtMessage.Text = "Catégorie supprimée.";
                }
            }
            catch (Exception ex)
            {
                txtMessage.Text = ex.Message;
            }
        }
    }
}
