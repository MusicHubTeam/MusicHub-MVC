/*
  Execute este script uma única vez no banco SQL Server do MusicHub.
  A tabela garante que cada ouvinte siga um artista no máximo uma vez.
*/
IF OBJECT_ID(N'dbo.Artista_Seguidor', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Artista_Seguidor
    (
        IdArtista INT NOT NULL,
        IdOuvinte INT NOT NULL,
        SeguidoEm DATETIME NOT NULL
            CONSTRAINT DF_Artista_Seguidor_SeguidoEm DEFAULT (GETDATE()),

        CONSTRAINT PK_Artista_Seguidor
            PRIMARY KEY (IdArtista, IdOuvinte),

        CONSTRAINT FK_ArtistaSeguidor_Artista
            FOREIGN KEY (IdArtista) REFERENCES dbo.Artista(IdArtista),

        CONSTRAINT FK_ArtistaSeguidor_Ouvinte
            FOREIGN KEY (IdOuvinte) REFERENCES dbo.Ouvinte(IdOuvinte)
    );

    CREATE INDEX IX_Artista_Seguidor_IdOuvinte
        ON dbo.Artista_Seguidor(IdOuvinte);
END;
