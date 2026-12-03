## 1. Pseudo-classes

- [x] 1.1 Make `PseudoClass.Pseudo()` `public abstract`
- [x] 1.2 Change `Pseudo()` in `SimplePseudoClass`, `NumeralPseudoClass` and `StringPseudoClass` to `public override`
- [x] 1.3 Add tests in `Selectors/SelectorTests.cs` calling `Pseudo()` through a `PseudoClass` reference for all three types

## 2. Selector signs

- [x] 2.1 Add `_ => throw new ArgumentOutOfRangeException(...)` to both `ToSign` switch expressions in `Base/Extensions.cs`
- [x] 2.2 Add tests in `Base/ExtensionTests.cs` for an undefined `SelectorType` and an undefined `SelectorCombinatorTypes`

## 3. Mixed values

- [x] 3.1 Make `MixedValue._mixedValue` `ValueBase?` and return `string.Empty` from `Value()` when it is null
- [x] 3.2 Add `Base/MixedValueTests.cs` covering both scenarios of the `mixed-values` spec

## 4. Release housekeeping

- [x] 4.1 Bump `Version`, `PackageVersion`, `AssemblyVersion`, `FileVersion` to 1.1.0
- [x] 4.2 Remove the `PseudoClass.Pseudo()` line from `rules.md` §12
- [x] 4.3 Build the solution with zero warnings and run all tests
