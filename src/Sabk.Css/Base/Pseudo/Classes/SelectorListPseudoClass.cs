using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Base.Pseudo.Classes;

public class SelectorListPseudoClass : PseudoClass, IPseudo
{
    private readonly SelectorListPseudoClassTypes _pseudo;
    private readonly string _selectors;

    public SelectorListPseudoClass(SelectorListPseudoClassTypes pseudoClassType, params Selector[] selectors)
    {
        _pseudo = pseudoClassType;
        EnsureSingleForHost(pseudoClassType, selectors?.Length ?? 0);
        _selectors = JoinSelectors(selectors);
    }

    public SelectorListPseudoClass(SelectorListPseudoClassTypes pseudoClassType, params string[] selectors)
    {
        _pseudo = pseudoClassType;
        EnsureSingleForHost(pseudoClassType, selectors?.Length ?? 0);
        _selectors = JoinSelectors(selectors);
    }

    private static void EnsureSingleForHost(SelectorListPseudoClassTypes pseudoClassType, int count)
    {
        if ((pseudoClassType == SelectorListPseudoClassTypes.host || pseudoClassType == SelectorListPseudoClassTypes.host_context) && count > 1)
        {
            throw new ArgumentException($"'{pseudoClassType}' takes a single compound selector.", "selectors");
        }
    }

    public override string Pseudo()
    {
        return $"{PreparePseudo(_pseudo.ToString())}({_selectors})";
    }

    internal static string JoinSelectors(Selector[]? selectors)
    {
        if (selectors == null || selectors.Length == 0)
        {
            throw new ArgumentException("At least one selector is required.", nameof(selectors));
        }

        if (selectors.Any(s => s == null))
        {
            throw new ArgumentNullException(nameof(selectors), "Selectors cannot be null.");
        }

        if (selectors.Any(s => s.Combinator != null))
        {
            throw new ArgumentException("A selector in a list cannot have a combinator; pass complex selectors as text.", nameof(selectors));
        }

        if (selectors.Any(s => s.PseudoElement != null))
        {
            throw new ArgumentException("A selector in a list cannot have a pseudo-element.", nameof(selectors));
        }

        var rendered = selectors.Select(s => s.ToString()).ToArray();

        if (rendered.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Selectors cannot be empty.", nameof(selectors));
        }

        return string.Join(", ", rendered);
    }

    internal static string JoinSelectors(string[]? selectors)
    {
        if (selectors == null || selectors.Length == 0)
        {
            throw new ArgumentException("At least one selector is required.", nameof(selectors));
        }

        if (selectors.Any(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Selectors cannot be empty.", nameof(selectors));
        }

        return string.Join(", ", selectors.Select(s => s.Trim()));
    }
}
