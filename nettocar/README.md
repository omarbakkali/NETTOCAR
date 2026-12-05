# NETTOCAR 1.0 — Gestion d'agences de lavage automobile

Application **desktop Windows** (VB.NET / WinForms) pour gérer les opérations quotidiennes d'un réseau d'agences de lavage auto : agences, clients, employés, services, produits, fournisseurs, sorties de stock et statistiques.

![VB.NET](https://img.shields.io/badge/VB.NET-WinForms-512BD4) ![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.0-5C2D91) ![Base de données](https://img.shields.io/badge/Base-Microsoft%20Access-A4373A) ![licence](https://img.shields.io/badge/licence-MIT-green)

> **English summary** — Windows desktop app (VB.NET / WinForms, Microsoft Access database) to manage car-wash agencies: agencies, customers, employees, services, products, suppliers, stock movements and a statistics dashboard with low-stock alerts.

## Fonctionnalités

| Module | Ce que l'application permet |
|---|---|
| **Agences** | Liste des agences et fiche détaillée (adresse, téléphone, responsable) |
| **Clients** | Ajout, modification, suppression et recherche de clients |
| **Employés** | Gestion du personnel (poste, date d'embauche, photo) |
| **Services** | Catalogue des prestations avec durée estimée et prix |
| **Produits** | Stock des produits d'entretien avec seuil d'alerte |
| **Fournisseurs** | Coordonnées des fournisseurs et de leurs interlocuteurs |
| **Sorties de stock** | Enregistrement et modification des sorties, recherche, impression |
| **Statistiques** | Compteurs (agences, clients, employés, services, produits, fournisseurs) et liste des produits en alerte de stock (quantité < 5) |

Interface en français, menu principal avec un accès direct à chaque module.

## Technologies

- **VB.NET** sur **.NET Framework 4.0**, interface **Windows Forms**
- Base de données **Microsoft Access** (`nettocar.mdb`) via **OleDb** (`Microsoft.ACE.OLEDB.12.0`)
- Visual Studio (solution `NETTOCAR10.sln`)

## Lancer le projet

**Prérequis** : Windows, Visual Studio (2010 ou plus récent) et le pilote **Microsoft Access Database Engine** (ACE.OLEDB.12.0). Si Visual Studio signale une incohérence 32/64 bits, installer la version du moteur Access qui correspond à la plateforme cible du projet.

1. Cloner le dépôt puis ouvrir `NETTOCAR10.sln`.
2. Compiler et lancer (`F5`) : le fichier `nettocar.mdb` est copié automatiquement dans le dossier de sortie, à côté de l'exécutable.
3. L'application s'ouvre sur le menu principal (`frmMenu`).

## Structure

```
NETTOCAR10.sln / NETTOCAR10.vbproj   solution et projet Visual Studio
frmMenu.vb                           menu principal
frmAgences.vb  frmAgenceDetail.vb    agences
frmClients.vb  frmEmployes.vb        clients et employés
frmServices.vb  frmProduits.vb       services et produits
frmFournisseurs.vb  frmSorties.vb    fournisseurs et sorties de stock
frmStatistiques.vb                   tableau de statistiques
modDatabase.vb                       accès aux données (OleDb)
modUI.vb                             style commun de l'interface
nettocar.mdb                         base Access avec des données de démonstration
database/schema_reference.sql        schéma des tables (référence)
```

## Base de données

Tables : `agence`, `service`, `employe`, `client`, `produit`, `entreestock`, `sortiestock`, `fournisseur` et `Voiture`. Le fichier fourni contient uniquement des **données de démonstration**.

## Pistes d'amélioration

- Utiliser des **requêtes paramétrées** partout (déjà en place pour une partie des écritures dans `modDatabase`) afin d'éliminer la construction de requêtes SQL par concaténation.
- Ajouter l'authentification des utilisateurs et la gestion des droits.
- Migrer la base vers **SQL Server** pour un usage multi-postes.
- Ajouter les entrées de stock dans l'interface et un historique des lavages par véhicule.

## Auteur

**Omar El Bakkali** — Développeur Full-Stack junior, étudiant en cycle ingénieur (ISGI Tétouan).
[GitHub](https://github.com/omarbakkali) · [LinkedIn](https://www.linkedin.com/in/omar-bakkali/) · bakkaliomar26@gmail.com

## Licence

Distribué sous licence MIT — voir [`LICENSE`](LICENSE).
