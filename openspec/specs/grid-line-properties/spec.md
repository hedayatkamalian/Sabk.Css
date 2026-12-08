# grid-line-properties Specification

## Purpose
`grid-auto-flow` and grid line placement (`grid-row-start/-end`, `grid-column-start/-end`) through `GridLineDeclaration`.
## Requirements
### Requirement: grid-auto-flow
`GridAutoFlow` SHALL accept `GridAutoFlowValues` (`row`, `column`, `dense`, `row dense`, `column dense`).

#### Scenario: row dense
- **WHEN** `new GridAutoFlow().SetValue(GridAutoFlowValues.row__dense).ToString()` is called
- **THEN** it returns `grid-auto-flow : row dense;`

### Requirement: Grid line placement
`GridRowStart`, `GridRowEnd`, `GridColumnStart` and `GridColumnEnd` SHALL derive from `GridLineDeclaration`. It SHALL provide:
- `SetValue(int line)`, `SetValue(string name)` and `SetValue(int line, string name)`;
- `SetSpan(int count)`, `SetSpan(string name)` and `SetSpan(int count, string name)`;
- `SetAuto()`.

A line number of 0 SHALL throw `ArgumentOutOfRangeException`, and so SHALL a span count that is not positive. A name that is not a CSS identifier, or that is a reserved word (`auto`, `span`, `none`, `default`, or a CSS-wide keyword, case-insensitive), SHALL throw `ArgumentException`.

#### Scenario: span with name
- **WHEN** `new GridRowEnd().SetSpan(2, "footer").ToString()` is called
- **THEN** it returns `grid-row-end : span 2 footer;`

#### Scenario: Line zero
- **WHEN** `new GridRowStart().SetValue(0)` is called
- **THEN** it throws `ArgumentOutOfRangeException`

