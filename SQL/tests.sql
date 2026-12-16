-- Tests de la table personne

-- Test 1 : insertion valide
INSERT INTO personne (identifiant, nom, prenom)
VALUES (100001, 'Dupont', 'Marc');

-- Verification de l'insertion
SELECT * FROM personne;

-- Test 2 : identifiant incorrect (erreur attendue)
INSERT INTO personne (identifiant, nom, prenom)
VALUES (12345, 'Martin', 'Paul');

-- Test 3 : nom manquant (erreur attendue)
INSERT INTO personne (identifiant, nom, prenom)
VALUES (100002, NULL, 'Julie');

-- Test 4 : identifiant en double (erreur attendue)
INSERT INTO personne (identifiant, nom, prenom)
VALUES (100001, 'Martin', 'Paul');s

-- Tests de la table mecanicien

-- Test 5 : insertion valide
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('M001', 'MecanicienGeneral', '2024-01-15', 100001);

-- Verification de l'insertion
SELECT * FROM mecanicien;

-- Test 6 : personne inexistante
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('M002', 'carrosserie', '2024-01-15', 999999);

-- Test 7 : personne deja mecanicien
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('M003', 'carrosserie', '2024-01-15', 100001);

-- Test 8 : specialite incorrecte
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('M004', 'Informatique', '2024-01-15', 100001);

-- Test 9 : date embauche dans le futur
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('M005', 'carrosserie', CURRENT_DATE + 1, 100001);

-- Tests de la table vehicule

-- Test 10 : insertion valide
INSERT INTO vehicule
VALUES ('1-ABC-123', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 100001);

-- Verification de l'insertion
SELECT * FROM vehicule;

-- Test 11 : kilometrage negatif
INSERT INTO vehicule
VALUES ('1-ABC-124', '2020-05-15', -500, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 100001);

-- Test 12 : carburant incorrect
INSERT INTO vehicule
VALUES ('1-ABC-125', '2020-05-15', 75000, 'inconnu',
        'Noir', 'Volkswagen', 'Golf', 100001);

-- Test 13 : date de circulation dans le futur
INSERT INTO vehicule
VALUES ('1-ABC-126', CURRENT_DATE + 1, 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 100001);

-- Test 14 : proprietaire inexistant
INSERT INTO vehicule
VALUES ('1-ABC-127', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 999999);

-- Test 15 : immatriculation deja existante
INSERT INTO vehicule
VALUES ('1-ABC-123', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 100001);

-- Tests de la table facture

-- Test 16 : insertion valide
INSERT INTO facture
VALUES (1, CURRENT_DATE, 'non payée', 100.00, 21.00, 121.00);

-- Verification de l'insertion
SELECT * FROM facture;

-- Test 17 : statut incorrect
INSERT INTO facture
VALUES (2, CURRENT_DATE, 'inconnu', 100.00, 21.00, 121.00);

-- Test 18 : montant HTVA negatif
INSERT INTO facture
VALUES (3, CURRENT_DATE, 'non payée', -100.00, 21.00, -79.00);

-- Test 19 : montant TVA negatif
INSERT INTO facture
VALUES (4, CURRENT_DATE, 'non payée', 100.00, -21.00, 79.00);

-- Test 20 : montant TVAC incorrect
INSERT INTO facture
VALUES (5, CURRENT_DATE, 'non payée', 100.00, 21.00, 150.00);

-- Test 21 : numero de facture deja existant
INSERT INTO facture
VALUES (1, CURRENT_DATE, 'payée', 100.00, 21.00, 121.00);

-- Tests de la table reparation

-- Test 22 : insertion valide
INSERT INTO reparation
VALUES (1, CURRENT_DATE, NULL, 'ouvert', NULL);

-- Verification de l'insertion
SELECT * FROM reparation;

-- Test 23 : date de cloture incorrecte
INSERT INTO reparation
VALUES (2, CURRENT_DATE, CURRENT_DATE - 1, 'terminé', NULL);

-- Test 24 : etat incorrect
INSERT INTO reparation
VALUES (3, CURRENT_DATE, NULL, 'inconnu', NULL);

-- Test 25 : reparation facturee sans facture
INSERT INTO reparation
VALUES (4, CURRENT_DATE, CURRENT_DATE, 'facturé', NULL);

-- Test 26 : facture inexistante
INSERT INTO reparation
VALUES (5, CURRENT_DATE, CURRENT_DATE, 'facturé', 999999);

-- Test 27 : reparation facturee valide
INSERT INTO reparation
VALUES (6, CURRENT_DATE, CURRENT_DATE, 'facturé', 1);

-- Test 28 : facture deja associee
INSERT INTO reparation
VALUES (7, CURRENT_DATE, CURRENT_DATE, 'facturé', 1);

-- Test 29 : numero de reparation deja existant
INSERT INTO reparation
VALUES (1, CURRENT_DATE, NULL, 'ouvert', NULL);

-- Tests de la table rendezVous

-- Test 30 : insertion valide
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE + 5, '09:00',
        'Entretien annuel', 'prévu', NULL);

-- Verification de l'insertion
SELECT * FROM rendezVous;

-- Test 31 : statut incorrect
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE + 5, '10:00',
        'Entretien annuel', 'inconnu', NULL);

-- Test 32 : date dans le passe
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE - 1, '09:00',
        'Entretien annuel', 'prévu', NULL);

-- Test 33 : vehicule inexistant
INSERT INTO rendezVous
VALUES ('9-XXX-999', CURRENT_DATE + 5, '09:00',
        'Entretien annuel', 'prévu', NULL);

-- Test 34 : motif manquant
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE + 5, '11:00',
        NULL, 'prévu', NULL);

-- Test 35 : rendez-vous deja existant
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE + 5, '09:00',
        'Vidange', 'prévu', NULL);

-- Test 36 : reparation inexistante
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE, '14:00',
        'Diagnostic', 'confirmé', 999999);

-- Test 37 : rendez-vous avec reparation valide
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE, '15:00',
        'Diagnostic', 'confirmé', 1);

-- Test 38 : reparation deja associee
INSERT INTO rendezVous
VALUES ('1-ABC-123', CURRENT_DATE, '16:00',
        'Diagnostic', 'confirmé', 1);

-- Tests de la table intervention

-- Test 39 : insertion valide
INSERT INTO intervention
VALUES (1, 'Vidange moteur', 1.50, 1.25, 65.00, 1, 'M001');

-- Verification de l'insertion
SELECT * FROM intervention;

-- Test 40 : temps prevu incorrect
INSERT INTO intervention
VALUES (2, 'Vidange moteur', -1.50, 1.25, 65.00, 1, 'M001');

-- Test 41 : temps reel incorrect
INSERT INTO intervention
VALUES (3, 'Vidange moteur', 1.50, -1.25, 65.00, 1, 'M001');

-- Test 42 : cout horaire incorrect
INSERT INTO intervention
VALUES (4, 'Vidange moteur', 1.50, 1.25, -65.00, 1, 'M001');

-- Test 43 : reparation inexistante
INSERT INTO intervention
VALUES (5, 'Vidange moteur', 1.50, 1.25, 65.00, 999999, 'M001');

-- Test 44 : mecanicien inexistant
INSERT INTO intervention
VALUES (6, 'Vidange moteur', 1.50, 1.25, 65.00, 1, 'M999');

-- Test 45 : identifiant deja existant
INSERT INTO intervention
VALUES (1, 'Changement des pneus', 2.00, 1.50, 65.00, 1, 'M001');

-- Test 46 : intervention non terminee
INSERT INTO intervention
VALUES (7, 'Changement des freins', 2.00, NULL, 65.00, 1, 'M001');

-- Tests de la table pieceDetachee

-- Test 47 : insertion valide
INSERT INTO pieceDetachee
VALUES ('P001', 'Filtre a huile', 10.00, 18.00, 50, 5);

-- Verification de l'insertion
SELECT * FROM pieceDetachee;

-- Test 48 : prix achat incorrect
INSERT INTO pieceDetachee
VALUES ('P002', 'Filtre a air', -10.00, 20.00, 30, 5);

-- Test 49 : prix vente incorrect
INSERT INTO pieceDetachee
VALUES ('P003', 'Filtre a air', 10.00, -20.00, 30, 5);

-- Test 50 : quantite stock negative
INSERT INTO pieceDetachee
VALUES ('P004', 'Plaquettes de frein', 25.00, 45.00, -10, 5);

-- Test 51 : seuil minimum incorrect
INSERT INTO pieceDetachee
VALUES ('P005', 'Plaquettes de frein', 25.00, 45.00, 30, 0);

-- Test 52 : designation manquante
INSERT INTO pieceDetachee
VALUES ('P006', NULL, 10.00, 20.00, 30, 5);

-- Test 53 : reference deja existante
INSERT INTO pieceDetachee
VALUES ('P001', 'Filtre a air', 10.00, 20.00, 30, 5);

-- Test 54 : rupture de stock valide
INSERT INTO pieceDetachee
VALUES ('P007', 'Batterie', 60.00, 95.00, 0, 3);

-- Tests de la table necessite

-- Test 55 : insertion valide
INSERT INTO necessite
VALUES (1, 'P001', 2);

-- Verification de l'insertion
SELECT * FROM necessite;

-- Test 56 : quantite negative
INSERT INTO necessite
VALUES (7, 'P001', -2);

-- Test 57 : quantite egale a zero
INSERT INTO necessite
VALUES (7, 'P001', 0);

-- Test 58 : intervention inexistante
INSERT INTO necessite
VALUES (999999, 'P001', 2);

-- Test 59 : piece inexistante
INSERT INTO necessite
VALUES (1, 'P999', 2);

-- Test 60 : association deja existante
INSERT INTO necessite
VALUES (1, 'P001', 3);

-- Test 61 : meme piece pour une autre intervention
INSERT INTO necessite
VALUES (7, 'P001', 1);

-- Test 62 : quantite manquante
INSERT INTO necessite
VALUES (1, 'P007', NULL);

-- Tests de la table mouvement_stock

-- Test 63 : entree de stock valide
INSERT INTO mouvement_stock
VALUES (1, CURRENT_DATE, 'entree', 20, 'P001');

-- Test 64 : sortie de stock valide
INSERT INTO mouvement_stock
VALUES (2, CURRENT_DATE, 'sortie', 5, 'P001');

-- Verification des insertions
SELECT * FROM mouvement_stock;

-- Test 65 : type de mouvement incorrect
INSERT INTO mouvement_stock
VALUES (3, CURRENT_DATE, 'inconnu', 10, 'P001');

-- Test 66 : quantite negative
INSERT INTO mouvement_stock
VALUES (4, CURRENT_DATE, 'entree', -10, 'P001');

-- Test 67 : quantite egale a zero
INSERT INTO mouvement_stock
VALUES (5, CURRENT_DATE, 'sortie', 0, 'P001');

-- Test 68 : piece inexistante
INSERT INTO mouvement_stock
VALUES (6, CURRENT_DATE, 'entree', 10, 'P999');

-- Test 69 : date manquante
INSERT INTO mouvement_stock
VALUES (7, NULL, 'entree', 10, 'P001');

-- Test 70 : identifiant deja existant
INSERT INTO mouvement_stock
VALUES (1, CURRENT_DATE, 'entree', 10, 'P001');

