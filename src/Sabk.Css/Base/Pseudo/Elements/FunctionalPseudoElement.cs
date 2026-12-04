using Sabk.Css.Base.Pseudo.Enums.Elements;

namespace Sabk.Css.Base.Pseudo.Elements;

public class FunctionalPseudoElement : PseudoElement, IPseudo
{
    private readonly FunctionalPseudoElementTypes _function;
    private readonly string _argument;

    public FunctionalPseudoElement(FunctionalPseudoElementTypes pseudo, string argument)
    {
        if (string.IsNullOrWhiteSpace(argument))
        {
            throw new ArgumentException("An argument is required.", nameof(argument));
        }

        _function = pseudo;
        _argument = argument.Trim();
    }

    public override string Pseudo()
    {
        return $"{PreparePseudo(_function.ToString(), true)}({_argument})";
    }
}
