namespace Superdev.Maui.Handlers
{
    /// <summary>
    /// Checks the visible index paths a list control reports against its current items source.
    /// UIKit can still report the index paths of the previous layout for a short while after a reload,
    /// e.g. when a grouped list is reset while a section insert animation is running. Indexing the items source
    /// with such a path fails, since the groups it refers to are gone.
    /// </summary>
    internal static class VisibleIndexPaths
    {
        /// <summary>
        /// Returns <c>true</c> if <paramref name="section" /> and <paramref name="item" /> exist in an items source
        /// with <paramref name="groupCount" /> groups. <paramref name="itemCountInGroup" /> is only called for an existing group.
        /// </summary>
        internal static bool IsInRange(int section, int item, int groupCount, Func<int, int> itemCountInGroup)
        {
            if (section < 0 || section >= groupCount || item < 0)
            {
                return false;
            }

            return item < itemCountInGroup(section);
        }
    }
}
