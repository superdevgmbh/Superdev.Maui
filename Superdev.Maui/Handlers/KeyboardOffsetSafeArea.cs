#if NET10_0_OR_GREATER
using Superdev.Maui.Controls;

namespace Superdev.Maui.Handlers
{
    /// <summary>
    /// Maps <see cref="PageExtensions.HasKeyboardOffsetProperty" /> onto MAUI 10's safe area handling: while it is
    /// <c>true</c>, the page's bottom edge also avoids the soft input (<see cref="SafeAreaRegions.SoftInput" />).
    /// MAUI then pads the page by the keyboard height on iOS and Android - on Android 15+ edge-to-edge windows, this is
    /// the only way to get the keyboard inset, since <c>adjustResize</c> no longer resizes the window.
    /// </summary>
    internal sealed class KeyboardOffsetSafeArea
    {
        private bool isApplied;
        private bool wasSafeAreaEdgesSet;
        private SafeAreaEdges originalSafeAreaEdges;

        internal void Update(ContentPage contentPage)
        {
            if (PageExtensions.GetHasKeyboardOffset(contentPage) == true)
            {
                this.Apply(contentPage);
            }
            else
            {
                this.Reset(contentPage);
            }
        }

        private void Apply(ContentPage contentPage)
        {
            if (this.isApplied)
            {
                return;
            }

            this.wasSafeAreaEdgesSet = contentPage.IsSet(ContentPage.SafeAreaEdgesProperty);
            this.originalSafeAreaEdges = contentPage.SafeAreaEdges;
            contentPage.SafeAreaEdges = WithBottomSoftInput(this.originalSafeAreaEdges);
            this.isApplied = true;
        }

        private void Reset(ContentPage contentPage)
        {
            if (!this.isApplied)
            {
                return;
            }

            if (this.wasSafeAreaEdgesSet)
            {
                contentPage.SafeAreaEdges = this.originalSafeAreaEdges;
            }
            else
            {
                contentPage.ClearValue(ContentPage.SafeAreaEdgesProperty);
            }

            this.isApplied = false;
        }

        /// <summary>
        /// Adds <see cref="SafeAreaRegions.SoftInput" /> to the bottom edge and keeps all other edges.
        /// A page's <see cref="SafeAreaRegions.Default" /> means <see cref="SafeAreaRegions.None" />.
        /// </summary>
        internal static SafeAreaEdges WithBottomSoftInput(SafeAreaEdges safeAreaEdges)
        {
            var bottom = safeAreaEdges.Bottom switch
            {
                SafeAreaRegions.Default => SafeAreaRegions.SoftInput,
                SafeAreaRegions.All => SafeAreaRegions.All,
                var region => region | SafeAreaRegions.SoftInput
            };

            return new SafeAreaEdges(safeAreaEdges.Left, safeAreaEdges.Top, safeAreaEdges.Right, bottom);
        }
    }
}
#endif
