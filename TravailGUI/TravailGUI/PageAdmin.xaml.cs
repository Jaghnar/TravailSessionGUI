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
            System.Diagnostics.Debug.WriteLine("PageAdmin chargée !");
            SingletonAdmin admin = SingletonAdmin.getInstance();
            listeAdministrateurs.ItemsSource = admin.administrateurs;
        }

        private async void Button_Click_Ajout(object sender, RoutedEventArgs e)
        {
            string nom = txtNomUtilisateur.Text;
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
            bool valide = true;
            if(string.IsNullOrWhiteSpace(txtNomUtilisateur.Text))
            {
                txtNomUtilisateur.Description = "Nom d'utilisateur requis";
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtMotDePasse.Password))
            {
                txtMotDePasse.Description = "Mot de passe requis";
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
        {/*
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Adherents";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile file = await picker.PickSaveFileAsync();

            if (file != null)
            {
                List<string> lignes = new List<string>();
                lignes.Add("num_adherant;nom;prenom;adresse;date_naissance;age");

               
                //lignes.AddRange(SingletonAdherent.getInstance().ListeCSV);


                await Windows.Storage.FileIO.WriteLinesAsync(file, lignes, Windows.Storage.Streams.UnicodeEncoding.Utf8);

            }*/
        }
        private void btnExportActivites(object sender, RoutedEventArgs e)
        {/*
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Adherents";
            picker.FileTypeChoices.Add("Fichier CSV", new List<string>() { ".csv" });

            Windows.Storage.StorageFile file = await picker.PickSaveFileAsync();

            if (file != null)
            {
                List<string> lignes = new List<string>();
                lignes.Add("num_adherant;nom;prenom;adresse;date_naissance;age");
                

                //lignes.AddRange(SingletonAdherent.getInstance().ListeCSV);


                await Windows.Storage.FileIO.WriteLinesAsync(file, lignes, Windows.Storage.Streams.UnicodeEncoding.Utf8);

            }*/
        }

       
    }
}
