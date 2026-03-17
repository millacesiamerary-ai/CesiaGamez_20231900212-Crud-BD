-- =============================================
-- Script de Base de Datos
-- Proyecto: CesiaGamez_20231900212
-- Autor: Cesia Gamez - 20231900212
-- =============================================

-- Crear la base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CesiaGamezDB')
BEGIN
    CREATE DATABASE CesiaGamezDB;
END
GO

USE CesiaGamezDB;
GO

-- Tabla Categorias
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categorias' AND xtype='U')
BEGIN
    CREATE TABLE Categorias (
        Id      INT IDENTITY(1,1) PRIMARY KEY,
        Nombre  NVARCHAR(100) NOT NULL,
        Activo  BIT NOT NULL DEFAULT 1
    );
END
GO

-- Tabla Productos
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Productos' AND xtype='U')
BEGIN
    CREATE TABLE Productos (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Nombre      NVARCHAR(150) NOT NULL,
        Descripcion NVARCHAR(500) NULL,
        CategoriaId INT NOT NULL,
        Activo      BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaId)
            REFERENCES Categorias(Id)
    );
END
GO

USE CesiaGamezDB;




INSERT INTO Categorias (Nombre, Activo) VALUES ('Ropa', 1);

INSERT INTO Productos (Nombre, Descripcion, CategoriaId, Activo) VALUES
('Camiseta Básica Blanca', 'Camiseta de algodón 100%, cuello redondo, talla M', 1, 1),
('Pantalón Jean Slim', 'Jean de corte slim fit, color azul oscuro, talla 32', 1, 1),
('Vestido Floral', 'Vestido de verano con estampado floral, talla S', 1, 1),
('Chaqueta de Cuero', 'Chaqueta negra de cuero sintético, talla L', 1, 1),
('Sudadera con Capucha', 'Sudadera gris con capucha y bolsillo frontal, talla XL', 1, 1),
('Falda Midi', 'Falda a la rodilla color beige, talla M', 1, 1);
-- Verificar datos
SELECT c.Id, c.Nombre AS Categoria, c.Activo AS CategoriaActiva,
       p.Id AS ProductoId, p.Nombre AS Producto, p.Descripcion, p.Activo AS ProductoActivo
FROM Categorias c
LEFT JOIN Productos p ON p.CategoriaId = c.Id
ORDER BY c.Id, p.Id;
GO

