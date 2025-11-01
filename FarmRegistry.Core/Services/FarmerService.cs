using FarmRegistry.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmRegistry.Core.Repository;
using Microsoft.EntityFrameworkCore;
using FarmRegistry.Core.DTOs;

namespace FarmRegistry.Core.Services
{
    public class FarmerService
    {
        private readonly FarmRegistryDbContext _context;
        public FarmerService(FarmRegistryDbContext context)
        {
            _context = context;
        }

        public async Task<List<Farmers>> GetAllAsync() =>
            await _context.Farmers.AsNoTracking().ToListAsync();

        public async Task AddAsync(AddFarmerDto request)
        {
            var farmer = new Farmers
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                NIN = request.NIN,
                BVN = request.BVN,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber
            };

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();
        }
    }
}
