namespace Superdev.Maui.Controls
{
    /// <summary>
    /// Keyboards used by the Superdev.Maui styles.
    /// </summary>
    public static class Keyboards
    {
        /// <summary>
        /// Gets the keyboard which <c>SuperdevMauiStyles</c> gives every input view through the resource
        /// <c>DefaultTextKeyboard</c>: sentence capitalization, without suggestions and spell checking.
        /// </summary>
        /// <remarks>
        /// <see cref="CustomEntry"/> treats this instance like <see cref="Keyboard.Default"/>, so the keyboard defaults of a
        /// <see cref="CustomEntry.TextContentType"/> still apply, e.g. the number pad for a one-time code on iOS.
        /// Any other keyboard counts as chosen by the app, even one with the same flags.
        /// </remarks>
        public static Keyboard DefaultText { get; } = Keyboard.Create(KeyboardFlags.CapitalizeSentence);

        /// <summary>
        /// Returns <c>true</c> if <paramref name="keyboard"/> is <see cref="Keyboard.Default"/> or <see cref="DefaultText"/>,
        /// i.e. the app has not chosen a keyboard of its own.
        /// </summary>
        internal static bool IsDefault(Keyboard? keyboard)
        {
            return keyboard == Keyboard.Default || keyboard == DefaultText;
        }
    }
}
