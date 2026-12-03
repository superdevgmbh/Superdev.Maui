using Microsoft.Extensions.Logging;
using Superdev.Maui.Effects;

namespace Superdev.Maui.Platforms.Effects
{
    /// <summary>
    ///     Adds safe-area padding to the bottom of the UI element.
    /// </summary>
#if NET10_0_OR_GREATER
    [Obsolete(Superdev.Maui.Effects.SafeAreaPaddingObsolete.Message, error: false)]
#endif
    public class SafeAreaBottomPaddingPlatformEffect : SafeAreaPaddingPlatformEffect
    {
        private readonly SafeAreaPaddingLayout safeAreaPaddingLayout;

        public SafeAreaBottomPaddingPlatformEffect()
        {
            this.safeAreaPaddingLayout = new SafeAreaPaddingLayout(SafeAreaPaddingLayout.PaddingPosition.Bottom);
        }

        protected override Thickness GetSafeAreaPadding(Thickness originalPadding, SafeAreaPaddingLayout _, Thickness safeAreaInsets, bool includeStatusBar)
        {
            var safeAreaPadding = base.GetSafeAreaPadding(originalPadding, this.safeAreaPaddingLayout, safeAreaInsets, includeStatusBar: false);

            if (IsDebugLogging)
            {
                Logger.LogDebug("SafeAreaBottomPaddingEffect computed the padding {Left}, {Top}, {Right}, {Bottom}",
                    safeAreaPadding.Left, safeAreaPadding.Top, safeAreaPadding.Right, safeAreaPadding.Bottom);
            }

            return safeAreaPadding;
        }
    }
}