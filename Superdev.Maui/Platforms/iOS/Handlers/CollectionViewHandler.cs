using Foundation;
using Microsoft.Maui.Controls.Handlers.Items;
using Microsoft.Maui.Controls.Handlers.Items2;
using Superdev.Maui.Controls;
using Superdev.Maui.Handlers;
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

        protected override ItemsViewController2<ReorderableItemsView> CreateController(ReorderableItemsView itemsView, UICollectionViewLayout layout)
        {
            return new CollectionViewController(itemsView, layout);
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

        private sealed class CollectionViewController : ReorderableItemsViewController2<ReorderableItemsView>
        {
            public CollectionViewController(ReorderableItemsView reorderableItemsView, UICollectionViewLayout layout)
                : base(reorderableItemsView, layout)
            {
            }

            protected override UICollectionViewDelegateFlowLayout CreateDelegator()
            {
                return new CollectionViewDelegator(this.ItemsViewLayout, this);
            }
        }

        /// <summary>
        /// Ignores visible index paths which UIKit still reports from the previous layout, e.g. after the groups of a grouped
        /// list were reset while a section insert animation was running. MAUI's <c>ItemsViewDelegator2.GetItemIndex</c> sums
        /// <see cref="IItemsViewSource.ItemCountInGroup" /> up to such a path without a bounds check, which throws on scroll
        /// (e.g. pull-to-refresh) and crashes the app. Scroll events are skipped until UIKit's next layout pass updates the paths.
        /// This override can be removed once MAUI validates the paths itself.
        /// </summary>
        private sealed class CollectionViewDelegator : ReorderableItemsViewDelegator2<ReorderableItemsView, ReorderableItemsViewController2<ReorderableItemsView>>
        {
            public CollectionViewDelegator(UICollectionViewLayout itemsViewLayout, ReorderableItemsViewController2<ReorderableItemsView> itemsViewController)
                : base(itemsViewLayout, itemsViewController)
            {
            }

            protected override (bool VisibleItems, NSIndexPath First, NSIndexPath Center, NSIndexPath Last) GetVisibleItemsIndexPath()
            {
                var visibleItemsIndexPath = base.GetVisibleItemsIndexPath();
                if (visibleItemsIndexPath.VisibleItems &&
                    this.ViewController?.ItemsSource is IItemsViewSource itemsSource &&
                    !(IsInRange(visibleItemsIndexPath.First, itemsSource) &&
                      IsInRange(visibleItemsIndexPath.Center, itemsSource) &&
                      IsInRange(visibleItemsIndexPath.Last, itemsSource)))
                {
                    return (false, null!, null!, null!);
                }

                return visibleItemsIndexPath;
            }

            private static bool IsInRange(NSIndexPath? indexPath, IItemsViewSource itemsSource)
            {
                return indexPath != null &&
                       VisibleIndexPaths.IsInRange(
                           (int)indexPath.Section,
                           (int)indexPath.Item,
                           itemsSource.GroupCount,
                           s => itemsSource.ItemCountInGroup(s));
            }
        }
    }
}
