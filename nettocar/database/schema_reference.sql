-- Schéma de référence (généré avec mdbtools depuis nettocar.mdb, syntaxe MySQL) — la base utilisée par l'application est Microsoft Access.
-- ----------------------------------------------------------
-- MDB Tools - A library for reading MS Access database files
-- Copyright (C) 2000-2011 Brian Bruns and others.
-- Files in libmdb are licensed under LGPL and the utilities under
-- the GPL, see COPYING.LIB and COPYING files respectively.
-- Check out http://mdbtools.sourceforge.net
-- ----------------------------------------------------------

-- That file uses encoding UTF-8

CREATE TABLE `agence`
 (
	`idagence`			int NOT NULL, 
	`nomagence`			varchar (255), 
	`adresse`			varchar (255), 
	`tel`			varchar (255), 
	`responsable`			varchar (255)
);

-- CREATE INDEXES ...
ALTER TABLE `agence` ADD PRIMARY KEY (`idagence`);

CREATE TABLE `service`
 (
	`idservice`			varchar (10) NOT NULL, 
	`nomservice`			varchar (100), 
	`description`			varchar (200), 
	`dureeestimee`			int, 
	`prix`			float
);

-- CREATE INDEXES ...
ALTER TABLE `service` ADD PRIMARY KEY (`idservice`);

CREATE TABLE `employe`
 (
	`idEmploye`			int, 
	`nom`			varchar (50) NOT NULL, 
	`prenom`			varchar (50) NOT NULL, 
	`dateNaissance`			datetime, 
	`adresse`			text, 
	`telephone`			varchar (20), 
	`dateEmbauche`			datetime, 
	`poste`			varchar (50), 
	`salaire`			float, 
	`photo`			varchar (255)
);

-- CREATE INDEXES ...
ALTER TABLE `employe` ADD PRIMARY KEY (`idEmploye`);

CREATE TABLE `client`
 (
	`idclient`			int not null auto_increment unique, 
	`nom`			varchar (100), 
	`telephone`			varchar (20), 
	`email`			varchar (100), 
	`adresse`			varchar (200), 
	`ville`			varchar (100), 
	`dateinscription`			datetime
);

-- CREATE INDEXES ...
ALTER TABLE `client` ADD PRIMARY KEY (`idclient`);

CREATE TABLE `produit`
 (
	`idproduit`			int not null auto_increment unique, 
	`nomproduit`			varchar (100), 
	`description`			varchar (255), 
	`quantite`			int, 
	`prixachat`			float, 
	`seuilalerte`			int
);

-- CREATE INDEXES ...
ALTER TABLE `produit` ADD PRIMARY KEY (`idproduit`);

CREATE TABLE `entreestock`
 (
	`idmouvement`			int not null auto_increment unique, 
	`idproduit`			int, 
	`typemouvement`			varchar (10), 
	`quantite`			int, 
	`datemouvement`			datetime
);

-- CREATE INDEXES ...
ALTER TABLE `entreestock` ADD PRIMARY KEY (`idmouvement`);

CREATE TABLE `sortiestock`
 (
	`idmouvement`			int not null auto_increment unique, 
	`idproduit`			int, 
	`typemouvement`			varchar (10), 
	`quantite`			int, 
	`datemouvement`			datetime
);

-- CREATE INDEXES ...
ALTER TABLE `sortiestock` ADD PRIMARY KEY (`idmouvement`);

CREATE TABLE `fournisseur`
 (
	`id_fournisseur`			int, 
	`nom`			varchar (100) NOT NULL, 
	`prenom`			varchar (100), 
	`raison_sociale`			varchar (150), 
	`adresse`			varchar (255), 
	`ville`			varchar (100), 
	`pays`			varchar (100), 
	`telephone`			varchar (20), 
	`email`			varchar (150), 
	`interlocuteur`			varchar (150), 
	`tel_interlocuteur`			varchar (20)
);

-- CREATE INDEXES ...
ALTER TABLE `fournisseur` ADD PRIMARY KEY (`id_fournisseur`);

CREATE TABLE `Voiture`
 (
	`ID_Voiture`			int not null auto_increment unique, 
	`Immatriculation`			varchar (20), 
	`Marque`			varchar (50), 
	`Modele`			varchar (50), 
	`Couleur`			varchar (30), 
	`Type_Voiture`			varchar (30), 
	`idclient`			varchar (100), 
	`Date_Entree`			datetime, 
	`Heure_Entree`			datetime, 
	`Type_Lavage`			varchar (50), 
	`Prix`			float, 
	`Statut`			varchar (30), 
	`Observations`			text, 
	`photo`			varchar (255)
);

-- CREATE INDEXES ...
ALTER TABLE `Voiture` ADD PRIMARY KEY (`ID_Voiture`);


-- CREATE Relationships ...
ALTER TABLE `MSysNavPaneGroups` ADD CONSTRAINT `MSysNavPaneGroups_GroupCategoryID_fk` FOREIGN KEY (`GroupCategoryID`) REFERENCES `MSysNavPaneGroupCategories`(`Id`) ON UPDATE CASCADE ON DELETE CASCADE;
ALTER TABLE `MSysNavPaneGroupToObjects` ADD CONSTRAINT `MSysNavPaneGroupToObjects_GroupID_fk` FOREIGN KEY (`GroupID`) REFERENCES `MSysNavPaneGroups`(`Id`) ON UPDATE CASCADE ON DELETE CASCADE;
