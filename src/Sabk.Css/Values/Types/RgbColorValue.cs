using Sabk.Css.Base;
using System.Text.RegularExpressions;

namespace Sabk.Css.Values.Types;

public class RgbColorValue : ValueBase
{
    private const string pattern = @"^(#?)([0-9a-fA-F]{2})([0-9a-fA-F]{2})([0-9a-fA-F]{2})$";
    public string _colorCode { get; set; } = string.Empty;

    public RgbColorValue(string rgbString)
    {
        ValidateRGB(rgbString);
    }

    public RgbColorValue(byte red, byte green, byte blue)
    {
        _colorCode = $"{red.ToString("x2")}{green.ToString("x2")}{blue.ToString("x2")}";
    }

    public void ValidateRGB(string rgbString)
    {
        _colorCode = rgbString.Replace("#", "");

        var match = Regex.Match(rgbString, pattern);

        if (!match.Success)
        {
            _colorCode += " invalid !";
        }

    }


    public override string Value()
    {
        return $"#{_colorCode}";
    }


}
