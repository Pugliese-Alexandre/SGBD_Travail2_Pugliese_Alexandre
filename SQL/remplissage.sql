BEGIN;

-- Suppression des donnees existantes
TRUNCATE TABLE mouvement_stock, necessite, intervention, rendezVous,
    reparation, facture, vehicule, mecanicien, personne, pieceDetachee
RESTART IDENTITY;

-- Remplissage de la table personne
INSERT INTO personne (identifiant, nom, prenom, gsm, rue, codePostal, localite) VALUES
                                                                                    (100001, 'Dupont', 'Marc', '0470000001', 'Rue des Lilas 12', '4000', 'Liege'),
                                                                                    (100002, 'Martin', 'Julie', '0470000002', 'Rue du Centre 8', '4800', 'Verviers'),
                                                                                    (100003, 'Lambert', 'Thomas', '0470000003', 'Rue des Roses 24', '4100', 'Seraing'),
                                                                                    (100004, 'Simon', 'Sophie', '0470000004', 'Rue de la Gare 15', '4600', 'Vise'),
                                                                                    (100005, 'Laurent', 'Nicolas', '0470000005', 'Rue du Parc 32', '4040', 'Herstal'),
                                                                                    (100006, 'Michel', 'Laura', '0470000006', 'Rue Haute 7', '4900', 'Spa'),
                                                                                    (100007, 'Bernard', 'David', '0470000007', 'Rue Basse 18', '4500', 'Huy'),
                                                                                    (100008, 'Robert', 'Emma', '0470000008', 'Rue du Moulin 5', '4430', 'Ans'),
                                                                                    (100009, 'Richard', 'Antoine', '0470000009', 'Rue Verte 42', '4620', 'Fleron'),
                                                                                    (100010, 'Petit', 'Sarah', '0470000010', 'Rue des Ecoles 9', '4020', 'Liege'),
                                                                                    (100011, 'Moreau', 'Pierre', '0470000011', 'Rue du Bois 11', '4000', 'Liege'),
                                                                                    (100012, 'Leroy', 'Julien', '0470000012', 'Rue Neuve 20', '4800', 'Verviers'),
                                                                                    (100013, 'Roux', 'Kevin', '0470000013', 'Rue du Pont 6', '4100', 'Seraing'),
                                                                                    (100014, 'Fournier', 'Lucas', '0470000014', 'Rue des Champs 14', '4040', 'Herstal'),
                                                                                    (100015, 'Girard', 'Alexis', '0470000015', 'Rue de la Paix 3', '4000', 'Liege');

-- Remplissage de la table mecanicien
INSERT INTO mecanicien (matricule, specialite, date_embauche, identifiantPersonne) VALUES
                                                                                       ('M001', 'MecanicienGeneral', '2015-03-10', 100011),
                                                                                       ('M002', 'carrosserie', '2018-06-15', 100012),
                                                                                       ('M003', 'diagnosticelectronique', '2020-09-01', 100013),
                                                                                       ('M004', 'MecanicienGeneral', '2022-01-17', 100014),
                                                                                       ('M005', 'carrosserie', '2024-04-08', 100015);

-- Remplissage de la table vehicule
INSERT INTO vehicule (immatriculation, date_mise_circulation, kilometrage, carburant, couleur, marque, modele, identifiantClient) VALUES
                                                                                                                                      ('1-ABC-123', '2020-05-15', 75000, 'diesel', 'Noir', 'Volkswagen', 'Golf', 100001),
                                                                                                                                      ('1-DEF-456', '2022-03-10', 32000, 'essence', 'Blanc', 'Peugeot', '208', 100001),
                                                                                                                                      ('1-GHI-789', '2018-07-20', 125000, 'diesel', 'Gris', 'BMW', 'Serie 3', 100002),
                                                                                                                                      ('1-JKL-123', '2021-09-12', 45000, 'essence', 'Rouge', 'Renault', 'Clio', 100003),
                                                                                                                                      ('1-MNO-456', '2019-02-18', 98000, 'diesel', 'Bleu', 'Audi', 'A3', 100004),
                                                                                                                                      ('1-PQR-789', '2023-01-25', 18000, 'essence', 'Blanc', 'Fiat', '500', 100005),
                                                                                                                                      ('1-STU-123', '2017-11-08', 145000, 'diesel', 'Noir', 'Mercedes', 'Classe A', 100006),
                                                                                                                                      ('1-VWX-456', '2022-06-14', 28000, 'essence', 'Gris', 'Toyota', 'Yaris', 100007),
                                                                                                                                      ('2-ABC-789', '2020-04-03', 65000, 'diesel', 'Bleu', 'Ford', 'Focus', 100008),
                                                                                                                                      ('2-DEF-123', '2021-08-19', 42000, 'essence', 'Rouge', 'Opel', 'Corsa', 100009),
                                                                                                                                      ('2-GHI-456', '2019-10-22', 110000, 'diesel', 'Blanc', 'Skoda', 'Octavia', 100010),
                                                                                                                                      ('2-JKL-789', '2023-05-16', 15000, 'carburant gazeux', 'Gris', 'Dacia', 'Sandero', 100002),
                                                                                                                                      ('2-MNO-123', '2018-12-05', 135000, 'diesel', 'Noir', 'Volvo', 'V40', 100004),
                                                                                                                                      ('2-PQR-456', '2022-02-11', 35000, 'biocarburant', 'Vert', 'Ford', 'Puma', 100006),
                                                                                                                                      ('2-STU-789', '2024-01-09', 12000, 'essence', 'Bleu', 'Hyundai', 'i20', 100008);

-- Remplissage de la table facture
INSERT INTO facture (numero, date_facture, statut, montantHTVA, montantTVA, montantTVAC) VALUES
                                                                                             (1, CURRENT_DATE, 'payée', 150.00, 31.50, 181.50),
                                                                                             (2, CURRENT_DATE, 'non payée', 350.00, 73.50, 423.50),
                                                                                             (3, CURRENT_DATE, 'payée', 85.00, 17.85, 102.85),
                                                                                             (4, CURRENT_DATE, 'non payée', 620.00, 130.20, 750.20),
                                                                                             (5, CURRENT_DATE, 'payée', 240.00, 50.40, 290.40);

-- Remplissage de la table reparation
INSERT INTO reparation (numero, date_ouverture, date_cloture, etat, numero_facture) VALUES
                                                                                        (1, CURRENT_DATE, CURRENT_DATE, 'facturé', 1),
                                                                                        (2, CURRENT_DATE, CURRENT_DATE, 'facturé', 2),
                                                                                        (3, CURRENT_DATE, CURRENT_DATE, 'facturé', 3),
                                                                                        (4, CURRENT_DATE, CURRENT_DATE, 'facturé', 4),
                                                                                        (5, CURRENT_DATE, CURRENT_DATE, 'facturé', 5),
                                                                                        (6, CURRENT_DATE, CURRENT_DATE, 'terminé', NULL),
                                                                                        (7, CURRENT_DATE, NULL, 'en cours', NULL),
                                                                                        (8, CURRENT_DATE, NULL, 'en cours', NULL),
                                                                                        (9, CURRENT_DATE, NULL, 'ouvert', NULL),
                                                                                        (10, CURRENT_DATE, NULL, 'ouvert', NULL);

-- Remplissage de la table rendezVous
INSERT INTO rendezVous (immatriculation, date_rendez_vous, heure, motif, statut, numeroReparation) VALUES
                                                                                                       ('1-ABC-123', CURRENT_DATE, '08:00', 'Entretien', 'réalisé', 1),
                                                                                                       ('1-DEF-456', CURRENT_DATE, '08:30', 'Freins', 'réalisé', 2),
                                                                                                       ('1-GHI-789', CURRENT_DATE, '09:00', 'Diagnostic', 'réalisé', 3),
                                                                                                       ('1-JKL-123', CURRENT_DATE, '09:30', 'Embrayage', 'réalisé', 4),
                                                                                                       ('1-MNO-456', CURRENT_DATE, '10:00', 'Entretien', 'réalisé', 5),
                                                                                                       ('1-PQR-789', CURRENT_DATE, '10:30', 'Vidange', 'réalisé', 6),
                                                                                                       ('1-STU-123', CURRENT_DATE, '11:00', 'Suspension', 'confirmé', 7),
                                                                                                       ('1-VWX-456', CURRENT_DATE, '11:30', 'Carrosserie', 'confirmé', 8),
                                                                                                       ('2-ABC-789', CURRENT_DATE, '13:00', 'Batterie', 'confirmé', 9),
                                                                                                       ('2-DEF-123', CURRENT_DATE, '13:30', 'Entretien', 'confirmé', 10),
                                                                                                       ('2-GHI-456', CURRENT_DATE + 1, '09:00', 'Vidange', 'prévu', NULL),
                                                                                                       ('2-JKL-789', CURRENT_DATE + 2, '10:00', 'Diagnostic', 'confirmé', NULL),
                                                                                                       ('2-MNO-123', CURRENT_DATE + 3, '11:00', 'Freins', 'annulé', NULL),
                                                                                                       ('2-PQR-456', CURRENT_DATE + 4, '14:00', 'Entretien', 'prévu', NULL),
                                                                                                       ('2-STU-789', CURRENT_DATE + 5, '15:00', 'Pneus', 'prévu', NULL);

-- Remplissage de la table intervention
INSERT INTO intervention (identifiant, description, temps_prevu, temps_reel, cout_horaire, numero_reparation, matriculeMecanicien) VALUES
                                                                                                                                       (1, 'Vidange', 1, 1, 60, 1, 'M001'),