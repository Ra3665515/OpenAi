using DAL.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Context
{
        public class AppDbContext : DbContext
        {
            public DbSet<CvAnalysis> CvAnalyses { get; set; }
            public DbSet<AiInteraction> AiInteractions { get; set; }

            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }
        }
    }
