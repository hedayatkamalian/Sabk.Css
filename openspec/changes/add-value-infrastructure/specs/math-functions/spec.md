## ADDED Requirements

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
