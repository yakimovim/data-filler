using Microsoft.EntityFrameworkCore;

namespace DataFiller.Tests.Loops.Storage;

public class StorageContext : DbContext
{
  public DbSet<User> Users { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlite("Data Source=loops.db");
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<User>(entity => {
      entity.HasIndex(u => u.ParentId).IsUnique();

      entity.HasOne<User>()
        .WithOne()
        .HasForeignKey<User>(u => u.ParentId)
        .IsRequired(false)
        .OnDelete(DeleteBehavior.Restrict);
    });
  }
}
