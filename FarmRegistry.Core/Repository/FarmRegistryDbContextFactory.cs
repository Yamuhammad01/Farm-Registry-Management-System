using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Core.Repository
{
    public class FarmRegistryDbContextFactory : IDesignTimeDbContextFactory<FarmRegistryDbContext>
    {
        public FarmRegistryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FarmRegistryDbContext>();

            // 
            optionsBuilder.UseSqlServer("Server=DESKTOP-2PC1NCD;Database=Farm-Registry-Db; Trusted_Connection=True;TrustServerCertificate=True");

            return new FarmRegistryDbContext(optionsBuilder.Options);
        }
    }
}