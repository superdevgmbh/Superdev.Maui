using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Android.Views;
using AndroidX.Core.View;
using AndroidX.Fragment.App;
using Microsoft.Maui.Platform;
using Superdev.Maui.Services;
using Color = Microsoft.Maui.Graphics.Color;

namespace Superdev.Maui.Platforms.Services
{
    /// <summary>
    /// Sets the system bar colors and the status bar style of the dialog window which hosts a modal page.
    /// </summary>
    /// <remarks>
    /// MAUI shows modal pages in a dialog window of their own. That window has its own system bars, whose colors come
    /// from the theme; <see cref="StatusBarService" /> only reaches the activity window.
    /// </remarks>
    internal sealed class PageWindowStatusBar : IStatusBarService
    {
        /// <summary>
        /// One instance per dialog: the pages of a modal <see cref="NavigationPage"/> share the same window.
        /// </summary>
        private static readonly ConditionalWeakTable<DialogFragment, PageWindowStatusBar> Instances = new();

        private readonly AWindow window;
        private readonly AView rootView;
        private readonly bool isEdgeToEdge;
        private readonly AColor defaultStatusBarColor;
        private readonly AColor defaultNavigationBarColor;
        private readonly bool defaultAppearanceLightStatusBars;

        private WindowInsetsHandler? insetsListener;
        private AColor? statusBarColor;
        private AColor? navigationBarColor;
        private StatusBarStyle? statusBarStyle;

        private PageWindowStatusBar(AWindow window, AView rootView)
        {
            this.window = window;
            this.rootView = rootView;
            this.isEdgeToEdge = StatusBarService.IsEdgeToEdgeEnforced(window.Context!);
            this.defaultStatusBarColor = new AColor(window.StatusBarColor);
            this.defaultNavigationBarColor = new AColor(window.NavigationBarColor);
            this.defaultAppearanceLightStatusBars = this.GetInsetsController().AppearanceLightStatusBars;
        }

        /// <summary>
        /// Gets the system bars of the dialog window which hosts <paramref name="page" />.
        /// </summary>
        /// <returns>
        /// <c>false</c> if the page is not (yet) shown in a dialog window.
        /// </returns>
        internal static bool TryGet(Page page, [NotNullWhen(true)] out PageWindowStatusBar? pageWindowStatusBar)
        {
            pageWindowStatusBar = null;

            if (page.Handler?.PlatformView is not AView { IsAttachedToWindow: true, RootView: AView decorView } ||
                Platform.CurrentActivity is not FragmentActivity activity ||
                Equals(decorView, activity.Window?.DecorView))
            {
                return false;
            }

            var dialogFragment = activity.SupportFragmentManager.Fragments
                .OfType<DialogFragment>()
                .FirstOrDefault(f => Equals(f.Dialog?.Window?.DecorView, decorView));

            if (dialogFragment?.Dialog?.Window is not AWindow window ||
                window.FindViewById(global::Android.Resource.Id.Content) is not AView rootView)
            {
                return false;
            }

            pageWindowStatusBar = Instances.GetValue(dialogFragment, _ => new PageWindowStatusBar(window, rootView));
            return true;
        }

        /// <summary>
        /// Nothing to restore: the dialog window keeps its system bars while the app is in the background.
        /// </summary>
        public void OnResume()
        {
        }

        public void SetStatusBarColor(Color? color)
        {
            this.statusBarColor = color?.ToPlatform();

            if (this.isEdgeToEdge)
            {
                this.UpdateInsetsListener();
            }
            else
            {
                this.window.AddFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
                this.window.ClearFlags(WindowManagerFlags.TranslucentStatus);
                this.window.SetStatusBarColor(this.statusBarColor ?? this.defaultStatusBarColor);
            }

            this.UpdateStyle();
        }

        public void SetNavigationBarColor(Color? color)
        {
            this.navigationBarColor = color?.ToPlatform();

            if (this.isEdgeToEdge)
            {
                this.UpdateInsetsListener();
            }
            else
            {
                this.window.AddFlags(WindowManagerFlags.DrawsSystemBarBackgrounds);
                this.window.ClearFlags(WindowManagerFlags.TranslucentNavigation);
                this.window.SetNavigationBarColor(this.navigationBarColor ?? this.defaultNavigationBarColor);
            }
        }

        public void SetStyle(StatusBarStyle statusBarStyle)
        {
            this.statusBarStyle = statusBarStyle;
            this.UpdateStyle();
        }

        /// <summary>
        /// A window which is not edge-to-edge fills its status bar with the theme's color (colorPrimaryDark) until the
        /// page sets one. The page's style is not meant for that color, so it only applies together with a page color.
        /// </summary>
        private void UpdateStyle()
        {
            var isStyleApplicable = this.isEdgeToEdge || this.statusBarColor != null;

            this.GetInsetsController().AppearanceLightStatusBars = isStyleApplicable && this.statusBarStyle is StatusBarStyle statusBarStyle
                ? statusBarStyle == StatusBarStyle.Light
                : this.defaultAppearanceLightStatusBars;
        }

        private void UpdateInsetsListener()
        {
            if (this.insetsListener == null)
            {
                if (this.statusBarColor == null && this.navigationBarColor == null)
                {
                    return;
                }

                this.insetsListener = new WindowInsetsHandler(this.rootView);
                ViewCompat.SetOnApplyWindowInsetsListener(this.rootView, this.insetsListener);
            }

            this.insetsListener.Update(this.statusBarColor, this.navigationBarColor);
            ViewCompat.RequestApplyInsets(this.rootView);
        }

        private WindowInsetsControllerCompat GetInsetsController()
        {
            return WindowCompat.GetInsetsController(this.window, this.window.DecorView)!;
        }
    }
}
