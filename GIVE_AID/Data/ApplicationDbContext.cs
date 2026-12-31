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
            new Cause { Id = 101, Name = "Children", Description = "Support children for a brighter future.", IconPath = "fa-solid fa-children", IsActive = true },
            new Cause { Id = 102, Name = "Education", Description = "Provide quality education for all.", IconPath = "fa-solid fa-book-open", IsActive = true },
            new Cause { Id = 103, Name = "Disabled", Description = "Support differently abled individuals.", IconPath = "fa-solid fa-wheelchair", IsActive = true },
            new Cause { Id = 104, Name = "Women Empowerment", Description = "Empower women through opportunities.", IconPath = "fa-solid fa-person-dress", IsActive = true },
            new Cause { Id = 105, Name = "Youth Development", Description = "Invest in youth for a better tomorrow.", IconPath = "fa-solid fa-people-group", IsActive = true },
            new Cause { Id = 106, Name = "Elderly Care", Description = "Care and support for senior citizens.", IconPath = "fa-solid fa-person-cane", IsActive = true }
        );

        // Programmes ka seed data
        b.Entity<Programme>().HasData(
            new Programme
            {
                Id = 101,
                NgoId = 101,
                CauseId = 101,
                Title = "Free Education for Every Child",
                ShortDescription = "Providing quality education to underprivileged children.",
                Description = "This programme supports children by providing educational resources, learning ...",
                Location = "Karachi, Sindh",
                StartDate = new DateTime(2026, 1, 10),
                EndDate = new DateTime(2026, 6, 30),
                IsActive = true
            },
            new Programme
            {
                Id = 102,
                NgoId = 102,
                CauseId = 102,
                Title = "Digital Learning Initiative",
                ShortDescription = "Helping students develop essential digital skills.",
                Description = "An educational initiative providing computer training and digital learning ...",
                Location = "Lahore, Punjab",
                StartDate = new DateTime(2026, 2, 1),
                EndDate = new DateTime(2026, 8, 31),
                IsActive = true
            },
            new Programme
            {
                Id = 103,
                NgoId = 103,
                CauseId = 103,
                Title = "Accessible Learning Support",
                ShortDescription = "Creating better learning opportunities for disabled individuals.",
                Description = "Supporting differently abled individuals through accessible educational resources ...",
                Location = "Islamabad, ICT",
                StartDate = new DateTime(2026, 3, 1),
                EndDate = null,
                IsActive = true
            },
            new Programme
            {
                Id = 104,
                NgoId = 104,
                CauseId = 104,
                Title = "Women Skills Development",
                ShortDescription = "Empowering women through practical skills and training.",
                Description = "Providing vocational training and skill development opportunities to help women ...",
                Location = "Multan, Punjab",
                StartDate = new DateTime(2026, 1, 15),
                EndDate = new DateTime(2026, 5, 30),
                IsActive = true
            },
            new Programme
            {
                Id = 105,
                NgoId = 105,
                CauseId = 105,
                Title = "Youth Leadership Programme",
                ShortDescription = "Developing leadership and teamwork skills among young people.",
                Description = "Encouraging young people to participate in community activities and develop ...",
                Location = "Peshawar, KPK",
                StartDate = new DateTime(2026, 4, 1),
                EndDate = new DateTime(2026, 9, 30),
                IsActive = true
            },
            new Programme
            {
                Id = 106,
                NgoId = 101,
                CauseId = 106,
                Title = "Elderly Care and Support",
                ShortDescription = "Providing care and assistance to senior citizens.",
                Description = "Supporting elderly people through community care, essential supplies ...",
                Location = "Karachi, Sindh",
                StartDate = new DateTime(2026, 2, 15),
                EndDate = null,
                IsActive = false
            },
            new Programme
            {
                Id = 107,
                NgoId = 102,
                CauseId = 105,
                Title = "Youth Career Guidance",
                ShortDescription = "Helping young people explore career and employment opportunities.",
                Description = "Providing career counselling, mentorship and professional development guidance ...",
                Location = "Lahore, Punjab",
                StartDate = new DateTime(2026, 5, 1),
                EndDate = new DateTime(2026, 10, 31),
                IsActive = true
            },
            new Programme
            {
                Id = 108,
                NgoId = 104,
                CauseId = 102,
                Title = "Community Education Workshops",
                ShortDescription = "Organising educational workshops for local communities.",
                Description = "Offering community-based educational workshops to improve learning ...",
                Location = "Multan, Punjab",
                StartDate = new DateTime(2026, 3, 15),
                EndDate = new DateTime(2026, 7, 15),
                IsActive = false
            }
        );

        // Seed dates fixed honi chahiye
        var seedDate = new DateTime(2026, 1, 5);

        // Test users (ye login nahi kar sakte)
        b.Entity<AppUser>().HasData(
            new AppUser { Id = 101, FullName = "Ayesha Khan", Email = "ayesha@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000011", City = "Karachi", CreatedAt = seedDate },
            new AppUser { Id = 102, FullName = "Muhammad Ali", Email = "ali@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000012", City = "Lahore", CreatedAt = seedDate },
            new AppUser { Id = 103, FullName = "Sara Ahmed", Email = "sara@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000013", City = "Islamabad", CreatedAt = seedDate },
            new AppUser { Id = 104, FullName = "Fatima Noor", Email = "fatima@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000014", City = "Multan", CreatedAt = seedDate },
            new AppUser { Id = 105, FullName = "Usman Tariq", Email = "usman@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000015", City = "Peshawar", CreatedAt = seedDate },
            new AppUser { Id = 106, FullName = "Ahmed Raza", Email = "ahmed@seed.example.com", PasswordHash = "TEST-ONLY", PhoneNumber = "0300-0000016", City = "Karachi", CreatedAt = seedDate }
        );

        // Participants: har aik aap ke maujooda programme se linked
        b.Entity<ProgrammeParticipant>().HasData(
            new ProgrammeParticipant { Id = 101, ProgrammeId = 101, UserId = 101, Status = ParticipationStatus.Approved, Message = "I would like to volunteer as a teaching assistant.", CreatedAt = seedDate },
            new ProgrammeParticipant { Id = 102, ProgrammeId = 102, UserId = 102, Status = ParticipationStatus.Approved, Message = "I can help students with computer basics.", CreatedAt = seedDate },
            new ProgrammeParticipant { Id = 103, ProgrammeId = 103, UserId = 103, Status = ParticipationStatus.Pending, Message = "I want to support accessible learning.", CreatedAt = seedDate },
            new ProgrammeParticipant { Id = 104, ProgrammeId = 104, UserId = 104, Status = ParticipationStatus.Approved, Message = "I want to join the skills training.", CreatedAt = seedDate },
            new ProgrammeParticipant { Id = 105, ProgrammeId = 105, UserId = 105, Status = ParticipationStatus.Pending, Message = "I am interested in leadership activities.", CreatedAt = seedDate },
            new ProgrammeParticipant { Id = 106, ProgrammeId = 107, UserId = 106, Status = ParticipationStatus.Rejected, Message = "I need career guidance.", AdminRemark = "Seats are full.", CreatedAt = seedDate }
        );

        // Dummy donations (fixed dates, required by HasData)
        b.Entity<Donation>().HasData(
            new Donation { Id = 101, UserId = 101, CauseId = 101, Amount = 10000m, PaymentMethod = PaymentMethod.Card, PaymentStatus = PaymentStatus.Success, TransactionReference = "SEED-000101", CreatedAt = new DateTime(2026, 12, 5, 10, 30, 0) },
            new Donation { Id = 102, UserId = 102, CauseId = 102, Amount = 5000m, PaymentMethod = PaymentMethod.JazzCash, PaymentStatus = PaymentStatus.Success, TransactionReference = "SEED-000102", CreatedAt = new DateTime(2026, 12, 12, 11, 0, 0) },
            new Donation { Id = 103, UserId = 103, CauseId = 103, Amount = 8000m, PaymentMethod = PaymentMethod.EasyPaisa, PaymentStatus = PaymentStatus.Success, TransactionReference = "SEED-000103", CreatedAt = new DateTime(2026, 11, 20, 9, 15, 0) },
            new Donation { Id = 104, UserId = 104, CauseId = 104, Amount = 12000m, PaymentMethod = PaymentMethod.Card, PaymentStatus = PaymentStatus.Pending, TransactionReference = "SEED-000104", CreatedAt = new DateTime(2026, 12, 18, 14, 45, 0) },
            new Donation { Id = 105, UserId = 105, CauseId = 106, Amount = 7500m, PaymentMethod = PaymentMethod.JazzCash, PaymentStatus = PaymentStatus.Success, TransactionReference = "SEED-000105", CreatedAt = new DateTime(2026, 10, 8, 16, 20, 0) },
            new Donation { Id = 106, UserId = 106, CauseId = 105, Amount = 15000m, PaymentMethod = PaymentMethod.EasyPaisa, PaymentStatus = PaymentStatus.Failed, TransactionReference = "SEED-000106", CreatedAt = new DateTime(2026, 12, 20, 12, 0, 0) }
        );


        // Support Queries seed data
        b.Entity<SupportQuery>().HasData(

            // Open Queries
            new SupportQuery
            {
                Id = 101,
                UserId = 101,
                Name = "Ayesha Khan",
                Email = "ayesha@seed.example.com",
                Subject = HelpCategory.DonationsAndPayments,
                Message = "I made a donation but have not received any confirmation. Can you please check my payment?",
                Status = QueryStatus.Open,
                Reply = null,
                RepliedAt = null,
                CreatedAt = new DateTime(2026, 12, 10, 10, 30, 0)
            },

            new SupportQuery
            {
                Id = 102,
                UserId = 102,
                Name = "Muhammad Ali",
                Email = "ali@seed.example.com",
                Subject = HelpCategory.AccountAndRegistration,
                Message = "I am unable to log in to my account. Please guide me on how to reset my password.",
                Status = QueryStatus.Open,
                Reply = null,
                RepliedAt = null,
                CreatedAt = new DateTime(2026, 12, 12, 11, 0, 0)
            },

            new SupportQuery
            {
                Id = 103,
                UserId = null,
                Name = "Hassan Ahmed",
                Email = "hassan@example.com",
                Subject = HelpCategory.NgoProgrammes,
                Message = "I would like to know how I can participate in your NGO programmes as a volunteer.",
                Status = QueryStatus.Open,
                Reply = null,
                RepliedAt = null,
                CreatedAt = new DateTime(2026, 12, 15, 9, 15, 0)
            },

            // Replied Queries
            new SupportQuery
            {
                Id = 104,
                UserId = 103,
                Name = "Sara Ahmed",
                Email = "sara@seed.example.com",
                Subject = HelpCategory.GeneralQueries,
                Message = "I want to know more about the mission and activities of GIVE-AID.",
                Status = QueryStatus.Replied,
                Reply = "Thank you for contacting GIVE-AID. We work with NGOs to support communities through education, healthcare and other welfare programmes.",
                RepliedAt = new DateTime(2026, 12, 18, 12, 0, 0),
                CreatedAt = new DateTime(2026, 12, 16, 10, 0, 0)
            },

            new SupportQuery
            {
                Id = 105,
                UserId = null,
                Name = "Zainab Malik",
                Email = "zainab@example.com",
                Subject = HelpCategory.DonationsAndPayments,
                Message = "Which payment methods are available for making donations?",
                Status = QueryStatus.Replied,
                Reply = "Thank you for your interest. Currently, you can make donations using Card, JazzCash and EasyPaisa.",
                RepliedAt = new DateTime(2026, 12, 20, 14, 30, 0),
                CreatedAt = new DateTime(2026, 12, 17, 13, 0, 0)
            },

            new SupportQuery
            {
                Id = 106,
                UserId = 104,
                Name = "Fatima Noor",
                Email = "fatima@seed.example.com",
                Subject = HelpCategory.NgoProgrammes,
                Message = "Are there any women empowerment programmes available in Multan?",
                Status = QueryStatus.Replied,
                Reply = "Yes, we have women skills development initiatives. Please visit our Programmes section to explore available opportunities.",
                RepliedAt = new DateTime(2026, 12, 22, 11, 0, 0),
                CreatedAt = new DateTime(2026, 12, 19, 9, 30, 0)
            }
        );


    } // OnModelCreating yahan khatam
}     // class yahan khatam