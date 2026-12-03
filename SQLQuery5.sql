ALTER TABLE Especies  ADD Nome VARCHAR(50) NULL;
ALTER TABLE Categoria ADD Nome VARCHAR(50) NULL;
GO

-- 2) Preencher as linhas que já existem
UPDATE Especies SET Nome = 'Cachorro' WHERE IDEspecies = 100;
UPDATE Especies SET Nome = 'Gato'     WHERE IDEspecies = 101;
UPDATE Especies SET Nome = 'Ave'      WHERE IDEspecies = 102;

UPDATE Categoria SET Nome = 'Porte grande'  WHERE IDCategoria = 100;
UPDATE Categoria SET Nome = 'Porte pequeno' WHERE IDCategoria = 101;
UPDATE Categoria SET Nome = 'Ave de gaiola' WHERE IDCategoria = 102;
GO

-- 3) Agora que nenhuma linha está vazia, torna obrigatório
ALTER TABLE Especies  ALTER COLUMN Nome VARCHAR(50) NOT NULL;
ALTER TABLE Categoria ALTER COLUMN Nome VARCHAR(50) NOT NULL;
GO