CREATE DATABASE RestauranteDB;
GO

SELECT name, database_id, create_date 
FROM sys.databases 
WHERE name = 'RestauranteDB';

USE RestauranteDB;
GO

CREATE TABLE PlatoPrincipal (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Ingredientes NVARCHAR(MAX) NOT NULL
);

CREATE TABLE Bebidas (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    EsAlcoholica BIT NOT NULL
);

CREATE TABLE Postre (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    Calorias INT NOT NULL CHECK (Calorias >= 0),
    ConAzucar BIT NOT NULL
);

CREATE TABLE Combo (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL CHECK (Precio >= 0),
    PlatoPrincipalId INT NOT NULL,
    BebidaId INT NOT NULL,
    PostreId INT NOT NULL,
    Descuento DECIMAL(5, 2) NOT NULL CHECK (Descuento >= 0)
);

CREATE TABLE Pedido (
    Id INT IDENTITY(1, 1) PRIMARY KEY,
    FechaPedido DATETIME NOT NULL,
    Descuento DECIMAL(5, 2) NOT NULL CHECK (Descuento >= 0),
    Impuesto DECIMAL(5, 2) NOT NULL CHECK (Impuesto >= 0),
    Total DECIMAL(10, 2) NOT NULL CHECK (Total >= 0)
);

INSERT INTO PlatoPrincipal (Nombre, Precio, Ingredientes)
VALUES 
('Plato combinado', 12.50, 'Pollo, patatas, tomate'),
('Plato vegetariano', 10.00, 'Tofu, verduras, arroz');

INSERT INTO Bebidas (Nombre, Precio, EsAlcoholica)
VALUES 
('Cocacola', 2.00, 0),
('1/3 Ambar', 1.80, 1);

INSERT INTO Postre (Nombre, Precio, Calorias, ConAzucar)
VALUES 
('Tarta de queso', 4.50, 350, 1),
('Fruta de temporada', 3.00, 90, 0);

INSERT INTO Combo (Nombre, Precio, PlatoPrincipalId, BebidaId, PostreId, Descuento)
VALUES 
('Combo clásico', 17.10, 1, 1, 1, 0.10),
('Combo vegetariano', 12.60, 2, 2, 2, 0.15);

INSERT INTO Pedido (FechaPedido, Descuento, Impuesto, Total)
VALUES 
(GETDATE(), 0.00, 0.21, 22.99),
(GETDATE(), 0.10, 0.21, 16.34);

SELECT * FROM PlatoPrincipal;

SELECT * 
FROM PlatoPrincipal
WHERE Ingredientes LIKE '%Tofu%';

SELECT * 
FROM PlatoPrincipal
ORDER BY Precio ASC;

SELECT DISTINCT Nombre, Precio FROM PlatoPrincipal;
