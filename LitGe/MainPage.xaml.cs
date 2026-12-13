using System.Diagnostics;
using System.IO;
using System.Reflection;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Animations;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;
using LitGe.Lib;
using LitGe.Lib.Services;
using LitGe.Pages;
using ResourceManager = LitGe.Lib.ResourceManager.ResourceManager;

namespace LitGe
{
    public partial class MainPage : ContentPage
    {
        //private double sheetStartY = 0; // The starting Y position of the sheet before dragging
        //private double totalY = 0;      // Total movement of the drag

        [Obsolete]
        public MainPage(ResourceManager resourceManager)
        {
            InitializeComponent();

            DeviceDisplay.MainDisplayInfoChanged += (sender, args) =>
            {
                try
                {
                    DisplayOrientation orientation = args.DisplayInfo.Orientation;

                    if (orientation == DisplayOrientation.Landscape)
                    {
                        MessagingCenter.Send<MainPage, SCREEN_DISPLAY>(
                            this,
                            nameof(SCREEN_DISPLAY),
                            SCREEN_DISPLAY.Landscape
                        );
                    }
                    else if (orientation == DisplayOrientation.Portrait)
                    {
                        MessagingCenter.Send<MainPage, SCREEN_DISPLAY>(
                            this,
                            nameof(SCREEN_DISPLAY),
                            SCREEN_DISPLAY.Portrait
                        );
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"MainDisplayInfoChanged handling failed: {ex.Message}");
                }
            };
            ResourceManager = resourceManager;
            resourceManager.StatusBarChangeRequestEvent += (sender, args) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        Behaviors.Add(args.NewBehavior);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"StatusBarChangeRequestEvent failed: {ex.Message}");
                    }
                });
            };
        }

        public ResourceManager ResourceManager { get; }

        //private void OnPanUpdated(object sender, PanUpdatedEventArgs e)
        //{
        //    switch (e.StatusType)
        //    {
        //        //case GestureStatus.Started:
        //        //    // When dragging starts, capture the current Y position of the bottom sheet
        //        //    sheetStartY = BottomSheet.TranslationY;
        //        //    break;

        //        case GestureStatus.Running:
        //            // As the user moves their finger, calculate the new Y position for the bottom sheet
        //            //totalY = sheetStartY + e.TotalY;

        //            // Ensure the bottom sheet doesn't go beyond the screen bounds (negative Y values)
        //            if (BottomSheet.TranslationY >= 0)
        //            {
        //                BottomSheet.TranslationY += e.TotalY;
        //            }
        //            else
        //            {
        //                BottomSheet.TranslationY = 0;
        //            }

        //            break;

        //            //case GestureStatus.Completed:
        //            //    // On release, snap to either full view or hidden based on where the sheet is
        //            //    if (BottomSheet.TranslationY > screenHeight / 2)
        //            //    {
        //            //        // Snap back to bottom (hidden)
        //            //        BottomSheet.TranslateTo(0, screenHeight, 250, Easing.SinInOut);
        //            //    }
        //            //    else
        //            //    {
        //            //        // Snap fully open
        //            //        BottomSheet.TranslateTo(0, 0, 250, Easing.SinInOut);
        //            //    }
        //            //    break;
        //    }
        //}

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                if (Preferences.Default.Get("logged", false) && Shell.Current != null)
                {
                    await Shell.Current.GoToAsync(nameof(Authenticator), true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MainPage.OnAppearing navigation failed: {ex.Message}");
            }
        }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.GoToAsync(nameof(Authenticator), true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MainPage.LoginButton_Clicked navigation failed: {ex.Message}");
            }
        }

    }
}
