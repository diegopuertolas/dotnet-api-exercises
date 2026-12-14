IF DB_ID(N'TiendaDB') IS NULL
    CREATE DATABASE TiendaDB;
GO
USE TiendaDB;

-- Añado esta línea a la base de datos para que el Id sea númerico.
ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;

GO
IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Precio DECIMAL(10,2) NOT NULL,
        Stock INT NOT NULL
    );
    INSERT INTO dbo.Productos (Nombre, Precio, Stock) VALUES (N'Teclado',29.99,15), (N'Monitor',189.99,8), (N'Ratón',19.95,25), (N'Auriculares',49.90,12);
END;
GO
