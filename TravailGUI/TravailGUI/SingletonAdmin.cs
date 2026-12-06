using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;

namespace TravailGUI
{
    internal class SingletonAdmin
    {
        static SingletonAdmin instance= null;
        MySqlConnection connect = new MySqlConnection("Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq8;Uid=9941251;Pwd=9941251");
        MySqlCommand commande = new MySqlCommand();

        public ObservableCollection<Administrateur> administrateurs { get; set;}


        private SingletonAdmin() {
            administrateurs = new ObservableCollection<Administrateur>();
            storeAdmin();
        }

        public static SingletonAdmin getInstance()
        {
            if (instance == null)
                instance = new SingletonAdmin();
            return instance;
        }

        public void storeAdmin()
        {
            administrateurs.Clear();

            try
            {
                commande.Connection = connect;
                commande.CommandText = "SELECT nom_utilisateur FROM administrateurs";
                connect.Open();

                MySqlDataReader r = commande.ExecuteReader();
                while (r.Read())
                {
                    Administrateur admin = new Administrateur(r["nom_utilisateur"].ToString());
                    administrateurs.Add(admin);
                }
            }
            catch (MySqlException e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
            }
            finally
            {
                if (connect.State == ConnectionState.Open)
                    connect.Close();
            }
        }
    }
}
