using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Functions;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Backgrounds;

public class Filter : Declaration, Accept<FunctionValue<FilterFunctions>>
{
    public Filter() : base(CssProperties.filter)
    {
    }

    public Declaration SetValue(FunctionValue<FilterFunctions> value)
    {
        return SetValueBase(value);
    }

    public Declaration SetNone()
    {
        return SetValueBase("none");
    }
}
