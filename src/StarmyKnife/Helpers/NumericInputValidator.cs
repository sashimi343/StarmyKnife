using System.Text.RegularExpressions;

namespace StarmyKnife.Helpers;

/// <summary>
/// Decides whether typed text is acceptable in a numeric text box.
/// </summary>
public static class NumericInputValidator
{
    private const string RegexIntegerDigit = @"[0-9-]";
    private const string RegexDecimalChar = @"[0-9-.]";

    public static bool IsValid(string input, string currentText, string selectedText, int caretIndex, bool isInteger)
    {
        if (!Regex.IsMatch(input, isInteger ? RegexIntegerDigit : RegexDecimalChar))
        {
            return false;
        }

        if (input == "-")
        {
            // A sign is allowed only at the beginning, and only once unless the whole text is being replaced
            return caretIndex == 0 && (selectedText == currentText || !currentText.Contains('-'));
        }

        // Nothing can precede an existing sign (a selection from the beginning replaces the sign)
        if (caretIndex == 0 && selectedText.Length == 0 && currentText.StartsWith('-'))
        {
            return false;
        }

        return isInteger || input != "." || !currentText.Contains('.');
    }
}
