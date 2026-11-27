using Foundation;
using Microsoft.Maui.LifecycleEvents;
using UIKit;

namespace LitGe
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
        public override UIWindow? Window { get; set; }

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            if (UIDevice.CurrentDevice.CheckSystemVersion(13, 0))
            {
                // Use this if you want to set Light Mode
                //OverrideUserInterfaceStyle = UIUserInterfaceStyle.Light;
            }

            return base.FinishedLaunching(application, launchOptions);
        }

        // Since adopting the UIScene lifecycle (SceneDelegate, build 134), MAUI destroys the
        // MAUI Window when the scene disconnects, and then tries to destroy it AGAIN from its
        // own WillTerminate handler -> InvalidOperationException("Window was already destroyed")
        // -> SIGABRT while the app is being closed (e.g. swiped away while audio is playing).
        // Instead of base.WillTerminate (which stops at the first throwing handler), run every
        // registered WillTerminate handler individually so one failure can't crash the app
        // or prevent the remaining handlers from running.
        public override void WillTerminate(UIApplication application)
        {
            var lifecycle = IPlatformApplication.Current?.Services?.GetService(typeof(ILifecycleEventService)) as ILifecycleEventService;
            if (lifecycle == null)
                return;

            foreach (var handler in lifecycle.GetEventDelegates<iOSLifecycle.WillTerminate>(nameof(iOSLifecycle.WillTerminate)))
            {
                try
                {
                    handler(application);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"WillTerminate handler failed (ignored): {ex.Message}");
                }
            }
        }
    }
}