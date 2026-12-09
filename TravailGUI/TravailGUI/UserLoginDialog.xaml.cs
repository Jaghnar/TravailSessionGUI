using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;



// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace TravailGUI;

public sealed partial class UserLoginDialog : ContentDialog
{
    bool canClose = true; //permet de savoir si on peut fermer la boite de dialogue

    public UserLoginDialog()
    {
        InitializeComponent();
    }

    private void rdb_role_SelectionChanged(object sender,SelectionChangedEventArgs e)
    {
        if (rdb_role.SelectedItem == rb_admin)
        {
            lbl_identifiant.Text = "Nom d'utilisateur";
            tbx_user.PlaceholderText = "Entrez votre nom d'utilisateur";

            pnl_password.Visibility = Visibility.Visible;
        }
        else if (rdb_role.SelectedItem == rb_adherent)
        {
            lbl_identifiant.Text = "Numéro d'adhérent";
            tbx_user.PlaceholderText = "Ex : AB-2026-001";

            pnl_password.Visibility = Visibility.Collapsed;
        }
    }

    private void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        canClose = true;
        tbx_user.Description = "";
        pwd_user.Description = "";

        SingletonLogin login = SingletonLogin.getInstance();

        if (rdb_role.SelectedItem == rb_admin)
        {
            if (string.IsNullOrWhiteSpace(tbx_user.Text))
            {
                tbx_user.Description = "Veuillez entrer le nom d'utilisateur";
                canClose = false;
            }

            if (string.IsNullOrWhiteSpace(pwd_user.Password))
            {
                pwd_user.Description = "Veuillez entrer le mot de passe";
                canClose = false;
            }

            if (canClose == true)
            {
                string username = tbx_user.Text;
                string motDePasse = pwd_user.Password;

                if (!login.ConnectAdmin(username, motDePasse))
                {
                    lbl_erreur.Text = "Informations incorrects.";
                    lbl_erreur.Visibility = Visibility.Visible;
                    canClose = false;
                }
            }
        }
        else if (rdb_role.SelectedItem == rb_adherent)
        {
            if (string.IsNullOrWhiteSpace(tbx_user.Text))
            {
                tbx_user.Description = "Veuillez entrer le nom d'utilisateur";
                canClose = false;
            }

            if (canClose == true)
            {
                string username = tbx_user.Text;
                if (!login.ConnectAdherant(username))
                {
                    lbl_erreur.Text = "Usager introuvable.";
                    lbl_erreur.Visibility = Visibility.Visible;
                    canClose = false;
                }
            }
        }
    }

    private void ContentDialog_Closing(ContentDialog sender, ContentDialogClosingEventArgs args)
    {
        args.Cancel = !canClose;
    }

    private void ContentDialog_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        canClose = true;
    }
}
