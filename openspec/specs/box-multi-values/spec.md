# box-multi-values Specification

## Purpose
TBD - created by archiving change complete-value-enums. Update Purpose after archive.
## Requirements
### Requirement: Two-value overflow
`Overflow.SetValue(OverflowValues x, OverflowValues y)` SHALL render `x`, a space, then `y`. `Overflow`, `OverflowX` and `OverflowY` SHALL derive from the abstract `OverflowDeclaration`, which provides only the single-value `SetValue`; `OverflowX` and `OverflowY` SHALL NOT derive from `Overflow` and SHALL NOT have a two-value overload.

#### Scenario: overflow hidden auto
- **WHEN** `AllDeclarations.Overflow.SetValue(OverflowValues.hidden, OverflowValues.auto)` is rendered
- **THEN** the output is `overflow : hidden auto;`

#### Scenario: Axis properties have no two-value overload
- **WHEN** `OverflowX` and `OverflowY` are inspected
- **THEN** neither has `SetValue(OverflowValues, OverflowValues)` and neither is assignable to `Overflow`

### Requirement: Two-value gap
`Gap.SetValue(row, column)` SHALL accept every pair of `NumeralLengthValue` and `PercentValue` and render `row`, a space, then `column`. A `null` argument SHALL throw `ArgumentNullException`.

#### Scenario: Lengths
- **WHEN** `AllDeclarations.Gap.SetValue(NumeralLengthValue.Pixel(8), NumeralLengthValue.Pixel(16))` is rendered
- **THEN** the output is `gap : 8px 16px;`

#### Scenario: Mixed
- **WHEN** `AllDeclarations.Gap.SetValue(PercentValue.Make(2), NumeralLengthValue.Rem(1))` is rendered
- **THEN** the output is `gap : 2% 1rem;`

