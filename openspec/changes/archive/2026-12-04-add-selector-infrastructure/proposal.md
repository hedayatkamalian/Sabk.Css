## Why

Selectors cover only one type, one name, one pseudo-class and one pseudo-element per `Selector`, and a `Rule` concatenates its selectors with no separator. So `h1, h2 { }`, `div.card#main`, `a:hover:focus`, `[href^="https"]`, `:is(...)`, `:nth-child(2n+1 of .x)`, `::part(...)` and CSS nesting cannot be built. This change completes the selector part of the library before at-rules and new properties.

## What Changes

- `Selector` gains compound parts: `AddClass(name)`, `AddId(name)`, `AddAttribute(AttributeSelector)`, rendered in insertion order after the type and name.
- `Selector` gains `AddPseudoClass(...)` and `PseudoClasses`; several pseudo-classes render in order. `SetPseudoClass` replaces all of them with one (null removes them all); `PseudoClass` returns the first (unchanged behavior for existing code).
- New `AttributeSelector` (`Base/Attributes`) with `AttributeMatchTypes` (`=`, `~=`, `|=`, `^=`, `$=`, `*=`) and `AttributeCaseTypes` (`i`, `s`). Values are always quoted with `"`, escaping `\`, `"` and newlines. Invalid names throw `ArgumentException`.
- `SelectorType` gains `Nesting` (`&`) and `Attribute`; factories `Selector.Nesting()` and `Selector.Attribute(AttributeSelector)`.
- `SelectorCombinatorTypes` gains `column` (` || `).
- `Rule` gains `AddGroup(params Selector[])` / read-only `SelectorGroups`: each group is a complex selector joined to the others with `, `. The existing `Selectors` list keeps rendering exactly as before.
- `Rule` gains `AddNestedRule(Rule)` / read-only `NestedRules`: nested rules render inside the block after the declarations, each followed by a newline. Cycles throw `ArgumentException`.
- Pseudo-classes: `SimplePseudoClassTypes` gains `focus_visible, focus_within, placeholder_shown, default, indeterminate, any_link, user_valid, user_invalid, autofill, defined, scope, popover_open, modal, fullscreen, host`; `StringPseudoClassTypes` gains `lang, dir`; new `SelectorListPseudoClass` (`:is`, `:where`, `:has`, `:not`, `:host()`, `:host-context()`) and `NthPseudoClass` (`an+b`, `odd`, `even`, `of S`).
- Pseudo-elements: `PseudoElementsTypes` gains `placeholder, backdrop, file_selector_button, cue, view_transition`; new `FunctionalPseudoElement` (`::part()`, `::slotted()`, `::highlight()`, `::cue()`, `::view-transition-group/image-pair/old/new()`), a subclass of `PseudoElement` (whose `Pseudo()` becomes virtual), set through the existing `SetPseudoElement`.
- **Bug fix (§12):** `Selector.Clone()` copies the combinator, every compound part and every pseudo-class.
- Version 1.2.0 → 1.3.0.

## Non-goals

- Namespace selectors (`ns|tag`).
- Validating the text passed to `StringPseudoClass`, the string overloads of `SelectorListPseudoClass`/`NthPseudoClass.Of`, or `FunctionalPseudoElement`.
- Indenting nested rules or changing any existing output.
- At-rules.

## Capabilities

### New Capabilities
- `compound-selectors`: compound parts, multiple pseudo-classes, attribute selectors, nesting selector, column combinator, clone.
- `selector-groups-and-nesting`: comma-separated selector groups and nested rules.
- `pseudo-elements`: new simple and functional pseudo-elements.

### Modified Capabilities
- `pseudo-classes`: new simple and string pseudo-classes, selector-list and nth pseudo-classes.
- `selector-signs`: signs for the new selector type and combinator members.

## Impact

`Base/` (`Selector`, `Rule`, `Extensions`, enums, pseudo types, new `Attributes/AttributeSelector`), tests, README, version. Additive public API only; no existing output changes.
