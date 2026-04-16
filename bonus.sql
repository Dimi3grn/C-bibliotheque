-- =============================================
--  Script BONUS — à exécuter après database.sql
-- =============================================

USE bibliotheque;

-- Ajout de la colonne couverture sur les livres
ALTER TABLE livres
    ADD COLUMN CouverturePath VARCHAR(500) DEFAULT NULL;

-- Table des emprunts
CREATE TABLE IF NOT EXISTS emprunts (
    Id                   INT AUTO_INCREMENT PRIMARY KEY,
    LivreId              INT          NOT NULL,
    NomEmprunteur        VARCHAR(255) NOT NULL,
    DateEmprunt          DATE         NOT NULL,
    DateRetourPrevue     DATE         NOT NULL,
    DateRetourEffective  DATE         NULL,
    FOREIGN KEY (LivreId) REFERENCES livres(Id) ON DELETE CASCADE
);
