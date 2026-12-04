using Sabk.Css.Base;
using Sabk.Css.Values.Constants.General;
using Sabk.Css.Values.Functions;

namespace Sabk.Css.Values.Types;

public class MathValue : ValueBase
{
    private readonly MathFunctions _function;
    private readonly string _arguments;

    private MathValue(MathFunctions function, string arguments)
    {
        _function = function;
        _arguments = arguments;
    }

    public override string Value()
    {
        return $"{_function}({_arguments})";
    }

    public static MathValue Calc(string expression)
    {
        if (string.IsNullOrWhiteSpace(expression))
        {
            throw new ArgumentException("An expression is required.", nameof(expression));
        }

        return new MathValue(MathFunctions.calc, expression.Trim());
    }

    public static MathValue Calc(ValueBase left, MathOperators mathOperator, ValueBase right)
    {
        if (left == null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right == null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        return new MathValue(MathFunctions.calc, $"{left.Value()} {OperatorSign(mathOperator)} {right.Value()}");
    }

    public static MathValue Min(params ValueBase[] values)
    {
        return new MathValue(MathFunctions.min, JoinArguments(values, nameof(values)));
    }

    public static MathValue Max(params ValueBase[] values)
    {
        return new MathValue(MathFunctions.max, JoinArguments(values, nameof(values)));
    }

    public static MathValue Clamp(ValueBase min, ValueBase preferred, ValueBase max)
    {
        if (min == null)
        {
            throw new ArgumentNullException(nameof(min));
        }

        if (preferred == null)
        {
            throw new ArgumentNullException(nameof(preferred));
        }

        if (max == null)
        {
            throw new ArgumentNullException(nameof(max));
        }

        return new MathValue(MathFunctions.clamp, JoinArguments(new[] { min, preferred, max }, nameof(min)));
    }

    public static MathValue Round(ValueBase value, ValueBase? interval = null)
    {
        return new MathValue(MathFunctions.round, JoinArguments(RoundArguments(value, interval), nameof(value)));
    }

    public static MathValue Round(RoundingStrategies strategy, ValueBase value, ValueBase? interval = null)
    {
        if (!Enum.IsDefined(typeof(RoundingStrategies), strategy))
        {
            throw new ArgumentOutOfRangeException(nameof(strategy), strategy, null);
        }

        var strategyName = strategy.ToString().DashReplace();
        return new MathValue(MathFunctions.round, $"{strategyName}, {JoinArguments(RoundArguments(value, interval), nameof(value))}");
    }

    public static MathValue Mod(ValueBase dividend, ValueBase divisor)
    {
        if (dividend == null)
        {
            throw new ArgumentNullException(nameof(dividend));
        }

        if (divisor == null)
        {
            throw new ArgumentNullException(nameof(divisor));
        }

        return new MathValue(MathFunctions.mod, JoinArguments(new[] { dividend, divisor }, nameof(dividend)));
    }

    public static MathValue Abs(ValueBase value)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return new MathValue(MathFunctions.abs, value.Value());
    }

    private static ValueBase[] RoundArguments(ValueBase value, ValueBase? interval)
    {
        if (value == null)
        {
            throw new ArgumentNullException(nameof(value));
        }

        return interval == null ? new[] { value } : new[] { value, interval };
    }

    private static string JoinArguments(ValueBase[] values, string parameterName)
    {
        if (values == null || values.Length == 0)
        {
            throw new ArgumentException("At least one value is required.", parameterName);
        }

        if (values.Any(v => v == null))
        {
            throw new ArgumentNullException(parameterName, "Values cannot be null.");
        }

        return string.Join(", ", values.Select(v => v.Value()));
    }

    private static string OperatorSign(MathOperators mathOperator)
    {
        return mathOperator switch
        {
            MathOperators.add => "+",
            MathOperators.subtract => "-",
            MathOperators.multiply => "*",
            MathOperators.divide => "/",
            _ => throw new ArgumentOutOfRangeException(nameof(mathOperator), mathOperator, null)
        };
    }
}
