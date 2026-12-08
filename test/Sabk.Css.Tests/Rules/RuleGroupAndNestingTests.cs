using Sabk.Css.Base;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Enums.Classes;

namespace Sabk.Css.Tests.Rules;

public class RuleGroupAndNestingTests
{
    [Fact]
    public void Rule_With_Groups_Should_Join_Them_With_Comma()
    {
        var rule = new Rule(Selector.Tag("h1"), AllDeclarations.Color.SetValue(CssColorValues.red))
            .AddGroup(Selector.Tag("h2"))
            .AddGroup(Selector.Class("title").SetCombinator(SelectorCombinatorTypes.child), Selector.Tag("span"));

        rule.ToString().ShouldBe("h1, h2, .title > span\r\n{\r\ncolor : red;\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_With_Only_Groups_Should_Not_Start_With_Comma()
    {
        var rule = new Rule().AddGroup(Selector.Tag("h1")).AddGroup(Selector.Tag("h2"));
        rule.ToString().ShouldBe("h1, h2\r\n{\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_Without_Groups_Should_Keep_Concatenated_Selectors()
    {
        var rule = new Rule(new[] { Selector.Tag("div").SetCombinator(SelectorCombinatorTypes.child), Selector.Tag("p") }, new List<Declaration>());
        rule.ToString().ShouldBe("div > p\r\n{\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void AddGroup_With_Invalid_Input_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new Rule().AddGroup());
        Should.Throw<ArgumentNullException>(() => new Rule().AddGroup(Selector.Tag("a"), null!));
    }

    [Fact]
    public void Nested_Rule_Should_Render_Inside_Block_After_Declarations()
    {
        var hover = new Rule(Selector.Nesting().AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover)),
            AllDeclarations.Color.SetValue(CssColorValues.blue));
        var child = new Rule(Selector.Class("icon"));

        var rule = new Rule(Selector.Class("button"), AllDeclarations.Color.SetValue(CssColorValues.red))
            .AddNestedRule(hover)
            .AddNestedRule(child)
            .AddNestedRule(new Rule());

        rule.ToString().ShouldBe(".button\r\n{\r\ncolor : red;\r\n&:hover\r\n{\r\ncolor : blue;\r\n}\r\n.icon\r\n{\r\n}\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Nested_Rule_Cycle_Should_Throw()
    {
        var outer = new Rule(Selector.Class("a"));
        var inner = new Rule(Selector.Class("b"));
        outer.AddNestedRule(inner);

        Should.Throw<ArgumentException>(() => outer.AddNestedRule(outer));
        Should.Throw<ArgumentException>(() => inner.AddNestedRule(outer));
        Should.Throw<ArgumentNullException>(() => outer.AddNestedRule(null!));
    }
}
