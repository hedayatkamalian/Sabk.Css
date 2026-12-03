namespace Sabk.Css.Base.Pseudo;

public class PseudoBase
{
    protected string PreparePseudo(string pseudoName, bool pseudoElement = false)
    {
        return (pseudoElement ? "::" : ":") + pseudoName.Replace("_", "-");
    }
}
