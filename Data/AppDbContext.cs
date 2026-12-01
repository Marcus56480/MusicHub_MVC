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

    public virtual DbSet<Adm> Adm { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adm>(entity =>
        {
            entity.HasKey(e => e.Id_Adm).HasName("PK__Adm__51977C4F8977FDDE");

            entity.HasIndex(e => e.NIF, "UQ__Adm__C7DEC330BBBA6A15").IsUnique();

            entity.HasIndex(e => e.Nivel_Acesso, "UQ__Adm__FFF281CDBCD9329B").IsUnique();

            entity.Property(e => e.NIF)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Adm)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Admin");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.Id_Album).HasName("PK__Album__8B44909078B2B7D7");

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
            entity.HasKey(e => e.Id_Artista).HasName("PK__Artista__A5A5FDD565499365");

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
            entity.HasKey(e => e.Id_Genero).HasName("PK__Genero__E76DD66E60E28651");

            entity.Property(e => e.Nome_Genero)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.Id_Musica).HasName("PK__Musica__85BCED1C87FEC4B0");

            entity.Property(e => e.NomeMusica)
                .HasMaxLength(255)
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
            entity.HasKey(e => e.Id_Ouvinte).HasName("PK__Ouvinte__A11082FD5FD043AE");

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Ouvinte)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Ouvinte");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.Id_Playlist).HasName("PK__Playlist__8ABFAA9C62B8BDCD");

            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_MusicaNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.Id_Musica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Musica");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id_Usuario).HasName("PK__Usuario__63C76BE2E4EDF208");

            entity.HasIndex(e => e.Telefone, "UQ__Usuario__4EC504B6D3C45F72").IsUnique();

            entity.HasIndex(e => e.Senha, "UQ__Usuario__7ABB9731BAAD8EC5").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534C6AEA4FF").IsUnique();

            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
