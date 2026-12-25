using Superdev.Maui.Controls;
using Superdev.Maui.Resources.Styles;
using Superdev.Maui.Tests.Navigation.TestDoubles;

namespace Superdev.Maui.Tests.Controls
{
    public class KeyboardsTests
    {
        [Fact]
        public void DefaultText_SuperdevMauiStyles_IsTheDefaultTextKeyboardResource()
        {
            // Arrange
            TestDispatcherProvider.EnsureInstalled();
            var styles = new SuperdevMauiStyles();

            // Act
            var keyboard = styles["DefaultTextKeyboard"];

            // Assert
            keyboard.Should().BeSameAs(Keyboards.DefaultText);
        }

        [Fact]
        public void DefaultText_Flags_CapitalizeSentence()
        {
            // Act
            var keyboard = Keyboards.DefaultText;

            // Assert
            keyboard.Should().BeOfType<CustomKeyboard>()
                .Which.Flags.Should().Be(KeyboardFlags.CapitalizeSentence);
        }

        [Fact]
        public void IsDefault_KeyboardDefault_ReturnsTrue()
        {
            // Act
            var isDefault = Keyboards.IsDefault(Keyboard.Default);

            // Assert
            isDefault.Should().BeTrue();
        }

        [Fact]
        public void IsDefault_DefaultText_ReturnsTrue()
        {
            // Act
            var isDefault = Keyboards.IsDefault(Keyboards.DefaultText);

            // Assert
            isDefault.Should().BeTrue();
        }

        [Fact]
        public void IsDefault_OtherKeyboardWithSameFlags_ReturnsFalse()
        {
            // Arrange
            var keyboard = Keyboard.Create(KeyboardFlags.CapitalizeSentence);

            // Act
            var isDefault = Keyboards.IsDefault(keyboard);

            // Assert
            isDefault.Should().BeFalse();
        }

        [Fact]
        public void IsDefault_CustomKeyboard_ReturnsFalse()
        {
            // Arrange
            var keyboard = Keyboard.Create(KeyboardFlags.CapitalizeCharacter);

            // Act
            var isDefault = Keyboards.IsDefault(keyboard);

            // Assert
            isDefault.Should().BeFalse();
        }

        [Fact]
        public void IsDefault_BuiltInKeyboard_ReturnsFalse()
        {
            // Act
            var isDefault = Keyboards.IsDefault(Keyboard.Email);

            // Assert
            isDefault.Should().BeFalse();
        }

        [Fact]
        public void IsDefault_Null_ReturnsFalse()
        {
            // Act
            var isDefault = Keyboards.IsDefault(null);

            // Assert
            isDefault.Should().BeFalse();
        }
    }
}
