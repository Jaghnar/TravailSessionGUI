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

        private void Button_Click_Ajout(object sender, RoutedEventArgs e)
        {
            if (Validation())
            {
                Administrateur admin = new Administrateur()
                {
                    nomUtilisateur = txtNomUtilisateur.Text,
                    motDePasse = txtMotDePasse.Password,
                }
                ;
            }
        }

        private bool Validation()
        {
            return true;
        }
    }
}
