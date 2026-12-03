using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.Transform;

namespace Sabk.Css.Declarations.Definitions.Texts.Transform;

public class TextTransform : Declaration, Accept<TextTransformValues>
{
    public TextTransform() : base(CssProperties.text_transform)
    {

    }

    public Declaration SetValue(TextTransformValues value)
    {
        return SetValueBase(value.ToString().SpaceReplace());
    }
}
