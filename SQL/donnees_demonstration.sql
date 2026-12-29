BEGIN;

-- Personnes associees aux mecaniciens

INSERT INTO personne (identifiant, nom, prenom)
VALUES
(110001, 'Martin', 'Pierre'),
(110002, 'Dupont', 'Julien'),
(110003, 'Simon', 'Kevin'),
(110004, 'Laurent', 'Lucas'),
(110005, 'Bernard', 'Alex'),
(110006, 'Robert', 'David'),
(110007, 'Petit', 'Marc'),
(110008, 'Michel', 'Thomas'),
(110009, 'Leroy', 'Nicolas'),
(110010, 'Lambert', 'Antoine');

-- Mecaniciens

INSERT INTO mecanicien
(matricule, specialite, date_embauche, identifiantPersonne)
VALUES
('1', 'MecanicienGeneral', '2020-01-01', 110001),
('2', 'MecanicienGeneral', '2020-01-01', 110002),
('3', 'carrosserie', '2020-01-01', 110003),
('4', 'diagnosticelectronique', '2020-01-01', 110004),
('5', 'MecanicienGeneral', '2020-01-01', 110005),
('6', 'carrosserie', '2020-01-01', 110006),
('7', 'MecanicienGeneral', '2020-01-01', 110007),
('8', 'diagnosticelectronique', '2020-01-01', 110008),
('9', 'MecanicienGeneral', '2020-01-01', 110009),
('10', 'carrosserie', '2020-01-01', 110010);

-- Clients

INSERT INTO personne
(identifiant, nom, prenom, gsm, rue, codePostal, localite)
VALUES
(111111, 'Martin', 'Jean', '0470000001', 'Rue du Centre 1', '4000', 'Liege'),
(222222, 'Dupont', 'Marie', '0470000002', 'Rue du Centre 2', '4000', 'Liege'),
(333333, 'Lambert', 'Paul', '0470000003', 'Rue du Centre 3', '4000', 'Liege'),
(444444, 'Simon', 'Julie', '0470000004', 'Rue du Centre 4', '4000', 'Liege'),
(555555, 'Michel', 'Thomas', '0470000005', 'Rue du Centre 5', '4000', 'Liege'),
(666666, 'Laurent', 'Sophie', '0470000006', 'Rue du Centre 6', '4000', 'Liege'),
(777777, 'Bernard', 'Lucas', '0470000007', 'Rue du Centre 7', '4000', 'Liege'),
(888888, 'Robert', 'Emma', '0470000008', 'Rue du Centre 8', '4000', 'Liege'),
(999999, 'Petit', 'Nicolas', '0470000009', 'Rue du Centre 9', '4000', 'Liege');

-- Vehicules

INSERT INTO vehicule
(immatriculation, date_mise_circulation, kilometrage,
 carburant, couleur, marque, modele, identifiantClient)
VALUES
('1-AAA-111', '2020-01-01', 50000, 'essence', 'Noir', 'Volkswagen', 'Golf', 111111),
('2-BBB-222', '2021-01-01', 30000, 'essence', 'Blanc', 'Peugeot', '208', 222222),
('3-CCC-333', '2020-01-01', 60000, 'diesel', 'Gris', 'Renault', 'Clio', 333333),
('4-DDD-444', '2022-01-01', 20000, 'essence', 'Noir', 'Audi', 'A3', 444444),
('5-EEE-555', '2019-01-01', 80000, 'diesel', 'Bleu', 'BMW', 'Serie 3', 555555),
('6-FFF-666', '2021-01-01', 40000, 'diesel', 'Gris', 'Mercedes', 'Classe A', 666666),
('7-GGG-777', '2023-01-01', 10000, 'essence', 'Rouge', 'Fiat', '500', 777777),
('8-HHH-888', '2020-01-01', 45000, 'essence', 'Blanc', 'Opel', 'Corsa', 888888),
('9-III-999', '2022-01-01', 25000, 'essence', 'Bleu', 'Toyota', 'Yaris', 999999);

-- Pieces detachees

INSERT INTO piecedetachee
(reference, designation, prix_achat,
 prix_vente, quantite_stock, seuil_min)
VALUES
('1', 'Filtre a huile', 10, 20, 0, 10),
('2', 'Filtre a air', 15, 30, 0, 5),
('3', 'Plaquettes de frein', 30, 60, 0, 5),
('4', 'Disque de frein', 40, 80, 0, 5),
('5', 'Batterie', 60, 120, 0, 3),
('6', 'Bougie', 5, 10, 0, 10),
('7', 'Pneu', 50, 100, 0, 5),
('8', 'Essuie-glace', 10, 20, 0, 5),
('9', 'Ampoule', 5, 10, 0, 10),
('10', 'Courroie', 25, 50, 0, 5);

-- Approvisionnement du stock

INSERT INTO mouvement_stock
(date_mouvement, type_mouvement, quantite, referencePiece)
VALUES
(CURRENT_DATE, 'entree', 50, '1'),
(CURRENT_DATE, 'entree', 30, '2'),
(CURRENT_DATE, 'entree', 20, '3'),
(CURRENT_DATE, 'entree', 20, '4'),
(CURRENT_DATE, 'entree', 10, '5'),
(CURRENT_DATE, 'entree', 50, '6'),
(CURRENT_DATE, 'entree', 20, '7'),
(CURRENT_DATE, 'entree', 2, '8'),
(CURRENT_DATE, 'entree', 3, '9');

-- Reparations

INSERT INTO reparation
(numero, date_ouverture, date_cloture, etat, numero_facture)
VALUES
(101, CURRENT_DATE, NULL, 'ouvert', NULL),
(102, CURRENT_DATE, NULL, 'ouvert', NULL),
(103, CURRENT_DATE, NULL, 'ouvert', NULL),
(104, CURRENT_DATE, NULL, 'ouvert', NULL),
(105, CURRENT_DATE, NULL, 'ouvert', NULL);

-- Rendez-vous

INSERT INTO rendezvous
(immatriculation, date_rendez_vous, heure,
 motif, statut, numeroReparation)
VALUES
('1-AAA-111', CURRENT_DATE, '09:00', 'Vidange', 'prévu', NULL),
('2-BBB-222', CURRENT_DATE, '10:00', 'Entretien', 'confirmé', NULL),
('3-CCC-333', CURRENT_DATE, '11:00', 'Freins', 'prévu', 101),
('4-DDD-444', CURRENT_DATE, '12:00', 'Batterie', 'confirmé', 102),
('5-EEE-555', CURRENT_DATE, '13:00', 'Vidange', 'confirmé', 103),
('6-FFF-666', CURRENT_DATE, '14:00', 'Entretien', 'confirmé', 104),
('7-GGG-777', CURRENT_DATE, '15:00', 'Freins', 'confirmé', 105),
('8-HHH-888', CURRENT_DATE + 1, '09:00', 'Entretien', 'prévu', NULL),
('9-III-999', CURRENT_DATE + 1, '10:00', 'Pneus', 'prévu', NULL);

-- Interventions

INSERT INTO intervention
(identifiant, description, temps_prevu, temps_reel,
 cout_horaire, numero_reparation, matriculeMecanicien)
VALUES
(101, 'Remplacement batterie', 1, NULL, 50, 102, '1'),
(102, 'Vidange moteur', 2, 2, 50, 103, '2'),
(103, 'Entretien general', 2, 2, 50, 104, '3'),
(104, 'Remplacement des freins', 2, 2, 50, 105, '4');

UPDATE reparation
SET etat = 'en cours'
WHERE numero IN (102, 103, 104, 105);

-- Pieces utilisees

INSERT INTO necessite
(identifiantIntervention, referencePiece, quantite)
VALUES
(102, '1', 1),
(103, '1', 1),
(103, '2', 1),
(104, '3', 2);

-- Cloture des reparations

UPDATE reparation
SET date_cloture = CURRENT_DATE,
    etat = 'terminé'
WHERE numero IN (103, 104, 105);

UPDATE rendezvous
SET statut = 'réalisé'
WHERE numeroReparation IN (103, 104, 105);

-- Factures

INSERT INTO facture
(numero, date_facture, statut,
 montantHTVA, montantTVA, montantTVAC)
VALUES
(101, CURRENT_DATE, 'non payée', 150, 31.50, 181.50),
(102, CURRENT_DATE, 'payée', 220, 46.20, 266.20);

UPDATE reparation
SET numero_facture = 101,
    etat = 'facturé'
WHERE numero = 104;

UPDATE reparation
SET numero_facture = 102,
    etat = 'facturé'
WHERE numero = 105;

COMMIT;