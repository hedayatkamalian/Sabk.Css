using Sabk.Css.Base.Enums;
using System.Text;

namespace Sabk.Css.Base.Attributes;

public class AttributeSelector
{
    public string Name { get; private set; }
    public AttributeMatchTypes? Match { get; private set; }
    public string? MatchValue { get; private set; }
    public AttributeCaseTypes? Case { get; private set; }

    public AttributeSelector(string name)
    {
        Name = ValidateName(name);
    }

    public AttributeSelector(string name, AttributeMatchTypes match, string value, AttributeCaseTypes? caseType = null)
        : this(name)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        MatchSign(match);

        if (caseType != null && caseType != AttributeCaseTypes.i && caseType != AttributeCaseTypes.s)
        {
            throw new ArgumentOutOfRangeException(nameof(caseType), caseType, null);
        }

        Match = match;
        MatchValue = value;
        Case = caseType;
    }

    public override string ToString()
    {
        if (Match == null)
        {
            return $"[{Name}]";
        }

        var caseSuffix = Case == null ? string.Empty : $" {Case}";
        return $"[{Name}{MatchSign(Match.Value)}\"{Escape(MatchValue ?? string.Empty)}\"{caseSuffix}]";
    }

    private static string ValidateName(string name)
    {
        if (!IsIdentifier(name))
        {
            throw new ArgumentException($"'{name}' is not a valid attribute name.", nameof(name));
        }

        return name;
    }

    private static bool IsIdentifier(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return false;
        }

        int start;

        if (name.StartsWith("--", StringComparison.Ordinal))
        {
            start = 2;
        }
        else
        {
            var first = name[0] == '-' ? 1 : 0;

            if (name.Length <= first || !IsNameStart(name[first]))
            {
                return false;
            }

            start = first + 1;
        }

        for (var index = start; index < name.Length; index++)
        {
            if (!IsNameStart(name[index]) && !(name[index] >= '0' && name[index] <= '9') && name[index] != '-')
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsNameStart(char c)
    {
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '_' || c >= (char)128;
    }

    private static string Escape(string value)
    {
        var builder = new StringBuilder(value.Length);

        for (var index = 0; index < value.Length; index++)
        {
            var c = value[index];

            switch (c)
            {
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '"':
                    builder.Append("\\\"");
                    break;
                case '\n':
                    builder.Append("\\a ");
                    break;
                case '\r':
                    builder.Append("\\d ");
                    break;
                case '\f':
                    builder.Append("\\c ");
                    break;
                default:
                    builder.Append(c);
                    break;
            }
        }

        return builder.ToString();
    }

    private static string MatchSign(AttributeMatchTypes match)
    {
        return match switch
        {
            AttributeMatchTypes.equals => "=",
            AttributeMatchTypes.includes => "~=",
            AttributeMatchTypes.dash => "|=",
            AttributeMatchTypes.prefix => "^=",
            AttributeMatchTypes.suffix => "$=",
            AttributeMatchTypes.substring => "*=",
            _ => throw new ArgumentOutOfRangeException(nameof(match), match, null)
        };
    }
}
