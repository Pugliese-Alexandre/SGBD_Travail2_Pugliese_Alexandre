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

-- Creation de la table mecanicien
CREATE TABLE mecanicien (
    matricule VARCHAR(20) PRIMARY KEY,
    specialite VARCHAR(50) NOT NULL,
    date_embauche DATE NOT NULL,
    identifiantPersonne INTEGER NOT NULL UNIQUE,
    CONSTRAINT fk_mecanicien_personne
        FOREIGN KEY (identifiantPersonne)
        REFERENCES personne(identifiant),
    CONSTRAINT ck_mecanicien_specialite
        CHECK (specialite IN ('MecanicienGeneral',
                              'carrosserie',
                              'diagnosticelectronique')),
    CONSTRAINT ck_mecanicien_date_embauche
        CHECK (date_embauche <= CURRENT_DATE)
);

-- Creation de la table vehicule
CREATE TABLE vehicule (
                          immatriculation VARCHAR(20) PRIMARY KEY,
                          date_mise_circulation DATE NOT NULL,
                          kilometrage INTEGER NOT NULL,
                          carburant VARCHAR(30) NOT NULL,
                          couleur VARCHAR(30),
                          marque VARCHAR(50) NOT NULL,
                          modele VARCHAR(50) NOT NULL,
                          identifiantClient INTEGER NOT NULL,
                          CONSTRAINT fk_vehicule_personne
                              FOREIGN KEY (identifiantClient)
                                  REFERENCES personne(identifiant),
                          CONSTRAINT ck_vehicule_kilometrage
                              CHECK (kilometrage >= 0),
                          CONSTRAINT ck_vehicule_carburant
                              CHECK (carburant IN ('essence', 'diesel',
                                                   'biocarburant', 'carburant gazeux')),
                          CONSTRAINT ck_vehicule_date
                              CHECK (date_mise_circulation <= CURRENT_DATE)
);

-- Creation de la table facture
CREATE TABLE facture (
                         numero INTEGER PRIMARY KEY,
                         date_facture DATE NOT NULL,
                         statut VARCHAR(20) NOT NULL,
                         montantHTVA NUMERIC(10,2) NOT NULL,
                         montantTVA NUMERIC(10,2) NOT NULL,
                         montantTVAC NUMERIC(10,2) NOT NULL,
                         CONSTRAINT ck_facture_statut
                             CHECK (statut IN ('payée', 'non payée')),
                         CONSTRAINT ck_facture_montantHTVA
                             CHECK (montantHTVA > 0),
                         CONSTRAINT ck_facture_montantTVA
                             CHECK (montantTVA > 0),
                         CONSTRAINT ck_facture_montantTVAC
                             CHECK (montantTVAC = montantHTVA + montantTVA)
);

-- Creation de la table reparation
CREATE TABLE reparation (
                            numero INTEGER PRIMARY KEY,
                            date_ouverture DATE NOT NULL,
                            date_cloture DATE,
                            etat VARCHAR(20) NOT NULL,
                            numero_facture INTEGER UNIQUE,
                            CONSTRAINT fk_reparation_facture
                                FOREIGN KEY (numero_facture)
                                    REFERENCES facture(numero),
                            CONSTRAINT ck_reparation_dates
                                CHECK (date_cloture IS NULL OR date_cloture >= date_ouverture),
                            CONSTRAINT ck_reparation_etat
                                CHECK (etat IN ('ouvert', 'en cours', 'terminé', 'facturé')),
                            CONSTRAINT ck_reparation_facture
                                CHECK (etat <> 'facturé' OR numero_facture IS NOT NULL)
);

-- Creation de la table rendezVous
CREATE TABLE rendezVous (
                            immatriculation VARCHAR(20),
                            date_rendez_vous DATE,
                            heure TIME,
                            motif VARCHAR(255) NOT NULL,
                            statut VARCHAR(20) NOT NULL,
                            numeroReparation INTEGER UNIQUE,
                            CONSTRAINT pk_rendezVous
                                PRIMARY KEY (immatriculation, date_rendez_vous, heure),
                            CONSTRAINT fk_rendezVous_vehicule
                                FOREIGN KEY (immatriculation)
                                    REFERENCES vehicule(immatriculation),
                            CONSTRAINT fk_rendezVous_reparation
                                FOREIGN KEY (numeroReparation)
                                    REFERENCES reparation(numero),
                            CONSTRAINT ck_rendezVous_statut
                                CHECK (statut IN ('prévu', 'confirmé', 'annulé', 'réalisé')),
                            CONSTRAINT ck_rendezVous_date
                                CHECK (date_rendez_vous >= CURRENT_DATE)
);

-- Creation de la table intervention
CREATE TABLE intervention (
                              identifiant INTEGER PRIMARY KEY,
                              description VARCHAR(255) NOT NULL,
                              temps_prevu NUMERIC(6,2) NOT NULL,
                              temps_reel NUMERIC(6,2),
                              cout_horaire NUMERIC(10,2) NOT NULL,
                              numero_reparation INTEGER NOT NULL,
                              matriculeMecanicien VARCHAR(20) NOT NULL,
                              CONSTRAINT fk_intervention_reparation
                                  FOREIGN KEY (numero_reparation)
                                      REFERENCES reparation(numero),
                              CONSTRAINT fk_intervention_mecanicien
                                  FOREIGN KEY (matriculeMecanicien)
                                      REFERENCES mecanicien(matricule),
                              CONSTRAINT ck_intervention_temps_prevu
                                  CHECK (temps_prevu > 0),
                              CONSTRAINT ck_intervention_temps_reel
                                  CHECK (temps_reel > 0),
                              CONSTRAINT ck_intervention_cout_horaire
                                  CHECK (cout_horaire > 0)
);

-- Creation de la table pieceDetachee
CREATE TABLE pieceDetachee (
                               reference VARCHAR(20) PRIMARY KEY,
                               designation VARCHAR(150) NOT NULL,
                               prix_achat NUMERIC(10,2) NOT NULL,
                               prix_vente NUMERIC(10,2) NOT NULL,
                               quantite_stock INTEGER NOT NULL,
                               seuil_min INTEGER NOT NULL,
                               CONSTRAINT ck_pieceDetachee_prix_achat
                                   CHECK (prix_achat > 0),
                               CONSTRAINT ck_pieceDetachee_prix_vente
                                   CHECK (prix_vente > 0),
                               CONSTRAINT ck_pieceDetachee_quantite_stock
                                   CHECK (quantite_stock >= 0),
                               CONSTRAINT ck_pieceDetachee_seuil_min
                                   CHECK (seuil_min > 0)
);

-- Creation de la table necessite
CREATE TABLE necessite (
                           identifiantIntervention INTEGER,
                           referencePiece VARCHAR(20),
                           quantite INTEGER NOT NULL,
                           CONSTRAINT pk_necessite
                               PRIMARY KEY (identifiantIntervention, referencePiece),
                           CONSTRAINT fk_necessite_intervention
                               FOREIGN KEY (identifiantIntervention)
                                   REFERENCES intervention(identifiant),
                           CONSTRAINT fk_necessite_piece
                               FOREIGN KEY (referencePiece)
                                   REFERENCES pieceDetachee(reference),
                           CONSTRAINT ck_necessite_quantite
                               CHECK (quantite > 0)
);

-- Creation de la table mouvement_stock
CREATE TABLE mouvement_stock (
                                 id_mouvement INTEGER PRIMARY KEY,
                                 date_mouvement DATE NOT NULL,
                                 type_mouvement VARCHAR(20) NOT NULL,
                                 quantite INTEGER NOT NULL,
                                 referencePiece VARCHAR(20) NOT NULL,
                                 CONSTRAINT fk_mouvement_stock_piece
                                     FOREIGN KEY (referencePiece)
                                         REFERENCES pieceDetachee(reference),
                                 CONSTRAINT ck_mouvement_stock_type
                                     CHECK (type_mouvement IN ('entree', 'sortie')),
                                 CONSTRAINT ck_mouvement_stock_quantite
                                     CHECK (quantite > 0)
);