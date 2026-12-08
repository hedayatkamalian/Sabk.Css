# function-values Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: Function names render with dashes
`FunctionValue<T>` SHALL render the function name with every `_` replaced by `-`. Names without `_` (including mixed-case names such as `translateX`) SHALL render unchanged.

#### Scenario: Gradient
- **WHEN** `new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.linear_gradient, "red", "blue").Value()` is called
- **THEN** it returns `linear-gradient(red, blue)`

#### Scenario: Filter
- **WHEN** `new FunctionValue<FilterFunctions>(FilterFunctions.drop_shadow, "2px 2px 4px black").Value()` is called
- **THEN** it returns `drop-shadow(2px 2px 4px black)`

#### Scenario: Mixed-case name
- **WHEN** `new FunctionValue<TransformFunctions>(TransformFunctions.translateX, NumeralLengthValue.Pixel(5)).Value()` is called
- **THEN** it returns `translateX(5px)`

