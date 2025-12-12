using Devlancer.Api.Models;
using DevLancer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevLancer.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<Gig> Gigs { get; set; } = default!;
        public DbSet<CategoryGig> CategoryGigs { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== Users =====
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).ValueGeneratedOnAdd();

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                      .IsUnique();                     

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.Role)
                      .HasMaxLength(50);

                entity.Property(u => u.Name)
                      .HasMaxLength(50);

                entity.Property(u => u.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            // ===== Gigs =====
            modelBuilder.Entity<Gig>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Id).ValueGeneratedOnAdd();

                entity.Property(g => g.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(g => g.Description)
                      .HasMaxLength(2000);

                entity.Property(g => g.Reviews)
                      .HasMaxLength(12);


                entity.Property(g => g.Seller)
                      .HasMaxLength(250);

                entity.Property(g => g.Price)
                      .HasColumnType("decimal(10,2)");

                entity.Property(g => g.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(g => g.CategoryId)
                      .IsRequired(false);

                entity.HasOne(g => g.Category)
                        .WithMany(u => u.Gigs) 
                        .HasForeignKey(g => g.CategoryId)
                        .OnDelete(DeleteBehavior.SetNull);

                entity.Property(g => g.UserId)
                      .IsRequired(false);

                entity.HasOne(g => g.User)
                      .WithMany(u => u.Gigs)
                      .HasForeignKey(g => g.UserId)
                      .OnDelete(DeleteBehavior.SetNull);         
            });

            modelBuilder.Entity<CategoryGig>(entity =>
            {
                entity.HasKey(g => g.Id);

                entity.Property(g => g.Description)
                        .HasMaxLength(250);

                entity.Property(g => g.Name)
                        .HasMaxLength(200);

                entity.Property(g => g.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

            });
        }
    }
}
