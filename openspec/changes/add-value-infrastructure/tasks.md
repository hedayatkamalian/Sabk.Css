## 1. Units and dimensions

- [x] 1.1 Append the new length units to `LengthUnits` and add `Em`, `Rem`, `Ch`, `Vw`, `Vh`, `Vmin`, `Vmax` factories to `NumeralLengthValue`
- [x] 1.2 Add `AngleUnits`, `TimeUnits`, `ResolutionUnits` to `Base/Enums`
- [x] 1.3 Add `DimensionValue<TUnit>`, `AngleValue`, `TimeValue`, `ResolutionValue`, `FlexValue`
- [x] 1.4 Add `Values/DimensionValueTests.cs`

## 2. Global keywords and variables

- [x] 2.1 Add `SetUnset`, `SetRevert`, `SetRevertLayer`, `SetVar(VarValue)`, `SetVar(string)` to `Declaration`
- [x] 2.2 Add `VarValue` and `CustomProperty`; register `AllDeclarations.CustomProperty(name)`
- [x] 2.3 Add `Base/DeclarationTests.cs`, `Values/VarValueTests.cs` and custom-property tests in `Declarations/GeneralTests.cs`
- [x] 2.4 Shorthands render keywords and `var()` through `OverrideValue`; their `SetValue`/`Set` clear it; tests in `Base/DeclarationTests.cs`

## 3. Math functions and lists

- [x] 3.1 Add `MathFunctions`, `MathOperators`, `MathValue`; `NumeralDeclaration` accepts `MathValue`
- [x] 3.2 Add `ValueList`
- [x] 3.3 Add `Values/MathValueTests.cs`, `Values/ValueListTests.cs`

## 4. Colors and functions

- [x] 4.1 Append the new members to `ColorFunctions` and `CssColorValues`
- [x] 4.2 Accept 3/4/8-digit hex in `RgbColorValue`; add the alpha constructor
- [x] 4.3 `FunctionValue` renders function names with `DashReplace()`
- [x] 4.4 Update `Values/ColorValueTest.cs` and `Values/FunctionValueTests.cs`

## 5. Release housekeeping

- [x] 5.1 Bump the four version properties to 1.2.0
- [x] 5.2 Update `rules.md` §4.3, §5, §6.3, §6.5, §12 and `README.md`
- [x] 5.3 Build with zero warnings and run all tests
