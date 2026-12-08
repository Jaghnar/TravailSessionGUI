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
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");


            // Navigate the root frame to the main page on startup.
            ContentFrame.Navigate(typeof(MainPage));
        }

        private void NavView_SelectionChanged(NavigationView sender,NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer is NavigationViewItem item)
            {
                switch (item.Tag?.ToString())
                {
                    case "Dashboard":
                        if (ContentFrame.CurrentSourcePageType != typeof(MainPage))
                            ContentFrame.Navigate(typeof(MainPage));
                        break;

                    case "Administrateurs":
                        if (ContentFrame.CurrentSourcePageType != typeof(PageAdmin))
                            ContentFrame.Navigate(typeof(PageAdmin));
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
                }
            }
        }
    }
}
