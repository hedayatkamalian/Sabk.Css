# global-keywords Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: CSS-wide keywords on every declaration
`Declaration` SHALL provide `SetUnset()`, `SetRevert()` and `SetRevertLayer()`, which set the value to `unset`, `revert` and `revert-layer` and return the declaration. `SetInitial()`, `SetInherit()` and the `AcceptInitials` interface SHALL stay, without `SetNormal()`.

#### Scenario: unset
- **WHEN** `AllDeclarations.Color.SetUnset().ToString()` is called
- **THEN** it returns `color : unset;`

#### Scenario: revert-layer with important
- **WHEN** `AllDeclarations.Width.SetRevertLayer().SetImportant().ToString()` is called
- **THEN** it returns `width : revert-layer !important;`

### Requirement: Keywords and var() on shorthands
Every shorthand (`margin`, `padding`, `border`, `border-top/right/bottom/left`, `border-radius`, `background`, `font`) SHALL render a value set through `SetInitial()`, `SetInherit()`, `SetUnset()`, `SetRevert()`, `SetRevertLayer()` or `SetVar(...)` instead of rebuilding its value from its parts. A later call to the shorthand's own `SetValue`/`Set` SHALL replace that keyword. For `background` and `font`, whose parts are set through their part properties, the keyword wins while it is set. No shorthand provides `SetNormal()`.

#### Scenario: margin with var()
- **WHEN** `AllDeclarations.Margin.SetVar("gap").ToString()` is called
- **THEN** it returns `margin : var(--gap);`

#### Scenario: border with unset
- **WHEN** `AllDeclarations.Border.SetUnset().ToString()` is called
- **THEN** it returns `border : unset;`

#### Scenario: SetValue after a keyword
- **WHEN** `SetVar("gap")` and then `SetValue(NumeralLengthValue.Pixel(10))` are called on the same `Margin` and `ToString()` is called
- **THEN** it returns `margin : 10px;`

### Requirement: var() on every declaration
`Declaration` SHALL provide `SetVar(VarValue value)` and `SetVar(string name)`, which set the value to the given `var()` reference and return the declaration. A null `VarValue` SHALL throw `ArgumentNullException`.

#### Scenario: Variable by name
- **WHEN** `AllDeclarations.Display.SetVar("display-mode").ToString()` is called
- **THEN** it returns `display : var(--display-mode);`

#### Scenario: Variable with fallback
- **WHEN** `AllDeclarations.Color.SetVar(new VarValue("brand", new RgbColorValue("ff0000"))).ToString()` is called
- **THEN** it returns `color : var(--brand, #ff0000);`

### Requirement: normal only where it is valid
`Declaration` and `AcceptInitials` SHALL NOT expose `SetNormal()`. The `AcceptNormal` interface SHALL provide `SetNormal()`, which sets the value to `normal` and returns the declaration, on `FontStyle`, `FontVariant`, `FontWeight`, `LetterSpacing`, `LineHeight`, `WhiteSpace`, `Content`, `MixBlendMode`, `BackgroundBlendMode`, `AlignItems`, `JustifyItems`, `JustifyContent` and `Gap`. A later `SetValue` replaces it.

#### Scenario: line-height normal
- **WHEN** `AllDeclarations.LineHeight.SetNormal().SetImportant().ToString()` is called
- **THEN** it returns `line-height : normal !important;`

#### Scenario: margin has no normal
- **WHEN** the public methods of `Margin` are inspected
- **THEN** there is no `SetNormal`

### Requirement: Value enums contain no CSS-wide keywords
Keyword enums SHALL NOT contain `initial`, `inherit`, `unset`, `revert` or `revert-layer`; these are set only through `Declaration` (`SetInitial()`, `SetInherit()`, `SetUnset()`, `SetRevert()`, `SetRevertLayer()`).

#### Scenario: TextAlignValues
- **WHEN** the names of `TextAlignValues` are listed
- **THEN** they do not contain `initial` or `inherit`

