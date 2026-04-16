-- =============================================
--  Script de création BDD Bibliothèque
--  Connexion : root / (sans mot de passe)
-- =============================================

CREATE DATABASE IF NOT EXISTS bibliotheque
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE bibliotheque;

CREATE TABLE IF NOT EXISTS livres (
    Id              INT AUTO_INCREMENT PRIMARY KEY,
    Titre           VARCHAR(255) NOT NULL,
    Auteur          VARCHAR(255) NOT NULL,
    ISBN            VARCHAR(20),
    AnneePublication INT,
    Genre           VARCHAR(100),
    Rayon           VARCHAR(50),
    Etagere         VARCHAR(50),
    Disponible      TINYINT(1) NOT NULL DEFAULT 1
);

-- Données de test
INSERT INTO livres (Titre, Auteur, ISBN, AnneePublication, Genre, Rayon, Etagere, Disponible) VALUES
('Le Petit Prince',        'Antoine de Saint-Exupéry', '978-2-07-040850-4', 1943, 'Roman',         'A', 'E1', 1),
('1984',                   'George Orwell',            '978-0-45-228285-3', 1949, 'Dystopie',      'B', 'E2', 1),
('Dune',                   'Frank Herbert',            '978-0-44-100590-9', 1965, 'Science-Fiction','C', 'E3', 0),
('Harry Potter T1',        'J.K. Rowling',             '978-2-07-054090-1', 1997, 'Fantasy',       'D', 'E1', 1),
('Le Seigneur des Anneaux','J.R.R. Tolkien',           '978-2-26-700941-0', 1954, 'Fantasy',       'D', 'E2', 1);
