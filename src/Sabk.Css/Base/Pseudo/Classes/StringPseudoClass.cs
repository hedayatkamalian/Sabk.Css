using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Base.Pseudo.Classes;

public class StringPseudoClass : PseudoClass, IPseudo
{
    private StringPseudoClassTypes _pseudo;
    private string _value;

    public StringPseudoClass(StringPseudoClassTypes pseudoClassType, string value)
    {
        _pseudo = pseudoClassType;
        _value = value;
    }

    public override string Pseudo()
    {
        return $"{PreparePseudo(_pseudo.ToString())}({_value})";
    }
}
