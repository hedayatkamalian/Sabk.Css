using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Declarations.Definitions.General;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Declarations.Definitions.Grids;

public class GridLineDeclaration : Declaration, Accept<int>, Accept<string>, AcceptFirstOrBoth<int, string>
{
    public GridLineDeclaration(CssProperties property) : base(property) { }

    public Declaration SetValue(int line)
    {
        return SetValueBase(new SimpleValue(Line(line, nameof(line))));
    }

    public Declaration SetValue(string name)
    {
        return SetValueBase(new SimpleValue(LineName(name, nameof(name))));
    }

    public Declaration SetValue(int line, string name)
    {
        return SetValueBase(new SimpleValue($"{Line(line, nameof(line))} {LineName(name, nameof(name))}"));
    }

    public Declaration SetSpan(int count)
    {
        return SetValueBase(new SimpleValue($"span {Count(count, nameof(count))}"));
    }

    public Declaration SetSpan(string name)
    {
        return SetValueBase(new SimpleValue($"span {LineName(name, nameof(name))}"));
    }

    public Declaration SetSpan(int count, string name)
    {
        return SetValueBase(new SimpleValue($"span {Count(count, nameof(count))} {LineName(name, nameof(name))}"));
    }

    public Declaration SetAuto()
    {
        return SetValueBase(new SimpleValue("auto"));
    }

    private static string Line(int line, string parameterName)
    {
        if (line == 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "A grid line number cannot be zero.");
        }

        return line.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string Count(int count, string parameterName)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "A span count must be positive.");
        }

        return count.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private static string LineName(string name, string parameterName)
    {
        return DeclarationValues.Name(name, parameterName, "auto", "span");
    }
}
