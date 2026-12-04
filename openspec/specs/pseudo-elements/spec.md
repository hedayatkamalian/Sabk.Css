# pseudo-elements Specification

## Purpose
How simple and functional pseudo-elements render their CSS text.
## Requirements
### Requirement: New simple pseudo-elements
`PseudoElementsTypes` SHALL contain, appended after the existing members, `placeholder`, `backdrop`, `file_selector_button`, `cue`, `view_transition`, rendered as `::` + the name with `_` replaced by `-`.

#### Scenario: file-selector-button
- **WHEN** `new PseudoElement(PseudoElementsTypes.file_selector_button).Pseudo()` is called
- **THEN** it returns `::file-selector-button`

### Requirement: Functional pseudo-elements
`FunctionalPseudoElement(type, argument)` SHALL render `::<name>(<argument trimmed>)` for `part`, `slotted`, `highlight`, `cue`, `view_transition_group`, `view_transition_image_pair`, `view_transition_old`, `view_transition_new`. A null, empty or whitespace argument SHALL throw `ArgumentException`. `FunctionalPseudoElement` SHALL derive from `PseudoElement` (whose `Pseudo()` becomes virtual), so it is set through the existing `Selector.SetPseudoElement(PseudoElement)`.

#### Scenario: part
- **WHEN** `Selector.Tag("custom-el").SetPseudoElement(new FunctionalPseudoElement(FunctionalPseudoElementTypes.part, "thumb")).ToString()` is called
- **THEN** it returns `custom-el::part(thumb)`

