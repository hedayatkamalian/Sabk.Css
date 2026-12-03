using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Declarations.Definitions.Fonts;
using Sabk.Css.Declarations.Definitions.Texts.LineHeights;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands;

public class Font : ShortHandBase
{
    public Font() : base(CssProperties.font) { }

    public FontStyle Style { get; private set; } = new FontStyle();
    public FontVariant Variant { get; private set; } = new FontVariant();
    public FontWeight Weight { get; private set; } = new FontWeight();
    public FontSize Size { get; private set; } = new FontSize();
    public LineHeight LineHeight { get; private set; } = new LineHeight();
    public FontFamily Family { get; private set; } = new FontFamily();

    private SimpleValue MakeValue()
    {
        var values = new List<string>();
        values.Add(ExtractDeclarationValue(Style));
        values.Add(ExtractDeclarationValue(Variant));
        values.Add(ExtractDeclarationValue(Weight));
        values.Add(GetValueSizeAndLineHeight());
        values.Add(ExtractDeclarationValue(Family));

        return new SimpleValue(JoinValues(values));
    }

    private string GetValueSizeAndLineHeight()
    {
        var fontSize = ExtractDeclarationValue(Size);
        var lineHeight = ExtractDeclarationValue(LineHeight);

        if (string.IsNullOrEmpty(fontSize))
        {
            return string.Empty;
        }
        else
        {
            if (string.IsNullOrEmpty(lineHeight))
            {
                return fontSize;
            }
            else
            {
                return $"{fontSize}/{lineHeight}";
            }
        }
    }

    public override string ToString()
    {
        Value = OverrideValue ?? MakeValue();
        return base.ToString();
    }

}

