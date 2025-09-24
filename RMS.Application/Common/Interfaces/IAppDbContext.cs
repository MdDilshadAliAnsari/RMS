using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using RMS.Domain;

namespace RMS.Application.Common.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<CompanyMaster> CompanyMasters { get; }
        DbSet<Job> Jobs { get; }
        DbSet<RMS.Domain.User> Users { get; }
        DbSet<Candidate> Candidates { get; }
        DbSet<App> Applications { get; }
        DbSet<AppStage> ApplicationStages { get; }
        DbSet<Offer> Offers { get; }
        DbSet<Tag> Tags { get; }
        DbSet<CandidateTag> CandidateTags { get; }
        DbSet<Note> Notes { get; }
        DbSet<AuditLog> AuditLogs { get; }
        DbSet<USEROTP> USERSOTP { get; }
        DbSet<AUTHTOKEN> AUTHTOKENS { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }

    //public interface IAppDbContext
    //{
    //    DbSet<Job> Jobs { get; }
    //    DbSet<User> Users { get; }
    //    DbSet<Candidate> Candidates { get; }
    //    DbSet<RMS.Domain.Application> Applications { get; }
    //    DbSet<ApplicationStage> ApplicationStages { get; }

    //    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    //}
}
