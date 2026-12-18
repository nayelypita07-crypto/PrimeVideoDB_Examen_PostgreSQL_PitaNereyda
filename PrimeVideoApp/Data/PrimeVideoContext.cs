using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PrimeVideoApp.Data.PrimeVideoModels;

namespace PrimeVideoApp.Data;

public partial class PrimeVideoContext : DbContext
{
    public PrimeVideoContext(DbContextOptions<PrimeVideoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Content> Contents { get; set; }

    public virtual DbSet<ContentPerson> ContentPeople { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<VwContentSummary> VwContentSummaries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Content>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("content_pkey");

            entity.HasMany(d => d.Countries).WithMany(p => p.Contents)
                .UsingEntity<Dictionary<string, object>>(
                    "ContentCountry",
                    r => r.HasOne<Country>().WithMany()
                        .HasForeignKey("CountryId")
                        .HasConstraintName("fk_cc_country"),
                    l => l.HasOne<Content>().WithMany()
                        .HasForeignKey("ContentId")
                        .HasConstraintName("fk_cc_content"),
                    j =>
                    {
                        j.HasKey("ContentId", "CountryId").HasName("content_country_pkey");
                        j.ToTable("content_country");
                        j.HasIndex(new[] { "CountryId" }, "idx_cc_country");
                        j.IndexerProperty<int>("ContentId").HasColumnName("content_id");
                        j.IndexerProperty<int>("CountryId").HasColumnName("country_id");
                    });

            entity.HasMany(d => d.Genres).WithMany(p => p.Contents)
                .UsingEntity<Dictionary<string, object>>(
                    "ContentGenre",
                    r => r.HasOne<Genre>().WithMany()
                        .HasForeignKey("GenreId")
                        .HasConstraintName("fk_cg_genre"),
                    l => l.HasOne<Content>().WithMany()
                        .HasForeignKey("ContentId")
                        .HasConstraintName("fk_cg_content"),
                    j =>
                    {
                        j.HasKey("ContentId", "GenreId").HasName("content_genre_pkey");
                        j.ToTable("content_genre");
                        j.HasIndex(new[] { "GenreId" }, "idx_cg_genre");
                        j.IndexerProperty<int>("ContentId").HasColumnName("content_id");
                        j.IndexerProperty<int>("GenreId").HasColumnName("genre_id");
                    });
        });

        modelBuilder.Entity<ContentPerson>(entity =>
        {
            entity.HasKey(e => new { e.ContentId, e.PersonId, e.Role }).HasName("content_person_pkey");

            entity.Property(e => e.CreditOrder).HasDefaultValue(0);

            entity.HasOne(d => d.Content).WithMany(p => p.ContentPeople).HasConstraintName("fk_cp_content");

            entity.HasOne(d => d.Person).WithMany(p => p.ContentPeople).HasConstraintName("fk_cp_person");
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("country_pkey");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("genre_pkey");
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("person_pkey");
        });

        modelBuilder.Entity<VwContentSummary>(entity =>
        {
            entity.ToView("vw_content_summary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
