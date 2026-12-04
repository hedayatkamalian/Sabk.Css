# compound-selectors Specification

## Purpose
How a selector is built from compound parts (classes, ids, attributes), several pseudo-classes, the nesting selector and the column combinator, and how it is cloned.
## Requirements
### Requirement: Compound selector parts
`Selector.AddClass(name)`, `AddId(name)` and `AddAttribute(AttributeSelector)` SHALL append a part that renders after the type sign and name, in insertion order, before the pseudo-classes, the pseudo-element and the combinator. A null, empty or whitespace-containing class or id name SHALL throw `ArgumentException`; a null attribute SHALL throw `ArgumentNullException`.

#### Scenario: Tag, class and id
- **WHEN** `Selector.Tag("div").AddClass("card").AddId("main").ToString()` is called
- **THEN** it returns `div.card#main`

### Requirement: Multiple pseudo-classes
`Selector.AddPseudoClass(...)` SHALL append a pseudo-class; all pseudo-classes render in insertion order. `SetPseudoClass(...)` SHALL replace every pseudo-class with the given one; `SetPseudoClass(null)` SHALL remove every pseudo-class. A null `AddPseudoClass` argument SHALL throw `ArgumentNullException`. `PseudoClass` SHALL return the first pseudo-class or null.

#### Scenario: hover and focus
- **WHEN** `Selector.Tag("a")` gets `AddPseudoClass(:hover)` and `AddPseudoClass(:focus)`
- **THEN** it renders `a:hover:focus`

### Requirement: Attribute selectors
`AttributeSelector(name)` SHALL render `[name]`. `AttributeSelector(name, match, value, caseType?)` SHALL render `[name<sign>"value"]`, where sign is `=`, `~=`, `|=`, `^=`, `$=` or `*=` for `equals`, `includes`, `dash`, `prefix`, `suffix`, `substring`, and append ` i` or ` s` before `]` when a case type is given. `\` and `"` in the value SHALL be escaped with `\`; line feed, carriage return and form feed SHALL be written as the CSS escapes `\a `, `\d ` and `\c `. A name that is not a CSS identifier (`--` followed by name characters, or an optional `-` followed by a letter, `_` or non-ASCII character and then name characters) SHALL throw `ArgumentException`; an undefined case type SHALL throw `ArgumentOutOfRangeException`; a null value SHALL throw `ArgumentNullException`; an undefined match type SHALL throw `ArgumentOutOfRangeException`. `Selector.Attribute(attribute)` SHALL create a selector that renders only the attribute; `new Selector(name, SelectorType.Attribute)` SHALL throw `ArgumentException`.

#### Scenario: Prefix match with case flag
- **WHEN** `new AttributeSelector("href", AttributeMatchTypes.prefix, "https", AttributeCaseTypes.i).ToString()` is called
- **THEN** it returns `[href^="https" i]`

### Requirement: Nesting selector
`Selector.Nesting()` SHALL render `&`, followed by its compound parts and pseudo-classes.

#### Scenario: Nested hover
- **WHEN** `Selector.Nesting().AddPseudoClass(:hover).ToString()` is called
- **THEN** it returns `&:hover`

### Requirement: Clone copies every part
`Selector.Clone()` SHALL return a selector with the same type, name, compound parts, pseudo-classes, pseudo-element and combinator; changing the clone SHALL NOT change the original.

#### Scenario: Combinator is copied
- **WHEN** a selector with `SetCombinator(child)` is cloned
- **THEN** the clone's `Combinator` is `child` and it renders the same text

