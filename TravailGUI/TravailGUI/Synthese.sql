-- Auteurs: Frank et Bastien
-- Sujet: Project synthese

-- =============================================================
-- Administrateurs
-- =============================================================

-- Creation de la table des admins
CREATE TABLE IF NOT EXISTS administrateurs(
    nom_utilisateur VARCHAR(32) NOT NULL,
    mot_de_passe VARCHAR(60) NOT NULL,

    CONSTRAINT pk_administrateurs PRIMARY KEY(nom_utilisateur)
);

-- NOTE: La longueur du mot de passe est de 60, parce que c'est la longueur typique d'un hash bcrypt.
--       Je recommande fortemment de hash les mots de passe pour la securite.
--       Tu peux ajouter BCrypt.Net-Next dans ton projet WinUI pour pouvoir faire ca :3

-- =============================================================
-- Adherants
-- =============================================================

-- Genere 3 chiffre au hasard pour les numero d'adherant
DELIMITER //
CREATE PROCEDURE IF NOT EXISTS rand_num(OUT numero VARCHAR(3))
BEGIN
    SELECT LPAD(FLOOR(RAND() * 1000), 3, '0') INTO numero;
END //
DELIMITER ;

-- Genere l'identifiant pour les adherants. Ex: AA-2001-156
DELIMITER //
CREATE PROCEDURE IF NOT EXISTS genere_numero_adherant(IN nom VARCHAR(255), IN prenom VARCHAR(255), IN date_naissance DATE, OUT identifiant VARCHAR(12))
BEGIN
    DECLARE nums VARCHAR(3);
    CALL rand_num(nums);
    SELECT CONCAT(
                UPPER(SUBSTRING(prenom, 1, 1)),
                UPPER(SUBSTRING(nom, 1, 1)),
                '-',
                YEAR(date_naissance),
                '-',
                nums
           ) INTO identifiant;
END //
DELIMITER ;

-- Creation de la table des adherants
CREATE TABLE IF NOT EXISTS adherants(
    num_adherant    VARCHAR(11)     NOT NULL,
    nom             VARCHAR(255)    NOT NULL,
    prenom          VARCHAR(255)    NOT NULL,
    adresse         VARCHAR(255)    NOT NULL,
    date_naissance  DATE            NOT NULL,
    age             INT UNSIGNED    NOT NULL,

    CONSTRAINT pk_adherant PRIMARY KEY(num_adherant),
    CONSTRAINT ck_age_18 CHECK(YEAR(CURDATE()) - YEAR(date_naissance) >= 18), -- Check si l'age est plus grande que 18
    CONSTRAINT ck_id_format CHECK(num_adherant REGEXP '^[A-Z]{2}-[0-9]{4}-[0-9]{3}$') -- Check si le format de l'identifiant est correcte
);

-- Automatiquement met un identifiant et l'age lorsque on cree un adherant
DELIMITER //
CREATE TRIGGER before_adherants_insert BEFORE INSERT
ON adherants FOR EACH ROW
BEGIN
    -- Numero d'adherant
    DECLARE identifiant VARCHAR(11);
    CALL genere_numero_adherant(NEW.nom, NEW.prenom, NEW.date_naissance, identifiant);
    SET NEW.num_adherant = identifiant;

    -- Age
    SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());
END //
DELIMITER ;

-- Automatiquement update les valeurs dependantes si leurs les valeurs independantes changent
DELIMITER //
CREATE TRIGGER before_adherants_update BEFORE UPDATE
ON adherants FOR EACH ROW
BEGIN
    -- Update l'identifiant seulement si les valeurs ont change
    IF NOT (OLD.nom <=> NEW.nom AND OLD.prenom <=> NEW.prenom AND OLD.date_naissance <=> NEW.date_naissance) THEN
        BEGIN
            DECLARE identifiant VARCHAR(11);
            CALL genere_numero_adherant(NEW.nom, NEW.prenom, NEW.date_naissance, identifiant);
            SET NEW.num_adherant = identifiant;
        END;
    END IF;

    -- Update age seulement si la valeur a change
    IF NOT (OLD.date_naissance <=> NEW.date_naissance) THEN
        SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());
    END IF;
END //
DELIMITER ;