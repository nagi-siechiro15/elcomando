# Gestion de produits

Application de bureau Windows pour gérer les produits d'un magasin, faite en C# avec Windows Forms et SQL Server.

## Fonctions

- Afficher les produits avec leur catégorie
- Ajouter un produit et enregistrer dans la base de données
- Exporter la liste des produits vers Word

Les écrans « catégorie » et « client » sont dessinés, mais pas encore reliés à la base de données.

## Technologies

- C# et .NET 10 (Windows Forms)
- SQL Server Express avec `Microsoft.Data.SqlClient`
- ReaLTaiizor pour l'interface

## Lancer le projet

1. Installer Visual Studio avec .NET 10, et SQL Server Express (instance `.\SQLEXPRESS`).
2. Créer la base de données `gestionprouduit` avec ces tables. Les types sont à adapter si besoin :

```sql
CREATE TABLE category (
    id_category INT IDENTITY PRIMARY KEY,
    name_category NVARCHAR(100)
);

CREATE TABLE products (
    id_product INT IDENTITY PRIMARY KEY,
    name_product NVARCHAR(100),
    id_category INT REFERENCES category(id_category),
    prix DECIMAL(10, 2),
    quantity INT,
    descriptions NVARCHAR(MAX)
);
```

3. Ouvrir `eydvzegvfbh.csproj` dans Visual Studio et appuyer sur F5.
