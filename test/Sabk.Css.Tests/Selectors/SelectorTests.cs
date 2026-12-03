using Sabk.Css.Base;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;
using Sabk.Css.Base.Pseudo.Enums.Classes;
using Sabk.Css.Base.Pseudo.Enums.Elements;

namespace Sabk.Css.Tests.Selectors;

public class SelectorTests
{
    [Fact]
    public void Selector_Should_Has_Correct_Output_With_Different_Id_Type()
    {
        var IdSelector = new Selector("main", SelectorType.Id);
        IdSelector.ToString().ShouldBe("#main");

        var tagSelector = new Selector("div", SelectorType.Tag);
        tagSelector.ToString().ShouldBe("div");

        var classSelector = new Selector("big-cards", SelectorType.Class);
        classSelector.ToString().ShouldBe(".big-cards");
    }

    [Fact]
    public void Selector_Should_Has_Correct_Output_With_Pseudos()
    {
        var IdSelector = new Selector("main", SelectorType.Id);
        IdSelector.SetPseudoElement(new PseudoElement(PseudoElementsTypes.after));
        IdSelector.ToString().ShouldBe("#main::after");

        IdSelector.SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.first_child));
        IdSelector.ToString().ShouldBe("#main:first-child::after");

        var tagSelector = new Selector("div", SelectorType.Tag);
        tagSelector.SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.active));
        tagSelector.ToString().ShouldBe("div:active");

        var classSelector = new Selector("big-cards", SelectorType.Class);
        classSelector.SetPseudoClass(new NumeralPseudoClass(NumeralPseudoClassTypes.nth_child, 10));
        classSelector.ToString().ShouldBe(".big-cards:nth-child(10)");

        classSelector.SetPseudoClass(new StringPseudoClass(StringPseudoClassTypes.not, "div"));
        classSelector.ToString().ShouldBe(".big-cards:not(div)");
    }

    [Fact]
    public void Selector_Clone_Function_Should_Create_Same_Selector()
    {
        var IdSelector = new Selector("main", SelectorType.Id);
        IdSelector.SetPseudoElement(new PseudoElement(PseudoElementsTypes.after));
        IdSelector.SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.first_child));

        var clonedSelector = IdSelector.Clone();
        clonedSelector.Name.ShouldBe(IdSelector.Name);
        clonedSelector.Type.ShouldBe(IdSelector.Type);
        clonedSelector.PseudoElement.ShouldBe(IdSelector.PseudoElement);
        clonedSelector.PseudoClass.ShouldBe(IdSelector.PseudoClass);
        clonedSelector.ToString().ShouldBe(IdSelector.ToString());
    }

    [Fact]
    public void SimplePseudoClass_Through_Base_Type_Should_Has_Correct_Output()
    {
        PseudoClass pseudo = new SimplePseudoClass(SimplePseudoClassTypes.hover);
        pseudo.Pseudo().ShouldBe(":hover");
    }

    [Fact]
    public void NumeralPseudoClass_Through_Base_Type_Should_Has_Correct_Output()
    {
        PseudoClass pseudo = new NumeralPseudoClass(NumeralPseudoClassTypes.nth_child, 2);
        pseudo.Pseudo().ShouldBe(":nth-child(2)");
    }

    [Fact]
    public void StringPseudoClass_Through_Base_Type_Should_Has_Correct_Output()
    {
        PseudoClass pseudo = new StringPseudoClass(StringPseudoClassTypes.not, ".active");
        pseudo.Pseudo().ShouldBe(":not(.active)");
    }
}

