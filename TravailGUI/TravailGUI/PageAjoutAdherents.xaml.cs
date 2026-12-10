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
    public sealed partial class PageAjoutAdherents : Page
    {
        public PageAjoutAdherents()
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
        }

        public DateTimeOffset MaxDate => DateTimeOffset.Now;


        // Méthode pour formater un nom ou un prénom
        private string FormaterNomPrenom(string texte)
        {
            var culture = new System.Globalization.CultureInfo("fr-CA");

            // Tout mettre en minuscules
            texte = texte.ToLower(culture);

            // Mettre la première lettre de chaque partie en majuscule
            texte = System.Text.RegularExpressions.Regex.Replace(
                texte,
                @"[\p{L}\p{M}]+",
                match =>
                    culture.TextInfo.ToUpper(match.Value.Substring(0, 1)) +
                    match.Value.Substring(1)
            );

            return texte;
        }

        // Méthode pour formater une adresse
        private string FormaterAdresse(string adresse)
        {
            // Séparer le numéro et le nom de la rue de la ville
            string[] parties = adresse.Split(',');

            // Récupérer le numéro et le nom de la rue
            string rue = parties[0].Trim();

            // Récupérer la ville
            string ville = parties[1].Trim();

            // Garder le numéro et formater le nom de la rue
            var correspondance = System.Text.RegularExpressions.Regex.Match(
                rue,
                @"^(\d+)\s+(.+)$"
            );

            string numeroRue = correspondance.Groups[1].Value;
            string nomRue = FormaterNomPrenom(correspondance.Groups[2].Value);

            // Formater la ville
            ville = FormaterNomPrenom(ville);

            return numeroRue + " " + nomRue + ", " + ville;
        }


        private async void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;
            // On efface les anciens messages d'erreur
            lblErreurNom.Text = "";
            lblErreurPrenom.Text = "";
            lblErreurAdresse.Text = "";
            lblErreurDate.Text = "";

            bool valide = true;

            // On récupère les valeurs saisies
            string nom = tbxNom.Text.Trim();
            string prenom = tbxPrenom.Text.Trim();
            string adresse = tbxAdresse.Text.Trim();

            // Expressions régulières
            string regexNomPrenom = @"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$";

            string regexAdresse = @"^\d{1,6}\s+[\p{L}\p{M}][\p{L}\p{M}0-9 .'’\-]*,\s*[\p{L}\p{M}][\p{L}\p{M}'’\- ]*$";

   
            // Validation du nom
            if (string.IsNullOrWhiteSpace(nom))
            {
                lblErreurNom.Text = "Le nom est obligatoire.";
                valide = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                         nom, regexNomPrenom))
            {
                lblErreurNom.Text = "Le nom doit contenir uniquement des lettres, espaces, apostrophes ou traits d'union.";
                valide = false;
            }
            else if (nom.Length < 2)
            {
                lblErreurNom.Text = "Le nom doit contenir au moins 2 caractères.";
                valide = false;
            }

            // Validation du prénom
            if (string.IsNullOrWhiteSpace(prenom))
            {
                lblErreurPrenom.Text = "Le prénom est obligatoire.";
                valide = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                         prenom, regexNomPrenom))
            {
                lblErreurPrenom.Text = "Le prénom doit contenir uniquement des lettres, espaces, apostrophes ou traits d'union.";
                valide = false;
            }
            else if (prenom.Length < 2)
            {
                lblErreurPrenom.Text = "Le prénom doit contenir au moins 2 caractères.";
                valide = false;
            }

            // Validation de l'adresse
            if (string.IsNullOrWhiteSpace(adresse))
            {
                lblErreurAdresse.Text = "L'adresse est obligatoire.";
                valide = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(
                         adresse, regexAdresse))
            {
                lblErreurAdresse.Text = "Format attendu : 123 rue Royale, Trois-Rivières.";
                valide = false;
            }

            // Validation de la date de naissance
            DateTime dateNaissance = dpDateNaissance.Date.DateTime.Date;

            if (dateNaissance >= DateTime.Today)
            {
                lblErreurDate.Text = "La date de naissance doit être antérieure à aujourd'hui.";
                valide = false;
            }
            else if (dateNaissance > DateTime.Today.AddYears(-18))
            {
                lblErreurDate.Text = "L'adhérent doit avoir au moins 18 ans.";
                valide = false;
            }
            if (nom.Length > 255)
            {
                lblErreurNom.Text = "Maximum 255 caractères.";
                valide = false;
            }

            if (prenom.Length > 255)
            {
                lblErreurPrenom.Text = "Maximum 255 caractères.";
                valide = false;
            }

            if (adresse.Length > 255)
            {
                lblErreurAdresse.Text = "Maximum 255 caractères.";
                valide = false;
            }
            // Si le formulaire contient des erreurs, on arrête
            if (!valide)
            {
                return;
            }

            // Mettre automatiquement la première lettre en majuscule
            // et les autres en minuscules
            nom = FormaterNomPrenom(nom);
            prenom = FormaterNomPrenom(prenom);

            // Formater l'adresse et la ville
            adresse = FormaterAdresse(adresse);

            

            try
            {
                // On ajoute l'adhérent dans la base de données
                await SingletonAdherents.getInstance().ajouterAdherent(
                    nom,
                    prenom,
                    adresse,
                    dateNaissance
                );

                // On vide les champs après l'ajout réussi
                tbxNom.Text = "";
                tbxPrenom.Text = "";
                tbxAdresse.Text = "";
                dpDateNaissance.Date = DateTimeOffset.Now;

                // Message de confirmation
                ContentDialog dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Adhérent ajouté",
                    Content = "L'adhérent a été ajouté avec succès.",
                    CloseButtonText = "OK",
                    DefaultButton = ContentDialogButton.Close
                };

                await dialog.ShowAsync();

                // Navigation vers la page d'affichage des adhérents
                Frame.Navigate(typeof(PageAdherents));
            }
            catch (MySqlException ex)
            {
                // Message si erreur avec la base de données
                ContentDialog dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Erreur de base de données",
                    Content = ex.Message,
                    CloseButtonText = "OK"
                };

                await dialog.ShowAsync();
            }
            catch (Exception ex)
            {
                // Message si autre erreur
                ContentDialog dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Erreur",
                    Content = ex.Message,
                    CloseButtonText = "OK"
                };

                await dialog.ShowAsync();
            }
        }


        private void btnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            else
            {
                Frame.Navigate(typeof(PageAdherents));
            }

        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            //Retourner à la page précédente
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            else
            {
                //Si aucune page précédente n'est disponible
                Frame.Navigate(typeof(PageAdherents));
            }

           
        }
    }
}
