CREATE DATABASE ControleIntegrado

CREATE TABLE Produtos (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Descricao VARCHAR(100),
    Valor DECIMAL(10, 2),
	DataTransacao date
);

USE ControleIntegrado

SELECT * FROM dbo.Lancamentos