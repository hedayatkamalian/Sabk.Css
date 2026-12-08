# z-index-declaration Specification

## Purpose
TBD - created by archiving change fix-known-issues. Update Purpose after archive.
## Requirements
### Requirement: ZIndex is a position declaration
The `ZIndex` declaration SHALL live in namespace `Sabk.Css.Declarations.Definitions.Positions`. No type named `ZIndex` SHALL remain in `Sabk.Css.Values.Constants.Displays`. `AllDeclarations.ZIndex` SHALL return a new `ZIndex` each time.

#### Scenario: Rendering
- **WHEN** `AllDeclarations.ZIndex.SetValue(NumeralValue.Make(10))` is rendered
- **THEN** the output is `z-index : 10;`

#### Scenario: New namespace
- **WHEN** code refers to `Sabk.Css.Declarations.Definitions.Positions.ZIndex`
- **THEN** it compiles and is the type `AllDeclarations.ZIndex` returns

