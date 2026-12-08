## 1. border-radius

- [x] 1.1 Pass `{ topLeft, topRight }` in `BorderRadius.Set(PercentValue, PercentValue)`
- [x] 1.2 Add a test for `Set(PercentValue.Make(10), PercentValue.Make(20))` that fails before the fix

## 2. RgbColorValue

- [x] 2.1 Throw `ArgumentNullException` for `null` and `ArgumentException` for input that does not match the hex pattern, in `ValidateRGB`; remove the ` invalid !` suffix
- [x] 2.2 Replace `Should_Show_Invalid_Inputs` in `Values/ColorValueTest.cs` with tests that expect the exceptions, keeping the same five inputs plus `null`
- [x] 2.3 Add a test that `AllDeclarations.Color.SetValue("zz")` throws `ArgumentException`

## 3. ZIndex

- [x] 3.1 Move `ZIndex.cs` to `Declarations/Definitions/Positions/` with namespace `Sabk.Css.Declarations.Definitions.Positions`
- [x] 3.2 Update the `using` in `AllDeclarations.cs` and any test that names the type
- [x] 3.3 Add or keep a test that `AllDeclarations.ZIndex.SetValue(NumeralValue.Make(10))` renders `z-index : 10;`

## 4. Portable tests and CI

- [x] 4.1 Replace every `\r\n` in expected strings with `Environment.NewLine` in `Rules/RuleTests.cs`, `Rules/RuleGroupAndNestingTests.cs` and `Selectors/CompoundSelectorTests.cs`
- [x] 4.2 Add an `os: [windows-latest, ubuntu-latest]` matrix to the `build` job; run tag verification, pack and artifact upload only when `matrix.os == 'windows-latest'`

## 5. Release housekeeping

- [x] 5.1 Remove the three known defects and the `ZIndex` legacy-name entry from `rules.md` §12; update §5 and §12's CI sentence
- [x] 5.2 Update `README.md` where it mentions the affected behavior
- [x] 5.3 Bump `Version`, `PackageVersion`, `AssemblyVersion`, `FileVersion` to the version the owner chooses (proposed 2.0.0)
- [x] 5.4 Build the solution with zero warnings and run all tests
