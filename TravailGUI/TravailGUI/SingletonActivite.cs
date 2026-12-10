using Microsoft.UI.Xaml;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace TravailGUI
{
    public class SingletonActivite
    {
        private static SingletonActivite? instance;

        public static SingletonActivite Instance
        {
            get
            {
                if (instance == null)
                    instance = new SingletonActivite();
                return instance;
            }
        }

        public string ChaineConnexion { get; set; } = "Server=cours.cegep3r.info;Database=a2026_420335-345ri_eq8;Uid=6362271;Pwd=6362271;";
        // Mettre la connexion de la BD dans la variable d'environnement pour cacher sur github (trouver enligne)
        // Environment.GetEnvironmentVariable("TRAVAILGUI_CONNEXION") ?? "";
        public bool EstAdmin 
        {
            get
            {
                SingletonLogin log = SingletonLogin.getInstance();
                return log.estConnecte && log.roleUsager == "admin";
            }
        }
        // Mettre la MainWindow ici pour exporter le CSV.
        public Window? Fenetre { get; set; }

        private SingletonActivite()
        {
        }

        private MySqlConnection Connexion()
        {
            if (ChaineConnexion == "")
                throw new Exception("La connexion a la BD n'est pas configuree.");

            return new MySqlConnection(ChaineConnexion);
        }

        private void VerifierAdmin()
        {
            if (!EstAdmin)
                throw new Exception("Vous devez etre administrateur.");
        }

        public List<Activite> ObtenirActivites()
        {
            List<Activite> liste = new List<Activite>();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "SELECT a.num_activite, a.nomActivite, a.idType, a.image, CASE WHEN @admin = 1 THEN a.coutOrganisation ELSE 0 END, a.prixVente, t.nomType, " +
            "(SELECT AVG(p.note) FROM participations p INNER JOIN seances s ON p.idSeance = s.idSeance WHERE s.activite = a.num_activite) FROM activites a " +
            "INNER JOIN typeactivite t ON a.idType = t.idType ORDER BY a.nomActivite";

            commande.Parameters.AddWithValue("@admin", EstAdmin ? 1 : 0);

            connexion.Open();
            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Activite activite = new Activite();
                activite.NumActivite = lecteur.GetInt32(0);
                activite.Nom = lecteur.GetString(1);
                activite.IdType = lecteur.GetInt32(2);
                activite.Image = lecteur.GetString(3);
                activite.CoutOrganisation = Convert.ToDecimal(lecteur.GetValue(4));
                activite.PrixVente = Convert.ToDecimal(lecteur.GetValue(5));
                activite.NomType = lecteur.GetString(6);
                if (!lecteur.IsDBNull(7))
                    activite.Moyenne = Convert.ToDecimal(lecteur.GetValue(7));
                liste.Add(activite);
            }

            return liste;
        }

        public List<TypeActivite> ObtenirTypes()
        {
            VerifierAdmin();
            List<TypeActivite> liste = new List<TypeActivite>();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "SELECT idType, nomType FROM typeactivite ORDER BY nomType";

            connexion.Open();
            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                TypeActivite type = new TypeActivite();
                type.IdType = lecteur.GetInt32(0);
                type.Nom = lecteur.GetString(1);
                liste.Add(type);
            }

            return liste;
        }
        public void AjouterActivite(Activite activite)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "INSERT INTO activites(nomActivite, idType, image, coutOrganisation, prixVente) VALUES(@nom, @type, @image, @cout, @prix)";
            commande.Parameters.AddWithValue("@nom", activite.Nom);
            commande.Parameters.AddWithValue("@type", activite.IdType);
            commande.Parameters.AddWithValue("@image", activite.Image);
            commande.Parameters.AddWithValue("@cout", activite.CoutOrganisation);
            commande.Parameters.AddWithValue("@prix", activite.PrixVente);

            connexion.Open();
            commande.ExecuteNonQuery();
        }

        public void ModifierActivite(Activite activite)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "UPDATE activites SET nomActivite = @nom, idType = @type, image = @image, coutOrganisation = @cout, prixVente = @prix WHERE num_activite = @numero";
            commande.Parameters.AddWithValue("@numero", activite.NumActivite);
            commande.Parameters.AddWithValue("@nom", activite.Nom);
            commande.Parameters.AddWithValue("@type", activite.IdType);
            commande.Parameters.AddWithValue("@image", activite.Image);
            commande.Parameters.AddWithValue("@cout", activite.CoutOrganisation);
            commande.Parameters.AddWithValue("@prix", activite.PrixVente);

            connexion.Open();
            commande.ExecuteNonQuery();
        }

        public void SupprimerActivite(int numero)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "DELETE FROM activites WHERE num_activite = @numero";
            commande.Parameters.AddWithValue("@numero", numero);

            connexion.Open();
            if (commande.ExecuteNonQuery() == 0)
                throw new Exception("Cette activite n'existe plus.");
        }

        public void AjouterType(TypeActivite type)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "INSERT INTO typeactivite(nomType) VALUES(@nom)";
            commande.Parameters.AddWithValue("@nom", type.Nom);

            connexion.Open();
            commande.ExecuteNonQuery();
        }

        public void ModifierType(TypeActivite type)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "UPDATE typeactivite SET nomType = @nom WHERE idType = @id";
            commande.Parameters.AddWithValue("@id", type.IdType);
            commande.Parameters.AddWithValue("@nom", type.Nom);

            connexion.Open();
            commande.ExecuteNonQuery();
        }

        public void SupprimerType(int id)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "DELETE FROM typeactivite WHERE idType = @id";
            commande.Parameters.AddWithValue("@id", id);

            connexion.Open();
            if (commande.ExecuteNonQuery() == 0)
                throw new Exception("Cette categorie n'existe plus.");
        }

        public string ExporterActivites()
        {
            VerifierAdmin();

            string csv = "num_activite;nomActivite;idType;image;coutOrganisation;prixVente\n";

            foreach (Activite activite in ObtenirActivites())
            {
                csv += activite.NumActivite + ";" +
                       ChampCsv(activite.Nom) + ";" +
                       activite.IdType + ";" +
                       ChampCsv(activite.Image) + ";" +
                       activite.CoutOrganisation + ";" +
                       activite.PrixVente + "\n";
            }

            return csv;
        }

        private string ChampCsv(string valeur)
        {
            if (valeur.StartsWith("=") || valeur.StartsWith("+") ||
                valeur.StartsWith("-") || valeur.StartsWith("@") ||
                valeur.StartsWith("\t") || valeur.StartsWith("\r") ||
                valeur.StartsWith("\n"))
            {
                valeur = "'" + valeur;
            }

            return "\"" + valeur.Replace("\"", "\"\"") + "\"";
        }
    }
}