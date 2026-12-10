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

        private SingletonSeance()
        {
        }

        private MySqlConnection Connexion()
        {
            string connectionString = SingletonActivite.Instance.ChaineConnexion;
            if (connectionString == "")
                throw new Exception("La connexion a la BD n'est pas configuree.");

            return new MySqlConnection(connectionString);
        }

        private void VerifierAdmin()
        {
            if (!SingletonActivite.Instance.EstAdmin)
                throw new Exception("Vous devez etre administrateur.");
        }

        public List<Activite> ObtenirActivites()
        {
            return SingletonActivite.Instance.ObtenirActivites();
        }

        public List<Seance> ObtenirSeances(int? numActivite = null)
        {
            List<Seance> liste = new List<Seance>();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "SELECT s.idSeance, s.activite, a.nomActivite, s.date, s.heure, s.nbPlaces, (SELECT COUNT(*) FROM participations p WHERE p.idSeance = s.idSeance) FROM seances s INNER JOIN activites a ON s.activite = a.num_activite";

            if (numActivite != null)
            {
                commande.CommandText += " WHERE s.activite = @activite";
                commande.Parameters.AddWithValue("@activite", numActivite.Value);
            }

            commande.CommandText += " ORDER BY s.date, s.heure";
            connexion.Open();
            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                Seance seance = new Seance();
                seance.IdSeance = lecteur.GetInt32(0);
                seance.NumActivite = lecteur.GetInt32(1);
                seance.NomActivite = lecteur.GetString(2);
                seance.Date = lecteur.GetDateTime(3);
                seance.Heure = lecteur.GetTimeSpan(4);
                seance.NbPlaces = Convert.ToInt32(lecteur.GetValue(5));
                seance.NbInscrits = Convert.ToInt32(lecteur.GetValue(6));
                liste.Add(seance);
            }
            return liste;
        }

        public void AjouterSeance(Seance seance)
        {
            VerifierAdmin();
            if (seance.NbPlaces <= 0)
                throw new Exception("Le nombre de places doit etre positif.");

            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "INSERT INTO seances(activite, date, heure, nbPlaces) VALUES(@activite, @date, @heure, @places)";
            commande.Parameters.AddWithValue("@activite", seance.NumActivite);
            commande.Parameters.AddWithValue("@date", seance.Date.Date);
            commande.Parameters.AddWithValue("@heure", seance.Heure);
            commande.Parameters.AddWithValue("@places", seance.NbPlaces);

            connexion.Open();
            commande.ExecuteNonQuery();
        }

        public void ModifierSeance(Seance seance)
        {
            VerifierAdmin();
            if (seance.NbPlaces <= 0)
                throw new Exception("Le nombre de places doit etre positif.");

            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "UPDATE seances SET activite = @activite, date = @date, heure = @heure, nbPlaces = @places WHERE idSeance = @id AND @places >= (SELECT COUNT(*) FROM participations WHERE idSeance = @id) AND (activite = @activite OR NOT EXISTS (SELECT 1 FROM participations WHERE idSeance = @id))";
            commande.Parameters.AddWithValue("@id", seance.IdSeance);
            commande.Parameters.AddWithValue("@activite", seance.NumActivite);
            commande.Parameters.AddWithValue("@date", seance.Date.Date);
            commande.Parameters.AddWithValue("@heure", seance.Heure);
            commande.Parameters.AddWithValue("@places", seance.NbPlaces);

            connexion.Open();
            if (commande.ExecuteNonQuery() == 0)
                throw new Exception("Modification impossible. Verifiez les places et les inscriptions.");
        }

        public void SupprimerSeance(int id)
        {
            VerifierAdmin();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "DELETE FROM seances WHERE idSeance = @id";
            commande.Parameters.AddWithValue("@id", id);

            connexion.Open();
            if (commande.ExecuteNonQuery() == 0)
                throw new Exception("Cette seance n'existe plus.");
        }

        public List<ParticipantSeance> ObtenirParticipants(int id)
        {
            VerifierAdmin();
            List<ParticipantSeance> liste = new List<ParticipantSeance>();
            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = connexion;
            commande.CommandText = "SELECT a.num_adherant, a.nom, a.prenom, p.note FROM participations p INNER JOIN adherants a ON p.num_adherant = a.num_adherant WHERE p.idSeance = @id ORDER BY a.nom, a.prenom";
            commande.Parameters.AddWithValue("@id", id);

            connexion.Open();
            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                ParticipantSeance participant = new ParticipantSeance();
                participant.NumAdherent = lecteur.GetString(0);
                participant.Nom = lecteur.GetString(1);
                participant.Prenom = lecteur.GetString(2);
                if (!lecteur.IsDBNull(3))
                    participant.Note = Convert.ToInt32(lecteur.GetValue(3));
                liste.Add(participant);
            }

            return liste;
        }

        private string VerifierAdherent()
        {
            SingletonLogin log = SingletonLogin.getInstance();

            if (!log.estConnecte || log.roleUsager != "adherant")
                throw new Exception("Vous devez être connecté comme adhérent.");

            return log.nomUsager;
        }

        public int? ObtenirSeanceInscrite(int numActivite)
        {
            string numero = VerifierAdherent();

            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.CommandText = "SELECT p.idSeance FROM participations p INNER JOIN seances s ON p.idSeance = s.idSeance WHERE p.num_adherant = @numero AND s.activite = @activite";

            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@activite", numActivite);

            connexion.Open();

            object? resultat = commande.ExecuteScalar();

            if (resultat == null)
                return null;

            return Convert.ToInt32(resultat);
        }

        public void InscrireSeance(int idSeance)
        {
            string numero = VerifierAdherent();

            using MySqlConnection connexion = Connexion();
            connexion.Open();

            using MySqlTransaction transaction = connexion.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.Transaction = transaction;

            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@id", idSeance);

            commande.CommandText = "SELECT num_adherant FROM adherants WHERE num_adherant = @numero FOR UPDATE";

            if (commande.ExecuteScalar() == null)
                throw new Exception("Cet adhérent n'existe plus.");

            commande.CommandText = "SELECT activite FROM seances WHERE idSeance = @id FOR UPDATE";

            object? resultat = commande.ExecuteScalar();

            if (resultat == null)
                throw new Exception("Cette séance n'existe plus.");

            commande.Parameters.AddWithValue("@activite", Convert.ToInt32(resultat));

            commande.CommandText = "SELECT COUNT(*) FROM participations p INNER JOIN seances s ON p.idSeance = s.idSeance WHERE p.num_adherant = @numero AND s.activite = @activite";

            if (Convert.ToInt32(commande.ExecuteScalar()) > 0)
                throw new Exception("Vous êtes déjà inscrit à cette activité.");

            commande.CommandText = "SELECT COUNT(*) FROM seances s WHERE s.idSeance = @id AND s.nbPlaces > (SELECT COUNT(*) FROM participations p WHERE p.idSeance = s.idSeance)";

            if (Convert.ToInt32(commande.ExecuteScalar()) == 0)
                throw new Exception("Cette séance est complète.");

            commande.CommandText = "INSERT INTO participations(num_adherant, idSeance, note) VALUES(@numero, @id, NULL)";

            commande.ExecuteNonQuery();

            transaction.Commit();
        }

        public int? ObtenirNote(int idSeance)
        {
            string numero = VerifierAdherent();

            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.CommandText = "SELECT note FROM participations WHERE num_adherant = @numero AND idSeance = @id";

            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@id", idSeance);

            connexion.Open();

            object? resultat = commande.ExecuteScalar();

            if (resultat == null || resultat == DBNull.Value)
                return null;

            return Convert.ToInt32(resultat);
        }

        public void NoterSeance(int idSeance, int note)
        {
            string numero = VerifierAdherent();

            if (note < 0 || note > 5)
                throw new Exception("La note doit être entre 0 et 5.");

            using MySqlConnection connexion = Connexion();
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.CommandText = "UPDATE participations SET note = @note WHERE num_adherant = @numero AND idSeance = @id";

            commande.Parameters.AddWithValue("@numero", numero);
            commande.Parameters.AddWithValue("@id", idSeance);
            commande.Parameters.AddWithValue("@note", note);

            connexion.Open();

            if (commande.ExecuteNonQuery() == 0 && ObtenirNote(idSeance) != note)
                throw new Exception("Vous devez être inscrit à cette séance.");
        }
    }
}
