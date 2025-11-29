using FarmRegistry.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Core.Repository
{
    public class FarmRegistryDbContext : DbContext
    {
        public FarmRegistryDbContext(DbContextOptions<FarmRegistryDbContext> options) : base(options) { }
        public DbSet<Farmers> Farmers { get; set; }
        public DbSet<FarmItems> FarmItems { get; set; }
    }
}
