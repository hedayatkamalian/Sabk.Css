# selector-signs Specification

## Purpose
How selector types and combinators map to their CSS sign, and how undefined enum values are rejected.
## Requirements
### Requirement: Undefined selector type is rejected
`Extensions.ToSign(SelectorType)` SHALL throw `ArgumentOutOfRangeException` when the value is not a defined `SelectorType` member. Defined members keep their existing signs.

#### Scenario: Undefined selector type
- **WHEN** `((SelectorType)99).ToSign()` is called
- **THEN** an `ArgumentOutOfRangeException` is thrown

### Requirement: Undefined combinator is rejected
`Extensions.ToSign(SelectorCombinatorTypes)` SHALL throw `ArgumentOutOfRangeException` when the value is not a defined `SelectorCombinatorTypes` member. Defined members keep their existing signs.

#### Scenario: Undefined combinator
- **WHEN** `((SelectorCombinatorTypes)99).ToSign()` is called
- **THEN** an `ArgumentOutOfRangeException` is thrown

### Requirement: Signs of the new selector type and combinator members
`Extensions.ToSign(SelectorType)` SHALL return `&` for `Nesting` and an empty string for `Attribute`. `Extensions.ToSign(SelectorCombinatorTypes)` SHALL return ` || ` for `column`. Existing members keep their signs.

#### Scenario: Column combinator
- **WHEN** `SelectorCombinatorTypes.column.ToSign()` is called
- **THEN** it returns ` || `

#### Scenario: Nesting type
- **WHEN** `SelectorType.Nesting.ToSign()` is called
- **THEN** it returns `&`

