# outline-and-ui-properties Specification

## Purpose
Outline longhands (`outline-color/-style/-width/-offset`), `cursor`, `visibility` and `aspect-ratio`.
## Requirements
### Requirement: Outline longhands
- `OutlineColor` SHALL be a `ColorDeclaration`.
- `OutlineStyle` SHALL accept `OutlineStyleValues`, which is the border styles without `hidden`, plus `auto`.
- `OutlineWidth` SHALL accept a `NumeralLengthValue`, a `BorderWidthValues` member or a `MathValue`.
- `OutlineOffset` SHALL accept a `NumeralLengthValue` or a `MathValue`.

Percentages SHALL NOT be accepted. A negative, NaN or infinite `NumeralLengthValue` in `OutlineWidth` SHALL throw `ArgumentOutOfRangeException`. `OutlineOffset` accepts negative lengths.

#### Scenario: outline-width keyword
- **WHEN** `new OutlineWidth().SetValue(BorderWidthValues.thick).ToString()` is called
- **THEN** it returns `outline-width : thick;`

### Requirement: cursor and visibility
`Cursor` SHALL accept `CursorValues`, where `@default` renders as `default` and `_` renders as `-`. `Visibility` SHALL accept `VisibilityValues` (`visible`, `hidden`, `collapse`).

#### Scenario: cursor
- **WHEN** `new Cursor().SetValue(CursorValues.not_allowed).ToString()` is called
- **THEN** it returns `cursor : not-allowed;`

### Requirement: aspect-ratio
`AspectRatio` SHALL provide:
- `SetValue(NumeralValue ratio)`, which renders `<ratio>`;
- `SetValue(NumeralValue width, NumeralValue height)`, which renders `<width> / <height>`;
- `SetAuto()`, which renders `auto`;
- `SetAuto(width, height)`, which renders `auto <width> / <height>`.

A number that is not positive, or is NaN or infinite, SHALL throw `ArgumentOutOfRangeException`.

#### Scenario: Ratio
- **WHEN** `new AspectRatio().SetValue(NumeralValue.Make(16), NumeralValue.Make(9)).ToString()` is called
- **THEN** it returns `aspect-ratio : 16 / 9;`

