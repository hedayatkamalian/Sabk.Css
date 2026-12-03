using Sabk.Css.Base.Enums;

namespace Sabk.Css.Base;

public abstract class ShortHandBase : Declaration
{
    protected List<Declaration> _values = new List<Declaration>();

    public ShortHandBase(CssProperties property) : base(property)
    {
    }

    protected string ExtractDeclarationValue(Declaration? declaration)
    {
        return declaration?.Value?.Value() ?? string.Empty;
    }

    protected string JoinValues(IEnumerable<string> values)
    {
        return string.Join(" ", values.Where(p => !string.IsNullOrEmpty(p)));
    }

    protected string JoinValues(IEnumerable<ValueBase> values)
    {
        return string.Join(" ", values.Where(p => p != null && !string.IsNullOrEmpty(p.Value())).Select(p => p.Value()));
    }

}
