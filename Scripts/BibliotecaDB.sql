/* ==========================================================================
   DES104 - Desarrollo de Software Empresarial
   Desafío Práctico 1 - Sistema de Biblioteca (Arquitectura N-Capas)

   Script de creación de la base de datos BibliotecaDB.

   NOTA: la aplicación crea el esquema automáticamente al iniciar
   (ver el bloque EnsureCreated/Migrate en Program.cs). Este script se incluye
   como entregable y para poder crear la base manualmente desde SSMS o Azure
   Data Studio si se prefiere. El esquema es idéntico al que genera EF Core.
   ========================================================================== */

IF DB_ID('BibliotecaDB') IS NULL
BEGIN
    CREATE DATABASE BibliotecaDB;
END
GO

USE BibliotecaDB;
GO

/* ----------------------------- Tabla Autores ----------------------------- */
IF OBJECT_ID('dbo.Autores', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Autores
    (
        AutorID  INT            IDENTITY(1,1) NOT NULL,
        Nombre   NVARCHAR(100)  NOT NULL,
        Apellido NVARCHAR(100)  NOT NULL,
        CONSTRAINT PK_Autores PRIMARY KEY (AutorID)
    );
END
GO

/* --------------------------- Tabla Categorias ---------------------------- */
IF OBJECT_ID('dbo.Categorias', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categorias
    (
        CategoriaID INT           IDENTITY(1,1) NOT NULL,
        Nombre      NVARCHAR(100) NOT NULL,
        CONSTRAINT PK_Categorias PRIMARY KEY (CategoriaID)
    );
END
GO

/* ------------------------------ Tabla Libros ------------------------------
   Un libro pertenece a un autor y a una categoría.
   Las llaves foráneas usan NO ACTION (equivalente a DeleteBehavior.Restrict)
   para impedir que se elimine un autor o una categoría con libros asociados.
   -------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.Libros', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Libros
    (
        LibroID          INT           IDENTITY(1,1) NOT NULL,
        Titulo           NVARCHAR(200) NOT NULL,
        FechaPublicacion DATETIME2     NOT NULL,
        AutorID          INT           NOT NULL,
        CategoriaID      INT           NOT NULL,
        CONSTRAINT PK_Libros PRIMARY KEY (LibroID),
        CONSTRAINT FK_Libros_Autores_AutorID
            FOREIGN KEY (AutorID) REFERENCES dbo.Autores (AutorID) ON DELETE NO ACTION,
        CONSTRAINT FK_Libros_Categorias_CategoriaID
            FOREIGN KEY (CategoriaID) REFERENCES dbo.Categorias (CategoriaID) ON DELETE NO ACTION
    );

    CREATE INDEX IX_Libros_AutorID     ON dbo.Libros (AutorID);
    CREATE INDEX IX_Libros_CategoriaID ON dbo.Libros (CategoriaID);
END
GO

/* --------------------- Datos de prueba (opcional) -------------------------
   Útiles para tomar las capturas de pantalla del informe.
   -------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Autores)
BEGIN
    INSERT INTO dbo.Autores (Nombre, Apellido) VALUES
        (N'Gabriel',  N'García Márquez'),
        (N'Julio',    N'Cortázar'),
        (N'Claudia',  N'Lars');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias)
BEGIN
    INSERT INTO dbo.Categorias (Nombre) VALUES
        (N'Novela'),
        (N'Poesía'),
        (N'Cuento');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Libros)
BEGIN
    INSERT INTO dbo.Libros (Titulo, FechaPublicacion, AutorID, CategoriaID) VALUES
        (N'Cien años de soledad', '1967-05-30', 1, 1),
        (N'Rayuela',              '1963-06-28', 2, 1),
        (N'Tierra de infancia',   '1958-01-01', 3, 2);
END
GO

SELECT 'Base de datos BibliotecaDB lista.' AS Resultado;
GO
