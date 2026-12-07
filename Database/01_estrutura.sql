-- Script de criação do banco SQL Server
IF DB_ID('SistemaEquipe') IS NULL
    CREATE DATABASE SistemaEquipe;
GO
USE SistemaEquipe;
GO
IF OBJECT_ID('dbo.Produtos') IS NULL
CREATE TABLE dbo.Produtos (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Descricao  NVARCHAR(100)  NOT NULL,
    Preco      DECIMAL(18,2)  NOT NULL,
    Estoque    INT            NOT NULL DEFAULT 0
);
GO
INSERT INTO dbo.Produtos (Descricao, Preco, Estoque)
VALUES (N'Teclado USB', 89.90, 25), (N'Mouse óptico', 39.90, 40);
GO
