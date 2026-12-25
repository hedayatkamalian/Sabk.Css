using Sabk.Css.Base;
using Sabk.Css.Base.Enums;
using Sabk.Css.Values.Types;
using System.Globalization;

namespace Sabk.Css.Declarations.Definitions.General;

internal static class DeclarationValues
{
    private static readonly string[] ReservedNames = { "none", "initial", "inherit", "unset", "revert", "revert-layer", "default" };

    internal static SimpleValue Keyword(Enum value)
    {
        return new SimpleValue(value.ToString().SpaceReplace(), true);
    }

    internal static ValueList CommaList<T>(IEnumerable<T>? items, Func<T, ValueBase> map, string parameterName)
    {
        if (items == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        var values = new List<ValueBase>();

        foreach (var item in items)
        {
            if (item == null)
            {
                throw new ArgumentException("A list item cannot be null.", parameterName);
            }

            values.Add(map(item));
        }

        if (values.Count == 0)
        {
            throw new ArgumentException("At least one value is required.", parameterName);
        }

        return ValueList.Comma(values);
    }

    internal static string Name(string name, string parameterName, params string[] reserved)
    {
        var validated = CssIdentifier.Validate(name, parameterName);

        if (ReservedNames.Concat(reserved).Any(r => string.Equals(r, validated, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException($"'{name}' is a reserved keyword and cannot be used as a name.", parameterName);
        }

        return validated;
    }

    internal static string DashedName(string name, string parameterName)
    {
        var validated = CssIdentifier.Validate(name, parameterName);

        if (!validated.StartsWith("--", StringComparison.Ordinal) || validated.Length == 2)
        {
            throw new ArgumentException($"'{name}' is not a dashed identifier (--name).", parameterName);
        }

        return validated;
    }

    internal static NumeralValue NonNegative(NumeralValue value, string parameterName)
    {
        CheckNumber(value?.Val, parameterName, allowZero: true);
        return value!;
    }

    internal static NumeralValue Positive(NumeralValue value, string parameterName)
    {
        CheckNumber(value?.Val, parameterName, allowZero: false);
        return value!;
    }

    internal static NumeralLengthValue NonNegative(NumeralLengthValue value, string parameterName)
    {
        CheckNumber(value?.NumeralValue, parameterName, allowZero: true);
        return value!;
    }

    internal static TimeValue NonNegative(TimeValue value, string parameterName)
    {
        CheckNumber(value?.Number, parameterName, allowZero: true);
        return value!;
    }

    internal static TimeValue Finite(TimeValue value, string parameterName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        if (double.IsNaN(value.Number) || double.IsInfinity(value.Number))
        {
            throw new ArgumentOutOfRangeException(parameterName, "The value must be a finite number.");
        }

        return value;
    }

    internal static NumeralValue InRange(NumeralValue value, double min, double max, string parameterName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        if (double.IsNaN(value.Val) || value.Val < min || value.Val > max)
        {
            throw new ArgumentOutOfRangeException(parameterName, string.Format(CultureInfo.InvariantCulture, "The value must be between {0} and {1}.", min, max));
        }

        return value;
    }

    internal static AngleValue DegreesInRange(AngleValue value, double minDegrees, double maxDegrees, string parameterName)
    {
        if (value == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        var degrees = value.Unit switch
        {
            AngleUnits.deg => value.Number,
            AngleUnits.rad => value.Number * 180 / Math.PI,
            AngleUnits.grad => value.Number * 0.9,
            AngleUnits.turn => value.Number * 360,
            _ => throw new ArgumentOutOfRangeException(parameterName, "Unknown angle unit.")
        };

        const double tolerance = 1e-9;

        if (double.IsNaN(degrees) || degrees < minDegrees - tolerance || degrees > maxDegrees + tolerance)
        {
            throw new ArgumentOutOfRangeException(parameterName, string.Format(CultureInfo.InvariantCulture, "The angle must be between {0}deg and {1}deg.", minDegrees, maxDegrees));
        }

        return value;
    }

    private static void CheckNumber(double? number, string parameterName, bool allowZero)
    {
        if (number == null)
        {
            throw new ArgumentNullException(parameterName);
        }

        var n = number.Value;

        if (double.IsNaN(n) || double.IsInfinity(n))
        {
            throw new ArgumentOutOfRangeException(parameterName, "The value must be a finite number.");
        }

        if (allowZero ? n < 0 : n <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, allowZero ? "The value cannot be negative." : "The value must be positive.");
        }
    }
}
