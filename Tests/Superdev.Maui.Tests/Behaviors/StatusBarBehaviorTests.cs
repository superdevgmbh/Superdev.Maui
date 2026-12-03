using Superdev.Maui.Behaviors;
using Superdev.Maui.Services;

namespace Superdev.Maui.Tests.Behaviors
{
    public class StatusBarBehaviorTests
    {
        [Fact]
        public void OnAttachedTo_PageNotLoaded_DoesNotApplySystemBars()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object)
            {
                StatusBarColor = Colors.Red,
                NavigationBarColor = Colors.Blue,
                StatusBarStyle = StatusBarStyle.Light
            };
            var contentPage = new ContentPage();

            // Act
            contentPage.Behaviors.Add(statusBarBehavior);

            // Assert
            statusBarServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public void OnPageLoaded_StatusBarColorSetBefore_AppliesStatusBarColor()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object) { StatusBarColor = Colors.Red };
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);

            // Act
            _ = new Window(contentPage);

            // Assert
            statusBarServiceMock.Verify(s => s.SetStatusBarColor(Colors.Red), Times.Once);
        }

        [Fact]
        public void StatusBarStyle_SetWhileLoaded_AppliesStyle()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object);
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            _ = new Window(contentPage);

            // Act
            statusBarBehavior.StatusBarStyle = StatusBarStyle.Light;

            // Assert
            statusBarServiceMock.Verify(s => s.SetStyle(StatusBarStyle.Light), Times.Once);
        }

        [Fact]
        public void NavigationBarColor_SetWhileLoaded_AppliesNavigationBarColor()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object);
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            _ = new Window(contentPage);

            // Act
            statusBarBehavior.NavigationBarColor = Colors.Blue;

            // Assert
            statusBarServiceMock.Verify(s => s.SetNavigationBarColor(Colors.Blue), Times.Once);
        }

        [Fact]
        public void StatusBarColor_SetAfterDetaching_IsNotApplied()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object);
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            contentPage.Behaviors.Remove(statusBarBehavior);

            // Act
            statusBarBehavior.StatusBarColor = Colors.Red;

            // Assert
            statusBarServiceMock.Verify(s => s.SetStatusBarColor(It.IsAny<Color?>()), Times.Never);
        }
    }
}
