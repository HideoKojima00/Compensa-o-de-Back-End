-- ==========================================
-- CRIAR BANCO DE DADOS
-- ==========================================

CREATE DATABASE MusicasDB;
GO

USE MusicasDB;
GO

-- ==========================================
-- CRIAR TABELA
-- ==========================================

CREATE TABLE Musica
(
    IdMusica UNIQUEIDENTIFIER PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Artista VARCHAR(100) NOT NULL
);
GO

-- ==========================================
-- INSERIR DADOS
-- ==========================================

INSERT INTO Musica
VALUES
(NEWID(), 'Numb', 'Linkin Park');

INSERT INTO Musica
VALUES
(NEWID(), 'In The End', 'Linkin Park');

INSERT INTO Musica
VALUES
(NEWID(), 'Thriller', 'Michael Jackson');

INSERT INTO Musica
VALUES
(NEWID(), 'Imagine', 'John Lennon');

GO

-- ==========================================
-- LISTAR TODAS AS MÚSICAS
-- ==========================================

SELECT *
FROM Musica;

GO

-- ==========================================
-- PESQUISAR POR ARTISTA
-- ==========================================

SELECT *
FROM Musica
WHERE Artista = 'Linkin Park';

GO

-- ==========================================
-- PESQUISAR POR NOME
-- ==========================================

SELECT *
FROM Musica
WHERE Nome = 'Thriller';

GO

-- ==========================================
-- ATUALIZAR UMA MÚSICA
-- ==========================================

UPDATE Musica
SET Nome = 'Numb Encore'
WHERE Nome = 'Numb';

GO

-- ==========================================
-- VERIFICAR ALTERAÇÃO
-- ==========================================

SELECT *
FROM Musica;

GO

-- ==========================================
-- EXCLUIR UMA MÚSICA
-- ==========================================

DELETE FROM Musica
WHERE Nome = 'Imagine';

GO

-- ==========================================
-- VERIFICAR EXCLUSÃO
-- ==========================================

SELECT *
FROM Musica;

GO

-- ==========================================
-- CONTAR REGISTROS
-- ==========================================

SELECT COUNT(*) AS TotalMusicas
FROM Musica;

GO

