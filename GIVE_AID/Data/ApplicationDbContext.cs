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

        // NGOs ka seed data
        b.Entity<Ngo>().HasData(
            new Ngo { Id = 101, Name = "Hope Foundation", Email = "info@hope.example.com", ContactNumber = "0300-0000001", Address = "Karachi, Sindh", Description = "Support for underprivileged children.", IsActive = true },
            new Ngo { Id = 102, Name = "Education for All", Email = "info@education.example.com", ContactNumber = "0300-0000002", Address = "Lahore, Punjab", Description = "Quality education for every child.", IsActive = true },
            new Ngo { Id = 103, Name = "Disability Care Trust", Email = "info@care.example.com", ContactNumber = "0300-0000003", Address = "Islamabad, ICT", Description = "Support for differently abled people.", IsActive = false },
            new Ngo { Id = 104, Name = "Women Empowerment", Email = "info@women.example.com", ContactNumber = "0300-0000004", Address = "Multan, Punjab", Description = "Skills and opportunities for women.", IsActive = true },
            new Ngo { Id = 105, Name = "Green Future Trust", Email = "info@green.example.com", ContactNumber = "0300-0000005", Address = "Peshawar, KPK", Description = "Environment and tree plantation projects.", IsActive = true }
        );

        // Causes ka seed data
        b.Entity<Cause>().HasData(
            new Cause { Id = 101, Name = "Children", Description = "Support underprivileged children for a brighter future.", IsActive = true },
            new Cause { Id = 102, Name = "Education", Description = "Provide quality education for all.", IsActive = true },
            new Cause { Id = 103, Name = "Disabled", Description = "Support differently abled individuals.", IsActive = true },
            new Cause { Id = 104, Name = "Women Empowerment", Description = "Empower women through skills and opportunities.", IsActive = false },
            new Cause { Id = 105, Name = "Youth Development", Description = "Invest in youth for a better tomorrow.", IsActive = true },
            new Cause { Id = 106, Name = "Elderly Care", Description = "Care and support for senior citizens.", IsActive = true }
        );

    } // OnModelCreating yahan khatam
}     // class yahan khatam