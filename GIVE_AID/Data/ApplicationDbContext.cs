using GIVE_AID.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GIVE_AID.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Ngo> Ngos => Set<Ngo>();
    public DbSet<Cause> Causes => Set<Cause>();
    public DbSet<NgoCause> NgoCauses => Set<NgoCause>();
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<ProgrammeParticipant> ProgrammeParticipants => Set<ProgrammeParticipant>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();
    public DbSet<Faq> Faqs => Set<Faq>();
    public DbSet<SupportQuery> SupportQueries => Set<SupportQuery>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // Unique fields
        b.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Ngo>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Cause>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Donation>().HasIndex(x => x.TransactionReference).IsUnique();

        // NgoCause: composite primary key
        b.Entity<NgoCause>().HasKey(x => new { x.NgoId, x.CauseId });

        // Aik user aik programme ki sirf aik request kar sakta hai
        b.Entity<ProgrammeParticipant>()
            .HasIndex(x => new { x.ProgrammeId, x.UserId })
            .IsUnique();

        // Saare relationships par cascade delete band
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}