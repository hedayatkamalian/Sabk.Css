## MODIFIED Requirements

### Requirement: Hex color forms
`RgbColorValue(string)` SHALL accept 3, 4, 6 or 8 hexadecimal digits, with or without a leading `#`, and render them prefixed with `#`. Any other string SHALL make the constructor throw `ArgumentException`, and `null` SHALL make it throw `ArgumentNullException`; invalid input is never rendered. `RgbColorValue(byte red, byte green, byte blue, byte alpha)` SHALL render 8 lowercase hex digits.

#### Scenario: Short hex
- **WHEN** `new RgbColorValue("fff").Value()` is called
- **THEN** it returns `#fff`

#### Scenario: Hex with alpha
- **WHEN** `new RgbColorValue("#ff000080").Value()` is called
- **THEN** it returns `#ff000080`

#### Scenario: Alpha constructor
- **WHEN** `new RgbColorValue(255, 0, 10, 128).Value()` is called
- **THEN** it returns `#ff000a80`

#### Scenario: Invalid length is rejected
- **WHEN** `new RgbColorValue("#99aaa")` is called
- **THEN** an `ArgumentException` is thrown

#### Scenario: Non-hex characters are rejected
- **WHEN** `new RgbColorValue("ff00xx")` is called
- **THEN** an `ArgumentException` is thrown

#### Scenario: Trailing newline is rejected
- **WHEN** `new RgbColorValue("fff\n")` is called
- **THEN** an `ArgumentException` is thrown

#### Scenario: Null is rejected
- **WHEN** `new RgbColorValue(null!)` is called
- **THEN** an `ArgumentNullException` is thrown
