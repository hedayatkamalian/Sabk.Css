# font-values Specification

## Purpose
TBD - created by archiving change complete-value-enums. Update Purpose after archive.
## Requirements
### Requirement: Numeric font-weight
`FontWeight.SetValue(NumeralValue)` SHALL accept a number from 1 to 1000 inclusive and render it unitless. Any other number, or NaN, SHALL throw `ArgumentOutOfRangeException`; `null` SHALL throw `ArgumentNullException`.

#### Scenario: In range
- **WHEN** `AllDeclarations.FontWeight.SetValue(NumeralValue.Make(450))` is rendered
- **THEN** the output is `font-weight : 450;`

#### Scenario: Out of range
- **WHEN** `AllDeclarations.FontWeight.SetValue(NumeralValue.Make(0))` is called
- **THEN** an `ArgumentOutOfRangeException` is thrown

### Requirement: Oblique with angle
`FontStyle.SetOblique(AngleValue angle)` SHALL render `oblique` followed by the angle as given. The angle, converted to degrees, SHALL be between -90 and 90 inclusive, otherwise `ArgumentOutOfRangeException` is thrown; `null` SHALL throw `ArgumentNullException`.

#### Scenario: Degrees
- **WHEN** `AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(14))` is rendered
- **THEN** the output is `font-style : oblique 14deg;`

#### Scenario: Other unit in range
- **WHEN** `AllDeclarations.FontStyle.SetOblique(AngleValue.Turn(0.25))` is rendered
- **THEN** the output is `font-style : oblique 0.25turn;`

#### Scenario: Out of range
- **WHEN** `AllDeclarations.FontStyle.SetOblique(AngleValue.Deg(91))` is called
- **THEN** an `ArgumentOutOfRangeException` is thrown

### Requirement: Generic font families
`GenericFontValues` SHALL include `system_ui`, `ui_serif`, `ui_sans_serif`, `ui_monospace`, `ui_rounded`, `math`, `emoji` and `fangsong`, appended after the existing members.

#### Scenario: system-ui
- **WHEN** `AllDeclarations.FontFamily.SetValue(new FontFamilyValue("Vazirmatn", GenericFontValues.system_ui))` is rendered
- **THEN** the output is `font-family : Vazirmatn, system-ui;`

