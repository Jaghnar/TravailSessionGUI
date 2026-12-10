using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Windows.Media.Protection.PlayReady;

namespace TravailGUI
{
    class SingletonLogin
    {
        static SingletonLogin instance = null;
        MySqlConnection connect = new MySqlConnection("Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq8;Uid=9941251;Pwd=9941251");
        MySqlCommand commande = new MySqlCommand();
        public string nomUsager { get; private set; }
        public string nomComplet { get; private set; }
        public string roleUsager { get; private set; }
        public bool estConnecte { get; private set; }

        private SingletonLogin()
        {
            Deconnecter();
        }
        
        private void Connecter(string nomUsager,string roleUsager)
        {
            this.nomUsager = nomUsager;
            this.nomComplet = nomUsager;
            this.roleUsager = roleUsager;
            estConnecte = true;
        }

        public void Deconnecter()
        {
            nomUsager = string.Empty;
            nomComplet = string.Empty;
            roleUsager = string.Empty;
            estConnecte = false;
        }
        public static SingletonLogin getInstance()
        {
            if (instance == null)
                instance = new SingletonLogin();

            return instance;
        }
        public bool ConnectAdmin(string nom, string pwd)
        {
            if (estConnecte)
                return false;
            try
            {
                commande.Connection = connect;
                commande.CommandText = "SELECT nom_utilisateur FROM administrateurs WHERE nom_utilisateur = @nom AND mot_de_passe = @pwd";
                commande.Parameters.Clear();
                commande.Parameters.AddWithValue("@nom", nom);
                commande.Parameters.AddWithValue("@pwd", pwd);
                connect.Open();

                object resultat = commande.ExecuteScalar();
                if (resultat != null)
                {
                    Connecter(resultat.ToString(), "admin");
                    return true;
                }
                return false;
            }
            catch (MySqlException e)
            { 
                System.Diagnostics.Debug.WriteLine(e.Message);
                return false;
            }
            finally
            {
                if(connect.State == System.Data.ConnectionState.Open) 
                    connect.Close();
            }
        }
        public bool ConnectAdherant(string numero)
        {
            if (estConnecte)
                return false;
            try
            {
                commande.Connection = connect;
                commande.CommandText = "SELECT num_adherant, prenom, nom FROM adherants WHERE num_adherant = @numero;";
                commande.Parameters.Clear();
                commande.Parameters.AddWithValue("@numero", numero);
                connect.Open();

                using (MySqlDataReader lecteur = commande.ExecuteReader())
                {
                    if (lecteur.Read())
                    {
                        Connecter(lecteur.GetString(0), "adherant");
                        nomComplet = lecteur.GetString(1) + " " + lecteur.GetString(2);
                        return true;
                    }
                }
                return false;
            }
            catch (MySqlException e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
                return false;
            }
            finally
            {
                if (connect.State == System.Data.ConnectionState.Open)
                    connect.Close();
            }
        }
    }

}
