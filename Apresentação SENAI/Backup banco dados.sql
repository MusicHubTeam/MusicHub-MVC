USE [MusicHubDB]
GO
SET IDENTITY_INSERT [dbo].[Usuario] ON 

INSERT [dbo].[Usuario] ([IdUsuario], [Nome], [Email], [Senha], [DataCadastro], [PaisOrigem], [CaminhoFotoPerfil], [Excluido], [Nif]) VALUES (1, N'Kelvin Mazeika', N'kelvin@gmail.com', N'AQAAAAIAAYagAAAAEDb7IkHecIn+xS92z4qcVN16P1eqppnlny3oKUVpmXeKOFzMwvVTNaCRvVUlC1TxdQ==', CAST(N'2026-12-11T21:25:32.627' AS DateTime), N'AU', N'/imgs/usuarios/72cdaceb-ebf1-4074-a8b7-bd34c996c481.jpg', 0, NULL)
INSERT [dbo].[Usuario] ([IdUsuario], [Nome], [Email], [Senha], [DataCadastro], [PaisOrigem], [CaminhoFotoPerfil], [Excluido], [Nif]) VALUES (2, N'Dr4vil soq adm', N'dr4vil@musichub.com', N'AQAAAAIAAYagAAAAEGv1Xma0Xuz1/ZOFHOWjASLQHBcsZDPH8Roy+O7deuEp0u0bLbEsAVWeGBfJkQ+p8g==', CAST(N'2026-12-11T21:39:31.117' AS DateTime), N'BM', N'/imgs/usuarios/fcf704ae-e1a1-4d84-8b71-5a8d1b9a1374.jpeg', 0, N'100000001')
INSERT [dbo].[Usuario] ([IdUsuario], [Nome], [Email], [Senha], [DataCadastro], [PaisOrigem], [CaminhoFotoPerfil], [Excluido], [Nif]) VALUES (3, N'Daniel', N'daniel@gmail.com', N'AQAAAAIAAYagAAAAEO0yjcuEVJH+ltQM9N5NyShoRy2VIKXSG94oMqW6su2dTav0rliBXKJx1l4rMdpcZw==', CAST(N'2026-12-12T12:49:02.507' AS DateTime), N'BR', NULL, 0, NULL)
INSERT [dbo].[Usuario] ([IdUsuario], [Nome], [Email], [Senha], [DataCadastro], [PaisOrigem], [CaminhoFotoPerfil], [Excluido], [Nif]) VALUES (4, N'Karina', N'karina@gmail.com', N'AQAAAAIAAYagAAAAEKacQHbXPKF5am/MI5jj+2ZYA80ZuX9JX1gksqzj4OtLSPlhlILYbxau4A5lEkWdig==', CAST(N'2026-12-12T19:23:59.210' AS DateTime), N'BR', NULL, 0, NULL)
SET IDENTITY_INSERT [dbo].[Usuario] OFF
GO
SET IDENTITY_INSERT [dbo].[Status] ON 

INSERT [dbo].[Status] ([IdStatus], [Descricao]) VALUES (1, N'Reproduzida')
SET IDENTITY_INSERT [dbo].[Status] OFF
GO
SET IDENTITY_INSERT [dbo].[Historico_Reproducao] ON 

INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (1, 2, 1, CAST(N'2026-12-12T02:45:34.267' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (2, 2, 1, CAST(N'2026-12-12T02:46:37.587' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (3, 2, 1, CAST(N'2026-12-12T12:47:24.193' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (4, 3, 1, CAST(N'2026-12-12T12:49:18.167' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (5, 2, 1, CAST(N'2026-12-12T19:22:21.067' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (6, 4, 1, CAST(N'2026-12-12T19:24:38.347' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (7, 4, 1, CAST(N'2026-12-12T19:25:12.270' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (8, 2, 1, CAST(N'2026-12-12T19:28:57.200' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (9, 2, 1, CAST(N'2026-12-12T22:32:04.720' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (10, 2, 1, CAST(N'2026-12-12T22:32:51.923' AS DateTime), 1)
INSERT [dbo].[Historico_Reproducao] ([IdHistorico], [IdUsuario], [IdStatus], [ReproduzidoEm], [Concluida]) VALUES (11, 2, 1, CAST(N'2026-12-14T12:50:54.447' AS DateTime), 1)
SET IDENTITY_INSERT [dbo].[Historico_Reproducao] OFF
GO
SET IDENTITY_INSERT [dbo].[Genero] ON 

INSERT [dbo].[Genero] ([IdGenero], [Nome]) VALUES (4, N'Eletrônica')
INSERT [dbo].[Genero] ([IdGenero], [Nome]) VALUES (2, N'MPB')
INSERT [dbo].[Genero] ([IdGenero], [Nome]) VALUES (3, N'Pop')
INSERT [dbo].[Genero] ([IdGenero], [Nome]) VALUES (1, N'Rock Alternativo')
SET IDENTITY_INSERT [dbo].[Genero] OFF
GO
SET IDENTITY_INSERT [dbo].[Musica] ON 

INSERT [dbo].[Musica] ([IdMusica], [IdGenero], [Titulo], [CapaUrl], [DataLancamento], [DuracaoSeg], [Excluido], [CaminhoAudio]) VALUES (1, 4, N'Fearless Pt.II', N'/imgs/capas/58c4be4a-7379-428a-be02-e584825a06ba.png', CAST(N'2009-08-09T00:00:00.000' AS DateTime), CAST(N'00:03:14' AS Time), 0, N'/audio/407eb2d3-6fdf-4b39-a644-3eda850aa16d.mp3')
INSERT [dbo].[Musica] ([IdMusica], [IdGenero], [Titulo], [CapaUrl], [DataLancamento], [DuracaoSeg], [Excluido], [CaminhoAudio]) VALUES (2, 4, N'Afterglow', N'/imgs/capas/6084ebc3-6350-4ff5-8e16-f8714bff0d99.jpg', CAST(N'2022-10-02T00:00:00.000' AS DateTime), CAST(N'00:06:00' AS Time), 0, N'/audio/9ef9054a-a0a1-42b3-a7e5-c4bc891b8bc2.mp3')
SET IDENTITY_INSERT [dbo].[Musica] OFF
GO
SET IDENTITY_INSERT [dbo].[Artista] ON 

INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (1, N'12345678', N'Taylor Swift', CAST(N'2000-10-01T00:00:00.000' AS DateTime), NULL, 0, N'La ele', 1, 0, 0, NULL, NULL, NULL)
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (3, N'21412444', N'teste', CAST(N'2000-02-02T00:00:00.000' AS DateTime), N'DC489A013F', 0, N'sdasd', 1, 1, 6, N'/imgs/banners-artistas/0be2a046-e0c3-4608-accb-49088c128884.jpg', NULL, NULL)
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (4, N'12345679', N'Taylor Swift', CAST(N'1989-12-13T00:00:00.000' AS DateTime), N'D9CF11BEF5', 0, N'Taylor Alison Swift é uma cantora, compositora, produtora musical, diretora e empresária norte-americana, considerada uma das artistas mais influentes e bem-sucedidas da história da música.', 0, 0, 0, N'/imgs/banners-artistas/3aa0306b-733a-4ec8-b3df-d1081058704a.jpg', NULL, N'/imgs/fotos-artistas/9363d246-5dd9-4f61-bec6-2bed5254a911.jpg')
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (5, N'10000001', N'NBSPLV', CAST(N'1998-01-28T00:00:00.000' AS DateTime), N'C8F715FFCC', 0, N'NBSPLV (nome artístico de Egor Aleksandrovich Popov) é um produtor musical e compositor russo de música eletrônica, conhecido por suas faixas de witch house, wave e ambient, como o sucesso viral "The Lost Soul Down".', 0, 1, 5, N'/imgs/banners-artistas/28464c99-63bf-4697-99de-2cb85954c9c8.jpg', NULL, N'/imgs/fotos-artistas/421f117d-4396-408c-b27a-bd0521914904.jpg')
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (6, N'10000002', N'The Weeknd', CAST(N'1990-02-16T00:00:00.000' AS DateTime), N'32F397938D', 0, N'The Weeknd (nome artístico de Abel Makkonen Tesfaye) é um cantor, compositor, produtor musical e ator canadense, amplamente reconhecido por sua versatilidade sonora e por redefinir o pop e o R&B contemporâneos com sucessos globais como "Blinding Lights" e "Starboy".', 0, 1, 0, N'/imgs/banners-artistas/01609927-3f2d-4667-a803-4128643a28c7.png', NULL, N'/imgs/fotos-artistas/52541095-cfc6-412e-9924-8038ca22a615.jpg')
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (7, N'10000003', N'Frank Ocean', CAST(N'1987-10-28T00:00:00.000' AS DateTime), N'8635BA2041', 0, N'Frank Ocean (nascido Christopher Edwin Breaux) é um cantor, compositor e produtor musical norte-americano, amplamente aclamado por sua abordagem vanguardista e experimental no R&B contemporâneo, com álbuns influentes como Channel Orange e Blonde.', 0, 0, 0, N'/imgs/banners-artistas/9dc5bd21-a928-48aa-9aa5-f0ee3afecea7.jpg', NULL, N'/imgs/fotos-artistas/8c7756a6-a8f6-45f0-9203-f39913db232b.jpg')
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (8, N'10000004', N'Billie Eilish', CAST(N'2001-12-18T00:00:00.000' AS DateTime), N'CC64EED812', 0, N'Billie Eilish (nascida Billie Eilish Pirate Baird O''Connell) é uma cantora, compositora e diretora norte-americana, considerada uma das principais vozes do pop alternativo moderno e vencedora de múltiplos prêmios Grammy e Oscar com sucessos como "bad guy" e "What Was I Made For?".', 0, 1, 0, N'/imgs/banners-artistas/2e3d86db-b76d-4d0f-834b-1de4ac9d3772.jpg', NULL, N'/imgs/fotos-artistas/ff992962-9172-4893-9481-442081adbc2c.jpg')
INSERT [dbo].[Artista] ([IdArtista], [CAEIPI], [NomeArtistico], [DataNasc], [CodVerifEmail], [EmailVerif], [Biografia], [Excluido], [Seguidor], [Visualicao], [CaminhoBanner], [IdUsuario], [CaminhoFoto]) VALUES (9, N'10000005', N'Drake', CAST(N'1986-10-24T00:00:00.000' AS DateTime), N'3377189C9C', 0, N'Drake (nome artístico de Aubrey Drake Graham) é um rapper, cantor, compositor, produtor executivo e ator canadense, amplamente reconhecido como uma das figuras mais influentes e comercialmente bem-sucedidas da história do hip-hop e do pop contemporâneo, com sucessos como "God''s Plan" e "One Dance".', 0, 1, 0, N'/imgs/banners-artistas/f0ecb5ea-f6a1-4119-b768-d7c6b1569c50.jpg', NULL, N'/imgs/fotos-artistas/a546544d-6591-44b8-ab09-0a0f1e1ad3cd.jpg')
SET IDENTITY_INSERT [dbo].[Artista] OFF
GO
INSERT [dbo].[Musica_Artista] ([IdMusica], [IdArtista], [TipoParticipacao]) VALUES (1, 3, N'Principal')
INSERT [dbo].[Musica_Artista] ([IdMusica], [IdArtista], [TipoParticipacao]) VALUES (2, 5, N'Principal')
GO
INSERT [dbo].[Ouvinte] ([IdOuvinte], [Celular], [DataNasc], [CodVerifEmail], [EmailVerif]) VALUES (1, NULL, NULL, NULL, 0)
INSERT [dbo].[Ouvinte] ([IdOuvinte], [Celular], [DataNasc], [CodVerifEmail], [EmailVerif]) VALUES (2, NULL, NULL, NULL, 0)
GO
INSERT [dbo].[Artista_Seguidor] ([IdArtista], [IdOuvinte], [SeguidoEm]) VALUES (3, 2, CAST(N'2026-12-12T03:20:16.460' AS DateTime))
INSERT [dbo].[Artista_Seguidor] ([IdArtista], [IdOuvinte], [SeguidoEm]) VALUES (5, 2, CAST(N'2026-12-12T12:47:46.407' AS DateTime))
INSERT [dbo].[Artista_Seguidor] ([IdArtista], [IdOuvinte], [SeguidoEm]) VALUES (6, 2, CAST(N'2026-12-12T19:46:17.897' AS DateTime))
INSERT [dbo].[Artista_Seguidor] ([IdArtista], [IdOuvinte], [SeguidoEm]) VALUES (8, 2, CAST(N'2026-12-12T12:46:33.600' AS DateTime))
INSERT [dbo].[Artista_Seguidor] ([IdArtista], [IdOuvinte], [SeguidoEm]) VALUES (9, 2, CAST(N'2026-12-14T12:52:09.300' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[Album] ON 

INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (1, 9, N'ICEMAN', N'/imgs/capas/ee7ffa78-2622-4ee5-9be2-829fec6c3632.jpg', CAST(N'2026-05-15T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (2, 8, N'HIT ME HARD AND SOFT', N'/imgs/capas/b1d906f2-1c28-4406-b6d8-808c4dc7fc55.jpg', CAST(N'2024-05-17T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (3, 7, N'blond', N'/imgs/capas/6dcbecfe-85d3-4df4-b54c-424ecae620c7.jpg', CAST(N'2016-08-20T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (4, 5, N'Perfect Decision', N'/imgs/capas/7207fe6d-3c34-4aed-a069-e483790167b1.jpg', CAST(N'2026-02-20T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (5, 4, N'The Life of a Showgirl: The Encore', N'/imgs/capas/93429107-8d6a-4238-b1e0-20256249ee04.jpg', CAST(N'2026-09-02T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (6, 6, N'Hurry Up Tomorrow', N'/imgs/capas/fa610434-80bb-436e-9cd3-9436f2dbd0ab.jpg', CAST(N'2025-01-31T00:00:00.000' AS DateTime), 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (7, 9, N'Maid of Honour', N'/imgs/capas/456e4ac4-5fd7-4cc3-8c3b-a46c2a1ddd12.jpg', NULL, 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (8, 9, N'Views', N'/imgs/capas/6bd916fb-9d23-47ce-95bd-a13b3b3c76d5.jpg', NULL, 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (9, 9, N'More Life', N'/imgs/capas/0ac13662-a01b-431b-bc9a-293af605d4cc.jpg', NULL, 0)
INSERT [dbo].[Album] ([IdAlbum], [IdArtista], [Titulo], [CapaUrl], [DataLancamento], [Excluido]) VALUES (10, 9, N'Nothing Was The Same', N'/imgs/capas/54d34e0c-60ea-4713-af33-088e9da023b6.jpg', NULL, 0)
SET IDENTITY_INSERT [dbo].[Album] OFF
GO
SET IDENTITY_INSERT [dbo].[Playlist] ON 

INSERT [dbo].[Playlist] ([IdPlaylist], [IdOuvinte], [IdMusica], [Titulo], [Publica], [CaminhoImagemCapa], [DataCriacao], [Excluido]) VALUES (1, 2, NULL, N'Fearless Pt.II', 1, N'/imgs/capas/d06ae57e-1790-4037-b398-c0126f866c11.png', CAST(N'2026-12-12T01:31:07.350' AS DateTime), 1)
SET IDENTITY_INSERT [dbo].[Playlist] OFF
GO
INSERT [dbo].[Playlist_Salva] ([IdPlaylist], [IdOuvinte], [SalvaEm]) VALUES (1, 1, CAST(N'2026-12-12T19:38:34.500' AS DateTime))
GO
SET IDENTITY_INSERT [dbo].[Favorito] ON 

INSERT [dbo].[Favorito] ([IdFav], [IdOuvinte], [IdMusica], [CapaUrl], [DataCurtida]) VALUES (3, 2, 2, NULL, CAST(N'2026-12-12T12:47:26.423' AS DateTime))
INSERT [dbo].[Favorito] ([IdFav], [IdOuvinte], [IdMusica], [CapaUrl], [DataCurtida]) VALUES (4, 2, 1, NULL, CAST(N'2026-12-12T19:27:58.127' AS DateTime))
INSERT [dbo].[Favorito] ([IdFav], [IdOuvinte], [IdMusica], [CapaUrl], [DataCurtida]) VALUES (5, 1, 2, NULL, CAST(N'2026-12-12T19:38:25.490' AS DateTime))
INSERT [dbo].[Favorito] ([IdFav], [IdOuvinte], [IdMusica], [CapaUrl], [DataCurtida]) VALUES (6, 1, 1, NULL, CAST(N'2026-12-12T19:38:49.077' AS DateTime))
SET IDENTITY_INSERT [dbo].[Favorito] OFF
GO
INSERT [dbo].[Playlist_Musica] ([IdMusica], [IdPlaylist], [OrdemFaixa], [DataAdicao]) VALUES (1, 1, 1, CAST(N'2026-12-12' AS Date))
INSERT [dbo].[Playlist_Musica] ([IdMusica], [IdPlaylist], [OrdemFaixa], [DataAdicao]) VALUES (2, 1, 2, CAST(N'2026-12-12' AS Date))
GO
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (1, 1, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (2, 1, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (3, 2, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (4, 1, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (5, 2, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (6, 1, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (7, 2, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (8, 1, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (9, 2, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (10, 2, 1)
INSERT [dbo].[Historico_Musica] ([IdHistorico], [IdMusica], [OrdemReproducao]) VALUES (11, 1, 1)
GO
INSERT [dbo].[Album_Musica] ([IdAlbum], [IdMusica], [OrdemFaixa]) VALUES (4, 2, 1)
GO
