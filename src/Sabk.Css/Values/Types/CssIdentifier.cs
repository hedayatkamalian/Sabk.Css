using System.Text.RegularExpressions;

namespace Sabk.Css.Values.Types;

internal static class CssIdentifier
{
    private const string Pattern = @"^(--|-?[A-Za-z_\u0080-\uFFFF])[A-Za-z0-9_\-\u0080-\uFFFF]*\z";

    internal static string Validate(string name, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A name is required.", parameterName);
        }

        var trimmed = name.Trim();

        if (!Regex.IsMatch(trimmed, Pattern))
        {
            throw new ArgumentException($"'{name}' is not a valid identifier.", parameterName);
        }

        return trimmed;
    }
}
