using System.Globalization;
using Sabk.Css.Base;
using System.Text;

namespace Sabk.Css.Values.Types;

public class FunctionValue<T> : ValueBase where T : Enum
{
    protected string _functionName { get; set; }
    protected IEnumerable<object>? _parameters { get; set; }

    public FunctionValue(T functionName, IEnumerable<object>? parameters = null)
    {
        _functionName = functionName.ToString().DashReplace();
        _parameters = parameters;
    }

    public FunctionValue(T functionName, params object[] parameters)
    {
        _functionName = functionName.ToString().DashReplace();
        _parameters = parameters;
    }


    public override string Value()
    {
        var output = new StringBuilder().Append(_functionName).Append("(");

        if (_parameters != null && _parameters.Any())
        {
            output.Append(string.Join(", ", _parameters.Select(FormatParameter)));
        }

        output.Append(")");

        return output.ToString();
    }

    private static string? FormatParameter(object? parameter)
    {
        return parameter is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture)
            : parameter?.ToString();
    }
}
