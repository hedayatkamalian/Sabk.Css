using Sabk.Css.Base;

namespace Sabk.Css.Values.Types;

public class ValueList : ValueBase
{
    private readonly IReadOnlyList<ValueBase> _values;
    private readonly string _separator;

    private ValueList(IEnumerable<ValueBase>? values, string separator)
    {
        _values = (values ?? Enumerable.Empty<ValueBase>()).ToList();
        _separator = separator;
    }

    public override string Value()
    {
        return string.Join(_separator, _values
            .Where(v => v != null)
            .Select(v => v.Value())
            .Where(v => !string.IsNullOrEmpty(v)));
    }

    public static ValueList Comma(params ValueBase[] values)
    {
        return new ValueList(values, ", ");
    }

    public static ValueList Comma(IEnumerable<ValueBase> values)
    {
        return new ValueList(values, ", ");
    }

    public static ValueList Space(params ValueBase[] values)
    {
        return new ValueList(values, " ");
    }

    public static ValueList Space(IEnumerable<ValueBase> values)
    {
        return new ValueList(values, " ");
    }
}
