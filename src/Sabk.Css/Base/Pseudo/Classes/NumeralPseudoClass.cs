using System.Globalization;
using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Base.Pseudo.Classes;

public class NumeralPseudoClass : PseudoClass, IPseudo
{
    private NumeralPseudoClassTypes _pseudo;
    private int _value;

    public NumeralPseudoClass(NumeralPseudoClassTypes pseudoClassType, int value)
    {
        _pseudo = pseudoClassType;
        _value = value;
    }

    public override string Pseudo()
    {
        return $"{PreparePseudo(_pseudo.ToString())}({_value.ToString(CultureInfo.InvariantCulture)})";
    }
}
