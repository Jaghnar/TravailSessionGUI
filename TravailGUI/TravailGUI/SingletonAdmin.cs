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

        public string ajoutAdmin(string nom, string pwd)
        {
            try
            {
                commande.Connection = connect;
                commande.CommandText = "INSERT INTO administrateurs (nom_Utilisateur, mot_de_passe) VALUES (@nom, @pwd)";
                commande.Parameters.Clear(); // Nettoie les paramètres de commande, juste au cas.

                commande.Parameters.AddWithValue("@nom", nom);
                commande.Parameters.AddWithValue("@pwd", pwd);

                connect.Open();

                int ligneAffect = commande.ExecuteNonQuery(); // Envoie la requête SQL: modification seulement.
                if (ligneAffect > 0)
                {
                    administrateurs.Add(new Administrateur(nom));
                    return "";
                }
                return "Erreur lors de l'ajout de l'administrateur.";
            }
            catch (MySqlException e)
            {
                System.Diagnostics.Debug.WriteLine(e.Message);
                
                // Code 1062 = Clé unique / primaire déjà existante dans MySQL
                if (e.Number == 1062)
                {
                    return "Ce nom d'utilisateur existe déjà.";
                }
                return "Erreur de base de données : " + e.Message;
            }
            finally
            {
                if(connect.State == ConnectionState.Open)
                    connect.Close() ;
            }
        }
    }
}
