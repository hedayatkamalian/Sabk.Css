using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Texts.Directions;

namespace Sabk.Css.Declarations.Definitions.Texts.Directions;

public class Direction : Declaration, Accept<TextDirectionValues>
{
    public Direction() : base(CssProperties.text_align) { }

    public Declaration SetValue(TextDirectionValues value)
    {
        return SetValueBase(value.ToString());
    }
}
