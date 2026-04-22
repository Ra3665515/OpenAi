using DAL.Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobApplicant> JobApplicants { get; set; }
        public DbSet<CandidateProfile> CandidateProfiles { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Indexes
            modelBuilder.Entity<JobApplicant>()
                .HasIndex(x => new { x.JobId, x.Score });

            modelBuilder.Entity<CandidateProfile>()
                .HasIndex(x => x.UserId);

            modelBuilder.Entity<JobApplicant>()
                .HasOne(x => x.Job)
                .WithMany(j => j.Applicants)
                .HasForeignKey(x => x.JobId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}