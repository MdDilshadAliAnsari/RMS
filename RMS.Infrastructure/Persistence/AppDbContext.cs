using Microsoft.EntityFrameworkCore;
using RMS.Application.Common.Interfaces;
using RMS.Domain;

namespace RMS.Infrastructure.Persistence
{
    public class RecruitmentDbContext : DbContext, IAppDbContext
    {
        public RecruitmentDbContext(DbContextOptions<RecruitmentDbContext> options)
            : base(options) { }
         
        public DbSet<CompanyMaster> CompanyMasters => Set<CompanyMaster>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Job> Jobs => Set<Job>(); 
        public DbSet<Tag> Tags => Set<Tag>();


        public DbSet<Candidate> Candidates => Set<Candidate>();
        public DbSet<App> Applications => Set<App>();
        public DbSet<AppStage> ApplicationStages => Set<AppStage>();
        public DbSet<Offer> Offers => Set<Offer>();
      
        public DbSet<CandidateTag> CandidateTags => Set<CandidateTag>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        public DbSet<USEROTP> USERSOTP => Set<USEROTP>();
        public DbSet<AUTHTOKEN> AUTHTOKENS => Set<AUTHTOKEN>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Composite Key for CandidateTag
            modelBuilder.Entity<CandidateTag>()
                .HasKey(ct => new { ct.CandidateId, ct.TagId });

            // Relationships
            modelBuilder.Entity<CandidateTag>()
                .HasOne(ct => ct.Candidate)
                .WithMany(c => c.CandidateTags)
                .HasForeignKey(ct => ct.CandidateId);

            modelBuilder.Entity<CandidateTag>()
                .HasOne(ct => ct.Tag)
                .WithMany(t => t.CandidateTags)
                .HasForeignKey(ct => ct.TagId);

            modelBuilder.Entity<App>()
                .HasOne(a => a.Job)
                .WithMany(j => j.Applications)
                .HasForeignKey(a => a.JobId);

            modelBuilder.Entity<App>()
                .HasOne(a => a.Candidate)
                .WithMany(c => c.Applications)
                .HasForeignKey(a => a.CandidateId);

            modelBuilder.Entity<AppStage>()
                .HasOne(s => s.Application)
                .WithMany(a => a.Stages)
                .HasForeignKey(s => s.ApplicationId);

            modelBuilder.Entity<Offer>()
                .HasOne(o => o.Application)
                .WithOne(a => a.Offer)
                .HasForeignKey<Offer>(o => o.ApplicationId);

            modelBuilder.Entity<Note>()
                .HasOne(n => n.Creator)
                .WithMany()
                .HasForeignKey(n => n.CreatedBy);

            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.Actor)
                .WithMany()
                .HasForeignKey(a => a.CreatedBy);

            modelBuilder.Entity<Candidate>()
               .Property(c => c.CurrentCTC)
               .HasPrecision(18, 2);

            modelBuilder.Entity<Candidate>()
               .Property(c => c.ExpectedCTC)
               .HasPrecision(18, 2);

            modelBuilder.Entity<Offer>()
                .Property(o => o.ProposedCTC)
                .HasPrecision(18, 2);

            modelBuilder.Entity<USEROTP>()
            .Property(o => o.Id);
            modelBuilder.Entity<AUTHTOKEN>()
           .Property(o => o.Id);

            modelBuilder.Entity<CompanyMaster>()
           .Property(o => o.Id);

            base.OnModelCreating(modelBuilder);
        }
    }
}
