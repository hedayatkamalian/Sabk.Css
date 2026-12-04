# pseudo-classes Specification

## Purpose
How pseudo-classes render their CSS text, including when used through the `PseudoClass` base type.
## Requirements
### Requirement: PseudoClass renders through its base type
`PseudoClass.Pseudo()` SHALL be abstract, and every concrete pseudo-class SHALL override it, so that calling `Pseudo()` on a `PseudoClass` reference returns the same text as calling it on the concrete type.

#### Scenario: Simple pseudo-class through the base type
- **WHEN** `PseudoClass p = new SimplePseudoClass(SimplePseudoClassTypes.hover)` and `p.Pseudo()` is called
- **THEN** it returns `:hover`

#### Scenario: Numeral pseudo-class through the base type
- **WHEN** `PseudoClass p = new NumeralPseudoClass(NumeralPseudoClassTypes.nth_child, 2)` and `p.Pseudo()` is called
- **THEN** it returns `:nth-child(2)`

#### Scenario: String pseudo-class through the base type
- **WHEN** `PseudoClass p` is a `StringPseudoClass` with a string argument `x` and `p.Pseudo()` is called
- **THEN** it returns `:<pseudo-name>(x)`, identical to the concrete type's output

### Requirement: New simple and string pseudo-classes
`SimplePseudoClassTypes` SHALL contain, appended after the existing members, `focus_visible, focus_within, placeholder_shown, default, indeterminate, any_link, user_valid, user_invalid, autofill, defined, scope, popover_open, modal, fullscreen, host`. `StringPseudoClassTypes` SHALL contain, appended, `lang` and `dir`.

#### Scenario: focus-visible
- **WHEN** `new SimplePseudoClass(SimplePseudoClassTypes.focus_visible).Pseudo()` is called
- **THEN** it returns `:focus-visible`

#### Scenario: dir
- **WHEN** `new StringPseudoClass(StringPseudoClassTypes.dir, "rtl").Pseudo()` is called
- **THEN** it returns `:dir(rtl)`

### Requirement: Selector-list pseudo-classes
`SelectorListPseudoClass(type, params Selector[])` and `(type, params string[])` SHALL render `:<name>(<items joined with ", ">)` for `is`, `where`, `has`, `not`, `host`, `host_context`. `host` and `host_context` SHALL accept exactly one item. An empty list, a null or whitespace item, a `Selector` that renders empty, a `Selector` with a combinator or a pseudo-element, or more than one item for `host`/`host_context` SHALL throw (`ArgumentException`, or `ArgumentNullException` for a null `Selector`).

#### Scenario: is
- **WHEN** `new SelectorListPseudoClass(SelectorListPseudoClassTypes.@is, Selector.Tag("h1"), Selector.Tag("h2")).Pseudo()` is called
- **THEN** it returns `:is(h1, h2)`

#### Scenario: Relative selectors as text
- **WHEN** `new SelectorListPseudoClass(SelectorListPseudoClassTypes.has, "> img").Pseudo()` is called
- **THEN** it returns `:has(> img)`

### Requirement: Nth pseudo-classes
`NthPseudoClass(type, a, b)` SHALL render the `an+b` formula: `b` when `a` is 0; otherwise `n`, `-n` or `<a>n` followed by `+<b>` when `b > 0` or `<b>` when `b < 0`. `NthPseudoClass.Odd/Even(type)` SHALL render `odd`/`even`. `Of(...)` SHALL return a new instance (the receiver is unchanged) that appends ` of <selectors joined with ", ">` and SHALL throw `InvalidOperationException` unless the type is `nth_child` or `nth_last_child`. Numbers use the invariant culture.

#### Scenario: Formula with of
- **WHEN** `new NthPseudoClass(NumeralPseudoClassTypes.nth_child, 2, 1).Of(Selector.Class("item")).Pseudo()` is called
- **THEN** it returns `:nth-child(2n+1 of .item)`

#### Scenario: Negative step
- **WHEN** `new NthPseudoClass(NumeralPseudoClassTypes.nth_last_child, -1, 3).Pseudo()` is called
- **THEN** it returns `:nth-last-child(-n+3)`

