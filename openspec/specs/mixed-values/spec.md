# mixed-values Specification

## Purpose
How `MixedValue` renders its inner value, including when none was set.
## Requirements
### Requirement: MixedValue without a value renders empty
`MixedValue.Value()` SHALL return an empty string when no inner value was set, instead of throwing. When an inner value is set, it SHALL return that value's text unchanged.

#### Scenario: No inner value
- **WHEN** a `MixedValue` subclass never assigns its inner value and `Value()` is called
- **THEN** it returns an empty string

#### Scenario: Inner value set
- **WHEN** `new WidthMixedValue(NumeralLengthValue.Pixel(10)).Value()` is called
- **THEN** it returns `10px`

