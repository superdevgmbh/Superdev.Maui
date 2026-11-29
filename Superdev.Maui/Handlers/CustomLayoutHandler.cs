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
                    layout.IgnoreSafeArea = true;
                }
#endif
            });
        }
    }
}