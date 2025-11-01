using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Core.Entities;
using FarmRegistry.Core.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FarmRegistry.Core.DTOs;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class FarmersViewModel : ObservableObject
    {
        private readonly FarmerService _farmerService;

        [ObservableProperty]
        private ObservableCollection<Farmers> farmers = new();

        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string NIN { get; set; }
        public string BVN { get; set; } 
        //public DateTime DateTime { get; set; } = DateTime.MinValue;
        public string Gender { get; set; }
        public string Religion { get; set; } 

        public FarmersViewModel(FarmerService farmerService)
        {
            _farmerService = farmerService;
        }

        [RelayCommand]
        public async Task LoadFarmersAsync()
        {
            var list = await _farmerService.GetAllAsync();
            Farmers = new ObservableCollection<Farmers>(list);
        }

        [RelayCommand]
        public async Task AddFarmerAsync()
        {
            try
            {
                var farmer = new AddFarmerDto
                { FirstName = FirstName, 
                    LastName = LastName,
                    NIN = NIN,
                    BVN =  BVN,
                    Gender = Gender,
                  //  Religion = Religion
                };
                await _farmerService.AddAsync(farmer);

              //  await _alertService.ShowAlertAsync("Success", "Farmer added!");
            }


            catch (Exception ex)
            {
                // Log and show an alert instead of crashing
                System.Diagnostics.Debug.WriteLine($"Error: {ex}");
               // await _alertService.ShowAlertAsync("Error", ex.Message);
            }
            await LoadFarmersAsync(); // Refresh list
        }
    }
}
