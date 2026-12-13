USE master;
GO

DROP DATABASE IF EXISTS MusicHubDB;
GO

CREATE DATABASE MusicHubDB;
GO

USE MusicHubDB;
GO

----------------------------------------------------------------------------- DDL:
CREATE TABLE Plano (
    IdPlano INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Descricao VARCHAR(255),
    Preco DECIMAL(5,2) NOT NULL,
    SemAnuncios BIT NOT NULL,
    ModoOffline BIT NOT NULL,
    CaminhoImagem VARCHAR(2000)
);
GO

CREATE TABLE Status (
    IdStatus INT IDENTITY(1,1) PRIMARY KEY,
    Descricao VARCHAR(255) NOT NULL
);
GO

CREATE TABLE Genero (
    IdGenero INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE Artista (
    IdArtista INT IDENTITY(1,1) PRIMARY KEY,
    CAEIPI VARCHAR(20) UNIQUE,
    NomeArtistico VARCHAR(50) NOT NULL,
    DataNasc DATETIME,
    CodVerifEmail VARCHAR(10) UNIQUE,
    EmailVerif BIT NOT NULL DEFAULT 0,
    Biografia VARCHAR(MAX),
    Excluido BIT NOT NULL DEFAULT 0,
    Seguidor INT NOT NULL DEFAULT 0,
    Visualicao INT NOT NULL DEFAULT 0,
    CaminhoBanner VARCHAR(2000) NULL,
    CaminhoFoto VARCHAR(2000) NULL,
    IdUsuario INT NULL -- usuário que gerencia o artista (papel "Artista")
);
GO

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(256) NOT NULL UNIQUE,
    Senha VARCHAR(256) NOT NULL DEFAULT '',
    DataCadastro DATETIME NOT NULL DEFAULT GETDATE(),
    PaisOrigem VARCHAR(100),
    CaminhoFotoPerfil VARCHAR(2000),
    Excluido BIT NOT NULL DEFAULT 0,
    Nif VARCHAR(9) NULL -- NULL para usuários comuns; 9 dígitos para Admins
);
GO

-- Artista.IdUsuario: o usuario que gerencia o artista (um usuario so gerencia um artista)
ALTER TABLE Artista ADD CONSTRAINT FK_Artista_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario);
GO
CREATE UNIQUE INDEX UQ_Artista_IdUsuario ON Artista(IdUsuario) WHERE IdUsuario IS NOT NULL;
GO

CREATE TABLE Ouvinte (
    IdOuvinte INT PRIMARY KEY,
    Celular VARCHAR(20) NULL,
    DataNasc DATETIME,
    CodVerifEmail VARCHAR(10) NULL,
    EmailVerif BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Ouvinte_Usuario FOREIGN KEY (IdOuvinte) REFERENCES Usuario(IdUsuario)
);
GO

-- UNIQUE comum aceita um unico NULL; estes indices ignoram os vazios
CREATE UNIQUE INDEX UQ_Ouvinte_Celular ON Ouvinte(Celular) WHERE Celular IS NOT NULL;
GO
CREATE UNIQUE INDEX UQ_Ouvinte_CodVerifEmail ON Ouvinte(CodVerifEmail) WHERE CodVerifEmail IS NOT NULL;
GO

CREATE TABLE Musica (
    IdMusica INT IDENTITY(1,1) PRIMARY KEY,
    IdGenero INT NOT NULL,
    Titulo VARCHAR(50) NOT NULL,
    CapaUrl VARCHAR(255),
    DataLancamento DATETIME,
    DuracaoSeg TIME(0), -- Exemplo: '00:03:45' (3 min e 45 seg)
    CaminhoAudio VARCHAR(2000) NULL,
    Excluido BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Musica_Genero FOREIGN KEY (IdGenero) REFERENCES Genero(IdGenero)
);
GO

CREATE TABLE Album (
    IdAlbum INT IDENTITY(1,1) PRIMARY KEY,
    IdArtista INT NOT NULL,
    Titulo VARCHAR(50) NOT NULL,
    CapaUrl VARCHAR(255),
    DataLancamento DATETIME,
    Excluido BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Album_Artista FOREIGN KEY (IdArtista) REFERENCES Artista(IdArtista)
);
GO

CREATE TABLE Letra (
    IdLetra INT IDENTITY(1,1) PRIMARY KEY,
    IdMusica INT NOT NULL,
    TextoLetra VARCHAR(3000),
    Idioma CHAR(3),
    CONSTRAINT FK_Letra_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
);
GO

CREATE TABLE Assinatura (
    IdAssinatura INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdPlano INT NOT NULL,
    DataInicio DATETIME NOT NULL,
    DataFinal DATETIME,
    Status DATETIME,
    CONSTRAINT FK_Assinatura_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    CONSTRAINT FK_Assinatura_Plano FOREIGN KEY (IdPlano) REFERENCES Plano(IdPlano)
);
GO

CREATE TABLE Playlist (
    IdPlaylist INT IDENTITY(1,1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdMusica INT,
    Titulo VARCHAR(100) NOT NULL,
    Publica BIT NOT NULL DEFAULT 1,
    CaminhoImagemCapa VARCHAR(2000),
    DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
    Excluido BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Playlist_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte(IdOuvinte),
    CONSTRAINT FK_Playlist_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
);
GO

CREATE TABLE Favorito (
    IdFav INT IDENTITY(1,1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdMusica INT NOT NULL,
    CapaUrl VARCHAR(255),
    DataCurtida DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Favorito_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte(IdOuvinte),
    CONSTRAINT FK_Favorito_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
);
GO

CREATE TABLE Historico_Reproducao (
    IdHistorico INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdStatus INT NOT NULL,
    ReproduzidoEm DATETIME NOT NULL DEFAULT GETDATE(),
    Concluida BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Historico_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    CONSTRAINT FK_Historico_Status FOREIGN KEY (IdStatus) REFERENCES Status(IdStatus)
);
GO

CREATE TABLE Musica_Artista (
    IdMusica INT NOT NULL,
    IdArtista INT NOT NULL,
    TipoParticipacao VARCHAR(50),
    PRIMARY KEY (IdMusica, IdArtista),
    CONSTRAINT FK_MusicaArtista_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),
    CONSTRAINT FK_MusicaArtista_Artista FOREIGN KEY (IdArtista) REFERENCES Artista(IdArtista)
);
GO

CREATE TABLE Playlist_Musica (
    IdMusica INT NOT NULL,
    IdPlaylist INT NOT NULL,
    OrdemFaixa INT,
    DataAdicao DATE NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (IdMusica, IdPlaylist),
    CONSTRAINT FK_PlaylistMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica),
    CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist)
);
GO

-- playlists de outras pessoas guardadas na biblioteca
CREATE TABLE Playlist_Salva (
    IdPlaylist INT NOT NULL,
    IdOuvinte INT NOT NULL,
    SalvaEm DATETIME NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (IdPlaylist, IdOuvinte),
    CONSTRAINT FK_PlaylistSalva_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist(IdPlaylist),
    CONSTRAINT FK_PlaylistSalva_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte(IdOuvinte)
);
GO

CREATE TABLE Historico_Musica (
    IdHistorico INT NOT NULL,
    IdMusica INT NOT NULL,
    OrdemReproducao INT NULL,
    PRIMARY KEY (IdHistorico, IdMusica),
    CONSTRAINT FK_HistoricoMusica_Historico FOREIGN KEY (IdHistorico) REFERENCES Historico_Reproducao(IdHistorico) ON DELETE CASCADE,
    CONSTRAINT FK_HistoricoMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica)
);
GO

CREATE TABLE Album_Musica (
    IdAlbum INT NOT NULL,
    IdMusica INT NOT NULL,
    OrdemFaixa INT NULL, -- Ordem da música dentro do álbum
    PRIMARY KEY (IdAlbum, IdMusica),
    CONSTRAINT FK_AlbumMusica_Album FOREIGN KEY (IdAlbum) REFERENCES Album(IdAlbum) ON DELETE CASCADE,
    CONSTRAINT FK_AlbumMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica(IdMusica) ON DELETE CASCADE
);
GO

CREATE TABLE Artista_Seguidor (
    IdArtista INT NOT NULL,
    IdOuvinte INT NOT NULL,
    SeguidoEm DATETIME NOT NULL DEFAULT GETDATE(),
    PRIMARY KEY (IdArtista, IdOuvinte),
    CONSTRAINT FK_ArtistaSeguidor_Artista FOREIGN KEY (IdArtista) REFERENCES Artista(IdArtista),
    CONSTRAINT FK_ArtistaSeguidor_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte(IdOuvinte)
);
GO
