using TA_sem3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace TA_sem3.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<DestinationCategory> DestinationCategories => Set<DestinationCategory>();
    public DbSet<DestinationFacility> DestinationFacilities => Set<DestinationFacility>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripParticipant> TripParticipants => Set<TripParticipant>();
    public DbSet<OrganizerRequest> OrganizerRequests => Set<OrganizerRequest>();
    public DbSet<DestinationMark> DestinationMarks => Set<DestinationMark>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<DestinationCategory>().HasKey(x => new { x.DestinationId, x.CategoryId });
        b.Entity<DestinationFacility>().HasKey(x => new { x.DestinationId, x.FacilityId });

        b.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
        b.Entity<Facility>().HasIndex(f => f.FacilityName).IsUnique();
        b.Entity<Destination>().HasIndex(d => d.Region);

        b.Entity<Review>(e =>
        {
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(r => new { r.DestinationId, r.UserId }).IsUnique();
            e.HasOne(r => r.Destination).WithMany(d => d.Reviews).HasForeignKey(r => r.DestinationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Trip>(e =>
        {
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(t => t.StartDate);
            e.HasOne(t => t.Destination).WithMany(d => d.Trips).HasForeignKey(t => t.DestinationId).OnDelete(DeleteBehavior.Cascade);
            // Restrict: hindari multiple cascade path dari AspNetUsers
            e.HasOne(t => t.Organizer).WithMany().HasForeignKey(t => t.OrganizerId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<TripParticipant>(e =>
        {
            e.HasKey(p => new { p.TripId, p.UserId });
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(p => p.Trip).WithMany(t => t.Participants).HasForeignKey(p => p.TripId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<OrganizerRequest>(e =>
        {
            e.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<DestinationMark>(e =>
        {
            e.HasKey(m => new { m.UserId, m.DestinationId, m.Type });
            e.Property(m => m.Type).HasConversion<string>().HasMaxLength(20);
            e.HasOne(m => m.Destination).WithMany().HasForeignKey(m => m.DestinationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(m => m.User).WithMany().HasForeignKey(m => m.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
