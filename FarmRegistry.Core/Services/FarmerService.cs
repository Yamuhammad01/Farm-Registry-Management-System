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

        // get all farmers
        public async Task<List<GetFarmerDto>> GetAllAsync()
        {
            var farmer = await _context.Farmers
                .Select(f => new GetFarmerDto
                {
                    Id = f.Id,
                    FirstName = f.FirstName,
                    LastName = f.LastName,
                    Email = f.Email,
                    Gender = f.Gender,
                    PhoneNumber = f.PhoneNumber
                })
                .ToListAsync();
            return farmer;
        }

        // get a farmer by his nin 
        public async Task<GetFarmerByNinDto> GetFarmerByNinAsync(string nin)
        {
            if (string.IsNullOrWhiteSpace(nin))
                return null;

            var farmer = await _context.Farmers
                .Where(f => f.NIN == nin)
                .Select(f => new GetFarmerByNinDto
                {
                    FirstName = f.FirstName,
                    MiddleName = f.MiddleName,
                    LastName = f.LastName,
                    NIN = f.NIN,
                    BVN = f.BVN
                })
                .FirstOrDefaultAsync();

            return farmer;
        }

        public async Task AddAsync(AddFarmerDto request)
        {
            var farmer = new Farmers
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                NIN = request.NIN,
                BVN = request.BVN,
                Gender = request.Gender,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                OtherPhoneNumber = request.OtherPhoneNumber,
                Address = request.Address,
                State = request.State,
                LGA = request.LGA,
                Ward = request.Ward,
                IdCardNumber = request.IdCardNumber,
                NextOfKin = request.NextOfKin,
                NextOfKinPhoneNumber = request.NextOfKinPhoneNumber,
                NextOfKinAddress = request.NextOfKinAddress,
                NextOfKinRelationship = request.NextOfKinRelationship,
                ImagePath = request.ImagePath,
                FingerPrintPath = request.FingerPrintPath,
                FingerPrintPath2 = request.FingerPrintPath2,
                IDCardImagePath = request.IDCardImagePath
                
            };

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();
        }

        // add a farm item 
        public async Task AddFarmItemAsync(AddFarmItemDto request)
        {
            var farmerItems = new FarmItems
            {
               
                Item = request.Item,
                Brand = request.Brand,
                Hectare = request.Hectare,
                Description = request.Description,
                CostGasoline  = request.CostGasoline,
                Unit = request.Unit,
                UnitCost = request.UnitCost,
                CostSolar = request.CostSolar,
                CostSolarPanel = request.CostSolarPanel,
            };

            _context.FarmItems.Add(farmerItems);
            await _context.SaveChangesAsync();
        }



        // update a farmer's details
        public async Task<bool> UpdateFarmerAsync(UpdateFarmerDto dto)
        {
            var existing = await _context.Farmers.FindAsync(dto.Id);
            if (existing == null)
                return false;

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.NIN = dto.NIN;
            existing.BVN = dto.BVN;
            existing.Gender = dto.Gender;
            existing.PhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
