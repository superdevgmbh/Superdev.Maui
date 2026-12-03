using Foundation;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using Superdev.Maui.Controls;
using UIKit;

namespace Superdev.Maui.Platforms.Handlers
{
    using PM = PropertyMapper<CustomEntry, CustomEntryHandler>;

    public class CustomEntryHandler : EntryHandler
    {
        public new static readonly PM Mapper = new PM(EntryHandler.Mapper)
        {
            [nameof(IEntry.Keyboard)] = MapKeyboard,
            [nameof(CustomEntry.TextContentType)] = MapTextContentType
        };

        public CustomEntryHandler(IPropertyMapper? mapper = null, CommandMapper? commandMapper = null)
            : base(mapper ?? Mapper, commandMapper ?? CommandMapper)
        {
        }

        public new CustomEntry? VirtualView => base.VirtualView as CustomEntry;

        public new MauiTextField? PlatformView => ((ElementHandler)this).PlatformView as MauiTextField;

        private static void MapKeyboard(CustomEntryHandler handler, CustomEntry customEntry)
        {
            // MAUI's own keyboard mapping first: it resets every keyboard trait to what Keyboard asks for.
            EntryHandler.Mapper.UpdateProperty(handler, customEntry, nameof(IEntry.Keyboard));

            if (handler.PlatformView is not MauiTextField textField ||
                GetTextContentTypeTraits(customEntry.TextContentType) is not TextContentTypeTraits traits)
            {
                return;
            }

            // Set after MAUI's mapping, because Keyboard.Date and Keyboard.Time bring a content type of their own.
            textField.TextContentType = traits.ContentType;
            ApplyKeyboardDefaults(textField, customEntry, traits);
            textField.ReloadInputViews();
        }

        private static void MapTextContentType(CustomEntryHandler handler, CustomEntry customEntry)
        {
            if (handler.PlatformView is not MauiTextField textField)
            {
                return;
            }

            if (customEntry.TextContentType == TextContentType.Default)
            {
                // Clears a content type set before (as an empty content type, as this handler always did).
                textField.TextContentType = NSString.Empty;
            }

            // Mapping the keyboard again resets the defaults of a previous content type and applies the new ones.
            handler.UpdateValue(nameof(IEntry.Keyboard));
        }

        private static void ApplyKeyboardDefaults(MauiTextField textField, CustomEntry customEntry, TextContentTypeTraits traits)
        {
            var keyboard = customEntry.Keyboard;

            // A keyboard the app chose sets the keyboard type and capitalization itself, e.g. a custom keyboard
            // with KeyboardFlags.CapitalizeCharacter for one-time codes which contain letters.
            if (Keyboards.IsDefault(keyboard))
            {
                if (traits.KeyboardType is UIKeyboardType keyboardType)
                {
                    textField.KeyboardType = keyboardType;
                }

                if (traits.IsVerbatim)
                {
                    textField.AutocapitalizationType = UITextAutocapitalizationType.None;
                }
            }

            // A custom keyboard decides suggestions and spell checking with its KeyboardFlags.
            if (traits.IsVerbatim && keyboard is not CustomKeyboard)
            {
                if (!customEntry.IsSet(InputView.IsTextPredictionEnabledProperty))
                {
                    textField.AutocorrectionType = UITextAutocorrectionType.No;
                }

                if (!customEntry.IsSet(InputView.IsSpellCheckEnabledProperty))
                {
                    textField.SpellCheckingType = UITextSpellCheckingType.No;
                }
            }
        }

        private static TextContentTypeTraits? GetTextContentTypeTraits(TextContentType textContentType)
        {
            return textContentType switch
            {
                TextContentType.OneTimeCode => new TextContentTypeTraits(UITextContentType.OneTimeCode, UIKeyboardType.NumberPad, IsVerbatim: true),
                TextContentType.FirstName => new TextContentTypeTraits(UITextContentType.GivenName),
                TextContentType.LastName => new TextContentTypeTraits(UITextContentType.FamilyName),
                TextContentType.Username => new TextContentTypeTraits(UITextContentType.Username, IsVerbatim: true),
                TextContentType.EmailAddress => new TextContentTypeTraits(UITextContentType.EmailAddress, UIKeyboardType.EmailAddress, IsVerbatim: true),
                TextContentType.PhoneNumber => new TextContentTypeTraits(UITextContentType.TelephoneNumber, UIKeyboardType.PhonePad, IsVerbatim: true),
                TextContentType.Password => new TextContentTypeTraits(UITextContentType.Password, IsVerbatim: true),
                TextContentType.NewPassword => new TextContentTypeTraits(UITextContentType.NewPassword, IsVerbatim: true),
                _ => null
            };
        }

        /// <summary>
        /// What a <see cref="TextContentType"/> means on iOS.
        /// </summary>
        /// <param name="ContentType">The UIKit text content type.</param>
        /// <param name="KeyboardType">The keyboard type to use while no keyboard is set, or <c>null</c> for the default keyboard.</param>
        /// <param name="IsVerbatim">
        /// <c>true</c> if the text is entered exactly as it is (no auto-capitalization, autocorrection or spell checking),
        /// e.g. codes, user names, email addresses and passwords.
        /// </param>
        private readonly record struct TextContentTypeTraits(
            NSString ContentType,
            UIKeyboardType? KeyboardType = null,
            bool IsVerbatim = false);
    }
}
