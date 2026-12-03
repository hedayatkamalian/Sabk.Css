using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Interfaces;
using Sabk.Css.Values.Types;

namespace Sabk.Css.Base;

public class Declaration : AcceptInitials
{
    public string Property { get; private set; }
    public ValueBase? Value { get; protected set; }
    private bool _important { get; set; }

    public Declaration SetInitial()
    {
        Value = new SimpleValue("initial");
        return this;
    }

    public Declaration SetInherit()
    {
        Value = new SimpleValue("inherit");
        return this;
    }

    public Declaration SetNormal()
    {
        Value = new SimpleValue("normal");
        return this;
    }

    protected string JoinValues(IEnumerable<ValueBase> values)
    {
        return string.Join(" ", values.Where(p => p != null && !string.IsNullOrEmpty(p.Value())).Select(p => p.Value()));
    }

    public Declaration(CssProperties property, ValueBase value) : this(property)
    {
        Value = value;
    }

    protected Declaration(CssProperties property)
    {
        Property = property.ToString().DashReplace();
    }

    protected Declaration(string property)
    {
        Property = property;
    }


    public Declaration Clone()
    {
        var clone = new Declaration(Property);
        clone.Value = Value;
        return clone;
    }

    protected Declaration SetValueBase(string value, bool dashReplace = true)
    {
        Value = new SimpleValue(value, dashReplace);
        return this;
    }

    protected Declaration SetValueBase(string firstsValue, string secondValue, bool dashReplace = true)
    {
        var first = new SimpleValue(firstsValue, dashReplace);
        var second = new SimpleValue(secondValue, dashReplace);

        var value = $"{first.Value()} {second.Value()}";
        Value = new SimpleValue(value, false);
        return this;
    }

    protected Declaration SetValueBase(ValueBase value)
    {
        Value = value;
        return this;
    }

    protected Declaration SetValueBase(IEnumerable<ValueBase> values)
    {
        Value = new SimpleValue(JoinValues(values));
        return this;
    }

    public Declaration SetImportant()
    {
        _important = true;
        return this;
    }

    private string ImportantSegment()
    {
        return _important ? " !important" : string.Empty;
    }

    public override string ToString()
    {
        return $"{Property} : {Value?.Value() ?? string.Empty}{ImportantSegment()};";
    }


}