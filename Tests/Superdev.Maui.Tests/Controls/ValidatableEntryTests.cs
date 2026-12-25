using Superdev.Maui.Controls;
using Superdev.Maui.Resources.Styles;
using Superdev.Maui.Tests.Navigation.TestDoubles;
using Application = Microsoft.Maui.Controls.Application;

namespace Superdev.Maui.Tests.Controls
{
    /// <summary>
    /// The iOS handler of <see cref="CustomEntry"/> only applies the keyboard defaults of a <see cref="TextContentType"/>
    /// while the entry's keyboard is a default one (see <see cref="Keyboards.IsDefault"/>).
    /// These tests pin down what <see cref="ValidatableEntry"/> hands its inner entry.
    /// </summary>
    [Collection(ApplicationCollection.Name)]
    public class ValidatableEntryTests : IDisposable
    {
        private readonly Application? previousApplication;

        public ValidatableEntryTests()
        {
            TestDispatcherProvider.EnsureInstalled();
            this.previousApplication = Application.Current;

            var application = new Application();
            application.Resources.MergedDictionaries.Add(new SuperdevMauiStyles());
            Application.Current = application;
        }

        public void Dispose()
        {
            Application.Current = this.previousApplication;
        }

        [Fact]
        public void Keyboard_NotSet_InnerEntryGetsDefaultTextKeyboardOfStyles()
        {
            // Act
            var validatableEntry = new ValidatableEntry { TextContentType = TextContentType.OneTimeCode };

            // Assert
            validatableEntry.Entry.Keyboard.Should().BeSameAs(Keyboards.DefaultText);
        }

        [Fact]
        public void Keyboard_CustomKeyboard_IsForwardedToInnerEntry()
        {
            // Arrange
            var keyboard = Keyboard.Create(KeyboardFlags.CapitalizeCharacter);

            // Act
            var validatableEntry = new ValidatableEntry { TextContentType = TextContentType.OneTimeCode, Keyboard = keyboard };

            // Assert
            validatableEntry.Entry.Keyboard.Should().BeSameAs(keyboard);
        }

        [Fact]
        public void Keyboard_ChangedBackToDefault_InnerEntryGetsDefaultKeyboard()
        {
            // Arrange
            var validatableEntry = new ValidatableEntry { Keyboard = Keyboard.Email };

            // Act
            validatableEntry.Keyboard = Keyboard.Default;

            // Assert
            validatableEntry.Entry.Keyboard.Should().BeSameAs(Keyboard.Default);
        }

        [Theory]
        [InlineData(TextContentType.Default)]
        [InlineData(TextContentType.OneTimeCode)]
        [InlineData(TextContentType.PhoneNumber)]
        [InlineData(TextContentType.NewPassword)]
        public void TextContentType_Set_IsForwardedToInnerEntry(TextContentType textContentType)
        {
            // Act
            var validatableEntry = new ValidatableEntry { TextContentType = textContentType };

            // Assert
            validatableEntry.Entry.TextContentType.Should().Be(textContentType);
        }

        [Fact]
        public void TextContentType_Changed_IsForwardedToInnerEntry()
        {
            // Arrange
            var validatableEntry = new ValidatableEntry { TextContentType = TextContentType.OneTimeCode };

            // Act
            validatableEntry.TextContentType = TextContentType.Default;

            // Assert
            validatableEntry.Entry.TextContentType.Should().Be(TextContentType.Default);
        }
    }
}
