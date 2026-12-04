using Sabk.Css.Base;
using Sabk.Css.Values.Constants.General;

namespace Sabk.Css.Values.Types;

public class EnvValue : ValueBase
{
    public string Name { get; private set; }
    private readonly ValueBase? _fallback;

    public EnvValue(EnvironmentVariables variable, ValueBase? fallback = null)
        : this(VariableName(variable), fallback)
    {
    }

    public EnvValue(string name, ValueBase? fallback = null)
    {
        Name = CssIdentifier.Validate(name, nameof(name));
        _fallback = fallback;
    }

    private static string VariableName(EnvironmentVariables variable)
    {
        if (!Enum.IsDefined(typeof(EnvironmentVariables), variable))
        {
            throw new ArgumentOutOfRangeException(nameof(variable), variable, null);
        }

        return variable.ToString().DashReplace();
    }

    public override string Value()
    {
        return _fallback == null ? $"env({Name})" : $"env({Name}, {_fallback.Value()})";
    }
}
