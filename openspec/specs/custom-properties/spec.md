# custom-properties Specification

## Purpose
TBD - created by archiving change add-value-infrastructure. Update Purpose after archive.
## Requirements
### Requirement: Custom property declarations
`CustomProperty` SHALL be a declaration whose property name is the given name, trimmed, with `--` prepended when missing. It SHALL accept any `ValueBase` and a raw `string` through `SetValue`. `AllDeclarations.CustomProperty(string name)` SHALL return a new instance on every call. A name that, after normalization, is not `--` followed by one or more letters, digits, `_`, `-` or non-ASCII characters (for example an empty name, `--`, `a b` or `a;b`) SHALL throw `ArgumentException`.

#### Scenario: Name without prefix
- **WHEN** `AllDeclarations.CustomProperty("main-color").SetValue(new RgbColorValue("ff0000")).ToString()` is called
- **THEN** it returns `--main-color : #ff0000;`

#### Scenario: Name with prefix and raw value
- **WHEN** `AllDeclarations.CustomProperty("--gap").SetValue("8px 16px").ToString()` is called
- **THEN** it returns `--gap : 8px 16px;`

#### Scenario: Empty name
- **WHEN** `AllDeclarations.CustomProperty("  ")` is called
- **THEN** it throws `ArgumentException`

### Requirement: var() values
`VarValue` SHALL render `var(--<name>)`, or `var(--<name>, <fallback>)` when a non-null `ValueBase` fallback is given (raw text through `SimpleValue`); a null fallback renders no fallback, and a fallback that renders as an empty string is kept as `var(--<name>, )`. The name SHALL be normalized and validated like a custom property name, throwing `ArgumentException` when invalid.

#### Scenario: Empty fallback
- **WHEN** `new VarValue("gap", new SimpleValue("")).Value()` is called
- **THEN** it returns `var(--gap, )`

#### Scenario: Name that would break the output
- **WHEN** `new VarValue("a;b")` is called
- **THEN** it throws `ArgumentException`

#### Scenario: Without fallback
- **WHEN** `new VarValue("--spacing").Value()` is called
- **THEN** it returns `var(--spacing)`

#### Scenario: With value fallback
- **WHEN** `new VarValue("spacing", NumeralLengthValue.Pixel(4)).Value()` is called
- **THEN** it returns `var(--spacing, 4px)`

#### Scenario: Nested fallback
- **WHEN** `new VarValue("a", new VarValue("b")).Value()` is called
- **THEN** it returns `var(--a, var(--b))`

