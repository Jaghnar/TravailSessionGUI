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
    public sealed partial class PageSeances : Page
    {
        public PageSeances()
        {
            InitializeComponent();
        }
        private void Recherche_Changee(object sender, TextChangedEventArgs e)
        {

        }

        private void Details_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageDetailsSeance));
        }

        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageAjoutSeance));
        }

        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageModificationSeance));
        }

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
