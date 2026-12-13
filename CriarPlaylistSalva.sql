-- Rode UMA vez no banco que ja existe (o MusicHubDB.sql novo ja cria a tabela).
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID('Playlist_Salva') IS NULL
    CREATE TABLE Playlist_Salva (
        IdPlaylist INT NOT NULL,
        IdOuvinte INT NOT NULL,
        SalvaEm DATETIME NOT NULL DEFAULT GETDATE(),
        PRIMARY KEY (IdPlaylist, IdOuvinte),
        CONSTRAINT FK_PlaylistSalva_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist),
        CONSTRAINT FK_PlaylistSalva_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte(IdOuvinte)
    );
GO
