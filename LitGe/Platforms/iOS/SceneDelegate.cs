using System;
using Foundation;
using Microsoft.Maui;
using UIKit;

namespace LitGe
{
    [Register("SceneDelegate")]
    public class SceneDelegate : MauiUISceneDelegate
    {
        public override void DidDisconnect(UIScene scene)
        {
            try
            {
                base.DidDisconnect(scene);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SceneDelegate.DidDisconnect error (ignored): {ex.Message}");
            }
        }
    }
}
