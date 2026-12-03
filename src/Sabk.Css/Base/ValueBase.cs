namespace Sabk.Css.Base;

public abstract class ValueBase
{
    public abstract string Value();
    public override string ToString()
    {
        return Value();
    }

}
