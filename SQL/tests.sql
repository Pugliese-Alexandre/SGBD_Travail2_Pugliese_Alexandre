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
VALUES (100001, 'Martin', 'Paul');