using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Data.Context
{
    public class ApplicationDbContext : DbContext
    {
        // Constructeur avec injection des options
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet : représente une table dans la BD
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Evenement> Evenements { get; set; }
        public DbSet<Adresse> Adresses { get; set; }
        public DbSet<Categorie> Categories { get; set; }

        // Configuration du modèle avec Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Appel des méthodes de configuration
            ConfigureUser(modelBuilder);
            ConfigureRole(modelBuilder);
            ConfigureAuditLog(modelBuilder);
            ConfigureAdresse(modelBuilder);
            ConfigureEvenement(modelBuilder);
            ConfigureCategorie(modelBuilder);

            // Insertion de données initiales
            SeedData(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Username");

                entity.HasIndex(u => u.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                entity.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(u => u.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(u => u.IsActive)
                    .HasDefaultValue(true);
            });
        }

        private void ConfigureRole(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(r => r.Name)
                    .IsUnique()
                    .HasDatabaseName("IX_Roles_Name");

                entity.Property(r => r.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }

        private void ConfigureAuditLog(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasIndex(a => a.EntityName)
                    .HasDatabaseName("IX_AuditLogs_EntityName");

                entity.HasIndex(a => a.Timestamp)
                    .HasDatabaseName("IX_AuditLogs_Timestamp");

                entity.Property(a => a.Timestamp)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }

        private void ConfigureAdresse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Adresse>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.Property(a => a.Rue)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(a => a.Ville)
                    .HasMaxLength(100);

                entity.Property(a => a.CodePostal)
                    .HasMaxLength(10);

                entity.Property(a => a.Pays)
                    .HasMaxLength(100)
                    .HasDefaultValue("France");
            });
        }

        private void ConfigureEvenement(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Evenement>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titre)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Description)
                    .HasColumnType("text");

                entity.Property(e => e.Statut)
                    .HasMaxLength(50)
                    .HasDefaultValue("Brouillon");

                entity.Property(e => e.Prix)
                    .HasColumnType("float");

                entity.Property(e => e.Visible)
                    .HasDefaultValue(true);

                entity.Property(e => e.DateCreation)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Relations
                entity.HasOne(e => e.Adresse)
                      .WithMany()
                      .HasForeignKey(e => e.Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Categorie)
                      .WithMany(c => c.Evenements) 
                      .HasForeignKey(e => e.Id)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Organisateur)
                      .WithMany()
                      .HasForeignKey(e => e.OrganisateurId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureCategorie(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categorie>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nom)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(c => c.Description)
                    .HasMaxLength(500);

                entity.Property(c => c.Icone)
                    .HasMaxLength(100);

                entity.Property(c => c.DateCreation)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(c => c.Actif)
                    .HasDefaultValue(true);

                // Relation 1 catégorie -> N événements
                entity.HasMany(c => c.Evenements)
                      .WithOne(e => e.Categorie)
                      .HasForeignKey(e => e.Id)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = "Admin",
                    Description = "Administrator with full access",
                    CreatedAt = DateTime.UtcNow
                },
                new Role
                {
                    Id = 2,
                    Name = "User",
                    Description = "Standard user with limited access",
                    CreatedAt = DateTime.UtcNow
                },
                new Role
                {
                    Id = 3,
                    Name = "Manager",
                    Description = "Manager with elevated privileges",
                    CreatedAt = DateTime.UtcNow
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@example.com",
                    PasswordHash = "hashed_password_here",
                    FirstName = "System",
                    LastName = "Administrator",
                    RoleId = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );
        }

        // Override SaveChanges pour mettre à jour automatiquement les timestamps
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e =>
                    (e.Entity is User || e.Entity is Evenement) &&
                    (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                if (entry.Entity is User user)
                {
                    if (entry.State == EntityState.Added)
                        user.CreatedAt = DateTime.UtcNow;
                    else
                        user.UpdatedAt = DateTime.UtcNow;
                }
                else if (entry.Entity is Evenement ev)
                {
                    if (entry.State == EntityState.Added)
                        ev.DateCreation = DateTime.UtcNow;
                }
            }
        }
    }
}
