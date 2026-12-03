using Superdev.Maui.Controls;
using Superdev.Maui.Handlers;

namespace Superdev.Maui.Tests.Handlers
{
    public class KeyboardOffsetSafeAreaTests
    {
        [Fact]
        public void ShouldAddSoftInputToBottomEdgeOnly()
        {
            // Arrange
            var safeAreaEdges = new SafeAreaEdges(
                SafeAreaRegions.Container,
                SafeAreaRegions.Container,
                SafeAreaRegions.None,
                SafeAreaRegions.Container);

            // Act
            var result = KeyboardOffsetSafeArea.WithBottomSoftInput(safeAreaEdges);

            // Assert
            result.Should().Be(new SafeAreaEdges(
                SafeAreaRegions.Container,
                SafeAreaRegions.Container,
                SafeAreaRegions.None,
                SafeAreaRegions.Container | SafeAreaRegions.SoftInput));
        }

        [Theory]
        [InlineData(SafeAreaRegions.None, SafeAreaRegions.SoftInput)]
        [InlineData(SafeAreaRegions.Default, SafeAreaRegions.SoftInput)]
        [InlineData(SafeAreaRegions.SoftInput, SafeAreaRegions.SoftInput)]
        [InlineData(SafeAreaRegions.All, SafeAreaRegions.All)]
        public void ShouldMapBottomRegion(SafeAreaRegions bottom, SafeAreaRegions expectedBottom)
        {
            // Arrange
            var safeAreaEdges = new SafeAreaEdges(SafeAreaRegions.None, SafeAreaRegions.None, SafeAreaRegions.None, bottom);

            // Act
            var result = KeyboardOffsetSafeArea.WithBottomSoftInput(safeAreaEdges);

            // Assert
            result.Bottom.Should().Be(expectedBottom);
        }

        [Fact]
        public void ShouldAddSoftInputToPageBottomEdge_HasKeyboardOffsetTrue()
        {
            // Arrange
            var contentPage = new ContentPage();
            PageExtensions.SetHasKeyboardOffset(contentPage, true);
            var keyboardOffsetSafeArea = new KeyboardOffsetSafeArea();

            // Act
            keyboardOffsetSafeArea.Update(contentPage);

            // Assert
            contentPage.SafeAreaEdges.Should().Be(new SafeAreaEdges(
                SafeAreaRegions.None,
                SafeAreaRegions.None,
                SafeAreaRegions.None,
                SafeAreaRegions.SoftInput));
        }

        [Fact]
        public void ShouldClearPageSafeAreaEdges_HasKeyboardOffsetFalseAfterTrue()
        {
            // Arrange
            var contentPage = new ContentPage();
            var keyboardOffsetSafeArea = new KeyboardOffsetSafeArea();
            PageExtensions.SetHasKeyboardOffset(contentPage, true);
            keyboardOffsetSafeArea.Update(contentPage);
            PageExtensions.SetHasKeyboardOffset(contentPage, false);

            // Act
            keyboardOffsetSafeArea.Update(contentPage);

            // Assert
            contentPage.IsSet(ContentPage.SafeAreaEdgesProperty).Should().BeFalse();
        }

        [Fact]
        public void ShouldRestoreExplicitPageSafeAreaEdges_HasKeyboardOffsetNullAfterTrue()
        {
            // Arrange
            var explicitSafeAreaEdges = new SafeAreaEdges(SafeAreaRegions.Container);
            var contentPage = new ContentPage { SafeAreaEdges = explicitSafeAreaEdges };
            var keyboardOffsetSafeArea = new KeyboardOffsetSafeArea();
            PageExtensions.SetHasKeyboardOffset(contentPage, true);
            keyboardOffsetSafeArea.Update(contentPage);
            PageExtensions.SetHasKeyboardOffset(contentPage, null);

            // Act
            keyboardOffsetSafeArea.Update(contentPage);

            // Assert
            contentPage.SafeAreaEdges.Should().Be(explicitSafeAreaEdges);
        }

        [Fact]
        public void ShouldNotChangePageSafeAreaEdges_HasKeyboardOffsetFalse()
        {
            // Arrange
            var contentPage = new ContentPage();
            PageExtensions.SetHasKeyboardOffset(contentPage, false);
            var keyboardOffsetSafeArea = new KeyboardOffsetSafeArea();

            // Act
            keyboardOffsetSafeArea.Update(contentPage);

            // Assert
            contentPage.IsSet(ContentPage.SafeAreaEdgesProperty).Should().BeFalse();
        }
    }
}
