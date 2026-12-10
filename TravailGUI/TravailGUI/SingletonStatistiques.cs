using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace TravailGUI
{
    public class SingletonStatistiques
    {
        private static SingletonStatistiques? instance;

        public static SingletonStatistiques Instance
        {
            get
            {
                if (instance == null)
                    instance = new SingletonStatistiques();

                return instance;
            }
        }

        private SingletonStatistiques()
        {
        }

        private List<string> ObtenirResultats(string requete)
        {
            if (!SingletonActivite.Instance.EstAdmin)
                throw new Exception("Accès non autorisé.");

            List<string> liste = new List<string>();

            using MySqlConnection connexion = new MySqlConnection(SingletonActivite.Instance.ChaineConnexion);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = connexion;
            commande.CommandText = requete;

            connexion.Open();

            using MySqlDataReader lecteur = commande.ExecuteReader();

            while (lecteur.Read())
            {
                liste.Add(lecteur.GetString(0));
            }

            if (liste.Count == 0)
                liste.Add("Aucune donnée disponible.");

            return liste;
        }

        public List<string> ObtenirMaximumSeances()
        {
            return ObtenirResultats(
                "SELECT CONCAT(a.nomActivite, ' : ', COUNT(s.idSeance), ' séance(s)') " +
                "FROM activites a LEFT JOIN seances s ON a.num_activite = s.activite " +
                "GROUP BY a.num_activite, a.nomActivite " +
                "HAVING COUNT(s.idSeance) = (SELECT COALESCE(MAX(t.nombre), 0) FROM " +
                "(SELECT COUNT(*) AS nombre FROM seances GROUP BY activite) t)");
        }

        public List<string> ObtenirPrixMoyens()
        {
            return ObtenirResultats(
                "SELECT CONCAT(ad.prenom, ' ', ad.nom, ' (', ad.num_adherant, ') : ', " +
                "COALESCE(CONCAT(ROUND(AVG(a.prixVente), 2), ' $'), 'Aucune participation')) " +
                "FROM adherants ad " +
                "LEFT JOIN participations p ON ad.num_adherant = p.num_adherant " +
                "LEFT JOIN seances s ON p.idSeance = s.idSeance " +
                "LEFT JOIN activites a ON s.activite = a.num_activite " +
                "GROUP BY ad.num_adherant, ad.prenom, ad.nom ORDER BY ad.nom, ad.prenom");
        }

        public List<string> ObtenirNotesActivites()
        {
            return ObtenirResultats(
                "SELECT CONCAT(a.nomActivite, ' : ', " +
                "COALESCE(CONCAT(ROUND(AVG(p.note), 2), ' / 5'), 'Aucune évaluation'), " +
                "' - ', COUNT(p.note), ' évaluation(s)', " +
                "' | 0/5 : ', COUNT(CASE WHEN p.note = 0 THEN 1 END), " +
                "' | 1/5 : ', COUNT(CASE WHEN p.note = 1 THEN 1 END), " +
                "' | 2/5 : ', COUNT(CASE WHEN p.note = 2 THEN 1 END), " +
                "' | 3/5 : ', COUNT(CASE WHEN p.note = 3 THEN 1 END), " +
                "' | 4/5 : ', COUNT(CASE WHEN p.note = 4 THEN 1 END), " +
                "' | 5/5 : ', COUNT(CASE WHEN p.note = 5 THEN 1 END)) " +
                "FROM activites a LEFT JOIN seances s ON a.num_activite = s.activite " +
                "LEFT JOIN participations p ON s.idSeance = p.idSeance " +
                "GROUP BY a.num_activite, a.nomActivite ORDER BY a.nomActivite");
        }

        public List<string> ObtenirMoyenneGenerale()
        {
            return ObtenirResultats(
                "SELECT COALESCE(CONCAT(ROUND(AVG(note), 2), ' / 5'), 'Aucune évaluation') " +
                "FROM participations");
        }

        public List<string> ObtenirParticipantsActivites()
        {
            return ObtenirResultats(
                "SELECT CONCAT(a.nomActivite, ' : ', COUNT(DISTINCT p.num_adherant), ' participant(s)') " +
                "FROM activites a LEFT JOIN seances s ON a.num_activite = s.activite " +
                "LEFT JOIN participations p ON s.idSeance = p.idSeance " +
                "GROUP BY a.num_activite, a.nomActivite ORDER BY a.nomActivite");
        }

        public List<string> ObtenirParticipantsMois()
        {
            return ObtenirResultats(
                "SELECT CONCAT(t.mois, ' : ', ROUND(AVG(t.nombre), 2), ' participant(s) par séance') " +
                "FROM (SELECT DATE_FORMAT(s.date, '%Y-%m') AS mois, COUNT(p.num_adherant) AS nombre " +
                "FROM seances s LEFT JOIN participations p ON s.idSeance = p.idSeance " +
                "GROUP BY s.idSeance, s.date) t " +
                "GROUP BY t.mois ORDER BY t.mois");
        }
    }
}