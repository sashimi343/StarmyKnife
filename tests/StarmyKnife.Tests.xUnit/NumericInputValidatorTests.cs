using StarmyKnife.Helpers;

using Xunit;

namespace StarmyKnife.Tests.XUnit;

public class NumericInputValidatorTests
{
    [Theory]
    // Digits and other characters
    [InlineData("5", "12", "", 2, true, true)]
    [InlineData("5", "1.2", "", 3, false, true)]
    [InlineData("a", "12", "", 2, true, false)]
    [InlineData("a", "12", "", 2, false, false)]
    // Sign
    [InlineData("-", "", "", 0, true, true)]
    [InlineData("-", "12", "", 0, true, true)]
    [InlineData("-", "12", "", 1, true, false)]
    [InlineData("-", "-12", "", 0, true, false)]
    [InlineData("-", "-12", "-12", 0, true, true)]
    [InlineData("-", "-12", "-1", 0, true, false)]
    [InlineData("-", "1.2", "", 0, false, true)]
    [InlineData("-", "1.2", "", 1, false, false)]
    [InlineData("-", "-1.2", "", 0, false, false)]
    // Nothing can be typed before an existing sign, unless the sign is being replaced
    [InlineData("5", "-5", "", 0, true, false)]
    [InlineData("5", "-5", "", 1, true, true)]
    [InlineData("5", "-12", "-1", 0, true, true)]
    [InlineData("5", "-12", "-12", 0, true, true)]
    [InlineData("5", "-1.2", "", 0, false, false)]
    [InlineData(".", "-12", "", 0, false, false)]
    // Decimal point
    [InlineData(".", "12", "", 2, true, false)]
    [InlineData(".", "12", "", 2, false, true)]
    [InlineData(".", "1.2", "", 3, false, false)]
    public void IsValid_ReturnsExpected(string input, string currentText, string selectedText, int caretIndex, bool isInteger, bool expected)
    {
        Assert.Equal(expected, NumericInputValidator.IsValid(input, currentText, selectedText, caretIndex, isInteger));
    }
}
