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

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.SetIcon("Assets/AppIcon.ico");
            log = SingletonLogin.getInstance();
            ActualiserPermission();
            ContentFrame.Navigate(typeof(PageActivites));
        }

        private void ActualiserPermission()
        {

            if (!log.estConnecte)
            {
                navAdmin.IsEnabled = false;
                navAdherents.IsEnabled = false;
                navActivites.IsEnabled = false;
                navSeances.IsEnabled = false;
                navLogin.IsEnabled = true;
                navLogout.IsEnabled = false;

            }
            else if (log.roleUsager == "admin")
            {
                navAdmin.IsEnabled = true;
                navAdherents.IsEnabled = true;
                navActivites.IsEnabled = true;
                navSeances.IsEnabled = true;
                navLogin.IsEnabled = false;
                navLogout.IsEnabled = true;
            }
            else if (log.roleUsager == "adherant")
            {
                navAdmin.IsEnabled = false;
                navAdherents.IsEnabled = true;
                navActivites.IsEnabled = true;
                navSeances.IsEnabled = true;
                navLogin.IsEnabled = false;
                navLogout.IsEnabled = true;
            }


            if (ContentFrame.Content is PageActivites pageAct)
            {
                pageAct.ActualiserPermission();

            }
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.InvokedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "Dashboard":
                        if (ContentFrame.CurrentSourcePageType != typeof(MainPage))
                            ContentFrame.Navigate(typeof(MainPage));
                        break;

                    case "Administrateurs":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageAdmin))
                            ContentFrame.Navigate(typeof(PageAdmin));
                        }
                        break;

                    case "Adherents":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageAdherents))
                            ContentFrame.Navigate(typeof(PageAdherents));
                        break;

                    case "Activites":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageActivites))
                            ContentFrame.Navigate(typeof(PageActivites));
                        break;

                    case "Seances":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageSeances))
                            ContentFrame.Navigate(typeof(PageSeances));
                        break;

                    case "Logout":
                        // On ajoutera ici la navigation vers la page de connexion.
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
            UserLoginDialog dialog = new UserLoginDialog();

            dialog.XamlRoot = NavView.XamlRoot;
            dialog.DefaultButton = ContentDialogButton.Close;

            ContentDialogResult resultat = await dialog.ShowAsync();
            if (resultat == ContentDialogResult.Primary)
            {
                ActualiserPermission();
            }
        }
         public async void logout()
        {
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

                ActualiserPermission();

                ContentFrame.Content = null;
                NavView.SelectedItem = null;
            }
        }

        
    }
}
