using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Declarations.Definitions.Backgrounds;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Shorthands;

public class Background : ShortHandBase
{
    public BackgroundColor Color { get; private set; } = new BackgroundColor();
    public BackgroundImage Image { get; private set; } = new BackgroundImage();
    public BackgroundPosition Position { get; private set; } = new BackgroundPosition();
    public BackgroundSize Size { get; private set; } = new BackgroundSize();
    public BackgroundRepeat Repeat { get; private set; } = new BackgroundRepeat();
    public BackgroundOrigin Origin { get; private set; } = new BackgroundOrigin();
    public BackgroundClip Clip { get; private set; } = new BackgroundClip();
    public BackgroundAttachment Attachment { get; private set; } = new BackgroundAttachment();

    public Background() : base(CssProperties.background)
    {
    }

    private ValueBase MakeValue()
    {
        var values = new List<string>();
        values.Add(ExtractDeclarationValue(Color));
        values.Add(ExtractDeclarationValue(Image));
        values.Add(ExtractDeclarationValue(Position));
        values.Add(ExtractDeclarationValueSize());
        values.Add(ExtractDeclarationValue(Repeat));
        values.Add(ExtractDeclarationValue(Origin));
        values.Add(ExtractDeclarationValue(Clip));
        values.Add(ExtractDeclarationValue(Attachment));

        return new SimpleValue(JoinValues(values.ToArray()));
    }


    private string ExtractDeclarationValueSize()
    {
        var value = ExtractDeclarationValue(Size);

        return string.IsNullOrEmpty(value) ? string.Empty : "/" + value;
    }

    public override string ToString()
    {
        Value = OverrideValue ?? MakeValue();
        return base.ToString();
    }

}
