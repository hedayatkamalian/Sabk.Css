# box-alignment-properties Specification

## Purpose
Flex item sizing (`flex-grow`, `flex-shrink`, `flex-basis`), `order`, box alignment (`align-content`, `align-self`, `justify-self`) and gaps (`row-gap`, `column-gap`).
## Requirements
### Requirement: Flex item sizing and order
`FlexGrow` and `FlexShrink` SHALL accept a `NumeralValue` or a `MathValue`. A negative, NaN or infinite number SHALL throw `ArgumentOutOfRangeException`, and a null value SHALL throw `ArgumentNullException`. `FlexBasis` SHALL accept everything `NumeralDeclaration` accepts, plus `FlexBasisValues` (`auto`, `content`, `max-content`, `min-content`, `fit-content`). `Order` SHALL accept an `int` or a `MathValue`.

#### Scenario: flex-grow
- **WHEN** `new FlexGrow().SetValue(NumeralValue.Make(1.5)).ToString()` is called
- **THEN** it returns `flex-grow : 1.5;`

#### Scenario: Negative flex-shrink
- **WHEN** `new FlexShrink().SetValue(NumeralValue.Make(-1))` is called
- **THEN** it throws `ArgumentOutOfRangeException`

#### Scenario: Negative order
- **WHEN** `new Order().SetValue(-2).ToString()` is called
- **THEN** it returns `order : -2;`

### Requirement: Box alignment
`AlignContent`, `AlignSelf` and `JustifySelf` SHALL accept their keyword enum. `__` SHALL render as a space and `_` as `-`, so `safe__flex_end` renders as `safe flex-end`. Each of them SHALL provide `SetNormal()`. The enums SHALL NOT contain `normal` or CSS-wide keywords.

#### Scenario: Overflow alignment
- **WHEN** `new AlignContent().SetValue(AlignContentValues.safe__flex_end).ToString()` is called
- **THEN** it returns `align-content : safe flex-end;`

### Requirement: Row and column gaps
`RowGap` and `ColumnGap` SHALL accept everything `NumeralDeclaration` accepts and SHALL provide `SetNormal()`.

#### Scenario: row-gap
- **WHEN** `new RowGap().SetValue(NumeralLengthValue.Pixel(10)).ToString()` is called
- **THEN** it returns `row-gap : 10px;`

