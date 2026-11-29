using Superdev.Maui.Behaviors;
using Superdev.Maui.Services;

namespace Superdev.Maui.Tests.Behaviors
{
    public class StatusBarBehaviorTests
    {
        [Fact]
        public void ShouldNotApplySystemBarsBeforePageIsLoaded()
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
    }
}
