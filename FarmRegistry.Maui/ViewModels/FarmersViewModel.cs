using FarmRegistry.Core.DTOs;
using FarmRegistry.Core.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class FarmersViewModel : BindableObject
    {
        private readonly FarmerService _farmerService;

        public ObservableCollection<GetFarmerDto> Farmers { get; } = new();

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy == value) return;
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadFarmersCommand { get; }

        public FarmersViewModel(FarmerService farmerService)
        {
            _farmerService = farmerService;
            LoadFarmersCommand = new Command(async () => await LoadFarmersAsync());
            _ = LoadFarmersAsync(); // auto-load on start
        }

        private async Task LoadFarmersAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                Farmers.Clear();
                var result = await _farmerService.GetAllAsync();

                foreach (var farmer in result)
                    Farmers.Add(farmer);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
