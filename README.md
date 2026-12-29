# Projet de développement SGBD - Travail 2

## Gestion d'un garage automobile

- Étudiant : Alexandre Pugliese
- Enseignante : Georgette Collard
- Année académique : 2026-2027

## Présentation du projet

Ce travail consiste à développer une application de gestion d'un garage automobile en se basant sur le correctif du travail n°1.

Le travail est divisé en deux parties :

- Partie 1 : développement d'une application console avec PostgreSQL.
- Partie 2 : développement d'une application WPF avec procédures stockées et architecture MVVM.

## Technologies utilisées

- PostgreSQL 18
- DBeaver
- C# / .NET 10
- Npgsql
- Visual Studio
- Git et GitHub
- WPF (partie 2)

## Structure du projet

- `Application_Console` : application console.
- `Application_WPF` : application graphique.
- `Documentation` : documents liés au projet.
- `SQL` : scripts de création, de remplissage et de test de la base de données.

## Architecture de l'application console

L'application est organisée en trois couches :

- `Metier` : classes représentant les objets métier.
- `AccesDonnees` : classes DAO permettant les interactions avec PostgreSQL.
- `Presentation` : menus, interactions avec l'utilisateur, vérifications et calculs.

## Fonctionnalités

L'application console comprend 31 fonctionnalités réparties en six catégories :

- Gestion des clients : 5 fonctionnalités.
- Gestion des véhicules : 5 fonctionnalités.
- Gestion des rendez-vous : 4 fonctionnalités.
- Gestion des réparations : 7 fonctionnalités.
- Gestion du stock : 7 fonctionnalités.
- Gestion de la facturation : 3 fonctionnalités.

La base de données utilise également 11 triggers permettant notamment de contrôler les contraintes métier et de gérer automatiquement les mouvements de stock.

## Installation de la base de données

Créer une base PostgreSQL nommée `garage_automobile_test`.

Exécuter les scripts SQL dans l'ordre suivant :

1. `SQL/creertables_PuglieseAlexandre.sql`
2. `SQL/remplissage.sql`
3. `SQL/triggers.sql`

Le fichier `SQL/tests.sql` permet de tester les contraintes et les triggers de la base de données. Il est préférable de l'utiliser sur une base de test séparée.

Le fichier `SQL/donnees_demonstration.sql` permet d'ajouter des données supplémentaires pour faciliter la présentation de l'application. Ce script est facultatif et ne doit être exécuté qu'une seule fois sur une base ne contenant pas encore ces données.

## Configuration de la connexion

Configuration PostgreSQL utilisée par défaut :

- Serveur : localhost
- Port : 5432
- Base de données : garage_automobile_test
- Utilisateur : postgres

Le mot de passe PostgreSQL est configuré à l'aide d'une variable d'environnement afin de ne pas être enregistré dans le code source.

Dans PowerShell :

```powershell
$env:GARAGE_DB_PASSWORD = Read-Host "Mot de passe PostgreSQL" -MaskInput

```

Il est également possible de sélectionner une autre base de données
sans modifier le code source :

```powershell
$env:GARAGE_DB_NAME = "garage_automobile_verification"
```

Si cette variable n'est pas définie, l'application utilise
la base garage_automobile_test par défaut.

## Lancement de l'application

Depuis la racine du dépôt, dans le même terminal PowerShell :

```powershell
dotnet run --project Application_Console/GarageAutomobile
```

## Données de démonstration

Le script de démonstration contient notamment :

- 9 clients supplémentaires.
- 10 mécaniciens supplémentaires.
- 9 véhicules supplémentaires.
- 10 pièces détachées.
- 9 rendez-vous.
- 5 réparations.
- 4 interventions.
- 2 factures.

Ces données permettent de présenter les différentes fonctionnalités avec des identifiants simples à utiliser.

## État d'avancement

- Partie 1 : application console développée et testée.
- Partie 2 : application WPF à réaliser.