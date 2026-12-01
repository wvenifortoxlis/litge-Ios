using LitGe.Pages;
using Mopups.Interfaces;
using Mopups.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LitGe.Lib.Services
{
    internal class LoadingService : ILoadingService, IDisposable
    {
        private readonly IPopupNavigation _navigation;

        public LoadingService()
        {
            _navigation = MopupService.Instance;
        }

        public async Task HideAsync()
        {
            try
            {
                if (_navigation.PopupStack.Count > 0)
                {
                    await _navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadingService.HideAsync skipped: {ex.Message}");
            }
        }

        public async void Dispose()
        {
            await HideAsync();
        }

        public async Task<IDisposable> Show()
        {
            try
            {
                await _navigation.PushAsync(new Loading(), true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadingService.Show skipped: {ex.Message}");
            }
            return this;
        }
    }

    public interface ILoadingService
    {
        Task<IDisposable> Show();
        Task HideAsync();
    }
}