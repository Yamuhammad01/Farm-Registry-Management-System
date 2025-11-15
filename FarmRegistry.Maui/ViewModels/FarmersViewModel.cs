using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Core.DTOs;
using FarmRegistry.Core.Services;
using FarmRegistry.Maui.Pages;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
        // public ICommand EditFarmerCommand { get; }
        // Use IAsyncRelayCommand instead of ICommand
        public IAsyncRelayCommand<UpdateFarmerDto> EditFarmerCommand { get; }



        public FarmersViewModel(FarmerService farmerService)
        {
            _farmerService = farmerService;
            LoadFarmersCommand = new Command(async () => await LoadFarmersAsync());
            _ = LoadFarmersAsync(); // auto-load on start
            EditFarmerCommand = new AsyncRelayCommand<UpdateFarmerDto>(GoToEditPage);
            _ = LoadFarmersAsync();
        }

        private async Task LoadFarmersAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = false;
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
        //go to edit page 
        private async Task GoToEditPage(UpdateFarmerDto farmer)
        {
            if (farmer == null)
                return;
            // Navigate to Edit Page with selected farmer
            await Shell.Current.GoToAsync(nameof(EditFarmerPage), true, new Dictionary<string, object>
        {
            { "Farmer", farmer }
        });
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;
            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
