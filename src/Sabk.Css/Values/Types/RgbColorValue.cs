using Sabk.Css.Base;
using System.Text.RegularExpressions;

namespace Sabk.Css.Values.Types;

public class RgbColorValue : ValueBase
{
    private const string pattern = @"^#?([0-9a-fA-F]{3}|[0-9a-fA-F]{4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})\z";
    public string _colorCode { get; set; } = string.Empty;

    public RgbColorValue(string rgbString)
    {
        ValidateRGB(rgbString);
    }

    public RgbColorValue(byte red, byte green, byte blue)
    {
        _colorCode = $"{red.ToString("x2")}{green.ToString("x2")}{blue.ToString("x2")}";
    }

    public RgbColorValue(byte red, byte green, byte blue, byte alpha)
    {
        _colorCode = $"{red.ToString("x2")}{green.ToString("x2")}{blue.ToString("x2")}{alpha.ToString("x2")}";
    }

    public void ValidateRGB(string rgbString)
    {
        if (rgbString is null)
        {
            throw new ArgumentNullException(nameof(rgbString));
        }

        if (!Regex.IsMatch(rgbString, pattern))
        {
            throw new ArgumentException($"'{rgbString}' is not a 3, 4, 6 or 8 digit hex color.", nameof(rgbString));
        }

        _colorCode = rgbString.Replace("#", "");
    }


    public override string Value()
    {
        return $"#{_colorCode}";
    }


}
