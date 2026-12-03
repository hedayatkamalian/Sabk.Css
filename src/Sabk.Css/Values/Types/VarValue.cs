using Sabk.Css.Base;
using System.Text.RegularExpressions;

namespace Sabk.Css.Values.Types;

public class VarValue : ValueBase
{
    private const string NamePattern = @"^--[A-Za-z0-9_\-\u0080-\uFFFF]+\z";

    public string Name { get; private set; }
    private readonly ValueBase? _fallback;

    public VarValue(string name, ValueBase? fallback = null)
    {
        Name = NormalizeName(name);
        _fallback = fallback;
    }

    public override string Value()
    {
        return _fallback == null ? $"var({Name})" : $"var({Name}, {_fallback.Value()})";
    }

    internal static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A custom property name is required.", nameof(name));
        }

        var trimmed = name.Trim();
        var normalized = trimmed.StartsWith("--", StringComparison.Ordinal) ? trimmed : $"--{trimmed}";

        if (!Regex.IsMatch(normalized, NamePattern))
        {
            throw new ArgumentException($"'{name}' is not a valid custom property name.", nameof(name));
        }

        return normalized;
    }
}
