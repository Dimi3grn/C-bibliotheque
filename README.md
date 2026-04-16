# 📚 Gestion de Bibliothèque

Application de bureau WinForms (.NET 8) connectée à une base de données MySQL pour gérer l'inventaire d'une bibliothèque.

## 🚀 Lancement

### Prérequis
- Visual Studio 2022+ ou .NET 8 SDK
- WAMP / XAMPP avec MySQL actif

### Installation
1. Lancer WAMP
2. Ouvrir phpMyAdmin → onglet SQL
3. Exécuter `database.sql` puis `bonus.sql`
4. Ouvrir `Bibliotheque.sln` dans Visual Studio
5. F5

## 🏗️ Architecture

```
Bibliotheque/
├── Models/
│   ├── Livre.cs          # Classe modèle (8 propriétés)
│   └── Emprunt.cs        # Classe modèle emprunt
├── Data/
│   └── DatabaseHelper.cs # Toutes les requêtes SQL (static)
└── Forms/
    ├── FormMain           # Fenêtre principale (tableau + recherche)
    ├── FormLivre          # Formulaire ajout / modification
    └── FormEmprunt        # Formulaire emprunt / retour
```

## ⚙️ Technologies

| Technologie | Rôle |
|-------------|------|
| .NET 8 WinForms | Framework interface graphique |
| MySql.Data (NuGet) | Driver connexion MySQL |
| MySQL (WAMP) | Base de données |

## 📋 Fonctionnalités

### CRUD Livres
- **Ajouter** : FormLivre (mode création)
- **Modifier** : FormLivre (mode édition, double-clic ou bouton)
- **Supprimer** : confirmation avant suppression
- **Afficher** : DataGridView avec toutes les colonnes

### Recherche
Recherche par **Titre**, **Auteur**, **Genre** ou **ISBN** via `LIKE %motcle%`

### Tri
Clic sur un en-tête de colonne → tri ascendant/descendant

### Filtre
ComboBox "Tous / Disponibles / Empruntés"

### 📖 Emprunt (Bonus)
- Enregistrer un emprunt (nom emprunteur + date retour prévue)
- Retourner un livre
- Détection automatique des retards
- Transaction MySQL (atomicité)

### 🖼️ Couvertures (Bonus)
- Chemin vers une image locale stocké en BDD
- PictureBox dans le panneau droit (mise à jour à la sélection)
- Bouton "Parcourir" dans FormLivre pour choisir une image

## 🗄️ Base de données

### Table `livres`
| Colonne | Type | Description |
|---------|------|-------------|
| Id | INT AUTO_INCREMENT | Clé primaire |
| Titre | VARCHAR(255) | Obligatoire |
| Auteur | VARCHAR(255) | Obligatoire |
| ISBN | VARCHAR(20) | Identifiant international |
| AnneePublication | INT | Année de parution |
| Genre | VARCHAR(100) | Catégorie |
| Rayon | VARCHAR(50) | Localisation (lettre) |
| Etagere | VARCHAR(50) | Localisation (numéro) |
| Disponible | TINYINT(1) | 1 = disponible, 0 = emprunté |
| CouverturePath | VARCHAR(500) | Chemin image (bonus) |

### Table `emprunts`
| Colonne | Type | Description |
|---------|------|-------------|
| Id | INT AUTO_INCREMENT | Clé primaire |
| LivreId | INT | Clé étrangère → livres.Id |
| NomEmprunteur | VARCHAR(255) | Nom de la personne |
| DateEmprunt | DATE | Date de l'emprunt |
| DateRetourPrevue | DATE | Échéance |
| DateRetourEffective | DATE NULL | NULL = pas encore rendu |

## 🔗 Chaîne de connexion MySQL
```
Server=localhost;Database=bibliotheque;Uid=root;Pwd=;CharSet=utf8mb4;
```
