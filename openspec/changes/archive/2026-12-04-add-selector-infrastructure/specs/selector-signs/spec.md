## ADDED Requirements

### Requirement: Signs of the new selector type and combinator members
`Extensions.ToSign(SelectorType)` SHALL return `&` for `Nesting` and an empty string for `Attribute`. `Extensions.ToSign(SelectorCombinatorTypes)` SHALL return ` || ` for `column`. Existing members keep their signs.

#### Scenario: Column combinator
- **WHEN** `SelectorCombinatorTypes.column.ToSign()` is called
- **THEN** it returns ` || `

#### Scenario: Nesting type
- **WHEN** `SelectorType.Nesting.ToSign()` is called
- **THEN** it returns `&`
