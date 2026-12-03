using Sabk.Css.Base;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Constants.Displays;
using Sabk.Css.Values.Functions;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Display;

public class Content : Declaration, Accept<FunctionValue<ContentFunctions>>, Accept<ContentValues>
{
    public Content() : base(Base.Enums.CssProperties.content) { }

    public Declaration SetValue(string value, string surroundBy = "\"")
    {
        return SetValueBase($"{surroundBy}{value}{surroundBy}", false);
    }

    public Declaration SetValue(ContentValues value)
    {
        return SetValueBase(value.ToString());
    }

    public Declaration SetValue(FunctionValue<ContentFunctions> value)
    {
        return SetValueBase(value);
    }
}
