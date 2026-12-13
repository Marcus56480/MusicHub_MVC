using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Models;

namespace Musichub_MVC.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.Id_Admin).HasName("PK__Administ__3F48CD79E44999AA");

            entity.HasIndex(e => e.NIF, "UQ__Administ__C7DEC330018B6FAA").IsUnique();

            entity.HasIndex(e => e.Nivel_Acesso, "UQ__Administ__FFF281CDF15A50B5").IsUnique();

            entity.Property(e => e.NIF)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Administrador)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Admin");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id_Album).HasName("PK__Album__8B449090E3077293");

            entity.Property(e => e.NomeAlbum)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_ArtistaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.Id_Artista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Artista");

            entity.HasOne(d => d.Id_GeneroNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.Id_Genero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Genero");

            entity.HasOne(d => d.Id_MusicaNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.Id_Musica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Musica");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.Id_Artista).HasName("PK__Artista__A5A5FDD56FF424D4");

            entity.Property(e => e.NomeArtistico)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_GeneroNavigation).WithMany(p => p.Artista)
                .HasForeignKey(d => d.Id_Genero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artista_Genero");

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Artista)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Artista");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.Id_Genero).HasName("PK__Genero__E76DD66E0CE8F7FD");

            entity.Property(e => e.Nome_Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.Id_Musica).HasName("PK__Musica__85BCED1C2DA7598D");

            entity.Property(e => e.NomeMusica)
                .HasMaxLength(255)
                .IsUnicode(false);

                entity.Property(e => e.Letra)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_ArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.Id_Artista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artista");

            entity.HasOne(d => d.Id_GeneroNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.Id_Genero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Genero");

        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.Id_Ouvinte).HasName("PK__Ouvinte__A11082FD3D7A4F09");

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Ouvinte)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Ouvinte");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.Id_Playlist).HasName("PK__Playlist__8ABFAA9C11525A4F");

            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_MusicaNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.Id_Musica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Musica");

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Usuario");

            entity.Property(e => e.CaminhoImagem)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id_Usuario).HasName("PK__Usuario__63C76BE29D4BBB6D");

            entity.HasIndex(e => e.Telefone, "UQ__Usuario__4EC504B6A3711651").IsUnique();

            entity.HasIndex(e => e.Senha, "UQ__Usuario__7ABB973128BFCD94").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534B167317B").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Excluido).HasDefaultValue(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasMany(d => d.Id_Musica).WithMany(p => p.Id_Usuario)
                .UsingEntity<Dictionary<string, object>>(
                    "FAVORITA",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("Id_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favorita_Musica"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("Id_Usuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favorita_Usuario"),
                    j =>
                    {
                        j.HasKey("Id_Usuario", "Id_Musica").HasName("PK__FAVORITA__BB9CA5339204450C");
                    });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
