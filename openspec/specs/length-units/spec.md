# length-units Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: Complete CSS length units
`LengthUnits` SHALL contain, after the existing `px, pt, vw, vh`, the units `em, rem, ch, ex, lh, rlh, vmin, vmax, svw, svh, lvw, lvh, dvw, dvh, cqw, cqh, cqi, cqb, cqmin, cqmax, cm, mm, in, pc, Q`. A `NumeralLengthValue` with any of them SHALL render the rounded number followed by the unit name exactly as written in CSS. Existing members SHALL keep their numeric values.

#### Scenario: Font-relative unit
- **WHEN** `new NumeralLengthValue(1.5, LengthUnits.rem).Value()` is called
- **THEN** it returns `1.5rem`

#### Scenario: Keyword-named unit
- **WHEN** `new NumeralLengthValue(2, LengthUnits.@in).Value()` is called
- **THEN** it returns `2in`

#### Scenario: Case-sensitive unit
- **WHEN** `new NumeralLengthValue(4, LengthUnits.Q).Value()` is called
- **THEN** it returns `4Q`

#### Scenario: Existing members unchanged
- **WHEN** `(int)LengthUnits.vh` is read
- **THEN** it is `3`

### Requirement: Length factories
`NumeralLengthValue` SHALL provide static factories `Em`, `Rem`, `Ch`, `Vw`, `Vh`, `Vmin`, `Vmax` taking a `double`, each returning a value with the matching unit.

#### Scenario: Em factory
- **WHEN** `NumeralLengthValue.Em(1.25).Value()` is called
- **THEN** it returns `1.25em`

#### Scenario: Rounding applies
- **WHEN** `NumeralLengthValue.Vmin(33.3333).Value()` is called
- **THEN** it returns `33.33vmin`

