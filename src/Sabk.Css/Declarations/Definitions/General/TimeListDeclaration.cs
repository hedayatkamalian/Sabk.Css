using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.General;

public class TimeListDeclaration : Declaration, Accept<TimeValue>
{
    private readonly bool _allowNegative;

    public TimeListDeclaration(CssProperties property, bool allowNegative = true) : base(property)
    {
        _allowNegative = allowNegative;
    }

    public Declaration SetValue(TimeValue value)
    {
        return SetValueBase(Check(value, nameof(value)));
    }

    public Declaration SetValue(params TimeValue[] values)
    {
        return SetValueBase(DeclarationValues.CommaList(values, v => Check(v, nameof(values)), nameof(values)));
    }

    private TimeValue Check(TimeValue value, string parameterName)
    {
        return _allowNegative
            ? DeclarationValues.Finite(value, parameterName)
            : DeclarationValues.NonNegative(value, parameterName);
    }
}
