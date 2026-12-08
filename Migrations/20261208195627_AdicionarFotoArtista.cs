using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicHub.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarFotoArtista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artista",
                columns: table => new
                {
                    IdArtista = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaminhoFoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CAEIPI = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    NomeArtistico = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    DataNasc = table.Column<DateTime>(type: "datetime", nullable: true),
                    CodVerifEmail = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    EmailVerif = table.Column<bool>(type: "bit", nullable: false),
                    Biografia = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: true),
                    Excluido = table.Column<bool>(type: "bit", nullable: false),
                    Seguidor = table.Column<int>(type: "int", nullable: false),
                    Visualicao = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Artista__0A2C1925754BDC94", x => x.IdArtista);
                });

            migrationBuilder.CreateTable(
                name: "Genero",
                columns: table => new
                {
                    IdGenero = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Genero__0F8349889EA46FA7", x => x.IdGenero);
                });

            migrationBuilder.CreateTable(
                name: "Plano",
                columns: table => new
                {
                    IdPlano = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    Preco = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    SemAnuncios = table.Column<bool>(type: "bit", nullable: false),
                    ModoOffline = table.Column<bool>(type: "bit", nullable: false),
                    CaminhoImagem = table.Column<string>(type: "varchar(2000)", unicode: false, maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Plano__4C970C546C35DAF0", x => x.IdPlano);
                });

            migrationBuilder.CreateTable(
                name: "Status",
                columns: table => new
                {
                    IdStatus = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descricao = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Status__B450643AF84FDE72", x => x.IdStatus);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    PaisOrigem = table.Column<string>(type: "varchar(2)", unicode: false, maxLength: 2, nullable: true),
                    CaminhoFotoPerfil = table.Column<string>(type: "varchar(2000)", unicode: false, maxLength: 2000, nullable: true),
                    Excluido = table.Column<bool>(type: "bit", nullable: false),
                    Senha = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Usuario__5B65BF97A280CDAB", x => x.IdUsuario);
                });

            migrationBuilder.CreateTable(
                name: "Album",
                columns: table => new
                {
                    IdAlbum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdArtista = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CapaUrl = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    DataLancamento = table.Column<DateTime>(type: "datetime", nullable: true),
                    Excluido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Album__BF9C2A22EFAB64A2", x => x.IdAlbum);
                    table.ForeignKey(
                        name: "FK_Album_Artista",
                        column: x => x.IdArtista,
                        principalTable: "Artista",
                        principalColumn: "IdArtista");
                });

            migrationBuilder.CreateTable(
                name: "Musica",
                columns: table => new
                {
                    IdMusica = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdGenero = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    CapaUrl = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    DataLancamento = table.Column<DateTime>(type: "datetime", nullable: true),
                    DuracaoSeg = table.Column<TimeOnly>(type: "time(0)", precision: 0, nullable: true),
                    Excluido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Musica__F026ACA76756B596", x => x.IdMusica);
                    table.ForeignKey(
                        name: "FK_Musica_Genero",
                        column: x => x.IdGenero,
                        principalTable: "Genero",
                        principalColumn: "IdGenero");
                });

            migrationBuilder.CreateTable(
                name: "Assinatura",
                columns: table => new
                {
                    IdAssinatura = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdPlano = table.Column<int>(type: "int", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "datetime", nullable: false),
                    DataFinal = table.Column<DateTime>(type: "datetime", nullable: true),
                    Status = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Assinatu__8017D889A5137CB6", x => x.IdAssinatura);
                    table.ForeignKey(
                        name: "FK_Assinatura_Plano",
                        column: x => x.IdPlano,
                        principalTable: "Plano",
                        principalColumn: "IdPlano");
                    table.ForeignKey(
                        name: "FK_Assinatura_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Historico_Reproducao",
                columns: table => new
                {
                    IdHistorico = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdStatus = table.Column<int>(type: "int", nullable: false),
                    ReproduzidoEm = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    Concluida = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Historic__9CC7EBF35F516766", x => x.IdHistorico);
                    table.ForeignKey(
                        name: "FK_Historico_Status",
                        column: x => x.IdStatus,
                        principalTable: "Status",
                        principalColumn: "IdStatus");
                    table.ForeignKey(
                        name: "FK_Historico_Usuario",
                        column: x => x.IdUsuario,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Ouvinte",
                columns: table => new
                {
                    IdOuvinte = table.Column<int>(type: "int", nullable: false),
                    Celular = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    DataNasc = table.Column<DateTime>(type: "datetime", nullable: true),
                    CodVerifEmail = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    EmailVerif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ouvinte__FD677C5E28A324ED", x => x.IdOuvinte);
                    table.ForeignKey(
                        name: "FK_Ouvinte_Usuario",
                        column: x => x.IdOuvinte,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario");
                });

            migrationBuilder.CreateTable(
                name: "Album_Musica",
                columns: table => new
                {
                    IdAlbum = table.Column<int>(type: "int", nullable: false),
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    OrdemFaixa = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Album_Mu__D09E40E86B295FEB", x => new { x.IdAlbum, x.IdMusica });
                    table.ForeignKey(
                        name: "FK_AlbumMusica_Album",
                        column: x => x.IdAlbum,
                        principalTable: "Album",
                        principalColumn: "IdAlbum",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AlbumMusica_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Letra",
                columns: table => new
                {
                    IdLetra = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    TextoLetra = table.Column<string>(type: "varchar(3000)", unicode: false, maxLength: 3000, nullable: true),
                    Idioma = table.Column<string>(type: "char(3)", unicode: false, fixedLength: true, maxLength: 3, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Letra__BA673C30CDBD74C4", x => x.IdLetra);
                    table.ForeignKey(
                        name: "FK_Letra_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                });

            migrationBuilder.CreateTable(
                name: "Musica_Artista",
                columns: table => new
                {
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    IdArtista = table.Column<int>(type: "int", nullable: false),
                    TipoParticipacao = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Musica_A__B0846D352E60CA90", x => new { x.IdMusica, x.IdArtista });
                    table.ForeignKey(
                        name: "FK_MusicaArtista_Artista",
                        column: x => x.IdArtista,
                        principalTable: "Artista",
                        principalColumn: "IdArtista");
                    table.ForeignKey(
                        name: "FK_MusicaArtista_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                });

            migrationBuilder.CreateTable(
                name: "Historico_Musica",
                columns: table => new
                {
                    IdHistorico = table.Column<int>(type: "int", nullable: false),
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    OrdemReproducao = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Historic__F3C58139D5C63327", x => new { x.IdHistorico, x.IdMusica });
                    table.ForeignKey(
                        name: "FK_HistoricoMusica_Historico",
                        column: x => x.IdHistorico,
                        principalTable: "Historico_Reproducao",
                        principalColumn: "IdHistorico",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistoricoMusica_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                });

            migrationBuilder.CreateTable(
                name: "Favorito",
                columns: table => new
                {
                    IdFav = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOuvinte = table.Column<int>(type: "int", nullable: false),
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    CapaUrl = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    DataCurtida = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Favorito__0FE27A17281CA523", x => x.IdFav);
                    table.ForeignKey(
                        name: "FK_Favorito_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                    table.ForeignKey(
                        name: "FK_Favorito_Ouvinte",
                        column: x => x.IdOuvinte,
                        principalTable: "Ouvinte",
                        principalColumn: "IdOuvinte");
                });

            migrationBuilder.CreateTable(
                name: "Playlist",
                columns: table => new
                {
                    IdPlaylist = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOuvinte = table.Column<int>(type: "int", nullable: false),
                    IdMusica = table.Column<int>(type: "int", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Publica = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CaminhoImagemCapa = table.Column<string>(type: "varchar(2000)", unicode: false, maxLength: 2000, nullable: true),
                    DataCriacao = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(getdate())"),
                    Excluido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Playlist__72ACF23BCC1423D7", x => x.IdPlaylist);
                    table.ForeignKey(
                        name: "FK_Playlist_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                    table.ForeignKey(
                        name: "FK_Playlist_Ouvinte",
                        column: x => x.IdOuvinte,
                        principalTable: "Ouvinte",
                        principalColumn: "IdOuvinte");
                });

            migrationBuilder.CreateTable(
                name: "Playlist_Musica",
                columns: table => new
                {
                    IdMusica = table.Column<int>(type: "int", nullable: false),
                    IdPlaylist = table.Column<int>(type: "int", nullable: false),
                    OrdemFaixa = table.Column<int>(type: "int", nullable: true),
                    DataAdicao = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Playlist__570C6384EBFCA625", x => new { x.IdMusica, x.IdPlaylist });
                    table.ForeignKey(
                        name: "FK_PlaylistMusica_Musica",
                        column: x => x.IdMusica,
                        principalTable: "Musica",
                        principalColumn: "IdMusica");
                    table.ForeignKey(
                        name: "FK_PlaylistMusica_Playlist",
                        column: x => x.IdPlaylist,
                        principalTable: "Playlist",
                        principalColumn: "IdPlaylist");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Album_IdArtista",
                table: "Album",
                column: "IdArtista");

            migrationBuilder.CreateIndex(
                name: "IX_Album_Musica_IdMusica",
                table: "Album_Musica",
                column: "IdMusica");

            migrationBuilder.CreateIndex(
                name: "UQ__Artista__7584A7F091C3DC54",
                table: "Artista",
                column: "CodVerifEmail",
                unique: true,
                filter: "[CodVerifEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ__Artista__AD451EE5D8E092B1",
                table: "Artista",
                column: "CAEIPI",
                unique: true,
                filter: "[CAEIPI] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Assinatura_IdPlano",
                table: "Assinatura",
                column: "IdPlano");

            migrationBuilder.CreateIndex(
                name: "IX_Assinatura_IdUsuario",
                table: "Assinatura",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Favorito_IdMusica",
                table: "Favorito",
                column: "IdMusica");

            migrationBuilder.CreateIndex(
                name: "IX_Favorito_IdOuvinte",
                table: "Favorito",
                column: "IdOuvinte");

            migrationBuilder.CreateIndex(
                name: "UQ__Genero__7D8FE3B2A71475F3",
                table: "Genero",
                column: "Nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Historico_Musica_IdMusica",
                table: "Historico_Musica",
                column: "IdMusica");

            migrationBuilder.CreateIndex(
                name: "IX_Historico_Reproducao_IdStatus",
                table: "Historico_Reproducao",
                column: "IdStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Historico_Reproducao_IdUsuario",
                table: "Historico_Reproducao",
                column: "IdUsuario");

            migrationBuilder.CreateIndex(
                name: "IX_Letra_IdMusica",
                table: "Letra",
                column: "IdMusica");

            migrationBuilder.CreateIndex(
                name: "IX_Musica_IdGenero",
                table: "Musica",
                column: "IdGenero");

            migrationBuilder.CreateIndex(
                name: "IX_Musica_Artista_IdArtista",
                table: "Musica_Artista",
                column: "IdArtista");

            migrationBuilder.CreateIndex(
                name: "UQ__Ouvinte__0E9B6C3BE43ED888",
                table: "Ouvinte",
                column: "Celular",
                unique: true,
                filter: "[Celular] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UQ__Ouvinte__7584A7F0FF580FEF",
                table: "Ouvinte",
                column: "CodVerifEmail",
                unique: true,
                filter: "[CodVerifEmail] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Playlist_IdMusica",
                table: "Playlist",
                column: "IdMusica");

            migrationBuilder.CreateIndex(
                name: "IX_Playlist_IdOuvinte",
                table: "Playlist",
                column: "IdOuvinte");

            migrationBuilder.CreateIndex(
                name: "IX_Playlist_Musica_IdPlaylist",
                table: "Playlist_Musica",
                column: "IdPlaylist");

            migrationBuilder.CreateIndex(
                name: "UQ__Usuario__A9D1053417780766",
                table: "Usuario",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Album_Musica");

            migrationBuilder.DropTable(
                name: "Assinatura");

            migrationBuilder.DropTable(
                name: "Favorito");

            migrationBuilder.DropTable(
                name: "Historico_Musica");

            migrationBuilder.DropTable(
                name: "Letra");

            migrationBuilder.DropTable(
                name: "Musica_Artista");

            migrationBuilder.DropTable(
                name: "Playlist_Musica");

            migrationBuilder.DropTable(
                name: "Album");

            migrationBuilder.DropTable(
                name: "Plano");

            migrationBuilder.DropTable(
                name: "Historico_Reproducao");

            migrationBuilder.DropTable(
                name: "Playlist");

            migrationBuilder.DropTable(
                name: "Artista");

            migrationBuilder.DropTable(
                name: "Status");

            migrationBuilder.DropTable(
                name: "Musica");

            migrationBuilder.DropTable(
                name: "Ouvinte");

            migrationBuilder.DropTable(
                name: "Genero");

            migrationBuilder.DropTable(
                name: "Usuario");
        }
    }
}
