using Sabk.Css.Base.Enums;

namespace Sabk.Css.Base;

public static class Extensions
{
    public static string DashReplace(this string input)
    {
        return input.Replace("_", "-");
    }

    public static string SpaceReplace(this string input)
    {
        return input.Replace("__", " ");
    }

    public static string ToSign(this SelectorType selectorType)
    {
        return selectorType switch
        {
            SelectorType.Tag => string.Empty,
            SelectorType.Class => ".",
            SelectorType.Id => "#",
            SelectorType.All => "*",
            SelectorType.Nesting => "&",
            SelectorType.Attribute => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(selectorType), selectorType, null)
        };
    }

    public static string ToSign(this SelectorCombinatorTypes selectorType)
    {
        return selectorType switch
        {
            SelectorCombinatorTypes.descendant => " ",
            SelectorCombinatorTypes.child => " > ",
            SelectorCombinatorTypes.adjacent_sibling => " + ",
            SelectorCombinatorTypes.general_sibling => " ~ ",
            SelectorCombinatorTypes.column => " || ",
            _ => throw new ArgumentOutOfRangeException(nameof(selectorType), selectorType, null)
        };
    }

    public static string? ExtractValue(this IEnumerable<Declaration> properties, string name)
    {
        var property = properties.Where(p => p.Property == name);

        if (property.Any())
        {
            return property.Last().Value?.Value() ?? string.Empty;
        }
        return null;
    }

    public static Declaration? ExtractDeclaration(this IEnumerable<Declaration> properties, string propertyName)
    {
        if (properties is not null && properties.Any())
        {
            var property = properties.Where(p => p.Property == propertyName);

            if (property.Any())
            {
                return property.Last();
            }
        }

        return null;
    }

    public static bool HasDeclaration(this IEnumerable<Declaration>? declarations, CssProperties propertyName)
    {
        return declarations.HasDeclaration(propertyName.ToString().DashReplace());
    }

    public static bool HasDeclaration(this IEnumerable<Declaration>? declarations, string propertyName)
    {
        return declarations?.Any(p => p.Property == propertyName) ?? false;
    }

    public static IEnumerable<Declaration>? RemoveDeclaration(this IEnumerable<Declaration>? declarations, CssProperties propertyName)
    {
        return declarations?.RemoveDeclaration(propertyName.ToString().DashReplace());
    }

    public static IEnumerable<Declaration>? RemoveDeclaration (this IEnumerable<Declaration>? declarations, string propertyName)
    {
        return declarations?.Where(p => p.Property != propertyName);
    }

    public static IEnumerable<Declaration>? AddOrReplaceDeclaration (this IEnumerable<Declaration>? declarations , Declaration declaration)
    {
        if (declarations is null)
        {
            declarations = new Declaration[] { };
        }

        if (declarations.HasDeclaration(declaration.Property))
        {
            declarations  = declarations.RemoveDeclaration(declaration.Property);
        }

        return declarations?.Append(declaration);

    }

}
