using Sabk.Css.Base.Enums;
using System.Text;

namespace Sabk.Css.Base;

public class Rule
{
    public List<Selector> Selectors { get; private set; } = new List<Selector>();
    public List<Declaration> Declarations { get; private set; } = new List<Declaration>();

    public Rule(IList<Selector> selectors, IList<Declaration> declarations)
    {
        Selectors.AddRange(selectors);
        Declarations.AddRange(declarations);

    }

    public Rule(Selector selector, IList<Declaration> declarations)
    {
        Selectors.Add(selector);
        Declarations.AddRange(declarations);
    }

    public Rule(Selector selector, Declaration declaration)
    {
        Selectors.Add(selector);
        Declarations.Add(declaration);
    }

    public Rule(Selector selector)
    {
        Selectors = new List<Selector>
        {
            selector
        };

        Declarations = new List<Declaration>();
    }

    public Rule(string propertyName, SelectorType selectorType)
        : this(new Selector(propertyName, selectorType))
    {
    }

    public Rule() { }

    public Rule AddDeclarations(IEnumerable<Declaration> declarations)
    {
        Declarations.AddRange(declarations);
        return this;
    }

    public Rule AddDeclaration(Declaration declarations)
    {
        Declarations.Add(declarations);
        return this;
    }

    public Rule AddSelector(Selector selector)
    {
        Selectors.Add(selector);
        return this;
    }

    public Rule AddSelectors(IEnumerable<Selector> selectors)
    {
        Selectors.AddRange(selectors);
        return this;
    }


    private string SelectorPart()
    {
        var selectorPart = new StringBuilder();
        foreach (var selector in Selectors)
        {
            selectorPart.Append(selector.ToString());
        }

        return selectorPart.ToString();
    }

    private string DeclarationPart()
    {
        var declarationPart = new StringBuilder();

        foreach (var declaration in Declarations)
        {
            declarationPart.Append(declaration.ToString()).Append(Environment.NewLine);
        }

        return declarationPart.ToString();
    }

    public override string ToString()
    {
        var rule = new StringBuilder();
        var selectorPart = SelectorPart();

        if (!string.IsNullOrEmpty(selectorPart))
        {
            rule.Append(selectorPart).Append(Environment.NewLine);
            rule.Append("{").Append(Environment.NewLine);
            rule.Append(DeclarationPart());
            rule.Append('}');
        }

        return rule.ToString();
    }
}
