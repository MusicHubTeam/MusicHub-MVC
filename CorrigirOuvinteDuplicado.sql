-- Rode no banco MusicHub que ja existe (o MusicHubDB.sql novo ja vem corrigido).
-- Problema: UNIQUE comum no SQL Server aceita um unico NULL, entao so o primeiro usuario
-- sem celular/codigo conseguia virar "Ouvinte" (curtir, seguir, criar playlist).
-- Solucao: continuar sem repetir valores, mas ignorar os vazios.
SET QUOTED_IDENTIFIER ON;
GO

-- remove as restricoes UNIQUE antigas (o nome delas muda de banco para banco)
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += N'ALTER TABLE Ouvinte DROP CONSTRAINT ' + QUOTENAME(k.name) + N';'
FROM sys.key_constraints k
WHERE k.parent_object_id = OBJECT_ID('Ouvinte') AND k.type = 'UQ';
EXEC sp_executesql @sql;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Ouvinte_Celular')
    CREATE UNIQUE INDEX UQ_Ouvinte_Celular ON Ouvinte(Celular) WHERE Celular IS NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_Ouvinte_CodVerifEmail')
    CREATE UNIQUE INDEX UQ_Ouvinte_CodVerifEmail ON Ouvinte(CodVerifEmail) WHERE CodVerifEmail IS NOT NULL;
GO
