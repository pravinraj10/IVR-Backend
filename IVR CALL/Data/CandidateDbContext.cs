using IVR_CALL.Models;
using Microsoft.EntityFrameworkCore;

namespace IVR_CALL.Data
{
    public partial class CandidateDbContext : DbContext
    {
        public CandidateDbContext(DbContextOptions<CandidateDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TblCandidate> TblCandidates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TblCandidate>()
                .ToTable("TblCandidate");
        }
    }
}