## 1. Math functions

- [x] 1.1 Append `round`, `mod`, `abs` to `MathFunctions`; add `RoundingStrategies`
- [x] 1.2 Add `MathValue.Round`, `Mod`, `Abs`

## 2. env() and attr()

- [x] 2.1 Add `EnvironmentVariables`, `AttrSyntaxTypes` and the internal identifier validation
- [x] 2.2 Add `EnvValue` and `AttrValue`
- [x] 2.3 `NumeralDeclaration` and `Content` accept `EnvValue` and `AttrValue`

## 3. Global keywords

- [x] 3.1 Remove `SetNormal()` from `Declaration`/`AcceptInitials`; add `AcceptNormal` and `SetNormalBase()`
- [x] 3.2 Add `SetNormal()` to the declarations that accept `normal`
- [x] 3.3 Remove CSS-wide keyword members from the value enums

## 4. Tests and docs

- [x] 4.1 Add `Values/EnvValueTests.cs`, `Values/AttrValueTests.cs`; extend `MathValueTests` and `DeclarationTests`
- [x] 4.2 Update README and `openspec/rules.md`
