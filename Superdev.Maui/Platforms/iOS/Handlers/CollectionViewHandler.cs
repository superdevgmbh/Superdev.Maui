using Microsoft.Maui.Controls.Handlers.Items2;
using Superdev.Maui.Controls;
using UIKit;

namespace Superdev.Maui.Platforms.Handlers
{
    using PM = PropertyMapper<CollectionView, CollectionViewHandler>;

    public class CollectionViewHandler : CollectionViewHandler2
    {
        public new static readonly PM Mapper = new PM(CollectionViewHandler2.Mapper)
        {
            [CollectionViewExtensions.HasSystemBarInset] = MapHasSystemBarInset
        };

        private nfloat bottomInset;

        public CollectionViewHandler(PropertyMapper? mapper = null)
            : base(mapper ?? Mapper)
        {
        }

        public CollectionViewHandler()
            : base(Mapper)
        {
        }

        public override void PlatformArrange(Rect rect)
        {
            base.PlatformArrange(rect);
            this.UpdateBottomInset();
        }

        protected override void DisconnectHandler(UIView platformView)
        {
            this.bottomInset = 0;
            base.DisconnectHandler(platformView);
        }

        private static void MapHasSystemBarInset(CollectionViewHandler handler, CollectionView collectionView)
        {
            handler.UpdateBottomInset();
        }

        private void UpdateBottomInset()
        {
            if (this.VirtualView is not CollectionView view || this.Controller?.CollectionView is not UICollectionView collectionView)
            {
                return;
            }

            var bottom = CollectionViewExtensions.GetHasSystemBarInset(view) ? GetBottomOverlap(collectionView) : 0;
            if (bottom != this.bottomInset)
            {
                this.bottomInset = bottom;
                collectionView.ContentInset = collectionView.ContentInset with { Bottom = bottom };
                collectionView.VerticalScrollIndicatorInsets = collectionView.VerticalScrollIndicatorInsets with { Bottom = bottom };
            }
        }

        /// <summary>
        /// The height of the part of <paramref name="view" /> which lies under the home indicator.
        /// </summary>
        private static nfloat GetBottomOverlap(UIView view)
        {
            if (view.Window is not UIWindow window)
            {
                return 0;
            }

            var viewBottom = view.ConvertRectToView(view.Bounds, window).Bottom;
            var safeAreaBottom = window.Bounds.Height - window.SafeAreaInsets.Bottom;

            return (nfloat)Math.Max(0, viewBottom - safeAreaBottom);
        }
    }
}
