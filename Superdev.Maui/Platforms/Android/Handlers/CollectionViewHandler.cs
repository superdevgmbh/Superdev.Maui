using AndroidX.Core.View;
using AndroidX.RecyclerView.Widget;
using Superdev.Maui.Controls;

namespace Superdev.Maui.Platforms.Handlers
{
    using PM = PropertyMapper<CollectionView, CollectionViewHandler>;

    public class CollectionViewHandler : Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler
    {
        public new static readonly PM Mapper = new PM(Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper)
        {
            [CollectionViewExtensions.HasSystemBarInset] = MapHasSystemBarInset
        };

        private bool hasSystemBarInset;
        private int bottomInset;

        public CollectionViewHandler(PropertyMapper? mapper = null)
            : base(mapper ?? Mapper)
        {
        }

        public CollectionViewHandler()
            : base(Mapper)
        {
        }

        public override void PlatformArrange(Rect frame)
        {
            base.PlatformArrange(frame);
            this.UpdateBottomInset();
        }

        protected override void DisconnectHandler(RecyclerView platformView)
        {
            this.hasSystemBarInset = false;
            this.bottomInset = 0;
            base.DisconnectHandler(platformView);
        }

        private static void MapHasSystemBarInset(CollectionViewHandler handler, CollectionView collectionView)
        {
            var hasSystemBarInset = CollectionViewExtensions.GetHasSystemBarInset(collectionView);
            if (hasSystemBarInset == handler.hasSystemBarInset)
            {
                return;
            }

            handler.hasSystemBarInset = hasSystemBarInset;
            handler.PlatformView.SetClipToPadding(!hasSystemBarInset);
            handler.UpdateBottomInset();
        }

        private void UpdateBottomInset()
        {
            var recyclerView = this.PlatformView;
            var bottom = this.hasSystemBarInset ? GetBottomOverlap(recyclerView) : 0;
            if (bottom != this.bottomInset)
            {
                this.bottomInset = bottom;
                recyclerView.SetPadding(recyclerView.PaddingLeft, recyclerView.PaddingTop, recyclerView.PaddingRight, bottom);
            }
        }

        /// <summary>
        /// The height of the part of <paramref name="view" /> which lies under the bottom system bar.
        /// </summary>
        private static int GetBottomOverlap(AView view)
        {
            var insets = ViewCompat.GetRootWindowInsets(view)?.GetInsets(WindowInsetsCompat.Type.SystemBars());
            if (insets == null || view.RootView is not AView rootView)
            {
                return 0;
            }

            var location = new int[2];
            view.GetLocationInWindow(location);
            var viewBottom = location[1] + view.Height;
            var barTop = rootView.Height - insets.Bottom;

            return Math.Max(0, viewBottom - barTop);
        }
    }
}
