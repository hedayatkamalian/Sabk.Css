## ADDED Requirements

### Requirement: round(), mod(), abs()
`MathValue.Round(value, interval?)` SHALL render `round(<value>[, <interval>])`. `MathValue.Round(RoundingStrategies strategy, value, interval?)` SHALL render `round(<strategy>, <value>[, <interval>])`, where `nearest`, `up`, `down`, `to_zero` render as `nearest`, `up`, `down`, `to-zero`; an undefined strategy SHALL throw `ArgumentOutOfRangeException`. `MathValue.Mod(dividend, divisor)` SHALL render `mod(<dividend>, <divisor>)` and `MathValue.Abs(value)` SHALL render `abs(<value>)`. A null value, dividend or divisor SHALL throw `ArgumentNullException`. `NumeralDeclaration` accepts these through its existing `SetValue(MathValue)`.

#### Scenario: round with interval
- **WHEN** `MathValue.Round(NumeralLengthValue.Pixel(17), NumeralLengthValue.Pixel(5)).Value()` is called
- **THEN** it returns `round(17px, 5px)`

#### Scenario: round with strategy
- **WHEN** `MathValue.Round(RoundingStrategies.to_zero, NumeralLengthValue.Pixel(17), NumeralLengthValue.Pixel(5)).Value()` is called
- **THEN** it returns `round(to-zero, 17px, 5px)`

#### Scenario: mod
- **WHEN** `MathValue.Mod(NumeralLengthValue.Pixel(18), NumeralLengthValue.Pixel(5)).Value()` is called
- **THEN** it returns `mod(18px, 5px)`

#### Scenario: abs of calc
- **WHEN** `MathValue.Abs(MathValue.Calc(NumeralLengthValue.Pixel(10), MathOperators.subtract, PercentValue.Make(50))).Value()` is called
- **THEN** it returns `abs(calc(10px - 50%))`

#### Scenario: Null argument
- **WHEN** `MathValue.Mod(null, NumeralLengthValue.Pixel(1))` is called
- **THEN** it throws `ArgumentNullException`
