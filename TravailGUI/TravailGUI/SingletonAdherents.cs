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

        private void VerifierAdmin()
        {
            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "admin")
                throw new UnauthorizedAccessException("Accès non autorisé.");
        }

        //Proprièté pr prendre la liste des adh converti en ToList D'ADH pour mon CSV
        public List<Adherents> ListeCSV => listeAdherents.ToList<Adherents>();

        //Méthode pr retourner la liste des Adhs
        //Propriété qui retourne la liste des Adhs
        public ObservableCollection<Adherents> ListeAdherents => listeAdherents;
        public List<Adherents> ListeAdherentsCSV => listeAdherents.ToList<Adherents>();
        public async Task chargerAdherents() //charge la liste avec tous des des Adhs
        {
            VerifierAdmin();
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

            VerifierAdmin();
            listeAdherents.Clear(); //permet de vider la liste avant de la recharger

            foreach (Adherents adherent in tempListe)
            {
                listeAdherents.Add(adherent);
            }
        }

        //Méthode pr supprime un adherent en fonction de son numero d'adherent
        public async Task supprimerAdherents(string num_adherant)
        {
            VerifierAdmin();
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

        // Méthode pour ajouter un adhérent dans la BD
        public async Task ajouterAdherent(string nom, string prenom, string adresse, DateTime date_naissance)
        {
            VerifierAdmin();
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            // Requête SQL : le numéro et l'âge sont générés automatiquement par les triggers
            commande.CommandText = @"INSERT INTO adherants (nom, prenom, adresse, date_naissance)
                                    VALUES (@nom, @prenom, @adresse, @date_naissance)";

            // Ajout des paramètres
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.Add("@date_naissance", MySqlDbType.Date).Value = date_naissance.Date;

            // Ouverture de la connexion
            await con.OpenAsync();

            // Exécution de la requête
            int i = await commande.ExecuteNonQueryAsync();

            // Si l'adhérent a bien été ajouté, on recharge la liste
            if (i > 0)
            {
                await chargerAdherents();
            }
        }


        //Méthode pour modifier un adhérent
        public async Task modifierAdherent(string num_adherant, string nom, string prenom, string adresse, DateTime date_naissance)
        {
            VerifierAdmin();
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


        // Méthode pour récupérer les informations d'un adhérent
        public async Task<Adherents> obtenirAdherent(string num_adherant)
        {
            VerifierAdmin();
            Adherents adherent = null;

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"SELECT *
                             FROM adherants
                             WHERE num_adherant = @num_adherant";

            commande.Parameters.AddWithValue("@num_adherant", num_adherant);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                adherent = new Adherents
                {
                    Num_adherant = r.GetString("num_adherant"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    Date_naissance = r.GetDateTime("date_naissance"),
                    Age = r.GetInt32("age")
                };
            }

            return adherent;
        }


        // Méthode pour récupérer les activités et les participations d'un adhérent
        public async Task<List<ActiviteParticipation>> obtenirParticipations(string num_adherant)
        {
            VerifierAdmin();
            List<ActiviteParticipation> listeParticipations = new List<ActiviteParticipation>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"SELECT
                                a.nomActivite AS NomActivite,
                                t.nomType AS NomType,
                                s.date AS DateSeance,
                                s.heure AS HeureSeance,
                                p.note AS Note
                            FROM participations p
                            INNER JOIN seances s
                                ON p.idSeance = s.idSeance
                            INNER JOIN activites a
                                ON s.activite = a.num_activite
                            INNER JOIN typeactivite t
                                ON a.idType = t.idType
                            WHERE p.num_adherant = @num_adherant";

            commande.Parameters.AddWithValue("@num_adherant", num_adherant);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                ActiviteParticipation participation = new ActiviteParticipation
                {
                    NomActivite = r.GetString("NomActivite"),
                    NomType = r.GetString("NomType"),
                    DateSeance = r.GetDateTime("DateSeance"),
                    HeureSeance = (TimeSpan)r.GetValue(r.GetOrdinal("HeureSeance")),

                    // La note peut être NULL dans la base de données
                    Note = r.IsDBNull(r.GetOrdinal("Note"))
                        ? (int?)null
                        : r.GetInt32("Note")
                };

                listeParticipations.Add(participation);
            }

            return listeParticipations;
        }

        public void ViderListe()
        {
            listeAdherents.Clear();
        }

        public async Task<string> ExporterAdherents()
        {
            VerifierAdmin();

            await chargerAdherents();

            VerifierAdmin();

            string csv = "num_adherant;nom;prenom;adresse;date_naissance;age\n";

            foreach (Adherents adherent in listeAdherents)
            {
                csv += ChampCsv(adherent.Num_adherant) + ";" +
                       ChampCsv(adherent.Nom) + ";" +
                       ChampCsv(adherent.Prenom) + ";" +
                       ChampCsv(adherent.Adresse) + ";" +
                       adherent.Date_naissance.ToString("yyyy-MM-dd") + ";" +
                       adherent.Age + "\n";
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
