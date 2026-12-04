using System.Globalization;
using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Base.Pseudo.Classes;

public class NthPseudoClass : PseudoClass, IPseudo
{
    private readonly NumeralPseudoClassTypes _pseudo;
    private readonly string _formula;
    private readonly string? _of;

    public NthPseudoClass(NumeralPseudoClassTypes pseudoClassType, int a, int b)
        : this(pseudoClassType, Formula(a, b))
    {
    }

    private NthPseudoClass(NumeralPseudoClassTypes pseudoClassType, string formula, string? of = null)
    {
        _pseudo = pseudoClassType;
        _formula = formula;
        _of = of;
    }

    public static NthPseudoClass Odd(NumeralPseudoClassTypes pseudoClassType)
    {
        return new NthPseudoClass(pseudoClassType, "odd");
    }

    public static NthPseudoClass Even(NumeralPseudoClassTypes pseudoClassType)
    {
        return new NthPseudoClass(pseudoClassType, "even");
    }

    public NthPseudoClass Of(params Selector[] selectors)
    {
        EnsureOfIsAllowed();
        return new NthPseudoClass(_pseudo, _formula, SelectorListPseudoClass.JoinSelectors(selectors));
    }

    public NthPseudoClass Of(params string[] selectors)
    {
        EnsureOfIsAllowed();
        return new NthPseudoClass(_pseudo, _formula, SelectorListPseudoClass.JoinSelectors(selectors));
    }

    private void EnsureOfIsAllowed()
    {
        if (_pseudo != NumeralPseudoClassTypes.nth_child && _pseudo != NumeralPseudoClassTypes.nth_last_child)
        {
            throw new InvalidOperationException("'of <selector>' is only valid for nth-child and nth-last-child.");
        }
    }

    public override string Pseudo()
    {
        var of = _of == null ? string.Empty : $" of {_of}";
        return $"{PreparePseudo(_pseudo.ToString())}({_formula}{of})";
    }

    private static string Formula(int a, int b)
    {
        if (a == 0)
        {
            return b.ToString(CultureInfo.InvariantCulture);
        }

        var step = a switch
        {
            1 => "n",
            -1 => "-n",
            _ => $"{a.ToString(CultureInfo.InvariantCulture)}n"
        };

        if (b == 0)
        {
            return step;
        }

        return b > 0
            ? $"{step}+{b.ToString(CultureInfo.InvariantCulture)}"
            : $"{step}{b.ToString(CultureInfo.InvariantCulture)}";
    }
}
