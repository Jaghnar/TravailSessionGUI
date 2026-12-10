using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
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
    public sealed partial class PageAdmin : Page
    {
        public PageAdmin()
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

            try
            {
                SingletonAdmin admin = SingletonAdmin.getInstance();
                listeAdministrateurs.ItemsSource = admin.administrateurs;
                admin.storeAdmin();
            }
            catch (Exception)
            {
                txtNomUtilisateur.Description = "Impossible de charger les administrateurs.";
            }
        }

        private async void Button_Click_Ajout(object sender, RoutedEventArgs e)
        {
            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "admin")
                return;

            string nom = txtNomUtilisateur.Text.Trim();
            string pwd = txtMotDePasse.Password;

            if (Validation())
            {
                string err = SingletonAdmin.getInstance().ajoutAdmin(nom, pwd);

                if (err == "")
                {
                    ContentDialog message = new ContentDialog()
                    {
                        Title = "Succès",
                        Content = "Administrateur ajouté.",
                        CloseButtonText = "OK",
                        XamlRoot = this.Content.XamlRoot
                    };

                    await message.ShowAsync();

                    txtNomUtilisateur.Text = "";
                    txtMotDePasse.Password = "";
                    txtConfMotDePasse.Password = "";
                }
                else
                {
                    txtNomUtilisateur.Description = err;
                }
            }
        }

        private bool Validation()
        {
            txtNomUtilisateur.Description = "";
            txtMotDePasse.Description = "";
            txtConfMotDePasse.Description = "";

            bool valide = true;
            if(string.IsNullOrWhiteSpace(txtNomUtilisateur.Text))
            {
                txtNomUtilisateur.Description = "Nom d'utilisateur requis";
                valide = false;
            }
            else if (txtNomUtilisateur.Text.Trim().Length > 32)
            {
                txtNomUtilisateur.Description = "Maximum 32 caractères.";
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtMotDePasse.Password))
            {
                txtMotDePasse.Description = "Mot de passe requis";
                valide = false;
            }
            else if (txtMotDePasse.Password.Length > 60)
            {
                txtMotDePasse.Description = "Maximum 60 caractères.";
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtConfMotDePasse.Password))
            {
                txtConfMotDePasse.Description = "Confirmation requise";
                valide = false;
            }
            if(txtMotDePasse.Password != txtConfMotDePasse.Password)
            {
                txtConfMotDePasse.Description = "Les mots de passe ne correspondent pas.";
                valide = false;
            }
            return valide;
        }

        private async void btnExportAdherents(object sender, RoutedEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            try
            {
                FileSavePicker picker = new FileSavePicker();

                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

                picker.SuggestedFileName = "Adherents";
                picker.FileTypeChoices.Add("Fichier CSV", new List<string> { ".csv" });

                StorageFile? fichier = await picker.PickSaveFileAsync();

                if (fichier == null || !SingletonActivite.Instance.EstAdmin)
                    return;

                string csv = await SingletonAdherents.getInstance().ExporterAdherents();

                await FileIO.WriteTextAsync(fichier, csv);

                ContentDialog dialogue = new ContentDialog();
                dialogue.Title = "Exportation réussie";
                dialogue.Content = "Les adhérents ont été exportés.";
                dialogue.CloseButtonText = "OK";
                dialogue.XamlRoot = XamlRoot;

                await dialogue.ShowAsync();
            }
            catch (Exception)
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.Title = "Erreur";
                dialogue.Content = "Impossible d'exporter les adhérents.";
                dialogue.CloseButtonText = "OK";
                dialogue.XamlRoot = XamlRoot;

                await dialogue.ShowAsync();
            }
        }
        private async void btnExportActivites(object sender, RoutedEventArgs e)
        {
            if (!SingletonActivite.Instance.EstAdmin)
                return;

            try
            {
                FileSavePicker picker = new FileSavePicker();

                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
                WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

                picker.SuggestedFileName = "Activites";
                picker.FileTypeChoices.Add("Fichier CSV", new List<string> { ".csv" });

                StorageFile? fichier = await picker.PickSaveFileAsync();

                if (fichier == null || !SingletonActivite.Instance.EstAdmin)
                    return;

                await FileIO.WriteTextAsync(fichier, SingletonActivite.Instance.ExporterActivites());

                ContentDialog dialogue = new ContentDialog();
                dialogue.Title = "Exportation réussie";
                dialogue.Content = "Les activités ont été exportées.";
                dialogue.CloseButtonText = "OK";
                dialogue.XamlRoot = XamlRoot;

                await dialogue.ShowAsync();
            }
            catch (Exception)
            {
                ContentDialog dialogue = new ContentDialog();
                dialogue.Title = "Erreur";
                dialogue.Content = "Impossible d'exporter les activités.";
                dialogue.CloseButtonText = "OK";
                dialogue.XamlRoot = XamlRoot;

                await dialogue.ShowAsync();
            }
        }

       
    }
}
