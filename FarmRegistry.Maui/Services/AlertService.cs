using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Maui.Services
{
    public class AlertService
    {
        public async Task ShowAlertAsync(string title, string message)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, "OK");
        }
        public async Task<bool> ShowConfirmAsync(string title, string message, string acceptButton = "Yes", string cancelButton = "No")
        {
            return await Application.Current.MainPage.DisplayAlert(title, message, acceptButton, cancelButton);
        }

    }
}
