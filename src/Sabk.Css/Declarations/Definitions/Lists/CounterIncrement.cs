using Sabk.Css.Base;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Lists;

public class CounterIncrement : Declaration
{
    public CounterIncrement() : base(Base.Enums.CssProperties.counter_increment) { }

    public Declaration SetValue(string value)
    {
        Value = new SimpleValue(value);
        return this;
    }
}
