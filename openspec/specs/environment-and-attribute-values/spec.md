# environment-and-attribute-values Specification

## Purpose
TBD - created by archiving change add-remaining-values. Update Purpose after archive.
## Requirements
### Requirement: env() values
`EnvValue` SHALL render `env(<name>)`, or `env(<name>, <fallback>)` when a non-null fallback is given. It SHALL be created from an `EnvironmentVariables` member (`_` rendered as `-`) or from a string name, trimmed. A name that is not a CSS identifier (empty, starting with a digit, or containing a space, `)`, `;` or `,`) SHALL throw `ArgumentException`; an undefined `EnvironmentVariables` member SHALL throw `ArgumentOutOfRangeException`.

#### Scenario: Safe area with fallback
- **WHEN** `new EnvValue(EnvironmentVariables.safe_area_inset_bottom, NumeralLengthValue.Pixel(20)).Value()` is called
- **THEN** it returns `env(safe-area-inset-bottom, 20px)`

#### Scenario: Invalid name
- **WHEN** `new EnvValue("a b")` is called
- **THEN** it throws `ArgumentException`

### Requirement: attr() values
`AttrValue` SHALL render `attr(<name>[ <type>][, <fallback>])`. `new AttrValue(name, fallback?)` has no type; `AttrValue.RawString(...)` uses `raw-string`; `AttrValue.Type(name, AttrSyntaxTypes, ...)` uses `type(<syntax>)` with `_` rendered as `-` (`AttrSyntaxTypes` has no `url`, because `attr()` may not produce a `<url>`); `AttrValue.Unit(name, LengthUnits, ...)` uses the unit. Names are validated like `EnvValue` names; an undefined syntax or unit SHALL throw `ArgumentOutOfRangeException`.

#### Scenario: Plain attribute
- **WHEN** `new AttrValue("data-label").Value()` is called
- **THEN** it returns `attr(data-label)`

#### Scenario: Typed attribute with fallback
- **WHEN** `AttrValue.Type("data-size", AttrSyntaxTypes.length, NumeralLengthValue.Pixel(0)).Value()` is called
- **THEN** it returns `attr(data-size type(<length>), 0px)`

#### Scenario: Unit attribute
- **WHEN** `AttrValue.Unit("data-width", LengthUnits.px).Value()` is called
- **THEN** it returns `attr(data-width px)`

### Requirement: Declarations accept env() and attr()
`NumeralDeclaration` (and every declaration derived from it) and `Content` SHALL accept `EnvValue` and `AttrValue` through `SetValue`.

#### Scenario: padding-top with env()
- **WHEN** `AllDeclarations.PaddingTop.SetValue(new EnvValue(EnvironmentVariables.safe_area_inset_top, NumeralLengthValue.Pixel(0))).ToString()` is called
- **THEN** it returns `padding-top : env(safe-area-inset-top, 0px);`

#### Scenario: content with attr()
- **WHEN** `AllDeclarations.Content.SetValue(new AttrValue("data-label")).ToString()` is called
- **THEN** it returns `content : attr(data-label);`

