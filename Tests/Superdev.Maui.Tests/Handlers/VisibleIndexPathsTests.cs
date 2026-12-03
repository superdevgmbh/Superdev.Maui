using Superdev.Maui.Handlers;

namespace Superdev.Maui.Tests.Handlers
{
    public class VisibleIndexPathsTests
    {
        [Theory]
        [InlineData(0, 0)]
        [InlineData(1, 2)]
        public void ShouldBeInRange_ExistingIndexPath(int section, int item)
        {
            // Arrange
            int[] itemCounts = [1, 3];

            // Act
            var isInRange = VisibleIndexPaths.IsInRange(section, item, itemCounts.Length, s => itemCounts[s]);

            // Assert
            isInRange.Should().BeTrue();
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 3)]
        [InlineData(0, -1)]
        public void ShouldNotBeInRange_ItemOutsideGroup(int section, int item)
        {
            // Arrange
            int[] itemCounts = [1, 3];

            // Act
            var isInRange = VisibleIndexPaths.IsInRange(section, item, itemCounts.Length, s => itemCounts[s]);

            // Assert
            isInRange.Should().BeFalse();
        }

        [Theory]
        [InlineData(2, 0, 2)]
        [InlineData(0, 0, 0)]
        [InlineData(-1, 0, 2)]
        public void ShouldNotBeInRange_SectionOutsideGroups(int section, int item, int groupCount)
        {
            // Arrange
            var itemCountInGroupCalls = new List<int>();

            int ItemCountInGroup(int s)
            {
                itemCountInGroupCalls.Add(s);
                return 10;
            }

            // Act
            var isInRange = VisibleIndexPaths.IsInRange(section, item, groupCount, ItemCountInGroup);

            // Assert
            isInRange.Should().BeFalse();
            itemCountInGroupCalls.Should().BeEmpty();
        }
    }
}
