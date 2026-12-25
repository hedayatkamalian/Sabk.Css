# keyword-additions Specification

## Purpose
TBD - created by archiving change complete-value-enums. Update Purpose after archive.
## Requirements
### Requirement: justify-content keywords
`JustifyContentValues` SHALL include `start`, `end`, `left`, `right`, `stretch` and the `safe__`/`unsafe__` forms of `center`, `start`, `end`, `flex_start`, `flex_end`, `left` and `right`, appended after the existing members. `__` SHALL render as a space and `_` as `-`.

#### Scenario: safe center
- **WHEN** `AllDeclarations.JustifyContent.SetValue(JustifyContentValues.safe__center)` is rendered
- **THEN** the output is `justify-content : safe center;`

#### Scenario: Existing member unchanged
- **WHEN** `AllDeclarations.JustifyContent.SetValue(JustifyContentValues.flex_start)` is rendered
- **THEN** the output is `justify-content : flex-start;`

### Requirement: text-align keywords
`TextAlignValues` SHALL include `start`, `end` and `match_parent`, appended after the existing members.

#### Scenario: match-parent
- **WHEN** `AllDeclarations.TextAlign.SetValue(TextAlignValues.match_parent)` is rendered
- **THEN** the output is `text-align : match-parent;`

### Requirement: Background image and content functions
`BackgroundImageFunctions` SHALL include `repeating_radial_gradient`, `repeating_conic_gradient`, `image_set` and `cross_fade`; `ContentFunctions` SHALL include `counters`. All are appended after the existing members.

#### Scenario: repeating-radial-gradient
- **WHEN** `new FunctionValue<BackgroundImageFunctions>(BackgroundImageFunctions.repeating_radial_gradient, "circle", "red 0 5px", "white 5px 10px")` is used in `background-image`
- **THEN** the output is `background-image : repeating-radial-gradient(circle, red 0 5px, white 5px 10px);`

#### Scenario: counters
- **WHEN** `new FunctionValue<ContentFunctions>(ContentFunctions.counters, "item", "'.'")` is used in `content`
- **THEN** the output is `content : counters(item, '.');`

### Requirement: filter none
`Filter.SetNone()` SHALL render `filter : none;`. `FilterFunctions.none` SHALL be marked obsolete and kept.

#### Scenario: none
- **WHEN** `AllDeclarations.Filter.SetNone()` is rendered
- **THEN** the output is `filter : none;`

