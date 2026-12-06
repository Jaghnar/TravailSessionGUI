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
        public PageTypeActivite()
        {
            InitializeComponent();
        }

        private void Selection_Changee(object sender, SelectionChangedEventArgs e)
        {
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }

        private void Nouveau_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Enregistrer_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
        }
    }
}
