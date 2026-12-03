using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Base.Pseudo.Classes;

public class SimplePseudoClass : PseudoClass, IPseudo
{
    private SimplePseudoClassTypes _pseudo;

    public SimplePseudoClass(SimplePseudoClassTypes pseudoClassName)
    {
        _pseudo = pseudoClassName;
    }

    public override string Pseudo()
    {
        return PreparePseudo(_pseudo.ToString());
    }
}
