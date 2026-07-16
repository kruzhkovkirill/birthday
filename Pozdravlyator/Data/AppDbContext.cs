using Microsoft.EntityFrameworkCore;
using Pozdravlyator.Models;

namespace Pozdravlyator.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<BirthdayPerson> BirthdayPeople => Set<BirthdayPerson>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BirthdayPerson>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(100).IsRequired();
            entity.Property(p => p.Note).HasMaxLength(500);
            entity.Property(p => p.PhotoPath).HasMaxLength(260);
            entity.Property(p => p.Category).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(p => p.BirthDate);
        });
    }
}
