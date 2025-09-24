using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RMS.Infrastructure.Persistence;

namespace RMS.Infrastructure
{
    public class RecruitmentDbContextFactory : IDesignTimeDbContextFactory<RecruitmentDbContext>
    {
        public RecruitmentDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RecruitmentDbContext>();

            // ⚡ Use your real connection string here
            optionsBuilder.UseSqlServer(
                "Server=NITLAP134\\MSSQLSERVER01;Database=RMS;Trusted_Connection=True;TrustServerCertificate=True;");

            return new RecruitmentDbContext(optionsBuilder.Options);
        }
    }
}
