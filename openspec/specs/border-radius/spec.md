# border-radius Specification

## Purpose
TBD - created by archiving change fix-known-issues. Update Purpose after archive.
## Requirements
### Requirement: Two-value border-radius keeps its argument order
`BorderRadius.Set(topLeft, topRight)` SHALL render `topLeft` then `topRight`, for both the `NumeralLengthValue` and the `PercentValue` overloads.

#### Scenario: Two percent values
- **WHEN** `AllDeclarations.BorderRadius.Set(PercentValue.Make(10), PercentValue.Make(20))` is rendered
- **THEN** the output is `border-radius : 10% 20%;`

#### Scenario: Two length values
- **WHEN** `AllDeclarations.BorderRadius.Set(NumeralLengthValue.Pixel(4), NumeralLengthValue.Pixel(8))` is rendered
- **THEN** the output is `border-radius : 4px 8px;`

