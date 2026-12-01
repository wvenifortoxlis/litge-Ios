using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LitGe.Pages
{
    public partial class Skeleteon : BoxView
    {
        private bool _isActive = true;

        public Skeleteon()
        {
            Unloaded += (_, _) => _isActive = false;
            HandlerChanged += (_, _) =>
            {
                if (Handler == null)
                    _isActive = false;
            };

            Dispatcher.StartTimer(
                TimeSpan.FromSeconds(1),
                () =>
                {
                    if (!_isActive || Handler == null || !IsVisible)
                        return false;

                    _ = PulseAsync();
                    return _isActive;
                }
            );
        }

        private async Task PulseAsync()
        {
            try
            {
                if (!_isActive || Handler == null) return;
                await this.FadeTo(0.2, 500, Easing.CubicIn);
                if (!_isActive || Handler == null) return;
                await this.FadeTo(1, 500, Easing.CubicOut);
            }
            catch
            {
                // Ignore animation cancellation if view is detached during state switch
            }
        }
    }
}
