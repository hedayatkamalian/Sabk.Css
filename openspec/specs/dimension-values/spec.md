# dimension-values Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: Dimension values render number and unit
`DimensionValue<TUnit>` SHALL render its number rounded to 2 decimal places and formatted with the invariant culture, immediately followed by the unit enum member name.

#### Scenario: Rounded invariant number
- **WHEN** `new DimensionValue<AngleUnits>(12.346, AngleUnits.deg).Value()` is called under any current culture
- **THEN** it returns `12.35deg`

### Requirement: Angle values
`AngleValue` SHALL support `deg`, `rad`, `grad`, `turn` through `AngleUnits`, with factories `Deg`, `Rad`, `Grad`, `Turn`.

#### Scenario: Degrees
- **WHEN** `AngleValue.Deg(45).Value()` is called
- **THEN** it returns `45deg`

#### Scenario: Turns
- **WHEN** `AngleValue.Turn(0.5).Value()` is called
- **THEN** it returns `0.5turn`

#### Scenario: Used as a function parameter
- **WHEN** `new FunctionValue<TransformFunctions>(TransformFunctions.rotate, AngleValue.Deg(90)).Value()` is called
- **THEN** it returns `rotate(90deg)`

### Requirement: Time values
`TimeValue` SHALL support `s` and `ms` through `TimeUnits`, with factories `Seconds` and `Milliseconds`.

#### Scenario: Seconds
- **WHEN** `TimeValue.Seconds(0.3).Value()` is called
- **THEN** it returns `0.3s`

#### Scenario: Milliseconds
- **WHEN** `TimeValue.Milliseconds(200).Value()` is called
- **THEN** it returns `200ms`

### Requirement: Resolution values
`ResolutionValue` SHALL support `dpi`, `dpcm`, `dppx`, `x` through `ResolutionUnits`, with factories `Dpi`, `Dpcm`, `Dppx`, `X`.

#### Scenario: Dots per pixel
- **WHEN** `ResolutionValue.Dppx(2).Value()` is called
- **THEN** it returns `2dppx`

#### Scenario: x unit
- **WHEN** `ResolutionValue.X(1.5).Value()` is called
- **THEN** it returns `1.5x`

### Requirement: Flex values
`FlexValue` SHALL render a rounded invariant number followed by `fr`, created through `FlexValue.Fr(double)`.

#### Scenario: Fraction
- **WHEN** `FlexValue.Fr(1).Value()` is called
- **THEN** it returns `1fr`

