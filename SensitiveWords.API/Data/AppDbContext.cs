using Microsoft.EntityFrameworkCore;
using SensitiveWords.API.Models;

namespace SensitiveWords.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SensitiveWord> SensitiveWords { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SensitiveWord>(entity =>
            {
                entity.Property(e => e.Word)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(e => e.Word)
                    .IsUnique();

            });
        }
    }
}
