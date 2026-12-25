# Sabk.Css

[![CI](https://github.com/hedayatkamalian/Sabk.Css/actions/workflows/ci.yml/badge.svg)](https://github.com/hedayatkamalian/Sabk.Css/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Sabk.Css.svg)](https://www.nuget.org/packages/Sabk.Css)

A small, dependency-free .NET library for building CSS in memory through a strongly-typed, fluent object model and rendering it to text or to a `.css` file.

- Strongly typed: every CSS property is a class, and every keyword is an enum member, so invalid property/value pairs do not compile.
- Fluent: setters return the object, so declarations and rules chain.
- Culture-independent: numbers are always written with `.` as the decimal separator, whatever the current culture is.
- No runtime dependencies. Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package Sabk.Css
```

## Quick start

```csharp
using Sabk.Css.Base;
using Sabk.Css.Declarations;
using Sabk.Css.Values.Constants.Displays;
using Sabk.Css.Values.Constants.General;
using Sabk.Css.Values.Types;

var card = new Rule(Selector.Class("card"))
    .AddDeclaration(AllDeclarations.Display.SetValue(DisplayValues.flex))
    .AddDeclaration(AllDeclarations.Color.SetValue(CssColorValues.white).SetImportant())
    .AddDeclaration(AllDeclarations.Width.SetValue(PercentValue.Make(50)))
    .AddDeclaration(AllDeclarations.Margin.SetValue(NumeralLengthValue.Pixel(8), NumeralLengthValue.Pixel(16)))
    .AddDeclaration(AllDeclarations.Opacity.SetValue(NumeralValue.Make(0.75)));

var file = new CssFile("site.css").AddRule(card);

string css = file.ToString();
file.Save("wwwroot/css");
```

Output:

```css
.card
{
display : flex;
color : white !important;
width : 50%;
margin : 8px 16px;
opacity : 0.75;
}
```

## Concepts

| Type | Role |
|---|---|
| `CssFile` | A file name and an ordered list of rules. `ToString()` renders it; `Save(path)` writes it to `path/FileName`. |
| `Rule` | One or more selectors plus a list of declarations. `AddGroup(...)` adds a comma-separated selector (`h1, h2`); `AddNestedRule(...)` nests a rule inside the block (CSS nesting). |
| `Selector` | `Selector.Id`, `Selector.Class`, `Selector.Tag`, `Selector.Attribute`, `Selector.Nesting()` (`&`), or `new Selector(name, SelectorType.All)`. Add compound parts with `AddClass`, `AddId`, `AddAttribute`, any number of pseudo-classes with `AddPseudoClass`, an optional pseudo-element and a combinator (including the column combinator `||`). |
| `Declaration` | One CSS property and its value. Get a fresh instance from `AllDeclarations` (for example `AllDeclarations.FontSize`) and call `SetValue(...)`. Every declaration also supports `SetInitial()`, `SetInherit()`, `SetUnset()`, `SetRevert()`, `SetRevertLayer()`, `SetVar(...)` and `SetImportant()`; properties that accept `normal` (for example `line-height`, `font-weight`, `gap`) also have `SetNormal()`. |
| Values | `NumeralLengthValue` (`12px`, `1.5rem`, `2in`, every CSS length unit), `PercentValue` (`50%`), `NumeralValue` (`0.75`), `AngleValue` (`45deg`), `TimeValue` (`200ms`), `ResolutionValue` (`2dppx`), `FlexValue` (`1fr`), `RgbColorValue` (`#ff000a`, `#fff`, `#ff000080`; any other string throws `ArgumentException`), `FontFamilyValue`, `FunctionValue<TEnum>` (`rotate(45deg)`, `oklch(...)`), `MathValue` (`calc(100% - 2rem)`, `clamp(...)`, `round(up, 17px, 5px)`, `mod(...)`, `abs(...)`), `VarValue` (`var(--gap, 8px)`), `EnvValue` (`env(safe-area-inset-top, 0px)`), `AttrValue` (`attr(data-size type(<length>), 0px)`), `ValueList` (comma- or space-separated), `SimpleValue` (raw text). |

### Variables and math

```csharp
var root = new Rule(Selector.Tag(":root"))
    .AddDeclaration(AllDeclarations.CustomProperty("gap").SetValue(NumeralLengthValue.Rem(1)));

var card = new Rule(Selector.Class("card"))
    .AddDeclaration(AllDeclarations.Width.SetValue(MathValue.Calc(PercentValue.Make(100), MathOperators.subtract, NumeralLengthValue.Rem(2))))
    .AddDeclaration(AllDeclarations.Gap.SetVar(new VarValue("gap", NumeralLengthValue.Pixel(8))))
    .AddDeclaration(AllDeclarations.PaddingTop.SetValue(new EnvValue(EnvironmentVariables.safe_area_inset_top, NumeralLengthValue.Pixel(0))))
    .AddDeclaration(AllDeclarations.Height.SetValue(MathValue.Round(RoundingStrategies.up, PercentValue.Make(33), NumeralLengthValue.Pixel(10))));
```

Output:

```css
:root
{
--gap : 1rem;
}
.card
{
width : calc(100% - 2rem);
gap : var(--gap, 8px);
padding-top : env(safe-area-inset-top, 0px);
height : round(up, 33%, 10px);
}
```

### Selectors and pseudo-classes

```csharp
using Sabk.Css.Base.Enums;
using Sabk.Css.Base.Pseudo.Classes;
using Sabk.Css.Base.Pseudo.Elements;
using Sabk.Css.Base.Pseudo.Enums.Classes;
using Sabk.Css.Base.Pseudo.Enums.Elements;

var parent = Selector.Class("menu")
    .SetPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
    .SetCombinator(SelectorCombinatorTypes.child);

var child = Selector.Tag("li")
    .SetPseudoElement(new PseudoElement(PseudoElementsTypes.before));

var rule = new Rule().AddSelector(parent).AddSelector(child);
// .menu:hover > li::before
```

Compound, attribute and functional selectors, selector groups and nesting:

```csharp
using Sabk.Css.Base.Attributes;

var link = Selector.Tag("a")
    .AddClass("external")
    .AddAttribute(new AttributeSelector("href", AttributeMatchTypes.prefix, "https"))
    .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover))
    .AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.focus_visible));
// a.external[href^="https"]:hover:focus-visible

var item = Selector.Tag("li")
    .AddPseudoClass(new NthPseudoClass(NumeralPseudoClassTypes.nth_child, 2, 1).Of(Selector.Class("item")))
    .AddPseudoClass(new SelectorListPseudoClass(SelectorListPseudoClassTypes.not, Selector.Class("hidden"), Selector.Id("x")));
// li:nth-child(2n+1 of .item):not(.hidden, #x)

var button = new Rule(Selector.Class("button"), AllDeclarations.Color.SetValue(CssColorValues.red))
    .AddGroup(Selector.Tag("button"))
    .AddNestedRule(new Rule(Selector.Nesting().AddPseudoClass(new SimplePseudoClass(SimplePseudoClassTypes.hover)),
        AllDeclarations.Color.SetValue(CssColorValues.blue)));
```

Output of `button`:

```css
.button, button
{
color : red;
&:hover
{
color : blue;
}
}
```

Other pseudo-classes and pseudo-elements: `StringPseudoClass` (`:lang(fa)`, `:dir(rtl)`), `SelectorListPseudoClass` (`:is()`, `:where()`, `:has()`, `:not()`, `:host()`, `:host-context()`), `NthPseudoClass` (`an+b`, `odd`, `even`, `of S`), and `FunctionalPseudoElement` (`::part()`, `::slotted()`, `::highlight()`, `::cue()`, `::view-transition-*()`).

### Layout, animation and interaction

```csharp
var card = new Rule(Selector.Class("card"))
    .AddDeclaration(AllDeclarations.FlexGrow.SetValue(NumeralValue.Make(1)))
    .AddDeclaration(AllDeclarations.AlignSelf.SetValue(AlignSelfValues.safe__center))
    .AddDeclaration(AllDeclarations.GridColumnEnd.SetSpan(2))
    .AddDeclaration(AllDeclarations.AspectRatio.SetValue(NumeralValue.Make(16), NumeralValue.Make(9)))
    .AddDeclaration(AllDeclarations.TransitionProperty.SetValue(CssProperties.opacity, CssProperties.transform))
    .AddDeclaration(AllDeclarations.TransitionDuration.SetValue(TimeValue.Milliseconds(200), TimeValue.Seconds(1)))
    .AddDeclaration(AllDeclarations.AnimationName.SetValue("fade-in"))
    .AddDeclaration(AllDeclarations.Cursor.SetValue(CursorValues.pointer));
```

```css
.card
{
flex-grow : 1;
align-self : safe center;
grid-column-end : span 2;
aspect-ratio : 16 / 9;
transition-property : opacity, transform;
transition-duration : 200ms, 1s;
animation-name : fade-in;
cursor : pointer;
}
```

Other longhands in this group: `flex-shrink`, `flex-basis`, `order`, `align-content`, `justify-self`, `row-gap`, `column-gap`, `grid-auto-flow`, `grid-row-start`/`-end`, `grid-column-start`, `transition-delay`, `transition-timing-function`, `transition-behavior`, `animation-duration`, `animation-delay`, `animation-timing-function`, `animation-iteration-count`, `animation-direction`, `animation-fill-mode`, `animation-play-state`, `animation-composition`, `animation-timeline`, `outline-color`, `outline-style`, `outline-width`, `outline-offset` and `visibility`. Transition and animation longhands accept a comma-separated list through their `params` overloads. Easing functions (`cubic-bezier()`, `steps()`, `linear()`) are not supported yet; only the easing keywords are.

Multi-value forms:

```csharp
AllDeclarations.Display.SetValue(DisplayOutsideValues.block, DisplayInsideValues.flex);    // display : block flex;
AllDeclarations.Display.SetListItem(DisplayOutsideValues.inline);                          // display : inline list-item;
AllDeclarations.Overflow.SetValue(OverflowValues.hidden, OverflowValues.auto);             // overflow : hidden auto;
AllDeclarations.Gap.SetValue(NumeralLengthValue.Pixel(8), PercentValue.Make(5));           // gap : 8px 5%;
AllDeclarations.FontWeight.SetValue(NumeralValue.Make(450));                               // font-weight : 450;  (1–1000)
AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(14));                                  // font-style : oblique 14deg;  (-90deg–90deg)
AllDeclarations.Filter.SetNone();                                                          // filter : none;
```

`overflow-x` and `overflow-y` take a single value and have no two-value `SetValue`; they derive from `OverflowDeclaration`, not from `Overflow`. `FilterFunctions.none` is obsolete; use `Filter.SetNone()`.

### Keyword naming

Enum members map to CSS keywords mechanically:

| Enum member | CSS |
|---|---|
| `fit_content` | `fit-content` |
| `_webkit_transform` | `-webkit-transform` |
| `first__baseline` | `first baseline` |
| `@float` | `float` |

## Output format

The emitted text is part of the public contract:

- Declaration: `property : value;` (with ` !important` before `;` when set).
- Rule: selectors (selector groups joined with `, `), a new line, `{`, one declaration per line, then each nested rule followed by a new line, `}`. A rule without selectors renders as an empty string.
- File: each rule followed by a new line. New lines are `Environment.NewLine`.
- Lengths are rounded to two decimal places, and every number is formatted with the invariant culture.

## Building from source

```text
Sabk.Css.sln
├── src/Sabk.Css/              the library (NuGet package Sabk.Css)
└── test/Sabk.Css.Tests/       xUnit + Shouldly tests
```

```shell
dotnet build Sabk.Css.sln
dotnet test Sabk.Css.sln
dotnet pack src/Sabk.Css/Sabk.Css.csproj -c Release -o artifacts
```

The test project targets `net10.0`, so the .NET 10 SDK is required. Tests run on Windows, Linux and macOS.

## Contributing

Architecture, conventions, the recipe for adding a CSS property and the development workflow are described in [`openspec/rules.md`](https://github.com/hedayatkamalian/Sabk.Css/blob/main/openspec/rules.md).

## License

[MIT](https://github.com/hedayatkamalian/Sabk.Css/blob/main/LICENSE)
