using Superdev.Maui.Localization;
using Superdev.Maui.Navigation;

namespace Superdev.Maui
{
    public class SuperdevMauiOptions
    {
        /// <summary>
        /// Configures the navigation behavior.
        /// </summary>
        public NavigationOptions Navigation { get; } = new NavigationOptions();

        /// <summary>
        /// Stops all layouts from padding themselves away from the safe area.
        /// If you ignore safe area for all layouts, it's your responsibility to add safe area padding if necessary.
        /// This is the workaround discussed in this MAUI issue: https://github.com/dotnet/maui/issues/12417.
        /// On .NET 10, it only applies to iOS and only to layouts without an explicit <c>SafeAreaEdges</c> value;
        /// on Android it would remove all system bar and keyboard insets from the app.
        /// Default: <c>false</c>
        /// </summary>
#if NET10_0_OR_GREATER
        [Obsolete("MAUI 10 handles safe areas per element: set SafeAreaEdges on pages and layouts instead. " +
                  "On .NET 10, this option only applies to iOS.", error: false)]
#endif
        public bool IgnoreSafeArea { get; set; } = false;

        /// <summary>
        /// When enabled, automatically clears Behaviors, Triggers, and Effects
        /// from all UI elements once a page is no longer in use.
        /// </summary>
        public bool AutoCleanupPage { get; set; } = true;

        /// <summary>
        /// Defines the translation provider used to resolve translation keys to localized strings.
        /// </summary>
        public ITranslationProvider TranslationProvider { get; set; } = new DefaultTranslationProvider();
    }
}