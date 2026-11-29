using Android.OS;
using Android.Views;
using Superdev.Maui.Services;

namespace Superdev.Maui.Platforms.Services
{
    /// <summary>
    /// MAUI shows modal pages in a dialog window of their own. That window has its own status bar appearance, which
    /// MAUI derives from the luminance of the theme's <c>colorPrimary</c>; <see cref="StatusBarService" /> only
    /// reaches the activity window.
    /// </summary>
    internal static class PageWindowStatusBar
    {
        /// <summary>
        /// Applies <paramref name="statusBarStyle" /> to the dialog window which hosts <paramref name="page" />.
        /// Below API 35, dialog windows are not edge-to-edge and draw their own status bar background
        /// (colorPrimaryDark), so the page's style is not applied there.
        /// </summary>
        /// <returns>
        /// <c>false</c> if the page is not (yet) shown in a window other than the activity window.
        /// </returns>
        internal static bool TrySetStyle(Page page, StatusBarStyle statusBarStyle)
        {
            if (page.Handler?.PlatformView is not AView { IsAttachedToWindow: true } pageView)
            {
                return false;
            }

            var activityDecorView = Platform.CurrentActivity?.Window?.DecorView;
            if (activityDecorView == null || ReferenceEquals(pageView.RootView, activityDecorView))
            {
                return false;
            }

            if ((int)Build.VERSION.SdkInt < 35 || pageView.WindowInsetsController is not IWindowInsetsController windowInsetsController)
            {
                return true;
            }

            var appearance = statusBarStyle == StatusBarStyle.Light
                ? (int)WindowInsetsControllerAppearance.LightStatusBars
                : 0;

            windowInsetsController.SetSystemBarsAppearance(appearance, (int)WindowInsetsControllerAppearance.LightStatusBars);
            return true;
        }
    }
}
