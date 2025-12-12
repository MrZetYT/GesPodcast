using Microsoft.EntityFrameworkCore;
using PodcastPlatform.Core.Models;
using PodcastPlatform.Core.Enums;
using System;
using System.Collections.Generic;

namespace PodcastPlatform.Infrastructure.Data
{
    public class PodcastDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Podcast> Podcasts { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<AudioFile> AudioFiles { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        public PodcastDbContext(DbContextOptions<PodcastDbContext> options) : base(options)
        {
            // Database.EnsureCreated() лучше убрать, если используешь миграции, 
            // иначе они могут конфликтовать.
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.Role).IsRequired();
                entity.Property(e => e.AvatarUrl).IsRequired(false); // Явно указываем, что может быть null

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();

                entity.HasMany(u => u.Podcasts)
                    .WithOne(p => p.Owner)
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(u => u.Subscriptions)
                    .WithOne(s => s.User)
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Podcast>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Category).HasMaxLength(50);
                entity.Property(e => e.Language).HasMaxLength(10);

                entity.HasMany(p => p.Episodes)
                    .WithOne(e => e.Podcast)
                    .HasForeignKey(e => e.PodcastId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(p => p.Subscriptions)
                    .WithOne(s => s.Podcast)
                    .HasForeignKey(s => s.PodcastId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Episode>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
                entity.Property(e => e.Description).HasMaxLength(5000);
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.DurationSeconds).IsRequired();

                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.PublishedAt);
                entity.HasIndex(e => new { e.PodcastId, e.CreatedAt });

                // Связь 1-к-1 с AudioFile
                entity.HasOne(e => e.AudioFile)
                    .WithOne(a => a.Episode)
                    .HasForeignKey<AudioFile>(a => a.EpisodeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AudioFile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Format).IsRequired().HasMaxLength(10);
            });

            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PricePerMonth).HasColumnType("decimal(10,2)");
                entity.HasIndex(e => new { e.UserId, e.PodcastId, e.Status });
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@podcast.com",
                    PasswordHash = "hashed_password",
                    Role = UserRole.Administrator,
                    FullName = "Администратор",
                    IsActive = true,
                    AvatarUrl = null,
                    CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}