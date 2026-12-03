using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.General;

public class CustomProperty : Declaration, Accept<ValueBase>, Accept<string>
{
    public CustomProperty(string name) : base(VarValue.NormalizeName(name))
    {
    }

    public Declaration SetValue(ValueBase value)
    {
        return SetValueBase(value);
    }

    public Declaration SetValue(string value)
    {
        return SetValueBase(new SimpleValue(value));
    }
}
