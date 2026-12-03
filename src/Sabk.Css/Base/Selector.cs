using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Pseudo;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;

namespace Sabk.Css.Base;

public class Selector
{
    public SelectorType Type { get; private set; }
    public string Name { get; private set; }
    public IPseudo? PseudoClass { get; private set; }
    public IPseudo? PseudoElement { get; private set; }

    public SelectorCombinatorTypes? Combinator { get; private set; }

    public override string ToString()
    {
        return $"{Type.ToSign()}{NameSegment()}{PseudoClass?.Pseudo() ?? ""}{PseudoElement?.Pseudo() ?? ""}{Combinator?.ToSign() ?? ""}";
    }

    public Selector(string name, SelectorType type)
    {
        Name = name;
        Type = type;
    }

    private string NameSegment()
    {
        return Type != SelectorType.All ? Name : string.Empty;
    }

    public Selector SetPseudoClass(PseudoClass pseudo)
    {
        PseudoClass = pseudo;
        return this;
    }

    public Selector SetPseudoElement(PseudoElement pseudo)
    {
        PseudoElement = pseudo;
        return this;
    }

    public Selector SetCombinator(SelectorCombinatorTypes combinator)
    {
        Combinator = combinator;
        return this;
    }

    public static Selector Id(string name)
    {
        return new Selector(name, SelectorType.Id);
    }

    public static Selector Class(string name)
    {
        return new Selector(name, SelectorType.Class);
    }

    public static Selector Tag(string name)
    {
        return new Selector(name, SelectorType.Tag);
    }

    public Selector Clone()
    {
        var selector = new Selector(Name, Type);

        if (PseudoClass != null) 
        {
            selector.SetPseudoClass((PseudoClass)PseudoClass);
        }

        if (PseudoElement != null)
        {
            selector.SetPseudoElement((PseudoElement)PseudoElement);
        }

        return selector;
    }

}
