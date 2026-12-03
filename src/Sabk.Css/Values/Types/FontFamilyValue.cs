using Sabk.Css.Base;
using Sabk.Css.Values.Constants.Fonts;
using System.Text;

namespace Sabk.Css.Values.Types;

public class FontFamilyValue : ValueBase
{
    protected IEnumerable<string> _familyNames { get; set; }
    protected GenericFontValues? _genericFont { get; set; }

    public FontFamilyValue(IEnumerable<string> fontFamilies, GenericFontValues? genericFont)
    {
        _familyNames = fontFamilies;
        _genericFont = genericFont;

        NormalizeFontFamilyNames();
    }

    public FontFamilyValue(string fontFamily, GenericFontValues? genericFont)
        : this(new string[] { fontFamily }, genericFont)
    {
    }

    public FontFamilyValue(string fontFamily)
        : this(new string[] { fontFamily }, null)
    {
    }

    public override string Value()
    {
        StringBuilder fontFamilies = new StringBuilder(string.Join(", ", _familyNames));
        if (_genericFont != null)
        {
            fontFamilies.Append(", ").Append(_genericFont.ToString()?.DashReplace());
        }

        return fontFamilies.ToString();

    }

    private void NormalizeFontFamilyNames()
    {
        var normalizedFamilyNames = new List<string>();

        foreach (string fontName in _familyNames)
        {
            {
                var name = fontName.Trim();
                if (name.Contains(' '))
                {
                    name = $"'{name}'";
                }

                normalizedFamilyNames.Add(name);
            }

            _familyNames = normalizedFamilyNames;
        }
    }
}
