using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System.Diagnostics;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailGUI
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        SingletonLogin log;
        public MainWindow()
        {
            InitializeComponent();
            GestionFenetre.FenetrePrincipale = this;
            SingletonActivite.Instance.Fenetre = this;

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.SetIcon("Assets/AppIcon.ico");
            log = SingletonLogin.getInstance();
            ActualiserPermission();
            ContentFrame.Navigate(typeof(PageActivites));
            NavView.SelectedItem = navActivites;
        }

        private void ActualiserPermission()
        {
            bool estAdmin = log.estConnecte && log.roleUsager == "admin";

            navAdmin.IsEnabled = estAdmin;
            navAdherents.IsEnabled = estAdmin;
            navStatistiques.IsEnabled = estAdmin;

            if (estAdmin)
            {
                navAdmin.Visibility = Visibility.Visible;
                navAdherents.Visibility = Visibility.Visible;
                navStatistiques.Visibility = Visibility.Visible;
            }
            else
            {
                navAdmin.Visibility = Visibility.Collapsed;
                navAdherents.Visibility = Visibility.Collapsed;
                navStatistiques.Visibility = Visibility.Collapsed;
            }

            navActivites.IsEnabled = true;
            navSeances.IsEnabled = true;

            if (log.estConnecte)
            {
                navLogin.IsEnabled = false;
                navLogin.Visibility = Visibility.Collapsed;
                navLogout.IsEnabled = true;
                navLogout.Visibility = Visibility.Visible;
                txtUtilisateur.Text = log.nomComplet;
                txtRole.Visibility = Visibility.Visible;

                if (estAdmin)
                    txtRole.Text = "Administrateur";
                else
                    txtRole.Text = "Adhérent";
            }
            else
            {
                navLogin.IsEnabled = true;
                navLogin.Visibility = Visibility.Visible;
                navLogout.IsEnabled = false;
                navLogout.Visibility = Visibility.Collapsed;
                txtUtilisateur.Text = "Visiteur";
                txtRole.Visibility = Visibility.Collapsed;
            }


            if (ContentFrame.Content is PageActivites pageAct)
            {
                pageAct.ActualiserPermission();
            }
            else if (ContentFrame.Content is PageSeances pageSea)
            {
                pageSea.ActualiserPermission();
            }
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "Administrateurs":
                        if (log.estConnecte && log.roleUsager == "admin")
                        {
                            if (ContentFrame.CurrentSourcePageType != typeof(PageAdmin))
                                ContentFrame.Navigate(typeof(PageAdmin));
                        }
                        break;

                    case "Adherents":
                        if (log.estConnecte && log.roleUsager == "admin")
                        {
                            if (ContentFrame.CurrentSourcePageType != typeof(PageAdherents))
                                ContentFrame.Navigate(typeof(PageAdherents));
                        }
                        break;

                    case "Activites":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageActivites))
                            ContentFrame.Navigate(typeof(PageActivites));
                        break;

                    case "Seances":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageSeances))
                            ContentFrame.Navigate(typeof(PageSeances));
                        break;
                    case "Statistiques":
                        if (log.estConnecte && log.roleUsager == "admin")
                        {
                            if (ContentFrame.CurrentSourcePageType != typeof(PageStatistiques))
                                ContentFrame.Navigate(typeof(PageStatistiques));
                        }
                        break;

                    case "Login":
                        login();
                        break;
                    case "Logout":         
                        logout();
                        break;
                }

            }
        }

        public async void login()
        {
            if (log.estConnecte)
                return;

            UserLoginDialog dialog = new UserLoginDialog();

            dialog.XamlRoot = NavView.XamlRoot;
            dialog.DefaultButton = ContentDialogButton.Close;

            ContentDialogResult resultat = await dialog.ShowAsync();
            if (resultat == ContentDialogResult.Primary && log.estConnecte)
            {
                ActualiserPermission();

                ContentFrame.Navigate(typeof(PageActivites));
                ContentFrame.BackStack.Clear();

                NavView.SelectedItem = navActivites;
            }
        }
         public async void logout()
        {
            if (!log.estConnecte)
                return;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Confirmer la déconnexion",
                Content = "Voulez-vous vraiment vous déconnecter ?",
                PrimaryButtonText = "Oui, me déconnecter",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.Content.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();
            if (resultat == ContentDialogResult.Primary)
            {
                log.Deconnecter();
                SingletonAdherents.getInstance().ViderListe();
                ActualiserPermission();

                ContentFrame.Navigate(typeof(PageActivites));
                ContentFrame.BackStack.Clear();

                NavView.SelectedItem = navActivites;
                
            }
        }

        
    }
}
