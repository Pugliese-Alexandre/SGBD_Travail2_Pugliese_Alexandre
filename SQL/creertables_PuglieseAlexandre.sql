-- Creation de la table personne
CREATE TABLE personne (
    identifiant INTEGER PRIMARY KEY,
    nom VARCHAR(50) NOT NULL,
    prenom VARCHAR(50) NOT NULL,
    gsm VARCHAR(20),
    rue VARCHAR(150),
    codePostal VARCHAR(10),
    localite VARCHAR(100),
    CONSTRAINT ck_personne_identifiant
        CHECK (identifiant BETWEEN 100000 AND 999999)
);