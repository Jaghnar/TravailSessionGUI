using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;

namespace TravailGUI
{
    internal class SingletonAdherents
    {
        string connectionString;
        ObservableCollection<Adherents> listeAdherents;

        static SingletonAdherents instance = null;

        private SingletonAdherents()
        {
            connectionString = "Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq8;Uid=6362271;Pwd=6362271;";
            listeAdherents = new ObservableCollection<Adherents>();
        }

        //retourne l'instance du singleton
        public static SingletonAdherents getInstance()
        {
            if (instance == null)
                instance = new SingletonAdherents();

            return instance;
        }

        //Méthode pr retourner la liste des Adhs
        //Propriété qui retourne la liste des Adhs
        public ObservableCollection<Adherents> ListeAdherents => listeAdherents;
        public List<Adherents> ListeAdherentsCSV => listeAdherents.ToList<Adherents>();
        public async Task chargerAdherents() //charge la liste avec tous des des Adhs
        {
            List<Adherents> tempListe = new List<Adherents>(); //Liste temporaire pour recueillir les données

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from adherants";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {

                string num_adherant = r.GetString("num_adherant");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                //Verifier ici si le type est correct
                DateTime date_naissance = r.GetDateTime("date_naissance");
                int age = r.GetInt32("age");

                Adherents adherent = new Adherents { Num_adherant = num_adherant, Nom = nom, Prenom = prenom, Adresse = adresse, Date_naissance = date_naissance, Age = age };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear(); //permet de vider la liste avant de la recharger

            foreach (Adherents adherent in tempListe)
            {
                listeAdherents.Add(adherent);
            }
        }

        //Méthode pr supprime un adherent en fonction de son numero d'adherent
        public async Task supprimerAdherents(string num_adherant)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM adherants WHERE num_adherant = @num_adherant";
            commande.Parameters.AddWithValue("@num_adherant", num_adherant);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Adherents adherent = listeAdherents.FirstOrDefault(c => c.Num_adherant.Equals(num_adherant));

                if (adherent != null)
                {
                    listeAdherents.Remove(adherent);
                }
            }
        }

        //Méthode pour add un adh ds BD
        public async Task ajouterAdherent(string num_adherant, string nom, string prenom, string adresse, DateTime date_naissance, int age)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"INSERT INTO adherants(num_adherant, nom, prenom, adresse, date_naissance, age)
                                        VALUES(@num_adherant, @nom, @prenom, @adresse, @date_naissance, @age)";

            // Ajout des paramètres
            commande.Parameters.AddWithValue("@num_adherant", num_adherant);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@date_naissance", date_naissance);
            commande.Parameters.AddWithValue("@age", age);


            // Ouverture de la connexion
            await con.OpenAsync();

            // Exécution de la requête
            int i = await commande.ExecuteNonQueryAsync();

            // Si l'ordinateur a bien été ajouté
            if (i > 0)
            {
                Adherents adherent = new Adherents
                {
                    Num_adherant = num_adherant,
                    Nom = nom,
                    Prenom = prenom,
                    Adresse = adresse,
                    Date_naissance = date_naissance,
                    Age = age,
                };

                listeAdherents.Add(adherent);
            }
        }


        //Méthode pour modifier un adhérent
        public async Task modifierAdherent(string num_adherant, string nom, string prenom, string adresse, DateTime date_naissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);

            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;

            commande.CommandText = @" UPDATE adherants SET nom = @nom, prenom = @prenom, adresse = @adresse,date_naissance = @date_naissance WHERE num_adherant = @num_adherant";

            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@date_naissance", date_naissance);
            commande.Parameters.AddWithValue("@num_adherant", num_adherant);

            await con.OpenAsync();

            await commande.ExecuteNonQueryAsync();

            // Recharger les adhérents après la modification
            await chargerAdherents();
        }

    }
}
