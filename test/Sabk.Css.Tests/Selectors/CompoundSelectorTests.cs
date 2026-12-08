using Sabk.Css.Base;
using Sabk.Css.Base.Attributes;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;
using Sabk.Css.Base.Pseudo.Enums.Classes;
using Sabk.Css.Base.Pseudo.Enums.Elements;

namespace Sabk.Css.Tests.Selectors;

public class CompoundSelectorTests
{
    [Fact]
    public void Compound_Selector_Should_Has_Correct_Output()
    {
        var selector = Selector.Tag("div").AddClass("card").AddId("main");
        selector.ToString().ShouldBe("div.card#main");
    }

    [Fact]
    public void Compound_Selector_Parts_Should_Render_Before_Pseudos()
    {
        var selector = Selector.Tag("a")
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
            .AddAttribute(new AttributeSelector("href"))
            .AddClass("x");
        selector.SetPseudoElement(PseudoElement.After);

        selector.ToString().ShouldBe("a[href].x:hover::after");
    }

    [Fact]
    public void AddClass_With_Invalid_Name_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => Selector.Tag("div").AddClass(""));
        Should.Throw<ArgumentException>(() => Selector.Tag("div").AddId("a b"));
    }

    [Fact]
    public void Multiple_Pseudo_Classes_Should_Has_Correct_Output()
    {
        var selector = Selector.Tag("a")
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.focus));

        selector.ToString().ShouldBe("a:hover:focus");
        selector.PseudoClasses.Count.ShouldBe(2);
    }

    [Fact]
    public void SetPseudoClass_Should_Replace_All_Pseudo_Classes()
    {
        var selector = Selector.Tag("a")
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.focus))
            .SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.visited));

        selector.ToString().ShouldBe("a:visited");
        selector.PseudoClass.ShouldBe(selector.PseudoClasses[0]);
    }

    [Fact]
    public void Attribute_Selectors_Should_Has_Correct_Output()
    {
        Selector.Attribute(new AttributeSelector("disabled")).ToString().ShouldBe("[disabled]");
        Selector.Tag("a").AddAttribute(new AttributeSelector("target", AttributeMatchTypes.equals, "_blank")).ToString().ShouldBe("a[target=\"_blank\"]");
        Selector.Attribute(new AttributeSelector("class", AttributeMatchTypes.includes, "logo")).ToString().ShouldBe("[class~=\"logo\"]");
        Selector.Attribute(new AttributeSelector("lang", AttributeMatchTypes.dash, "en")).ToString().ShouldBe("[lang|=\"en\"]");
        Selector.Attribute(new AttributeSelector("href", AttributeMatchTypes.prefix, "https")).ToString().ShouldBe("[href^=\"https\"]");
        Selector.Attribute(new AttributeSelector("href", AttributeMatchTypes.suffix, ".pdf")).ToString().ShouldBe("[href$=\".pdf\"]");
        Selector.Attribute(new AttributeSelector("title", AttributeMatchTypes.substring, "x")).ToString().ShouldBe("[title*=\"x\"]");
    }

    [Fact]
    public void Attribute_Selector_With_Case_Flag_Should_Has_Correct_Output()
    {
        new AttributeSelector("type", AttributeMatchTypes.equals, "a", AttributeCaseTypes.i).ToString().ShouldBe("[type=\"a\" i]");
        new AttributeSelector("type", AttributeMatchTypes.equals, "A", AttributeCaseTypes.s).ToString().ShouldBe("[type=\"A\" s]");
    }

    [Fact]
    public void Attribute_Selector_With_Quotes_And_Backslashes_Should_Escape_Them()
    {
        new AttributeSelector("title", AttributeMatchTypes.equals, "a\"b\\c").ToString().ShouldBe("[title=\"a\\\"b\\\\c\"]");
    }

    [Fact]
    public void Attribute_Selector_With_Invalid_Name_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new AttributeSelector(""));
        Should.Throw<ArgumentException>(() => new AttributeSelector("a b"));
        Should.Throw<ArgumentException>(() => new AttributeSelector("a]"));
        Should.Throw<ArgumentNullException>(() => new AttributeSelector("a", AttributeMatchTypes.equals, null!));
        Should.Throw<ArgumentOutOfRangeException>(() => new AttributeSelector("a", (AttributeMatchTypes)99, "x"));
    }

    [Fact]
    public void Attribute_Selector_With_Newlines_Should_Escape_Them()
    {
        new AttributeSelector("title", AttributeMatchTypes.equals, "a\nb\rc\fd\r\ne").ToString().ShouldBe("[title=\"a\\a b\\d c\\c d\\d \\a e\"]");
    }

    [Fact]
    public void Attribute_Selector_With_Css_Identifiers_Should_Accept_Them()
    {
        new AttributeSelector("--x").ToString().ShouldBe("[--x]");
        new AttributeSelector("-webkit-x").ToString().ShouldBe("[-webkit-x]");
        new AttributeSelector("data-ü1").ToString().ShouldBe("[data-ü1]");
        Should.Throw<ArgumentException>(() => new AttributeSelector("1a"));
        Should.Throw<ArgumentException>(() => new AttributeSelector("-1"));
        Should.Throw<ArgumentException>(() => new AttributeSelector("-"));
    }

    [Fact]
    public void Attribute_Selector_With_Undefined_Case_Should_Throw()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => new AttributeSelector("a", AttributeMatchTypes.equals, "x", (AttributeCaseTypes)7));
    }

    [Fact]
    public void Null_Arguments_Should_Throw()
    {
        Should.Throw<ArgumentNullException>(() => Selector.Tag("a").AddAttribute(null!));
        Should.Throw<ArgumentNullException>(() => Selector.Attribute(null!));
        Should.Throw<ArgumentNullException>(() => Selector.Tag("a").AddPseudoClass(null!));
        Should.Throw<ArgumentNullException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, Selector.Tag("a"), null!));
        Should.Throw<ArgumentException>(() => new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, null!));
    }

    [Fact]
    public void SetPseudoClass_With_Null_Should_Remove_Pseudo_Classes()
    {
        var selector = Selector.Tag("a").AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover));
        selector.SetPseudoClass(null);

        selector.ToString().ShouldBe("a");
        selector.PseudoClass.ShouldBeNull();
        selector.PseudoClasses.Count.ShouldBe(0);
    }

    [Fact]
    public void Nesting_Selector_Should_Has_Correct_Output()
    {
        Selector.Nesting().ToString().ShouldBe("&");
        Selector.Nesting().AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover)).ToString().ShouldBe("&:hover");
        Selector.Nesting().AddClass("active").ToString().ShouldBe("&.active");
    }

    [Fact]
    public void New_Selector_Signs_Should_Be_Correct()
    {
        SelectorType.Nesting.ToSign().ShouldBe("&");
        SelectorType.Attribute.ToSign().ShouldBe("");
        SelectorCombinatorTypes.column.ToSign().ShouldBe(" || ");
    }

    [Fact]
    public void Column_Combinator_Should_Has_Correct_Output()
    {
        Selector.Class("selected").SetCombinator(SelectorCombinatorTypes.column).ToString().ShouldBe(".selected || ");
    }

    [Fact]
    public void Clone_Should_Copy_Combinator_And_Compound_Parts()
    {
        var selector = Selector.Tag("div")
            .AddClass("card")
            .AddAttribute(new AttributeSelector("open"))
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
            .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.focus))
            .SetCombinator(SelectorCombinatorTypes.child);
        selector.SetPseudoElement(new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, "label"));

        var clone = selector.Clone();

        clone.Combinator.ShouldBe(SelectorCombinatorTypes.child);
        clone.ToString().ShouldBe("div.card[open]:hover:focus::part(label) > ");

        clone.AddClass("other");
        selector.ToString().ShouldBe("div.card[open]:hover:focus::part(label) > ");
    }

    [Fact]
    public void New_Simple_Pseudo_Classes_Should_Has_Correct_Output()
    {
        new SimplePseudoClass(SimplePseudoClassTypes.focus_visible).Pseudo().ShouldBe(":focus-visible");
        new SimplePseudoClass(SimplePseudoClassTypes.focus_within).Pseudo().ShouldBe(":focus-within");
        new SimplePseudoClass(SimplePseudoClassTypes.placeholder_shown).Pseudo().ShouldBe(":placeholder-shown");
        new SimplePseudoClass(SimplePseudoClassTypes.@default).Pseudo().ShouldBe(":default");
        new SimplePseudoClass(SimplePseudoClassTypes.any_link).Pseudo().ShouldBe(":any-link");
        new SimplePseudoClass(SimplePseudoClassTypes.user_valid).Pseudo().ShouldBe(":user-valid");
        new SimplePseudoClass(SimplePseudoClassTypes.user_invalid).Pseudo().ShouldBe(":user-invalid");
        new SimplePseudoClass(SimplePseudoClassTypes.popover_open).Pseudo().ShouldBe(":popover-open");
        new SimplePseudoClass(SimplePseudoClassTypes.host).Pseudo().ShouldBe(":host");
    }

    [Fact]
    public void Lang_And_Dir_Pseudo_Classes_Should_Has_Correct_Output()
    {
        new StringPseudoClass(StringPseudoClassTypes.lang, "fa").Pseudo().ShouldBe(":lang(fa)");
        new StringPseudoClass(StringPseudoClassTypes.dir, "rtl").Pseudo().ShouldBe(":dir(rtl)");
    }

    [Fact]
    public void Selector_List_Pseudo_Classes_Should_Has_Correct_Output()
    {
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, Selector.Tag("h1"), Selector.Tag("h2")).Pseudo().ShouldBe(":is(h1, h2)");
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.where, Selector.Class("a")).Pseudo().ShouldBe(":where(.a)");
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.has, "> img", "+ p").Pseudo().ShouldBe(":has(> img, + p)");
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.not, Selector.Class("a"), Selector.Id("b")).Pseudo().ShouldBe(":not(.a, #b)");
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.host, Selector.Class("dark")).Pseudo().ShouldBe(":host(.dark)");
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.host_context, Selector.Tag("body")).Pseudo().ShouldBe(":host-context(body)");
    }

    [Fact]
    public void Selector_List_Pseudo_Class_With_Invalid_Input_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, new Selector[0]));
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, " "));
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, Selector.Tag("div").SetCombinator(SelectorCombinatorTypes.child)));
    }

    [Fact]
    public void Selector_List_With_Empty_Selectors_Or_Pseudo_Elements_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, new Selector("", SelectorType.Tag), Selector.Tag("h1")));
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, Selector.Tag("a").SetPseudoElement(PseudoElement.Before)));
        Should.Throw<ArgumentException>(() => NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_child).Of(Selector.Tag("p").SetPseudoElement(PseudoElement.After)));
    }

    [Fact]
    public void Host_Pseudo_Classes_With_More_Than_One_Selector_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.host, Selector.Class("a"), Selector.Class("b")));
        Should.Throw<ArgumentException>(() => new SelectorListPseudoClass(SelectorListPseudoClassTypes.host_context, "body", ".x"));
        new SelectorListPseudoClass(SelectorListPseudoClassTypes.host_context, "body.dark").Pseudo().ShouldBe(":host-context(body.dark)");
    }

    [Fact]
    public void Attribute_Type_Through_Public_Constructor_Should_Throw()
    {
        Should.Throw<ArgumentException>(() => new Selector("href", SelectorType.Attribute));
        Selector.Attribute(new AttributeSelector("href")).Clone().ToString().ShouldBe("[href]");
    }

    [Fact]
    public void Nth_Pseudo_Class_Should_Has_Correct_Output()
    {
        new NthPseudoClass(NumeralPseudoClassTypes.nth_child, 2, 1).Pseudo().ShouldBe(":nth-child(2n+1)");
        new NthPseudoClass(NumeralPseudoClassTypes.nth_child, 3, -2).Pseudo().ShouldBe(":nth-child(3n-2)");
        new NthPseudoClass(NumeralPseudoClassTypes.nth_of_type, 1, 0).Pseudo().ShouldBe(":nth-of-type(n)");
        new NthPseudoClass(NumeralPseudoClassTypes.nth_last_child, -1, 3).Pseudo().ShouldBe(":nth-last-child(-n+3)");
        new NthPseudoClass(NumeralPseudoClassTypes.nth_last_of_type, 0, 4).Pseudo().ShouldBe(":nth-last-of-type(4)");
        NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_child).Pseudo().ShouldBe(":nth-child(odd)");
        NthPseudoClass.Even(NumeralPseudoClassTypes.nth_of_type).Pseudo().ShouldBe(":nth-of-type(even)");
    }

    [Fact]
    public void Nth_Pseudo_Class_With_Of_Should_Has_Correct_Output()
    {
        new NthPseudoClass(NumeralPseudoClassTypes.nth_child, 2, 1).Of(Selector.Class("item")).Pseudo().ShouldBe(":nth-child(2n+1 of .item)");
        NthPseudoClass.Even(NumeralPseudoClassTypes.nth_last_child).Of("li.a", "li.b").Pseudo().ShouldBe(":nth-last-child(even of li.a, li.b)");
        Should.Throw<InvalidOperationException>(() => NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_of_type).Of(Selector.Tag("p")));
        Should.Throw<ArgumentException>(() => NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_child).Of(new Selector[0]));
        Should.Throw<ArgumentException>(() => NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_child).Of(" "));
    }

    [Fact]
    public void Nth_Pseudo_Class_Of_Should_Return_New_Instance()
    {
        var odd = NthPseudoClass.Odd(NumeralPseudoClassTypes.nth_child);
        var withOf = odd.Of(Selector.Class("x"));

        odd.Pseudo().ShouldBe(":nth-child(odd)");
        withOf.Pseudo().ShouldBe(":nth-child(odd of .x)");
    }

    [Fact]
    public void Functional_Pseudo_Element_Through_Base_Type_Should_Has_Correct_Output()
    {
        PseudoElement pseudo = new FunctionalPseudoElement(FunctionalPseudoElementTypes.slotted, "span");
        pseudo.Pseudo().ShouldBe("::slotted(span)");
    }

    [Fact]
    public void New_Pseudo_Elements_Should_Has_Correct_Output()
    {
        new PseudoElement(PseudoElementsTypes.placeholder).Pseudo().ShouldBe("::placeholder");
        new PseudoElement(PseudoElementsTypes.backdrop).Pseudo().ShouldBe("::backdrop");
        new PseudoElement(PseudoElementsTypes.file_selector_button).Pseudo().ShouldBe("::file-selector-button");
        new PseudoElement(PseudoElementsTypes.cue).Pseudo().ShouldBe("::cue");
        new PseudoElement(PseudoElementsTypes.view_transition).Pseudo().ShouldBe("::view-transition");
    }

    [Fact]
    public void Functional_Pseudo_Elements_Should_Has_Correct_Output()
    {
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, "label").Pseudo().ShouldBe("::part(label)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.slotted, "span").Pseudo().ShouldBe("::slotted(span)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.highlight, "search").Pseudo().ShouldBe("::highlight(search)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.cue, "b").Pseudo().ShouldBe("::cue(b)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.view_transition_group, "root").Pseudo().ShouldBe("::view-transition-group(root)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.view_transition_image_pair, "*").Pseudo().ShouldBe("::view-transition-image-pair(*)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.view_transition_old, "root").Pseudo().ShouldBe("::view-transition-old(root)");
        new FunctionalPseudoElement(FunctionalPseudoElementTypes.view_transition_new, "root").Pseudo().ShouldBe("::view-transition-new(root)");
        Should.Throw<ArgumentException>(() => new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, " "));
    }

    [Fact]
    public void Selector_With_Functional_Pseudo_Element_Should_Has_Correct_Output()
    {
        Selector.Tag("custom-el").SetPseudoElement(new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, "thumb")).ToString().ShouldBe("custom-el::part(thumb)");
    }
}
