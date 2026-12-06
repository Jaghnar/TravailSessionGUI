using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace TravailGUI
{
    public class SingletonSeance
    {
        private static SingletonSeance? instance;

        public static SingletonSeance Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new SingletonSeance();
                }

                return instance;
            }
        }

        private string connectionString = "Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq8;Uid=6362271;Pwd=6362271;";
        //Environment.GetEnvironmentVariable("TRAVAILGUI_CONNEXION") ?? "";

        private SingletonSeance()
        {
        }

        public List<Activite> ObtenirActivites()
        {
            List<Activite> liste = new List<Activite>();

            using MySqlConnection connexion = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.CommandText = "SELECT num_activite, nomActivite FROM activites";

            connexion.Open();

            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Activite activite = new Activite();

                activite.NumActivite = lecteur.GetString(0);
                activite.Nom = lecteur.GetString(1);

                liste.Add(activite);
            }

            return liste;
        }

        public List<Seance> ObtenirSeances()
        {
            List<Seance> liste = new List<Seance>();

            // Faire le SELECT quand les colonnes de seances seront confirmees

            return liste;
        }

        // Faire les requetes pour ajouter, modifier et supprimer une seance
        // Faire la requete pour afficher les participants
        // Verifier si admin avant les modifications
    }
}
