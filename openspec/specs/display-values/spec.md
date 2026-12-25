# display-values Specification

## Purpose
TBD - created by archiving change complete-value-enums. Update Purpose after archive.
## Requirements
### Requirement: Display keywords
`DisplayValues` SHALL include `flow_root`, `ruby`, `ruby_base`, `ruby_text`, `ruby_base_container` and `ruby_text_container`, appended after the existing members, rendered with `_` as `-`.

#### Scenario: flow-root
- **WHEN** `AllDeclarations.Display.SetValue(DisplayValues.flow_root)` is rendered
- **THEN** the output is `display : flow-root;`

### Requirement: Two-keyword display
`Display.SetValue(DisplayOutsideValues outside, DisplayInsideValues inside)` SHALL render the outside keyword, a space, then the inside keyword. `Display.SetValue(DisplayOutsideValues outside)` SHALL render the outside keyword alone.

#### Scenario: block flex
- **WHEN** `AllDeclarations.Display.SetValue(DisplayOutsideValues.block, DisplayInsideValues.flex)` is rendered
- **THEN** the output is `display : block flex;`

#### Scenario: inline flow-root
- **WHEN** `AllDeclarations.Display.SetValue(DisplayOutsideValues.inline, DisplayInsideValues.flow_root)` is rendered
- **THEN** the output is `display : inline flow-root;`

### Requirement: List-item display
`Display.SetListItem(DisplayOutsideValues outside)` SHALL render the outside keyword followed by `list-item`.

#### Scenario: inline list-item
- **WHEN** `AllDeclarations.Display.SetListItem(DisplayOutsideValues.inline)` is rendered
- **THEN** the output is `display : inline list-item;`

