using Sabk.Css.Base.Attributes;
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Pseudo;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;

namespace Sabk.Css.Base;

public class Selector
{
    private readonly List<string> _compoundParts = new List<string>();
    private readonly List<IPseudo> _pseudoClasses = new List<IPseudo>();

    public SelectorType Type { get; private set; }
    public string Name { get; private set; }
    public IPseudo? PseudoClass => _pseudoClasses.Count > 0 ? _pseudoClasses[0] : null;
    public IReadOnlyList<IPseudo> PseudoClasses => _pseudoClasses;
    public IPseudo? PseudoElement { get; private set; }

    public SelectorCombinatorTypes? Combinator { get; private set; }

    public override string ToString()
    {
        return $"{Type.ToSign()}{NameSegment()}{string.Concat(_compoundParts)}{string.Concat(_pseudoClasses.Select(p => p.Pseudo()))}{PseudoElement?.Pseudo() ?? ""}{Combinator?.ToSign() ?? ""}";
    }

    public Selector(string name, SelectorType type)
        : this(name, type, false)
    {
    }

    private Selector(string name, SelectorType type, bool allowAttribute)
    {
        if (type == SelectorType.Attribute && !allowAttribute)
        {
            throw new ArgumentException("Use Selector.Attribute(...) to create an attribute selector.", nameof(type));
        }

        Name = name;
        Type = type;
    }

    private string NameSegment()
    {
        return Type != SelectorType.All && Type != SelectorType.Nesting && Type != SelectorType.Attribute ? Name : string.Empty;
    }

    public Selector SetPseudoClass(PseudoClass? pseudo)
    {
        _pseudoClasses.Clear();

        if (pseudo != null)
        {
            _pseudoClasses.Add(pseudo);
        }

        return this;
    }

    public Selector AddPseudoClass(PseudoClass pseudo)
    {
        if (pseudo == null)
        {
            throw new ArgumentNullException(nameof(pseudo));
        }

        _pseudoClasses.Add(pseudo);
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

    public Selector AddClass(string name)
    {
        _compoundParts.Add(SelectorType.Class.ToSign() + RequireName(name));
        return this;
    }

    public Selector AddId(string name)
    {
        _compoundParts.Add(SelectorType.Id.ToSign() + RequireName(name));
        return this;
    }

    public Selector AddAttribute(AttributeSelector attribute)
    {
        if (attribute == null)
        {
            throw new ArgumentNullException(nameof(attribute));
        }

        _compoundParts.Add(attribute.ToString());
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

    public static Selector Nesting()
    {
        return new Selector(string.Empty, SelectorType.Nesting);
    }

    public static Selector Attribute(AttributeSelector attribute)
    {
        if (attribute == null)
        {
            throw new ArgumentNullException(nameof(attribute));
        }

        return new Selector(attribute.Name, SelectorType.Attribute, true).AddAttribute(attribute);
    }

    public Selector Clone()
    {
        var selector = new Selector(Name, Type, true)
        {
            PseudoElement = PseudoElement,
            Combinator = Combinator
        };

        selector._compoundParts.AddRange(_compoundParts);
        selector._pseudoClasses.AddRange(_pseudoClasses);

        return selector;
    }

    private static string RequireName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Any(char.IsWhiteSpace))
        {
            throw new ArgumentException($"'{name}' is not a valid selector name.", nameof(name));
        }

        return name;
    }
}
