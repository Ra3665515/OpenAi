using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Context
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    namespace DAL.Context
    {
        public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
        {
            public AppDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

                optionsBuilder.UseSqlServer(
                    "Server=.;Database=AI_DB;Trusted_Connection=True;TrustServerCertificate=True;");

                return new AppDbContext(optionsBuilder.Options);
            }
        }
    }
}
