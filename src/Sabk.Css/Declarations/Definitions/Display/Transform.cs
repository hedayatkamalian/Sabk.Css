using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Functions;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Transform : Declaration, Accept<FunctionValue<TransformFunctions>>
{
    public Transform() : base(Base.Enums.CssProperties.transform) { }
    public Transform(CssProperties property) : base(property) { }

    public Declaration SetValue(FunctionValue<TransformFunctions> value)
    {
        return SetValueBase(value);
    }
}
