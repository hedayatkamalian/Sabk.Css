# transition-and-animation-properties Specification

## Purpose
Transition and animation longhands, the shared `TimeListDeclaration` and `TimingFunctionDeclaration` bases, and their validation.
## Requirements
### Requirement: Time lists
`TimeListDeclaration` SHALL accept a `TimeValue` or a comma list of them through `params TimeValue[]`. A null list, a null item or an empty list SHALL throw an `ArgumentException` (`ArgumentNullException` for a null value or list). NaN or infinite times SHALL throw `ArgumentOutOfRangeException`. When it is constructed with `allowNegative: false`, as `TransitionDuration` and `AnimationDuration` are, a negative time SHALL also throw `ArgumentOutOfRangeException`. `TransitionDelay` and `AnimationDelay` SHALL accept negative times.

#### Scenario: Duration list
- **WHEN** `new TransitionDuration().SetValue(TimeValue.Seconds(1), TimeValue.Milliseconds(250)).ToString()` is called
- **THEN** it returns `transition-duration : 1s, 250ms;`

#### Scenario: Negative duration
- **WHEN** `new AnimationDuration().SetValue(TimeValue.Seconds(-1))` is called
- **THEN** it throws `ArgumentOutOfRangeException`

### Requirement: Easing keywords
`TimingFunctionDeclaration` (`TransitionTimingFunction`, `AnimationTimingFunction`) SHALL accept a `TimingFunctionValues` member (`ease`, `ease-in`, `ease-out`, `ease-in-out`, `linear`, `step-start`, `step-end`) or a comma list of them. It does not cover easing functions.

#### Scenario: Easing list
- **WHEN** `new TransitionTimingFunction().SetValue(TimingFunctionValues.ease_in, TimingFunctionValues.step_end).ToString()` is called
- **THEN** it returns `transition-timing-function : ease-in, step-end;`

### Requirement: Transition longhands
`TransitionProperty` SHALL accept a `CssProperties` member or a comma list of them, rendered with `-`, and SHALL provide `SetAll()` and `SetNone()`. `TransitionBehavior` SHALL accept `TransitionBehaviorValues.allow_discrete` or a list of it, and SHALL provide `SetNormal()`.

#### Scenario: Property list
- **WHEN** `new TransitionProperty().SetValue(CssProperties.opacity, CssProperties.transform).ToString()` is called
- **THEN** it returns `transition-property : opacity, transform;`

### Requirement: Animation longhands
- `AnimationName` SHALL accept one or more identifiers. An invalid identifier SHALL throw `ArgumentException`, and so SHALL `none`, `default` or a CSS-wide keyword (case-insensitive). It SHALL provide `SetNone()`.
- `AnimationIterationCount` SHALL accept one or more `NumeralValue`. A negative, NaN or infinite value SHALL throw `ArgumentOutOfRangeException`. It SHALL provide `SetInfinite()`.
- `AnimationDirection` (with `SetNormal()`), `AnimationFillMode`, `AnimationPlayState` and `AnimationComposition` SHALL accept their keyword enum or a comma list of it.
- `AnimationTimeline` SHALL accept one or more dashed identifiers (`--name`). Any other name SHALL throw `ArgumentException`. It SHALL provide `SetAuto()` and `SetNone()`.

#### Scenario: Animation names
- **WHEN** `new AnimationName().SetValue("fade", "bounce").ToString()` is called
- **THEN** it returns `animation-name : fade, bounce;`

#### Scenario: Reserved name
- **WHEN** `new AnimationName().SetValue("none")` is called
- **THEN** it throws `ArgumentException`

#### Scenario: Timeline
- **WHEN** `new AnimationTimeline().SetValue("--scroller").ToString()` is called
- **THEN** it returns `animation-timeline : --scroller;`

