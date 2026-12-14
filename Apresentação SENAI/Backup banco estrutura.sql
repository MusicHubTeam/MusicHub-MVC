CREATE DATABASE [MusicHubDB]
GO
USE [MusicHubDB]
GO
/****** Objeto:  Table [dbo].[Album]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Album](
	[IdAlbum] [int] IDENTITY(1,1) NOT NULL,
	[IdArtista] [int] NOT NULL,
	[Titulo] [varchar](50) NOT NULL,
	[CapaUrl] [varchar](255) NULL,
	[DataLancamento] [datetime] NULL,
	[Excluido] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAlbum] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Album_Musica]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Album_Musica](
	[IdAlbum] [int] NOT NULL,
	[IdMusica] [int] NOT NULL,
	[OrdemFaixa] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAlbum] ASC,
	[IdMusica] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Artista]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Artista](
	[IdArtista] [int] IDENTITY(1,1) NOT NULL,
	[CAEIPI] [varchar](20) NULL,
	[NomeArtistico] [varchar](50) NOT NULL,
	[DataNasc] [datetime] NULL,
	[CodVerifEmail] [varchar](10) NULL,
	[EmailVerif] [bit] NOT NULL,
	[Biografia] [varchar](max) NULL,
	[Excluido] [bit] NOT NULL,
	[Seguidor] [int] NOT NULL,
	[Visualicao] [int] NOT NULL,
	[CaminhoBanner] [varchar](2000) NULL,
	[IdUsuario] [int] NULL,
	[CaminhoFoto] [varchar](2000) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdArtista] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[CodVerifEmail] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[CAEIPI] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Artista_Seguidor]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Artista_Seguidor](
	[IdArtista] [int] NOT NULL,
	[IdOuvinte] [int] NOT NULL,
	[SeguidoEm] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdArtista] ASC,
	[IdOuvinte] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Assinatura]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Assinatura](
	[IdAssinatura] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdPlano] [int] NOT NULL,
	[DataInicio] [datetime] NOT NULL,
	[DataFinal] [datetime] NULL,
	[Status] [datetime] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdAssinatura] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Favorito]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Favorito](
	[IdFav] [int] IDENTITY(1,1) NOT NULL,
	[IdOuvinte] [int] NOT NULL,
	[IdMusica] [int] NOT NULL,
	[CapaUrl] [varchar](255) NULL,
	[DataCurtida] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdFav] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Genero]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genero](
	[IdGenero] [int] IDENTITY(1,1) NOT NULL,
	[Nome] [varchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdGenero] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Nome] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Historico_Musica]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Historico_Musica](
	[IdHistorico] [int] NOT NULL,
	[IdMusica] [int] NOT NULL,
	[OrdemReproducao] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdHistorico] ASC,
	[IdMusica] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Historico_Reproducao]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Historico_Reproducao](
	[IdHistorico] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdStatus] [int] NOT NULL,
	[ReproduzidoEm] [datetime] NOT NULL,
	[Concluida] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdHistorico] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Letra]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Letra](
	[IdLetra] [int] IDENTITY(1,1) NOT NULL,
	[IdMusica] [int] NOT NULL,
	[TextoLetra] [varchar](3000) NULL,
	[Idioma] [char](3) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdLetra] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Musica]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Musica](
	[IdMusica] [int] IDENTITY(1,1) NOT NULL,
	[IdGenero] [int] NOT NULL,
	[Titulo] [varchar](50) NOT NULL,
	[CapaUrl] [varchar](255) NULL,
	[DataLancamento] [datetime] NULL,
	[DuracaoSeg] [time](0) NULL,
	[Excluido] [bit] NOT NULL,
	[CaminhoAudio] [varchar](2000) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdMusica] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Musica_Artista]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Musica_Artista](
	[IdMusica] [int] NOT NULL,
	[IdArtista] [int] NOT NULL,
	[TipoParticipacao] [varchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdMusica] ASC,
	[IdArtista] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Ouvinte]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ouvinte](
	[IdOuvinte] [int] NOT NULL,
	[Celular] [varchar](20) NULL,
	[DataNasc] [datetime] NULL,
	[CodVerifEmail] [varchar](10) NULL,
	[EmailVerif] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdOuvinte] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Plano]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Plano](
	[IdPlano] [int] IDENTITY(1,1) NOT NULL,
	[Nome] [varchar](100) NOT NULL,
	[Descricao] [varchar](255) NULL,
	[Preco] [decimal](5, 2) NOT NULL,
	[SemAnuncios] [bit] NOT NULL,
	[ModoOffline] [bit] NOT NULL,
	[CaminhoImagem] [varchar](2000) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPlano] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Playlist]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Playlist](
	[IdPlaylist] [int] IDENTITY(1,1) NOT NULL,
	[IdOuvinte] [int] NOT NULL,
	[IdMusica] [int] NULL,
	[Titulo] [varchar](100) NOT NULL,
	[Publica] [bit] NOT NULL,
	[CaminhoImagemCapa] [varchar](2000) NULL,
	[DataCriacao] [datetime] NOT NULL,
	[Excluido] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPlaylist] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Playlist_Musica]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Playlist_Musica](
	[IdMusica] [int] NOT NULL,
	[IdPlaylist] [int] NOT NULL,
	[OrdemFaixa] [int] NULL,
	[DataAdicao] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdMusica] ASC,
	[IdPlaylist] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Playlist_Salva]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Playlist_Salva](
	[IdPlaylist] [int] NOT NULL,
	[IdOuvinte] [int] NOT NULL,
	[SalvaEm] [datetime] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPlaylist] ASC,
	[IdOuvinte] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Status]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Status](
	[IdStatus] [int] IDENTITY(1,1) NOT NULL,
	[Descricao] [varchar](255) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdStatus] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Table [dbo].[Usuario]    Data do Script: 12/12/2026 23:52:13 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuario](
	[IdUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Nome] [varchar](100) NOT NULL,
	[Email] [varchar](256) NOT NULL,
	[Senha] [varchar](256) NOT NULL,
	[DataCadastro] [datetime] NOT NULL,
	[PaisOrigem] [varchar](100) NULL,
	[CaminhoFotoPerfil] [varchar](2000) NULL,
	[Excluido] [bit] NOT NULL,
	[Nif] [varchar](9) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto:  Index [UQ_Artista_IdUsuario]    Data do Script: 12/12/2026 23:52:13 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Artista_IdUsuario] ON [dbo].[Artista]
(
	[IdUsuario] ASC
)
WHERE ([IdUsuario] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto:  Index [UQ_Ouvinte_Celular]    Data do Script: 12/12/2026 23:52:13 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Ouvinte_Celular] ON [dbo].[Ouvinte]
(
	[Celular] ASC
)
WHERE ([Celular] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Objeto:  Index [UQ_Ouvinte_CodVerifEmail]    Data do Script: 12/12/2026 23:52:13 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_Ouvinte_CodVerifEmail] ON [dbo].[Ouvinte]
(
	[CodVerifEmail] ASC
)
WHERE ([CodVerifEmail] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Album] ADD  DEFAULT ((0)) FOR [Excluido]
GO
ALTER TABLE [dbo].[Artista] ADD  DEFAULT ((0)) FOR [EmailVerif]
GO
ALTER TABLE [dbo].[Artista] ADD  DEFAULT ((0)) FOR [Excluido]
GO
ALTER TABLE [dbo].[Artista] ADD  DEFAULT ((0)) FOR [Seguidor]
GO
ALTER TABLE [dbo].[Artista] ADD  DEFAULT ((0)) FOR [Visualicao]
GO
ALTER TABLE [dbo].[Artista_Seguidor] ADD  DEFAULT (getdate()) FOR [SeguidoEm]
GO
ALTER TABLE [dbo].[Favorito] ADD  DEFAULT (getdate()) FOR [DataCurtida]
GO
ALTER TABLE [dbo].[Historico_Reproducao] ADD  DEFAULT (getdate()) FOR [ReproduzidoEm]
GO
ALTER TABLE [dbo].[Historico_Reproducao] ADD  DEFAULT ((1)) FOR [Concluida]
GO
ALTER TABLE [dbo].[Musica] ADD  DEFAULT ((0)) FOR [Excluido]
GO
ALTER TABLE [dbo].[Ouvinte] ADD  DEFAULT ((0)) FOR [EmailVerif]
GO
ALTER TABLE [dbo].[Playlist] ADD  DEFAULT ((1)) FOR [Publica]
GO
ALTER TABLE [dbo].[Playlist] ADD  DEFAULT (getdate()) FOR [DataCriacao]
GO
ALTER TABLE [dbo].[Playlist] ADD  DEFAULT ((0)) FOR [Excluido]
GO
ALTER TABLE [dbo].[Playlist_Musica] ADD  DEFAULT (getdate()) FOR [DataAdicao]
GO
ALTER TABLE [dbo].[Playlist_Salva] ADD  DEFAULT (getdate()) FOR [SalvaEm]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT ('') FOR [Senha]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT (getdate()) FOR [DataCadastro]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT ((0)) FOR [Excluido]
GO
ALTER TABLE [dbo].[Album]  WITH CHECK ADD  CONSTRAINT [FK_Album_Artista] FOREIGN KEY([IdArtista])
REFERENCES [dbo].[Artista] ([IdArtista])
GO
ALTER TABLE [dbo].[Album] CHECK CONSTRAINT [FK_Album_Artista]
GO
ALTER TABLE [dbo].[Album_Musica]  WITH CHECK ADD  CONSTRAINT [FK_AlbumMusica_Album] FOREIGN KEY([IdAlbum])
REFERENCES [dbo].[Album] ([IdAlbum])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Album_Musica] CHECK CONSTRAINT [FK_AlbumMusica_Album]
GO
ALTER TABLE [dbo].[Album_Musica]  WITH CHECK ADD  CONSTRAINT [FK_AlbumMusica_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Album_Musica] CHECK CONSTRAINT [FK_AlbumMusica_Musica]
GO
ALTER TABLE [dbo].[Artista]  WITH CHECK ADD  CONSTRAINT [FK_Artista_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Artista] CHECK CONSTRAINT [FK_Artista_Usuario]
GO
ALTER TABLE [dbo].[Artista_Seguidor]  WITH CHECK ADD  CONSTRAINT [FK_ArtistaSeguidor_Artista] FOREIGN KEY([IdArtista])
REFERENCES [dbo].[Artista] ([IdArtista])
GO
ALTER TABLE [dbo].[Artista_Seguidor] CHECK CONSTRAINT [FK_ArtistaSeguidor_Artista]
GO
ALTER TABLE [dbo].[Artista_Seguidor]  WITH CHECK ADD  CONSTRAINT [FK_ArtistaSeguidor_Ouvinte] FOREIGN KEY([IdOuvinte])
REFERENCES [dbo].[Ouvinte] ([IdOuvinte])
GO
ALTER TABLE [dbo].[Artista_Seguidor] CHECK CONSTRAINT [FK_ArtistaSeguidor_Ouvinte]
GO
ALTER TABLE [dbo].[Assinatura]  WITH CHECK ADD  CONSTRAINT [FK_Assinatura_Plano] FOREIGN KEY([IdPlano])
REFERENCES [dbo].[Plano] ([IdPlano])
GO
ALTER TABLE [dbo].[Assinatura] CHECK CONSTRAINT [FK_Assinatura_Plano]
GO
ALTER TABLE [dbo].[Assinatura]  WITH CHECK ADD  CONSTRAINT [FK_Assinatura_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Assinatura] CHECK CONSTRAINT [FK_Assinatura_Usuario]
GO
ALTER TABLE [dbo].[Favorito]  WITH CHECK ADD  CONSTRAINT [FK_Favorito_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Favorito] CHECK CONSTRAINT [FK_Favorito_Musica]
GO
ALTER TABLE [dbo].[Favorito]  WITH CHECK ADD  CONSTRAINT [FK_Favorito_Ouvinte] FOREIGN KEY([IdOuvinte])
REFERENCES [dbo].[Ouvinte] ([IdOuvinte])
GO
ALTER TABLE [dbo].[Favorito] CHECK CONSTRAINT [FK_Favorito_Ouvinte]
GO
ALTER TABLE [dbo].[Historico_Musica]  WITH CHECK ADD  CONSTRAINT [FK_HistoricoMusica_Historico] FOREIGN KEY([IdHistorico])
REFERENCES [dbo].[Historico_Reproducao] ([IdHistorico])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Historico_Musica] CHECK CONSTRAINT [FK_HistoricoMusica_Historico]
GO
ALTER TABLE [dbo].[Historico_Musica]  WITH CHECK ADD  CONSTRAINT [FK_HistoricoMusica_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Historico_Musica] CHECK CONSTRAINT [FK_HistoricoMusica_Musica]
GO
ALTER TABLE [dbo].[Historico_Reproducao]  WITH CHECK ADD  CONSTRAINT [FK_Historico_Status] FOREIGN KEY([IdStatus])
REFERENCES [dbo].[Status] ([IdStatus])
GO
ALTER TABLE [dbo].[Historico_Reproducao] CHECK CONSTRAINT [FK_Historico_Status]
GO
ALTER TABLE [dbo].[Historico_Reproducao]  WITH CHECK ADD  CONSTRAINT [FK_Historico_Usuario] FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Historico_Reproducao] CHECK CONSTRAINT [FK_Historico_Usuario]
GO
ALTER TABLE [dbo].[Letra]  WITH CHECK ADD  CONSTRAINT [FK_Letra_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Letra] CHECK CONSTRAINT [FK_Letra_Musica]
GO
ALTER TABLE [dbo].[Musica]  WITH CHECK ADD  CONSTRAINT [FK_Musica_Genero] FOREIGN KEY([IdGenero])
REFERENCES [dbo].[Genero] ([IdGenero])
GO
ALTER TABLE [dbo].[Musica] CHECK CONSTRAINT [FK_Musica_Genero]
GO
ALTER TABLE [dbo].[Musica_Artista]  WITH CHECK ADD  CONSTRAINT [FK_MusicaArtista_Artista] FOREIGN KEY([IdArtista])
REFERENCES [dbo].[Artista] ([IdArtista])
GO
ALTER TABLE [dbo].[Musica_Artista] CHECK CONSTRAINT [FK_MusicaArtista_Artista]
GO
ALTER TABLE [dbo].[Musica_Artista]  WITH CHECK ADD  CONSTRAINT [FK_MusicaArtista_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Musica_Artista] CHECK CONSTRAINT [FK_MusicaArtista_Musica]
GO
ALTER TABLE [dbo].[Ouvinte]  WITH CHECK ADD  CONSTRAINT [FK_Ouvinte_Usuario] FOREIGN KEY([IdOuvinte])
REFERENCES [dbo].[Usuario] ([IdUsuario])
GO
ALTER TABLE [dbo].[Ouvinte] CHECK CONSTRAINT [FK_Ouvinte_Usuario]
GO
ALTER TABLE [dbo].[Playlist]  WITH CHECK ADD  CONSTRAINT [FK_Playlist_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Playlist] CHECK CONSTRAINT [FK_Playlist_Musica]
GO
ALTER TABLE [dbo].[Playlist]  WITH CHECK ADD  CONSTRAINT [FK_Playlist_Ouvinte] FOREIGN KEY([IdOuvinte])
REFERENCES [dbo].[Ouvinte] ([IdOuvinte])
GO
ALTER TABLE [dbo].[Playlist] CHECK CONSTRAINT [FK_Playlist_Ouvinte]
GO
ALTER TABLE [dbo].[Playlist_Musica]  WITH CHECK ADD  CONSTRAINT [FK_PlaylistMusica_Musica] FOREIGN KEY([IdMusica])
REFERENCES [dbo].[Musica] ([IdMusica])
GO
ALTER TABLE [dbo].[Playlist_Musica] CHECK CONSTRAINT [FK_PlaylistMusica_Musica]
GO
ALTER TABLE [dbo].[Playlist_Musica]  WITH CHECK ADD  CONSTRAINT [FK_PlaylistMusica_Playlist] FOREIGN KEY([IdPlaylist])
REFERENCES [dbo].[Playlist] ([IdPlaylist])
GO
ALTER TABLE [dbo].[Playlist_Musica] CHECK CONSTRAINT [FK_PlaylistMusica_Playlist]
GO
ALTER TABLE [dbo].[Playlist_Salva]  WITH CHECK ADD  CONSTRAINT [FK_PlaylistSalva_Ouvinte] FOREIGN KEY([IdOuvinte])
REFERENCES [dbo].[Ouvinte] ([IdOuvinte])
GO
ALTER TABLE [dbo].[Playlist_Salva] CHECK CONSTRAINT [FK_PlaylistSalva_Ouvinte]
GO
ALTER TABLE [dbo].[Playlist_Salva]  WITH CHECK ADD  CONSTRAINT [FK_PlaylistSalva_Playlist] FOREIGN KEY([IdPlaylist])
REFERENCES [dbo].[Playlist] ([IdPlaylist])
GO
ALTER TABLE [dbo].[Playlist_Salva] CHECK CONSTRAINT [FK_PlaylistSalva_Playlist]
GO
