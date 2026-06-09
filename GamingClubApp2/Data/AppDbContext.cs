namespace GamingClubApp2.Data;

using GamingClubApp2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Room> Rooms { get; set; }
    public DbSet<Computer> Computers { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Tag> Tags { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<News>()
            .HasMany(n => n.Tags)
            .WithMany(t => t.News);
    }
}
