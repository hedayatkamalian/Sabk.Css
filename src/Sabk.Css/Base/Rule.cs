using Sabk.Css.Base.Enums;
using System.Text;

namespace Sabk.Css.Base;

public class Rule
{
    public List<Selector> Selectors { get; private set; } = new List<Selector>();
    public List<Declaration> Declarations { get; private set; } = new List<Declaration>();
    private readonly List<IReadOnlyList<Selector>> _selectorGroups = new List<IReadOnlyList<Selector>>();
    private readonly List<Rule> _nestedRules = new List<Rule>();

    public IReadOnlyList<IReadOnlyList<Selector>> SelectorGroups => _selectorGroups;
    public IReadOnlyList<Rule> NestedRules => _nestedRules;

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
    public Rule AddGroup(params Selector[] selectors)
    {
        if (selectors == null || selectors.Length == 0)
        {
            throw new ArgumentException("At least one selector is required.", nameof(selectors));
        }

        if (selectors.Any(s => s == null))
        {
            throw new ArgumentNullException(nameof(selectors), "Selectors cannot be null.");
        }

        _selectorGroups.Add(selectors.ToList().AsReadOnly());
        return this;
    }

    public Rule AddNestedRule(Rule rule)
    {
        if (rule == null)
        {
            throw new ArgumentNullException(nameof(rule));
        }

        if (ReferenceEquals(rule, this) || rule.ContainsNested(this))
        {
            throw new ArgumentException("A rule cannot be nested in itself.", nameof(rule));
        }

        _nestedRules.Add(rule);
        return this;
    }

    private bool ContainsNested(Rule rule)
    {
        return NestedRules.Any(n => ReferenceEquals(n, rule) || n.ContainsNested(rule));
    }

    private static string ChainPart(IEnumerable<Selector> selectors)
    {
        var selectorPart = new StringBuilder();
        foreach (var selector in selectors)
        {
            selectorPart.Append(selector.ToString());
        }

        return selectorPart.ToString();
    }

    private string SelectorPart()
    {
        var chains = new[] { ChainPart(Selectors) }
            .Concat(SelectorGroups.Select(ChainPart))
            .Where(c => !string.IsNullOrEmpty(c));

        return string.Join(", ", chains);
    }

    private string DeclarationPart()
    {
        var declarationPart = new StringBuilder();

        foreach (var declaration in Declarations)
        {
            declarationPart.Append(declaration.ToString()).Append(Environment.NewLine);
        }

        foreach (var nestedRule in NestedRules)
        {
            var nested = nestedRule.ToString();

            if (!string.IsNullOrEmpty(nested))
            {
                declarationPart.Append(nested).Append(Environment.NewLine);
            }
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
