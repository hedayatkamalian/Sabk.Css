using Sabk.Css.Base;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;
using Sabk.Css.Base.Pseudo.Enums.Classes;
using Sabk.Css.Base.Pseudo.Enums.Elements;

namespace Sabk.Css.Tests.Rules;

public class RuleTests
{
    [Fact]
    public void Rule_Without_Selector_Has_No_Output()
    {
        var rule = new Rule();
        rule.ToString().ShouldBe("");
    }

    [Fact]
    public void Empty_Rule_Should_Has_Correct_Output()
    {
        var rule = new Rule(Selector.Id("mydiv"));
        rule.ToString().ShouldBe("#mydiv\r\n{\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_With_All_Selector_Type_Should_Not_Have_Name()
    {
        var rule = new Rule(new Selector("mydiv", SelectorType.All));
        rule.ToString().ShouldBe("*\r\n{\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_With_Single_Declaration_Should_Has_Correct_Output()
    {
        var rule = new Rule(Selector.Id("mydiv"));
        rule.AddDeclaration(AllDeclarations.Color.SetValue(CssColorValues.orange));
        rule.ToString().ShouldBe("#mydiv\r\n{\r\ncolor : orange;\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_With_Declaration_And_Pseudo_Should_Has_Correct_Output()
    {
        var rule = new Rule(Selector.Class("bigbox").SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.active)));
        rule.AddDeclaration(AllDeclarations.Color.SetValue(CssColorValues.gray));
        rule.ToString().ShouldBe(".bigbox:active\r\n{\r\ncolor : gray;\r\n}".Replace("\r\n", Environment.NewLine));
    }

    [Fact]
    public void Rule_With_Declaration_And_Multiple_Pseudos_Should_Has_Correct_Output()
    {
        var firstSelector = Selector.Class("bigbox");
        firstSelector.SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.active));
        firstSelector.SetCombinator(SelectorCombinatorTypes.child);

        var secondSelector = Selector.Tag("div");
        secondSelector.SetPseudoElement(new PseudoElement(PseudoElementsTypes.before));


        var rule = new Rule().AddSelector(firstSelector).AddSelector(secondSelector);
        rule.AddDeclaration(AllDeclarations.Color.SetValue(CssColorValues.gray));
        var t = rule.ToString();
        rule.ToString().ShouldBe(".bigbox:active > div::before\r\n{\r\ncolor : gray;\r\n}".Replace("\r\n", Environment.NewLine));
    }

}
