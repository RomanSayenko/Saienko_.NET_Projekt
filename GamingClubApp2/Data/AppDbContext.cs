namespace GamingClubApp2.Data;

using GamingClubApp2.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Computer> Computers { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<RoomClass> RoomClasses { get; set; }
    public DbSet<RoomClassHelp> RoomClassHelps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomClassHelp>()
            .HasKey(x => new { x.RoomId, x.RoomClassId });

        modelBuilder.Entity<RoomClassHelp>()
            .HasOne(x => x.Room)
            .WithMany(r => r.RoomClasses)
            .HasForeignKey(x => x.RoomId);

        modelBuilder.Entity<RoomClassHelp>()
            .HasOne(x => x.RoomClass)
            .WithMany(rc => rc.Rooms)
            .HasForeignKey(x => x.RoomClassId);
    }
}
