using Android.Views;
using Superdev.Maui.Controls;
using View = Android.Views.View;
using AndroidX.AppCompat.Widget;
using Microsoft.Maui.Handlers;

namespace Superdev.Maui.Platforms.Handlers
{
    using PM = PropertyMapper<CustomEntry, CustomEntryHandler>;

    public class CustomEntryHandler : Microsoft.Maui.Handlers.EntryHandler
    {
        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_SMS_OTP</c>.</summary>
        private const string AutofillHintSmsOtp = "smsOTPCode";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_EMAIL_OTP</c>.</summary>
        private const string AutofillHintEmailOtp = "emailOTPCode";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_2FA_APP_OTP</c>.</summary>
        private const string AutofillHint2FaAppOtp = "2faAppOTPCode";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_PERSON_NAME_GIVEN</c>.</summary>
        private const string AutofillHintPersonNameGiven = "personGivenName";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_PERSON_NAME_FAMILY</c>.</summary>
        private const string AutofillHintPersonNameFamily = "personFamilyName";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_PHONE_NUMBER</c>.</summary>
        private const string AutofillHintPhoneNumber = "phoneNumber";

        /// <summary>androidx <c>HintConstants.AUTOFILL_HINT_NEW_PASSWORD</c>.</summary>
        private const string AutofillHintNewPassword = "newPassword";

        private static readonly string[] AutofillHintsOneTimeCode = { AutofillHintSmsOtp, AutofillHintEmailOtp, AutofillHint2FaAppOtp, "one-time-code" };
        private static readonly string[] AutofillHintsFirstName = { AutofillHintPersonNameGiven, "given-name" };
        private static readonly string[] AutofillHintsLastName = { AutofillHintPersonNameFamily, "family-name" };
        private static readonly string[] AutofillHintsUsername = { View.AutofillHintUsername };
        private static readonly string[] AutofillHintsEmailAddress = { View.AutofillHintEmailAddress, "email" };
        private static readonly string[] AutofillHintsPhoneNumber = { AutofillHintPhoneNumber, View.AutofillHintPhone, "tel" };
        private static readonly string[] AutofillHintsPassword = { View.AutofillHintPassword };
        private static readonly string[] AutofillHintsNewPassword = { AutofillHintNewPassword, "new-password" };

        public new static readonly PM Mapper = new PM(Microsoft.Maui.Handlers.EntryHandler.Mapper)
        {
            [nameof(CustomEntry.TextContentType)] = MapTextContentType,
        };

        public CustomEntryHandler(IPropertyMapper? mapper = null, CommandMapper? commandMapper = null)
            : base(mapper ?? Mapper, commandMapper ?? CommandMapper)
        {
        }

        public CustomEntryHandler()
            : base(Mapper)
        {
        }

        public new CustomEntry? VirtualView => base.VirtualView as CustomEntry;

        public new AppCompatEditText? PlatformView => ((ElementHandler)this).PlatformView as AppCompatEditText;

        private static void MapTextContentType(CustomEntryHandler handler, CustomEntry customEntry)
        {
            if (!OperatingSystem.IsAndroidVersionAtLeast(26) || handler.PlatformView is not AppCompatEditText editText)
            {
                return;
            }

            var autofillHints = GetAutofillHints(customEntry.TextContentType);
            editText.SetAutofillHints(autofillHints);
            editText.ImportantForAutofill = autofillHints == null ? ImportantForAutofill.No : ImportantForAutofill.Yes;
        }

        private static string[]? GetAutofillHints(TextContentType textContentType)
        {
            return textContentType switch
            {
                TextContentType.OneTimeCode => AutofillHintsOneTimeCode,
                TextContentType.FirstName => AutofillHintsFirstName,
                TextContentType.LastName => AutofillHintsLastName,
                TextContentType.Username => AutofillHintsUsername,
                TextContentType.EmailAddress => AutofillHintsEmailAddress,
                TextContentType.PhoneNumber => AutofillHintsPhoneNumber,
                TextContentType.Password => AutofillHintsPassword,
                TextContentType.NewPassword => AutofillHintsNewPassword,
                _ => null
            };
        }
    }
}
