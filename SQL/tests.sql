-- Tests a executer apres le remplissage et les triggers.
-- Les donnees de test sont annulees a la fin.
BEGIN;

CREATE FUNCTION pg_temp.tester(n INTEGER, instruction TEXT, attendu TEXT DEFAULT NULL)
RETURNS VOID AS $$
DECLARE
    code_erreur TEXT;
BEGIN
    BEGIN
        EXECUTE instruction;
    EXCEPTION WHEN OTHERS THEN
        code_erreur := SQLSTATE;
    END;
    IF code_erreur IS DISTINCT FROM attendu THEN
        RAISE EXCEPTION 'Test % : attendu %, obtenu %', n,
            COALESCE(attendu, 'succes'), COALESCE(code_erreur, 'succes');
    END IF;
    RAISE NOTICE 'Test % : OK', n;
END;
$$ LANGUAGE plpgsql;

CREATE FUNCTION pg_temp.verifier(n INTEGER, condition BOOLEAN)
RETURNS VOID AS $$
BEGIN
    IF condition IS DISTINCT FROM TRUE THEN
        RAISE EXCEPTION 'Test % : resultat incorrect', n;
    END IF;
    RAISE NOTICE 'Test % : OK', n;
END;
$$ LANGUAGE plpgsql;

-- Test 1 : insertion valide
SELECT pg_temp.tester(1, $sql$INSERT INTO personne (identifiant, nom, prenom)
VALUES (980001, 'Dupont', 'Marc');$sql$);

-- Test 2 : identifiant incorrect (erreur attendue)
SELECT pg_temp.tester(2, $sql$INSERT INTO personne (identifiant, nom, prenom)
VALUES (12345, 'Martin', 'Paul');$sql$, '23514');

-- Test 3 : nom manquant (erreur attendue)
SELECT pg_temp.tester(3, $sql$INSERT INTO personne (identifiant, nom, prenom)
VALUES (980002, NULL, 'Julie');$sql$, '23502');

-- Test 4 : identifiant en double (erreur attendue)
SELECT pg_temp.tester(4, $sql$INSERT INTO personne (identifiant, nom, prenom)
VALUES (980001, 'Martin', 'Paul');$sql$, '23505');

-- Test 5 : insertion valide
SELECT pg_temp.tester(5, $sql$INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('TEST-M001', 'MecanicienGeneral', '2024-01-15', 980001);$sql$);

-- Test 6 : personne inexistante
SELECT pg_temp.tester(6, $sql$INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('TEST-M002', 'carrosserie', '2024-01-15', 989999);$sql$, '23503');

-- Test 7 : personne deja mecanicien
SELECT pg_temp.tester(7, $sql$INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('TEST-M003', 'carrosserie', '2024-01-15', 980001);$sql$, '23505');

INSERT INTO personne (identifiant, nom, prenom) VALUES (980003, 'Test', 'Mecanicien');
-- Test 8 : specialite incorrecte
SELECT pg_temp.tester(8, $sql$INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('TEST-M004', 'Informatique', '2024-01-15', 980003);$sql$, '23514');

-- Test 9 : date embauche dans le futur
SELECT pg_temp.tester(9, $sql$INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne)
VALUES ('TEST-M005', 'carrosserie', CURRENT_DATE + 1, 980003);$sql$, '23514');

-- Test 10 : insertion valide
SELECT pg_temp.tester(10, $sql$INSERT INTO vehicule
VALUES ('TEST-123', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 980001);$sql$);

-- Test 11 : kilometrage negatif
SELECT pg_temp.tester(11, $sql$INSERT INTO vehicule
VALUES ('TEST-124', '2020-05-15', -500, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 980001);$sql$, '23514');

-- Test 12 : carburant incorrect
SELECT pg_temp.tester(12, $sql$INSERT INTO vehicule
VALUES ('TEST-125', '2020-05-15', 75000, 'inconnu',
        'Noir', 'Volkswagen', 'Golf', 980001);$sql$, '23514');

-- Test 13 : date de circulation dans le futur
SELECT pg_temp.tester(13, $sql$INSERT INTO vehicule
VALUES ('TEST-126', CURRENT_DATE + 1, 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 980001);$sql$, '23514');

-- Test 14 : proprietaire inexistant
SELECT pg_temp.tester(14, $sql$INSERT INTO vehicule
VALUES ('TEST-127', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 989999);$sql$, '23503');

-- Test 15 : immatriculation deja existante
SELECT pg_temp.tester(15, $sql$INSERT INTO vehicule
VALUES ('TEST-123', '2020-05-15', 75000, 'diesel',
        'Noir', 'Volkswagen', 'Golf', 980001);$sql$, '23505');

-- Test 16 : insertion valide
SELECT pg_temp.tester(16, $sql$INSERT INTO facture
VALUES (980001, CURRENT_DATE, 'non payée', 100.00, 21.00, 121.00);$sql$);

-- Test 17 : statut incorrect
SELECT pg_temp.tester(17, $sql$INSERT INTO facture
VALUES (980002, CURRENT_DATE, 'inconnu', 100.00, 21.00, 121.00);$sql$, '23514');

-- Test 18 : montant HTVA negatif
SELECT pg_temp.tester(18, $sql$INSERT INTO facture
VALUES (980003, CURRENT_DATE, 'non payée', -100.00, 21.00, -79.00);$sql$, '23514');

-- Test 19 : montant TVA negatif
SELECT pg_temp.tester(19, $sql$INSERT INTO facture
VALUES (980004, CURRENT_DATE, 'non payée', 100.00, -21.00, 79.00);$sql$, '23514');

-- Test 20 : montant TVAC incorrect
SELECT pg_temp.tester(20, $sql$INSERT INTO facture
VALUES (980005, CURRENT_DATE, 'non payée', 100.00, 21.00, 150.00);$sql$, '23514');

-- Test 21 : numero de facture deja existant
SELECT pg_temp.tester(21, $sql$INSERT INTO facture
VALUES (980001, CURRENT_DATE, 'payée', 100.00, 21.00, 121.00);$sql$, '23505');

-- Test 22 : insertion valide
SELECT pg_temp.tester(22, $sql$INSERT INTO reparation
VALUES (980001, CURRENT_DATE, NULL, 'ouvert', NULL);$sql$);

-- Test 23 : date de cloture incorrecte
SELECT pg_temp.tester(23, $sql$INSERT INTO reparation
VALUES (980002, CURRENT_DATE, CURRENT_DATE - 1, 'terminé', NULL);$sql$, '23514');

-- Test 24 : etat incorrect
SELECT pg_temp.tester(24, $sql$INSERT INTO reparation
VALUES (980003, CURRENT_DATE, NULL, 'inconnu', NULL);$sql$, '23514');

-- Test 25 : reparation facturee sans facture
SELECT pg_temp.tester(25, $sql$INSERT INTO reparation
VALUES (980004, CURRENT_DATE, CURRENT_DATE, 'facturé', NULL);$sql$, 'P0001');

-- Test 26 : facture inexistante
SELECT pg_temp.tester(26, $sql$INSERT INTO reparation
VALUES (980005, CURRENT_DATE, CURRENT_DATE, 'facturé', 989999);$sql$, '23503');

-- Test 27 : reparation facturee valide
SELECT pg_temp.tester(27, $sql$INSERT INTO reparation
VALUES (980006, CURRENT_DATE, CURRENT_DATE, 'facturé', 980001);$sql$);

-- Test 28 : facture deja associee
SELECT pg_temp.tester(28, $sql$INSERT INTO reparation
VALUES (980007, CURRENT_DATE, CURRENT_DATE, 'facturé', 980001);$sql$, '23505');

-- Test 29 : numero de reparation deja existant
SELECT pg_temp.tester(29, $sql$INSERT INTO reparation
VALUES (980001, CURRENT_DATE, NULL, 'ouvert', NULL);$sql$, '23505');

-- Test 30 : insertion valide
SELECT pg_temp.tester(30, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE + 5, '09:00',
        'Entretien annuel', 'prévu', NULL);$sql$);

-- Test 31 : statut incorrect
SELECT pg_temp.tester(31, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE + 5, '10:00',
        'Entretien annuel', 'inconnu', NULL);$sql$, '23514');

-- Test 32 : date dans le passe
SELECT pg_temp.tester(32, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE - 1, '09:00',
        'Entretien annuel', 'prévu', NULL);$sql$, 'P0001');

-- Test 33 : vehicule inexistant
SELECT pg_temp.tester(33, $sql$INSERT INTO rendezVous
VALUES ('TEST-ABSENT', CURRENT_DATE + 5, '09:00',
        'Entretien annuel', 'prévu', NULL);$sql$, '23503');

-- Test 34 : motif manquant
SELECT pg_temp.tester(34, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE + 5, '11:00',
        NULL, 'prévu', NULL);$sql$, '23502');

-- Test 35 : rendez-vous deja existant
SELECT pg_temp.tester(35, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE + 5, '09:00',
        'Vidange', 'prévu', NULL);$sql$, '23505');

-- Test 36 : reparation inexistante
SELECT pg_temp.tester(36, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE, '14:00',
        'Diagnostic', 'confirmé', 989999);$sql$, '23503');

-- Test 37 : rendez-vous avec reparation valide
SELECT pg_temp.tester(37, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE, '15:00',
        'Diagnostic', 'confirmé', 980001);$sql$);

-- Test 38 : reparation deja associee
SELECT pg_temp.tester(38, $sql$INSERT INTO rendezVous
VALUES ('TEST-123', CURRENT_DATE, '16:00',
        'Diagnostic', 'confirmé', 980001);$sql$, '23505');

-- Test 39 : insertion valide
SELECT pg_temp.tester(39, $sql$INSERT INTO intervention
VALUES (980001, 'Vidange moteur', 1.50, 1.25, 65.00, 980001, 'TEST-M001');$sql$);

-- Test 40 : temps prevu incorrect
SELECT pg_temp.tester(40, $sql$INSERT INTO intervention
VALUES (980002, 'Vidange moteur', -1.50, 1.25, 65.00, 980001, 'TEST-M001');$sql$, '23514');

-- Test 41 : temps reel incorrect
SELECT pg_temp.tester(41, $sql$INSERT INTO intervention
VALUES (980003, 'Vidange moteur', 1.50, -1.25, 65.00, 980001, 'TEST-M001');$sql$, '23514');

-- Test 42 : cout horaire incorrect
SELECT pg_temp.tester(42, $sql$INSERT INTO intervention
VALUES (980004, 'Vidange moteur', 1.50, 1.25, -65.00, 980001, 'TEST-M001');$sql$, '23514');

-- Test 43 : reparation inexistante
SELECT pg_temp.tester(43, $sql$INSERT INTO intervention
VALUES (980005, 'Vidange moteur', 1.50, 1.25, 65.00, 989999, 'TEST-M001');$sql$, '23503');

-- Test 44 : mecanicien inexistant
SELECT pg_temp.tester(44, $sql$INSERT INTO intervention
VALUES (980006, 'Vidange moteur', 1.50, 1.25, 65.00, 980001, 'TEST-M999');$sql$, '23503');

-- Test 45 : identifiant deja existant
SELECT pg_temp.tester(45, $sql$INSERT INTO intervention
VALUES (980001, 'Changement des pneus', 2.00, 1.50, 65.00, 980001, 'TEST-M001');$sql$, '23505');

-- Test 46 : intervention non terminee
SELECT pg_temp.tester(46, $sql$INSERT INTO intervention
VALUES (980007, 'Changement des freins', 2.00, NULL, 65.00, 980001, 'TEST-M001');$sql$);

-- Test 47 : insertion valide
SELECT pg_temp.tester(47, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P001', 'Filtre a huile', 10.00, 18.00, 50, 5);$sql$);

-- Test 48 : prix achat incorrect
SELECT pg_temp.tester(48, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P002', 'Filtre a air', -10.00, 20.00, 30, 5);$sql$, '23514');

-- Test 49 : prix vente incorrect
SELECT pg_temp.tester(49, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P003', 'Filtre a air', 10.00, -20.00, 30, 5);$sql$, '23514');

-- Test 50 : quantite stock negative
SELECT pg_temp.tester(50, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P004', 'Plaquettes de frein', 25.00, 45.00, -10, 5);$sql$, '23514');

-- Test 51 : seuil minimum incorrect
SELECT pg_temp.tester(51, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P005', 'Plaquettes de frein', 25.00, 45.00, 30, 0);$sql$, '23514');

-- Test 52 : designation manquante
SELECT pg_temp.tester(52, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P006', NULL, 10.00, 20.00, 30, 5);$sql$, '23502');

-- Test 53 : reference deja existante
SELECT pg_temp.tester(53, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P001', 'Filtre a air', 10.00, 20.00, 30, 5);$sql$, '23505');

-- Test 54 : rupture de stock valide
SELECT pg_temp.tester(54, $sql$INSERT INTO pieceDetachee
VALUES ('TEST-P007', 'Batterie', 60.00, 95.00, 0, 3);$sql$);

-- Test 55 : insertion valide
SELECT pg_temp.tester(55, $sql$INSERT INTO necessite
VALUES (980001, 'TEST-P001', 2);$sql$);

-- Test 56 : quantite negative
SELECT pg_temp.tester(56, $sql$INSERT INTO necessite
VALUES (980007, 'TEST-P001', -2);$sql$, '23514');

-- Test 57 : quantite egale a zero
SELECT pg_temp.tester(57, $sql$INSERT INTO necessite
VALUES (980007, 'TEST-P001', 0);$sql$, '23514');

-- Test 58 : intervention inexistante
SELECT pg_temp.tester(58, $sql$INSERT INTO necessite
VALUES (989999, 'TEST-P001', 2);$sql$, '23503');

-- Test 59 : piece inexistante
SELECT pg_temp.tester(59, $sql$INSERT INTO necessite
VALUES (980001, 'TEST-P999', 2);$sql$, '23503');

-- Test 60 : association deja existante
SELECT pg_temp.tester(60, $sql$INSERT INTO necessite
VALUES (980001, 'TEST-P001', 3);$sql$, '23505');

-- Test 61 : meme piece pour une autre intervention
SELECT pg_temp.tester(61, $sql$INSERT INTO necessite
VALUES (980007, 'TEST-P001', 1);$sql$);

-- Test 62 : quantite manquante
SELECT pg_temp.tester(62, $sql$INSERT INTO necessite
VALUES (980001, 'TEST-P007', NULL);$sql$, '23502');

-- Test 63 : entree de stock valide
SELECT pg_temp.tester(63, $sql$INSERT INTO mouvement_stock
VALUES (980001, CURRENT_DATE, 'entree', 20, 'TEST-P001');$sql$);

-- Test 64 : sortie de stock valide
SELECT pg_temp.tester(64, $sql$INSERT INTO mouvement_stock
VALUES (980002, CURRENT_DATE, 'sortie', 5, 'TEST-P001');$sql$);

-- Test 65 : type de mouvement incorrect
SELECT pg_temp.tester(65, $sql$INSERT INTO mouvement_stock
VALUES (980003, CURRENT_DATE, 'inconnu', 10, 'TEST-P001');$sql$, '23514');

-- Test 66 : quantite negative
SELECT pg_temp.tester(66, $sql$INSERT INTO mouvement_stock
VALUES (980004, CURRENT_DATE, 'entree', -10, 'TEST-P001');$sql$, '23514');

-- Test 67 : quantite egale a zero
SELECT pg_temp.tester(67, $sql$INSERT INTO mouvement_stock
VALUES (980005, CURRENT_DATE, 'sortie', 0, 'TEST-P001');$sql$, '23514');

-- Test 68 : piece inexistante
SELECT pg_temp.tester(68, $sql$INSERT INTO mouvement_stock
VALUES (980006, CURRENT_DATE, 'entree', 10, 'TEST-P999');$sql$, '23503');

-- Test 69 : date manquante
SELECT pg_temp.tester(69, $sql$INSERT INTO mouvement_stock
VALUES (980007, NULL, 'entree', 10, 'TEST-P001');$sql$, '23502');

-- Test 70 : identifiant deja existant
SELECT pg_temp.tester(70, $sql$INSERT INTO mouvement_stock
VALUES (980001, CURRENT_DATE, 'entree', 10, 'TEST-P001');$sql$, '23505');

-- Tests des triggers
SELECT pg_temp.tester(71, $sql$UPDATE vehicule SET kilometrage = 70000 WHERE immatriculation = 'TEST-123'$sql$, 'P0001');
SELECT pg_temp.tester(72, $sql$UPDATE vehicule SET kilometrage = 80000 WHERE immatriculation = 'TEST-123'$sql$);
SELECT pg_temp.tester(73, $sql$UPDATE rendezvous SET date_rendez_vous = CURRENT_DATE - 1 WHERE immatriculation = 'TEST-123' AND heure = '09:00'$sql$, 'P0001');
SELECT pg_temp.tester(74, $sql$UPDATE reparation SET etat = 'terminé' WHERE numero = 980001$sql$, 'P0001');
SELECT pg_temp.tester(75, $sql$UPDATE reparation SET etat = 'en cours' WHERE numero = 980001$sql$);
SELECT pg_temp.tester(76, $sql$UPDATE reparation SET etat = 'ouvert' WHERE numero = 980001$sql$, 'P0001');
SELECT pg_temp.tester(77, $sql$INSERT INTO necessite VALUES (980007, 'TEST-P007', 1)$sql$, 'P0001');
SELECT pg_temp.tester(78, $sql$INSERT INTO necessite VALUES (980001, 'TEST-P007', 1)$sql$, 'P0001');
SELECT pg_temp.tester(79, $sql$UPDATE necessite SET quantite = 4 WHERE identifiantintervention = 980001 AND referencepiece = 'TEST-P001'$sql$);
SELECT pg_temp.verifier(80, (SELECT quantite_stock = 65 FROM piecedetachee WHERE reference = 'TEST-P001'));
SELECT pg_temp.tester(81, $sql$DELETE FROM necessite WHERE identifiantintervention = 980001 AND referencepiece = 'TEST-P001'$sql$);
SELECT pg_temp.verifier(82, (SELECT quantite_stock = 69 FROM piecedetachee WHERE reference = 'TEST-P001'));
SELECT pg_temp.verifier(83, (SELECT COUNT(*) = 1 FROM mouvement_stock WHERE referencepiece = 'TEST-P001' AND type_mouvement = 'entree' AND quantite = 4));
SELECT pg_temp.tester(84, $sql$INSERT INTO rendezvous VALUES ('TEST-123', CURRENT_DATE + 10, '17:00', 'Test', 'réalisé', NULL)$sql$, 'P0001');
SELECT pg_temp.tester(85, $sql$UPDATE rendezvous SET statut = 'réalisé' WHERE numeroreparation = 980001$sql$, 'P0001');
SELECT pg_temp.tester(86, $sql$UPDATE reparation SET date_cloture = NULL WHERE numero = 980006$sql$, 'P0001');
SELECT pg_temp.tester(87, $sql$UPDATE reparation SET date_ouverture = CURRENT_DATE - 1 WHERE numero = 980001$sql$, 'P0001');
SELECT pg_temp.tester(88, $sql$UPDATE rendezvous SET date_rendez_vous = CURRENT_DATE + 30 WHERE numeroreparation = 980001$sql$, 'P0001');
SELECT pg_temp.tester(89, $sql$UPDATE reparation SET etat = 'terminé', date_cloture = CURRENT_DATE WHERE numero = 980001$sql$);
SELECT pg_temp.tester(90, $sql$UPDATE rendezvous SET statut = 'réalisé' WHERE numeroreparation = 980001$sql$);
SELECT pg_temp.tester(91, $sql$UPDATE reparation SET date_cloture = NULL WHERE numero = 980001$sql$, 'P0001');
SELECT pg_temp.tester(92, $sql$UPDATE reparation SET numero_facture = NULL WHERE numero = 980006$sql$, 'P0001');
SELECT pg_temp.tester(93, $sql$INSERT INTO mouvement_stock (date_mouvement,type_mouvement,quantite,referencepiece) VALUES (CURRENT_DATE,'entree',10,'TEST-P001')$sql$);
SELECT pg_temp.verifier(94, (SELECT quantite_stock = 79 FROM piecedetachee WHERE reference = 'TEST-P001'));

ROLLBACK;
