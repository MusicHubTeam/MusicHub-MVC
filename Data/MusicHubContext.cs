using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHub.Models;

namespace MusicHub.Data;

public partial class MusicHubContext : DbContext
{
    public MusicHubContext(DbContextOptions<MusicHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<AlbumMusica> AlbumMusica { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Assinatura> Assinatura { get; set; }

    public virtual DbSet<Favorito> Favorito { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<ArtistaSeguidor> ArtistaSeguidor { get; set; }

    public virtual DbSet<HistoricoMusica> HistoricoMusica { get; set; }

    public virtual DbSet<HistoricoReproducao> HistoricoReproducao { get; set; }

    public virtual DbSet<Letra> Letra { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<MusicaArtista> MusicaArtista { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Plano> Plano { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<PlaylistMusica> PlaylistMusica { get; set; }

    public virtual DbSet<PlaylistSalva> PlaylistSalva { get; set; }

    public virtual DbSet<Status> Status { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A22EFAB64A2");

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataLancamento).HasColumnType("datetime");
            entity.Property(e => e.Titulo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Artista");
        });

        modelBuilder.Entity<AlbumMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdAlbum, e.IdMusica }).HasName("PK__Album_Mu__D09E40E86B295FEB");

            entity.ToTable("Album_Musica");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.AlbumMusica)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_AlbumMusica_Album");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.AlbumMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_AlbumMusica_Musica");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artista__0A2C1925754BDC94");

            entity.HasIndex(e => e.CodVerifEmail, "UQ__Artista__7584A7F091C3DC54").IsUnique();

            entity.HasIndex(e => e.Caeipi, "UQ__Artista__AD451EE5D8E092B1").IsUnique();

            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Caeipi)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CAEIPI");
            entity.Property(e => e.CaminhoBanner)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(2000)
                .IsUnicode(false);

            // um usuário gerencia no máximo um artista (e um artista tem no máximo um usuário)
            entity.HasIndex(e => e.IdUsuario, "UQ_Artista_IdUsuario")
                .IsUnique()
                .HasFilter("[IdUsuario] IS NOT NULL");
            entity.HasOne<Usuario>().WithMany()
                .HasForeignKey(e => e.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artista_Usuario");
            entity.Property(e => e.CodVerifEmail)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DataNasc).HasColumnType("datetime");
            entity.Property(e => e.NomeArtistico)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ArtistaSeguidor>(entity =>
        {
            entity.HasKey(e => new { e.IdArtista, e.IdOuvinte });

            entity.ToTable("Artista_Seguidor");

            entity.Property(e => e.SeguidoEm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany()
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ArtistaSeguidor_Artista");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany()
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ArtistaSeguidor_Ouvinte");
        });

        modelBuilder.Entity<Assinatura>(entity =>
        {
            entity.HasKey(e => e.IdAssinatura).HasName("PK__Assinatu__8017D889A5137CB6");

            entity.Property(e => e.DataFinal).HasColumnType("datetime");
            entity.Property(e => e.DataInicio).HasColumnType("datetime");
            entity.Property(e => e.Status).HasColumnType("datetime");

            entity.HasOne(d => d.IdPlanoNavigation).WithMany(p => p.Assinatura)
                .HasForeignKey(d => d.IdPlano)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assinatura_Plano");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Assinatura)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assinatura_Usuario");
        });

        modelBuilder.Entity<Favorito>(entity =>
        {
            entity.HasKey(e => e.IdFav).HasName("PK__Favorito__0FE27A17281CA523");

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCurtida)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Favorito)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Favorito_Ouvinte");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero).HasName("PK__Genero__0F8349889EA46FA7");

            entity.HasIndex(e => e.Nome, "UQ__Genero__7D8FE3B2A71475F3").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HistoricoMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdHistorico, e.IdMusica }).HasName("PK__Historic__F3C58139D5C63327");

            entity.ToTable("Historico_Musica");

            entity.HasOne(d => d.IdHistoricoNavigation).WithMany(p => p.HistoricoMusica)
                .HasForeignKey(d => d.IdHistorico)
                .HasConstraintName("FK_HistoricoMusica_Historico");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.HistoricoMusica)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistoricoMusica_Musica");
        });

        modelBuilder.Entity<HistoricoReproducao>(entity =>
        {
            entity.HasKey(e => e.IdHistorico).HasName("PK__Historic__9CC7EBF35F516766");

            entity.ToTable("Historico_Reproducao");

            entity.Property(e => e.Concluida).HasDefaultValue(true);
            entity.Property(e => e.ReproduzidoEm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.HistoricoReproducao)
                .HasForeignKey(d => d.IdStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historico_Status");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.HistoricoReproducao)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Historico_Usuario");
        });

        modelBuilder.Entity<Letra>(entity =>
        {
            entity.HasKey(e => e.IdLetra).HasName("PK__Letra__BA673C30CDBD74C4");

            entity.Property(e => e.Idioma)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.TextoLetra)
                .HasMaxLength(3000)
                .IsUnicode(false);

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Letra)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Letra_Musica");
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA76756B596");

            entity.Property(e => e.CapaUrl)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataLancamento).HasColumnType("datetime");
            entity.Property(e => e.DuracaoSeg).HasPrecision(0);
            entity.Property(e => e.CaminhoAudio)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Titulo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Genero");
        });

        modelBuilder.Entity<MusicaArtista>(entity =>
        {
            entity.HasKey(e => new { e.IdMusica, e.IdArtista }).HasName("PK__Musica_A__B0846D352E60CA90");

            entity.ToTable("Musica_Artista");

            entity.Property(e => e.TipoParticipacao)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.MusicaArtista)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MusicaArtista_Artista");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.MusicaArtista)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MusicaArtista_Musica");
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte).HasName("PK__Ouvinte__FD677C5E28A324ED");

            entity.HasIndex(e => e.Celular, "UQ_Ouvinte_Celular").IsUnique().HasFilter("[Celular] IS NOT NULL");

            entity.HasIndex(e => e.CodVerifEmail, "UQ_Ouvinte_CodVerifEmail").IsUnique().HasFilter("[CodVerifEmail] IS NOT NULL");

            entity.Property(e => e.IdOuvinte).ValueGeneratedNever();
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.CodVerifEmail)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.DataNasc).HasColumnType("datetime");

            entity.HasOne(d => d.IdOuvinteNavigation).WithOne(p => p.Ouvinte)
                .HasForeignKey<Ouvinte>(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ouvinte_Usuario");
        });

        modelBuilder.Entity<Plano>(entity =>
        {
            entity.HasKey(e => e.IdPlano).HasName("PK__Plano__4C970C546C35DAF0");

            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Preco).HasColumnType("decimal(5, 2)");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23BCC1423D7");

            entity.Property(e => e.CaminhoImagemCapa)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Publica).HasDefaultValue(true);
            entity.Property(e => e.Titulo)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_Playlist_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Ouvinte");
        });

        modelBuilder.Entity<PlaylistSalva>(entity =>
        {
            entity.HasKey(e => new { e.IdPlaylist, e.IdOuvinte });
            entity.ToTable("Playlist_Salva");
            entity.Property(e => e.SalvaEm)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.HasOne<Playlist>().WithMany()
                .HasForeignKey(e => e.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistSalva_Playlist");
            entity.HasOne<Ouvinte>().WithMany()
                .HasForeignKey(e => e.IdOuvinte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistSalva_Ouvinte");
        });

        modelBuilder.Entity<PlaylistMusica>(entity =>
        {
            entity.HasKey(e => new { e.IdMusica, e.IdPlaylist }).HasName("PK__Playlist__570C6384EBFCA625");

            entity.ToTable("Playlist_Musica");

            entity.Property(e => e.DataAdicao).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdMusica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdPlaylist)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlaylistMusica_Playlist");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.IdStatus).HasName("PK__Status__B450643AF84FDE72");

            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97A280CDAB");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D1053417780766").IsUnique();

            entity.Property(e => e.CaminhoFotoPerfil)
                .HasMaxLength(2000)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(256)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PaisOrigem)
                .HasMaxLength(2)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasDefaultValue("");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
