using Microsoft.Maui.Handlers;

namespace Superdev.Maui.Handlers
{
    public class CustomLayoutHandler : LayoutHandler
    {
        static CustomLayoutHandler()
        {
            Mapper.AppendToMapping("GlobalIgnoreSafeArea", (_, v) =>
            {
#if NET10_0_OR_GREATER
                // Layout.IgnoreSafeArea would override even an explicit SafeAreaEdges value.
                if (v is Layout layout && !layout.IsSet(Layout.SafeAreaEdgesProperty))
                {
                    layout.SafeAreaEdges = SafeAreaEdges.None;
                }
#else
                if (v is Layout layout)
                {
                    // The replacement this member points at, SafeAreaElement.IgnoreSafeArea, is internal
                    // in Microsoft.Maui.Controls 10.0, so there is no public API to migrate to yet.
#pragma warning disable CS0618
                    layout.IgnoreSafeArea = true;
#pragma warning restore CS0618
                }
#endif
            });
        }
    }
}