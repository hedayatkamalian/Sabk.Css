# math-functions Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: calc()
`MathValue.Calc(ValueBase left, MathOperators op, ValueBase right)` SHALL render `calc(<left> <op> <right>)` where `add`, `subtract`, `multiply`, `divide` render as `+`, `-`, `*`, `/`. `MathValue.Calc(string expression)` SHALL render `calc(<expression>)` with the trimmed expression, and SHALL throw `ArgumentException` for a null, empty or whitespace expression. A null operand SHALL throw `ArgumentNullException`, here and in `Min`, `Max` and `Clamp`.

#### Scenario: Null operand
- **WHEN** `MathValue.Calc(null, MathOperators.add, NumeralLengthValue.Pixel(1))` is called
- **THEN** it throws `ArgumentNullException`

#### Scenario: Typed operands
- **WHEN** `MathValue.Calc(PercentValue.Make(100), MathOperators.subtract, NumeralLengthValue.Rem(2)).Value()` is called
- **THEN** it returns `calc(100% - 2rem)`

#### Scenario: Raw expression
- **WHEN** `MathValue.Calc("(100% - 10px) / 3").Value()` is called
- **THEN** it returns `calc((100% - 10px) / 3)`

#### Scenario: Nested
- **WHEN** `MathValue.Calc(MathValue.Calc(NumeralLengthValue.Pixel(10), MathOperators.add, NumeralLengthValue.Em(1)), MathOperators.multiply, NumeralValue.Make(2)).Value()` is called
- **THEN** it returns `calc(calc(10px + 1em) * 2)`

### Requirement: min(), max(), clamp()
`MathValue.Min(...)` and `MathValue.Max(...)` SHALL render their arguments separated by `, `, and SHALL throw `ArgumentException` when called with no arguments. `MathValue.Clamp(min, preferred, max)` SHALL render `clamp(<min>, <preferred>, <max>)`.

#### Scenario: min
- **WHEN** `MathValue.Min(NumeralLengthValue.Pixel(600), PercentValue.Make(90)).Value()` is called
- **THEN** it returns `min(600px, 90%)`

#### Scenario: clamp
- **WHEN** `MathValue.Clamp(NumeralLengthValue.Rem(1), NumeralLengthValue.Vw(2.5), NumeralLengthValue.Rem(2)).Value()` is called
- **THEN** it returns `clamp(1rem, 2.5vw, 2rem)`

#### Scenario: Empty max
- **WHEN** `MathValue.Max()` is called
- **THEN** it throws `ArgumentException`

### Requirement: Numeral declarations accept math values
`NumeralDeclaration` and every declaration derived from it SHALL accept a `MathValue` through `SetValue(MathValue)`.

#### Scenario: Width with calc
- **WHEN** `AllDeclarations.Width.SetValue(MathValue.Calc(PercentValue.Make(100), MathOperators.subtract, NumeralLengthValue.Pixel(20))).ToString()` is called
- **THEN** it returns `width : calc(100% - 20px);`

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

