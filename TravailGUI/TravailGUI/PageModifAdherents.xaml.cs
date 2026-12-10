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
    public sealed partial class PageModifAdherents : Page
    {
        public PageModifAdherents()
        {
            InitializeComponent();

        }
        // Empêcher de sélectionner une année future
        public DateTimeOffset MaxYear => DateTimeOffset.Now;

        private Adherents adherent;

        // Expressions régulières
        string regexNomPrenom = @"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$";

        string regexAdresse = @"^\d{1,6}\s+[\p{L}\p{M}][\p{L}\p{M}0-9 .'’\-]*,\s*[\p{L}\p{M}][\p{L}\p{M}'’\- ]*$";

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "admin")
            {
                Frame.Navigate(typeof(PageActivites));
                return;
            }
            // Récupérer l'adhérent transmis par la page précédente
            adherent = e.Parameter as Adherents;

            if (adherent != null)
            {
                // Afficher les informations actuelles
                tbxNumeroAdherent.Text = adherent.Num_adherant;
                tbxPrenom.Text = adherent.Prenom;
                tbxNom.Text = adherent.Nom;
                tbxAdresse.Text = adherent.Adresse;

                dpDateNaissance.Date =
                    new DateTimeOffset(adherent.Date_naissance);
            }
        }
        // Méthode pour formater un nom ou un prénom
        private string FormaterNomPrenom(string texte)
        {
            var culture = new System.Globalization.CultureInfo("fr-CA");

            texte = texte.ToLower(culture);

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
            string[] parties = adresse.Split(',');

            string rue = parties[0].Trim();
            string ville = parties[1].Trim();

            var correspondance = System.Text.RegularExpressions.Regex.Match(
                rue,
                @"^(\d+)\s+(.+)$"
            );

            string numeroRue = correspondance.Groups[1].Value;
            string nomRue = FormaterNomPrenom(correspondance.Groups[2].Value);

            ville = FormaterNomPrenom(ville);

            return numeroRue + " " + nomRue + ", " + ville;
        }
        private async void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (!SingletonLogin.getInstance().estConnecte || SingletonLogin.getInstance().roleUsager != "admin")
                return;

            if (adherent == null)
                return;
            // Effacer les anciens messages d'erreur
            lblErreurNom.Text = "";
            lblErreurPrenom.Text = "";
            lblErreurAdresse.Text = "";
            lblErreurDate.Text = "";

            bool valide = true;

            // Récupérer les informations saisies
            string nom = tbxNom.Text.Trim();
            string prenom = tbxPrenom.Text.Trim();
            string adresse = tbxAdresse.Text.Trim();
            DateTime dateNaissance = dpDateNaissance.Date.DateTime.Date;

            // Vérifier le prénom
            if (prenom == "")
            {
                lblErreurPrenom.Text = "Veuillez saisir le prénom.";
                valide = false;
            }
            else if (prenom.Length < 2)
            {
                lblErreurPrenom.Text = "Le prénom doit contenir au moins 2 caractères.";
                valide = false;
            }

            // Vérifier le nom
            if (nom == "")
            {
                lblErreurNom.Text = "Veuillez saisir le nom.";
                valide = false;
            }
            else if (nom.Length < 2)
            {
                lblErreurNom.Text = "Le nom doit contenir au moins 2 caractères.";
                valide = false;
            }

            // Vérifier l'adresse
            if (adresse == "")
            {
                lblErreurAdresse.Text = "Veuillez saisir une adresse.";
                valide = false;
            }

            // Vérifier la date de naissance
            if (dateNaissance >= DateTime.Today)
            {
                lblErreurDate.Text = "Veuillez saisir une date de naissance valide.";
                valide = false;
            }
            else if (dateNaissance > DateTime.Today.AddYears(-18))
            {
                lblErreurDate.Text = "L'adhérent doit avoir au moins 18 ans.";
                valide = false;
            }
            if (nom != "" && !System.Text.RegularExpressions.Regex.IsMatch(nom, regexNomPrenom))
            {
                lblErreurNom.Text = "Le format du nom est invalide.";
                valide = false;
            }

            if (prenom != "" && !System.Text.RegularExpressions.Regex.IsMatch(prenom, regexNomPrenom))
            {
                lblErreurPrenom.Text = "Le format du prénom est invalide.";
                valide = false;
            }

            if (adresse != "" && !System.Text.RegularExpressions.Regex.IsMatch(adresse, regexAdresse))
            {
                lblErreurAdresse.Text = "Format attendu : 123 rue Royale, Trois-Rivières.";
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
            // Arrêter si les informations sont invalides
            if (!valide)
            {
                return;
            }

            // Formater le nom et le prénom
            nom = FormaterNomPrenom(nom);
            prenom = FormaterNomPrenom(prenom);

            // Formater l'adresse
            adresse = FormaterAdresse(adresse);

            try
            {
                // Activer le chargement
                prRing.IsActive = true;
                btnModifier.IsEnabled = false;
                btnAnnuler.IsEnabled = false;

                // Enregistrer les modifications dans la base de données
                await SingletonAdherents.getInstance().modifierAdherent(
                    adherent.Num_adherant,
                    nom,
                    prenom,
                    adresse,
                    dateNaissance
                );

                // Afficher le message de confirmation
                ContentDialog succes = new ContentDialog
                {
                    Title = "Modification réussie",
                    Content = "L'adhérent a été modifié avec succès.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await succes.ShowAsync();

                // Retourner à la liste des adhérents
                Frame.Navigate(typeof(PageAdherents));
            }
            catch (MySqlException ex)
            {
                ContentDialog erreur = new ContentDialog
                {
                    Title = "Erreur de base de données",
                    Content = "Une erreur est survenue lors de la modification de l'adhérent.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await erreur.ShowAsync();
            }
            catch (Exception ex)
            {
                ContentDialog erreur = new ContentDialog
                {
                    Title = "Erreur",
                    Content = "Une erreur inattendue est survenue lors de la modification.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await erreur.ShowAsync();
            }
            finally
            {
                // Arrêter le chargement et réactiver les boutons
                prRing.IsActive = false;
                btnModifier.IsEnabled = true;
                btnAnnuler.IsEnabled = true;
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
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            else
            {
                Frame.Navigate(typeof(PageAdherents));
            }
        }
    }
}
