using Sabk.Css.Base.Pseudo.Enums.Elements;

namespace Sabk.Css.Base.Pseudo.Elements;

public class PseudoElement : PseudoBase, IPseudo
{
    protected PseudoElementsTypes _pseudo { get; set; }

    public PseudoElement(PseudoElementsTypes pseudo)
    {
        _pseudo = pseudo;
    }

    protected PseudoElement()
    {
    }

    public virtual string Pseudo()
    {
        return PreparePseudo(_pseudo.ToString(), true);
    }

    public static PseudoElement Before { get { return new PseudoElement(PseudoElementsTypes.before); } }
    public static PseudoElement After { get { return new PseudoElement(PseudoElementsTypes.after); } }
}
