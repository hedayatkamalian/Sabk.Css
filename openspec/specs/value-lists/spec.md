# value-lists Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: Comma and space separated lists
`ValueList.Comma(...)` SHALL render its values separated by `, ` and `ValueList.Space(...)` separated by a single space. Both SHALL accept `params ValueBase[]` and `IEnumerable<ValueBase>`, and SHALL skip null values and values that render an empty string. A list with no remaining values SHALL render an empty string.

#### Scenario: Comma list
- **WHEN** `ValueList.Comma(TimeValue.Seconds(1), TimeValue.Milliseconds(200)).Value()` is called
- **THEN** it returns `1s, 200ms`

#### Scenario: Space list skips empty values
- **WHEN** `ValueList.Space(NumeralLengthValue.Pixel(1), new SimpleValue(""), NumeralLengthValue.Pixel(2)).Value()` is called
- **THEN** it returns `1px 2px`

#### Scenario: Nested lists
- **WHEN** `ValueList.Comma(ValueList.Space(NumeralLengthValue.Pixel(1), NumeralLengthValue.Pixel(2)), ValueList.Space(NumeralLengthValue.Pixel(3), NumeralLengthValue.Pixel(4))).Value()` is called
- **THEN** it returns `1px 2px, 3px 4px`

#### Scenario: Empty list
- **WHEN** `ValueList.Comma().Value()` is called
- **THEN** it returns an empty string

