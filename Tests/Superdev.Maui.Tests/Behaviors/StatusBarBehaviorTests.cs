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
        public void StatusBarColor_SetWhileLoaded_AppliesStatusBarColor()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object);
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            _ = new Window(contentPage);

            // Act
            statusBarBehavior.StatusBarColor = Colors.Red;

            // Assert
            statusBarServiceMock.Verify(s => s.SetStatusBarColor(Colors.Red), Times.Once);
        }

        [Fact]
        public async Task OnPageLoaded_ModalPage_AppliesSystemBars()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object)
            {
                StatusBarColor = Colors.Red,
                NavigationBarColor = Colors.Blue,
                StatusBarStyle = StatusBarStyle.Light
            };
            var modalPage = new ContentPage();
            modalPage.Behaviors.Add(statusBarBehavior);
            var window = CreateWindow(new ContentPage());

            // Act
            await window.Navigation.PushModalAsync(modalPage);

            // Assert
            statusBarServiceMock.Verify(s => s.SetStatusBarColor(Colors.Red), Times.AtLeastOnce);
            statusBarServiceMock.Verify(s => s.SetNavigationBarColor(Colors.Blue), Times.AtLeastOnce);
            statusBarServiceMock.Verify(s => s.SetStyle(StatusBarStyle.Light), Times.AtLeastOnce);
            statusBarServiceMock.VerifyNoOtherCalls();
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

        [Fact]
        public async Task OnPageAppearing_ModalPagePopped_ReappliesSystemBars()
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
            contentPage.Behaviors.Add(statusBarBehavior);
            var window = CreateWindow(contentPage);
            await window.Navigation.PushModalAsync(new ContentPage());
            statusBarServiceMock.Invocations.Clear();

            // Act
            await window.Navigation.PopModalAsync();

            // Assert
            statusBarServiceMock.Verify(s => s.SetStatusBarColor(Colors.Red), Times.Once);
            statusBarServiceMock.Verify(s => s.SetNavigationBarColor(Colors.Blue), Times.Once);
            statusBarServiceMock.Verify(s => s.SetStyle(StatusBarStyle.Light), Times.Once);
            statusBarServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task OnPageAppearing_SystemBarsNotSet_AppliesNothing()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object);
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            var window = CreateWindow(contentPage);
            await window.Navigation.PushModalAsync(new ContentPage());

            // Act
            await window.Navigation.PopModalAsync();

            // Assert
            statusBarServiceMock.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task OnPageAppearing_AfterDetaching_DoesNotApplySystemBars()
        {
            // Arrange
            var statusBarServiceMock = new Mock<IStatusBarService>();
            var statusBarBehavior = new StatusBarBehavior(statusBarServiceMock.Object) { StatusBarColor = Colors.Red };
            var contentPage = new ContentPage();
            contentPage.Behaviors.Add(statusBarBehavior);
            var window = CreateWindow(contentPage);
            await window.Navigation.PushModalAsync(new ContentPage());
            contentPage.Behaviors.Remove(statusBarBehavior);
            statusBarServiceMock.Invocations.Clear();

            // Act
            await window.Navigation.PopModalAsync();

            // Assert
            statusBarServiceMock.VerifyNoOtherCalls();
        }

        /// <summary>
        /// Pages only appear in a window which belongs to an application.
        /// </summary>
        private static Window CreateWindow(Page page)
        {
            var application = new TestApplication(page);
            return (Window)((IApplication)application).CreateWindow(null);
        }

        private sealed class TestApplication : Application
        {
            private readonly Page page;

            public TestApplication(Page page)
            {
                this.page = page;
            }

            protected override Window CreateWindow(IActivationState? activationState)
            {
                return new Window(this.page);
            }
        }
    }
}
