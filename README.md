<div align="center">

# 🚗 NETTOCAR 1.0 — Gestion d'Agences de Lavage Automobile

**Application desktop Windows (VB.NET / Windows Forms & Microsoft Access) centralisant la gestion opérationnelle multi-agences d'un réseau de lavage automobile : agences, clients, employés, catalogue de prestations, produits, fournisseurs, mouvements de stock et statistiques.**

[![VB.NET](https://img.shields.io/badge/VB.NET-Windows%20Forms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](#)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.0-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)](#)
[![Microsoft Access](https://img.shields.io/badge/Base%20de%20donn%C3%A9es-Microsoft%20Access%20(.mdb)-A4373A?style=for-the-badge&logo=microsoftaccess&logoColor=white)](#)
[![Licence MIT](https://img.shields.io/badge/Licence-MIT-2ea44f?style=for-the-badge)](nettocar/LICENSE)

<br />

[![Étude de cas Portfolio](https://img.shields.io/badge/%F0%9F%93%96%20Voir%20l'%C3%89tude%20de%20cas%20sur%20le%20Portfolio-D6FF68?style=for-the-badge&labelColor=0b0c10)](https://omarbk-portfolio.vercel.app/project-nettocar.html)
[![Portfolio](https://img.shields.io/badge/%F0%9F%92%BC%20Portfolio%20Omar%20El%20Bakkali-111827?style=for-the-badge)](https://omarbk-portfolio.vercel.app)

<br />

<img src="https://raw.githubusercontent.com/omarbakkali/Omarbk-portfolio/main/portfolio_omar_pro_v22/assets/project-previews/nettocar/1.jpg" alt="NETTOCAR — Vue d'ensemble illustrative" width="100%" />

</div>

---

## 📌 Présentation

**NETTOCAR 1.0** est une solution logicielle de bureau conçue sous **Visual Studio** en **VB.NET (WinForms)** connectée via **OleDb** à une base relationnelle **Microsoft Access (`nettocar.mdb`)**. Elle permet au gérant d'un centre ou d'un réseau de lavage auto de piloter l'ensemble de son activité quotidienne depuis un point d'entrée unique, rapide et hors-ligne.

---

## 📸 Aperçu visuel des modules

> *Note : Les visuels ci-dessous sont des maquettes illustratives issues de mon portfolio illustrant l'organisation fonctionnelle des modules de NETTOCAR avec des données d'exemple.*

| 🏢 Gestion Multi-Agences | 👥 Clients & Employés |
| :---: | :---: |
| ![Gestion des agences](https://raw.githubusercontent.com/omarbakkali/Omarbk-portfolio/main/portfolio_omar_pro_v22/assets/project-previews/nettocar/2.jpg) | ![Clients et employés](https://raw.githubusercontent.com/omarbakkali/Omarbk-portfolio/main/portfolio_omar_pro_v22/assets/project-previews/nettocar/3.jpg) |
| *Suivi des agences, localisations, effectifs et responsables* | *Fiches clients, véhicules rattachés et gestion du personnel* |

| 🧼 Prestations & Fournisseurs | 📦 Suivi de Stock & Statistiques |
| :---: | :---: |
| ![Services et fournisseurs](https://raw.githubusercontent.com/omarbakkali/Omarbk-portfolio/main/portfolio_omar_pro_v22/assets/project-previews/nettocar/4.jpg) | ![Stock et statistiques](https://raw.githubusercontent.com/omarbakkali/Omarbk-portfolio/main/portfolio_omar_pro_v22/assets/project-previews/nettocar/5.jpg) |
| *Catalogue tarifaire des lavages et carnet fournisseurs* | *Niveaux de stock, alertes de réapprovisionnement et indicateurs* |

---

## ✨ Modules & Fonctionnalités

| Module (`Form`) | Fonctionnalités clés |
| :--- | :--- |
| 🧭 **Menu Principal** (`frmMenu.vb`) | Tableau d'accueil ergonomique donnant un accès direct à tous les modules opérationnels. |
| 🏢 **Agences** (`frmAgences.vb`, `frmAgenceDetail.vb`) | Répertoire des agences du réseau et fiche détaillée (adresse, téléphone, responsable, effectif). |
| 👤 **Clients** (`frmClients.vb`) | Opérations CRUD complètes (ajout, modification, suppression) et recherche multicritère des clients. |
| 🧑‍🔧 **Employés** (`frmEmployes.vb`) | Gestion des équipes par agence : poste occupé, coordonnées, date d'embauche et photo. |
| 🚿 **Services** (`frmServices.vb`) | Catalogue des formules de lavage et d'entretien avec durée estimée et tarification. |
| 🧴 **Produits** (`frmProduits.vb`) | Inventaire des produits d'entretien utilisés et suivi des seuils critiques de stock. |
| 🚚 **Fournisseurs** (`frmFournisseurs.vb`) | Carnet d'adresses des fournisseurs et de leurs interlocuteurs commerciaux. |
| 📤 **Sorties de stock** (`frmSorties.vb`) | Enregistrement, édition, filtrage et impression des sorties de consommables. |
| 📊 **Statistiques** (`frmStatistiques.vb`) | Synthèse chiffrée globale et détection automatique des produits en alerte de rupture (`quantité < 5`). |

---

## 🛠️ Stack technique & Base de données

- **Langage & Framework** : `VB.NET` — `.NET Framework 4.0`
- **Interface graphique** : `Windows Forms` avec module d'harmonisation visuelle (`modUI.vb`)
- **Accès aux données** : `ADO.NET / OleDb` (`Microsoft.ACE.OLEDB.12.0`) centralisé dans `modDatabase.vb`
- **Base de données** : `Microsoft Access` (`nettocar.mdb`) accompagnée du schéma SQL de référence (`database/schema_reference.sql`)
- **Tables principales** : `agence`, `client`, `Voiture`, `employe`, `service`, `produit`, `fournisseur`, `entreestock`, `sortiestock`

---

## 🚀 Lancer l'application sur Windows

### Prérequis
- **Windows** + **Visual Studio** (2010, 2019, 2022 ou plus récent)
- Pilote **Microsoft Access Database Engine** (`ACE.OLEDB.12.0`) correspondant à l'architecture cible (32 bits / 64 bits)

### Étapes
1. Clonez le dépôt :
   ```bash
   git clone https://github.com/omarbakkali/NETTOCAR.git
   ```
2. Ouvrez la solution [`nettocar/NETTOCAR10.sln`](nettocar/NETTOCAR10.sln) dans **Visual Studio**.
3. Lancez la compilation et l'exécution avec **`F5`** : la base de démonstration `nettocar.mdb` est copiée automatiquement dans le répertoire de sortie aux côtés de l'exécutable.

---

## 📂 Structure du projet

```text
NETTOCAR/
└── nettocar/
    ├── NETTOCAR10.sln / .vbproj      # Solution et configuration du projet Visual Studio
    ├── frmMenu.vb                    # Écran d'accueil et navigation principale
    ├── frmAgences.vb / Detail.vb     # Gestion des agences et fiches détaillées
    ├── frmClients.vb                 # Gestion du portefeuille clients
    ├── frmEmployes.vb                # Gestion des ressources humaines
    ├── frmServices.vb                # Catalogue des prestations de lavage
    ├── frmProduits.vb                # Gestion du stock de produits
    ├── frmFournisseurs.vb            # Répertoire des fournisseurs
    ├── frmSorties.vb                 # Mouvements de sortie de stock et impression
    ├── frmStatistiques.vb            # Tableau de bord statistique et alertes stock bas
    ├── modDatabase.vb / modUI.vb     # Couche d'accès OleDb et thème graphique partagé
    ├── nettocar.mdb                  # Base de données Access (données de démonstration)
    └── database/schema_reference.sql # Schéma SQL complet de référence
```

---

## 🌐 Autres Projets & Repositories

| Projet | Description courte | Liens |
| :--- | :--- | :---: |
| **[Omarbk-portfolio](https://github.com/omarbakkali/Omarbk-portfolio)** | Portfolio interactif trilingue (FR/EN/AR) avec études de cas | [🌐 Site](https://omarbk-portfolio.vercel.app) · [💻 Repo](https://github.com/omarbakkali/Omarbk-portfolio) |
| **MOREA Concierge** | Plateforme vitrine & réservation pour conciergerie premium | [🌐 Site](https://moreaconcierge.com/) · [📖 Étude](https://omarbk-portfolio.vercel.app/project-morea.html) |
| **[SyndicPro](https://github.com/omarbakkali/SyndicPro)** | Gestion complète de copropriété (Admin, Syndic, Copropriétaire) | [🌐 Démo](https://omar.gt.tc/SyndicPro/syndic-app-php5/login.php) · [💻 Repo](https://github.com/omarbakkali/SyndicPro) |
| **[TECHSOL](https://github.com/omarbakkali/TECHSOL)** | Portail web de réservation d'espaces professionnels (PHP/MySQL) | [🌐 Démo](https://omar.gt.tc/techsol_portail_reservation_v3/) · [💻 Repo](https://github.com/omarbakkali/TECHSOL) |
| **[Dar-Anfa-Palace](https://github.com/omarbakkali/Dar-Anfa-Palace)** | Site d'hôtel de luxe à Casablanca & réservation directe | [🌐 Site](https://dar-anfa-palace.vercel.app/) · [💻 Repo](https://github.com/omarbakkali/Dar-Anfa-Palace) |
| **[zone-des-jeux](https://github.com/omarbakkali/zone-des-jeux)** | Boutique gaming animée (GSAP/Lenis) + API Serverless | [🌐 Site](https://zone-de-jeux.vercel.app) · [💻 Repo](https://github.com/omarbakkali/zone-des-jeux) |

---

## 👤 Auteur & Licence

**Omar El Bakkali** — *Développeur Web & Logiciel Full-Stack*
[Portfolio](https://omarbk-portfolio.vercel.app) · [GitHub](https://github.com/omarbakkali) · [LinkedIn](https://www.linkedin.com/in/omar-bakkali/) · [bakkaliomar26@gmail.com](mailto:bakkaliomar26@gmail.com)

Distribué sous licence **MIT** — voir [`LICENSE`](nettocar/LICENSE).
