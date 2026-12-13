using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Maui.Behaviors;
using LitGe.Lib.Services;
using LitGe.Pages;
using Newtonsoft.Json;

namespace LitGe
{
    public partial class AppShell : Shell
    {
        private static bool _routesRegistered;
        private bool _statusBarConfigured;

        [Obsolete]
        public AppShell()
        {
            InitializeComponent();

            BindingContext = this;

            if (!_routesRegistered)
            {
                _routesRegistered = true;
                Routing.RegisterRoute(nameof(Authenticator), typeof(Authenticator));
                Routing.RegisterRoute(nameof(NoInternetRealm), typeof(NoInternetRealm));
            }

            Loaded += OnAppShellLoaded;
        }

        private void OnAppShellLoaded(object? sender, EventArgs e)
        {
            if (_statusBarConfigured)
                return;

            _statusBarConfigured = true;

#if ANDROID
            try
            {
                Behaviors.Add(
                    new StatusBarBehavior
                    {
                        StatusBarStyle = CommunityToolkit.Maui.Core.StatusBarStyle.LightContent,
                        StatusBarColor = Colors.Black,
                    }
                );
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"AppShell StatusBarBehavior setup skipped: {ex.Message}");
            }
#endif
        }
    }
}
