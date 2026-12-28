using System.Runtime.CompilerServices;
using Superdev.Maui.Services;

namespace Superdev.Maui.Behaviors
{
    /// <summary>
    /// StatusBarBehavior can be used to set the color and style of the status bar at the top of the page.
    /// </summary>
    /// <remarks>
    /// <see cref="StatusBarColor"/> and <see cref="StatusBarStyle"/> can only be used with static values
    /// or StaticResource bindings. This is due to a limitation in .NET MAUI (https://github.com/dotnet/maui/issues/23578).
    /// Use <c>StatusBar.Color</c> and <c>StatusBar.Style</c> if dynamic resource bindings (DynamicResource) is required.
    /// </remarks>
    public class StatusBarBehavior : BehaviorBase<Page>
    {
        private readonly Queue<string?> propertyChanges = new Queue<string?>();
        private bool hasBeenLoaded;

        /// <summary>
        /// <see cref="BindableProperty"/> that manages the StatusBarColor property.
        /// </summary>
        public static readonly BindableProperty StatusBarColorProperty = BindableProperty.Create(
            nameof(StatusBarColor),
            typeof(Color),
            typeof(StatusBarBehavior));

        /// <summary>
        /// Property that holds the value of the Status bar color.
        /// </summary>
        public Color StatusBarColor
        {
            get => (Color)this.GetValue(StatusBarColorProperty);
            set => this.SetValue(StatusBarColorProperty, value);
        }

        /// <summary>
        /// <see cref="BindableProperty"/> that manages the NavigationBarColor property.
        /// </summary>
        public static readonly BindableProperty NavigationBarColorProperty = BindableProperty.Create(
            nameof(NavigationBarColor),
            typeof(Color),
            typeof(StatusBarBehavior));

        /// <summary>
        /// Property that holds the value of the Status bar color.
        /// </summary>
        public Color NavigationBarColor
        {
            get => (Color)this.GetValue(NavigationBarColorProperty);
            set => this.SetValue(NavigationBarColorProperty, value);
        }

        /// <summary>
        /// <see cref="BindableProperty"/> that manages the StatusBarColor property.
        /// </summary>
        public static readonly BindableProperty StatusBarStyleProperty = BindableProperty.Create(
            nameof(StatusBarStyle),
            typeof(StatusBarStyle),
            typeof(StatusBarBehavior),
            StatusBarStyle.Default);

        /// <summary>
        /// Property that holds the value of the Status bar color.
        /// </summary>
        public StatusBarStyle StatusBarStyle
        {
            get => (StatusBarStyle)this.GetValue(StatusBarStyleProperty);
            set => this.SetValue(StatusBarStyleProperty, value);
        }

        private readonly IStatusBarService statusBarService;

        internal StatusBarBehavior(IStatusBarService statusBarService)
        {
            this.statusBarService = statusBarService;
        }

        public StatusBarBehavior()
            : this(IStatusBarService.Current)
        {
        }

        protected override void OnAttachedTo(Page page)
        {
            base.OnAttachedTo(page);
            page.Loaded += this.OnPageLoaded;
            page.Appearing += this.OnPageAppearing;

            // We replicate all property changes which occurred
            // while the AssociatedObject was not set yet.
            while (this.propertyChanges.TryDequeue(out var propertyName))
            {
                this.OnPropertyChanged(propertyName);
            }
        }

        protected override void OnDetachingFrom(Page page)
        {
            page.Loaded -= this.OnPageLoaded;
            page.Appearing -= this.OnPageAppearing;
            this.propertyChanges.Clear();
            this.hasBeenLoaded = false;
            base.OnDetachingFrom(page);
        }

        /// <summary>
        /// The system bars are applied once the page is loaded. Before, there may be no window to apply them to:
        /// iOS has no key window while the first page is created, and an Android modal page gets its dialog window
        /// only when it is shown.
        /// </summary>
        private void OnPageLoaded(object? sender, EventArgs e)
        {
            if (sender is Page page)
            {
                this.hasBeenLoaded = true;
                this.ApplySystemBars(page);
            }
        }

        /// <summary>
        /// A page which is shown anew (e.g. after a modal page was closed, or when the app returns from the
        /// background) is not necessarily loaded again; it only appears. The system bars are re-applied then, so
        /// that the values of a modal page do not outlive it. This must not depend on <see cref="VisualElement.IsLoaded"/>:
        /// iOS removes the page below a full-screen modal page from the window, and a FlyoutPage is not loaded
        /// again when it is put back. A page which appears for the first time is applied by <see cref="OnPageLoaded"/>.
        /// </summary>
        private void OnPageAppearing(object? sender, EventArgs e)
        {
            if (sender is Page page && this.hasBeenLoaded)
            {
                this.ApplySystemBars(page);
            }
        }

        private void ApplySystemBars(Page page)
        {
            var statusBarService = this.GetStatusBarService(page);

            if (this.IsSet(StatusBarColorProperty))
            {
                statusBarService.SetStatusBarColor(this.StatusBarColor);
            }

            if (this.IsSet(NavigationBarColorProperty))
            {
                statusBarService.SetNavigationBarColor(this.NavigationBarColor);
            }

            if (this.IsSet(StatusBarStyleProperty))
            {
                statusBarService.SetStyle(this.StatusBarStyle);
            }
        }

        /// <summary>
        /// Android shows modal pages in a window of their own, which <see cref="statusBarService"/> does not reach.
        /// </summary>
        private IStatusBarService GetStatusBarService(Page page)
        {
#if ANDROID
            if (Superdev.Maui.Platforms.Services.PageWindowStatusBar.TryGet(page, out var pageWindowStatusBar))
            {
                return pageWindowStatusBar;
            }
#endif
            return this.statusBarService;
        }

        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (this.AssociatedObject is not { IsLoaded: true } page)
            {
                // Applied by OnPageLoaded.
                if (this.AssociatedObject == null)
                {
                    this.propertyChanges.Enqueue(propertyName);
                }

                return;
            }

            if (propertyName == StatusBarColorProperty.PropertyName)
            {
                this.GetStatusBarService(page).SetStatusBarColor(this.StatusBarColor);
            }
            else if (propertyName == NavigationBarColorProperty.PropertyName)
            {
                this.GetStatusBarService(page).SetNavigationBarColor(this.NavigationBarColor);
            }
            else if (propertyName == StatusBarStyleProperty.PropertyName)
            {
                this.GetStatusBarService(page).SetStyle(this.StatusBarStyle);
            }
        }
    }
}