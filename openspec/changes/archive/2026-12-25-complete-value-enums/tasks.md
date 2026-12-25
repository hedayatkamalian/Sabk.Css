## 1. Enum members

- [x] 1.1 Append the new members to `DisplayValues`, `JustifyContentValues`, `TextAlignValues`, `GenericFontValues`, `BackgroundImageFunctions`, `ContentFunctions`
- [x] 1.2 Render `JustifyContent` through `DeclarationValues.Keyword`
- [x] 1.3 Mark `FilterFunctions.none` `[Obsolete]` and add `Filter.SetNone()`

## 2. Overloads

- [x] 2.1 Add `DisplayOutsideValues`, `DisplayInsideValues` and the `Display` overloads plus `SetListItem`
- [x] 2.2 Add `DeclarationValues.InRange` and `DegreesInRange`; add `FontWeight.SetValue(NumeralValue)` and `FontStyle.SetOblique(AngleValue)`
- [x] 2.3 Add abstract `OverflowDeclaration`; `Overflow`, `OverflowX`, `OverflowY` derive from it; add `Overflow.SetValue(x, y)`
- [x] 2.4 Add the four two-value `Gap.SetValue` overloads with null checks

## 3. Tests and docs

- [x] 3.1 Tests for every new member with `_`/`__` and every new overload, including range and null failures, and that `OverflowX`/`OverflowY` have no two-value overload and are not assignable to `Overflow`
- [x] 3.2 README multi-value examples
- [x] 3.3 Build and run all tests
