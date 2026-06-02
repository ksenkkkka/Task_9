using Task_9.Models;
using Microsoft.EntityFrameworkCore;

namespace Task_9.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
    {
        
    }
    
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<UserNote> UserNotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>().HasKey(p => p.Id);
        modelBuilder.Entity<AppUser>().HasIndex(p => p.Email).IsUnique();
        modelBuilder.Entity<AppUser>().Property(p => p.Email).IsRequired().HasMaxLength(256);
        modelBuilder.Entity<AppUser>().Property(p => p.Role).HasMaxLength(50);
        modelBuilder.Entity<UserNote>().HasKey(o => o.Id);
        modelBuilder.Entity<UserNote>().Property(o => o.Title).IsRequired().HasMaxLength(200);
        modelBuilder.Entity<UserNote>().Property(o => o.Content).IsRequired();
        modelBuilder.Entity<UserNote>().HasOne(o => o.AppUser).WithMany(o => o.Notes).HasForeignKey(o => o.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}