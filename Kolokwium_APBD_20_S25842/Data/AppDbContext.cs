using Kolokwium_APBD_20_S25842.Entity;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium_APBD_20_S25842.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
    {
        
    }
    public DbSet<Race> Races { get; set; }
    public DbSet<Race_Participation> RaceParticipations { get; set; }
    public DbSet<Racer> Racers { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<Track_Race> TrackRaces { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Race>(e =>
        {
            e.HasKey(r => r.RaceId);
            e.Property(r => r.Name).HasMaxLength(50);
            e.Property(r => r.Location).HasMaxLength(100);
            e.Property(r=>r.Date).HasColumnType("date");
            e.ToTable("Races");
        });

        modelBuilder.Entity<Racer>(e =>
        {
            e.HasKey(r => r.RacerId);
            e.Property(r => r.FirstName).HasMaxLength(50);
            e.Property(r => r.LastName).HasMaxLength(100);
            e.ToTable("Racers");
        });

        modelBuilder.Entity<Track>(e =>
        {
            e.HasKey(t => t.TrackId);
            e.Property(t => t.Name).HasMaxLength(100);
            e.Property(t => t.LengthInKm).HasColumnType("decimal(5,2");
            e.ToTable("Tracks");
        });

        modelBuilder.Entity<Race_Participation>(e =>
        {
            e.HasKey(r => new { r.TrackRaceId, r.RacerId });
            e.HasOne(r => r.TrackRace)
                .WithMany(Trace => Trace.Participations)
                .HasForeignKey(r => r.TrackRaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Track_Race>(e =>
        {
            e.HasKey(r => r.TrackRaceId);
            e.HasMany(r => r.Participations)
                .WithOne(RTace => RTace.TrackRace)
                .HasForeignKey(r => r.TrackRaceId)
                .OnDelete(DeleteBehavior.Cascade);
            
            e.HasOne(r => r.Track)
                .WithMany(Trace => Trace.Races)
                .HasForeignKey(r => r.TrackId)
                .OnDelete(DeleteBehavior.Cascade);
            
            e.HasOne(r => r.Race)
                .WithMany(Trace => Trace.Races)
                .HasForeignKey(r => r.Race)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
    
}