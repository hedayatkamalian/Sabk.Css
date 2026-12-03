# pseudo-classes Specification

## Purpose
How pseudo-classes render their CSS text, including when used through the `PseudoClass` base type.
## Requirements
### Requirement: PseudoClass renders through its base type
`PseudoClass.Pseudo()` SHALL be abstract, and every concrete pseudo-class SHALL override it, so that calling `Pseudo()` on a `PseudoClass` reference returns the same text as calling it on the concrete type.

#### Scenario: Simple pseudo-class through the base type
- **WHEN** `PseudoClass p = new SimplePseudoClass(SimplePseudoClassTypes.hover)` and `p.Pseudo()` is called
- **THEN** it returns `:hover`

#### Scenario: Numeral pseudo-class through the base type
- **WHEN** `PseudoClass p = new NumeralPseudoClass(NumeralPseudoClassTypes.nth_child, 2)` and `p.Pseudo()` is called
- **THEN** it returns `:nth-child(2)`

#### Scenario: String pseudo-class through the base type
- **WHEN** `PseudoClass p` is a `StringPseudoClass` with a string argument `x` and `p.Pseudo()` is called
- **THEN** it returns `:<pseudo-name>(x)`, identical to the concrete type's output

