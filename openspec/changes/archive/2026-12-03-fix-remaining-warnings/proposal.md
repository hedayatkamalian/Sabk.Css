## Why

The library still builds with three compiler warnings (CS0108, CS8524, CS8618), all in `Base/`. Each one points at a real defect: `PseudoClass.Pseudo()` throws `NotImplementedException` (a known issue in `rules.md` §12), `Extensions.ToSign` fails with an opaque `SwitchExpressionException` on an undefined enum value, and `MixedValue` can throw `NullReferenceException` when a subclass never sets its value. They are behavioral changes, so they were left out of the earlier behavior-preserving warning cleanup.

## What Changes

- `PseudoClass.Pseudo()` becomes `public abstract`; `SimplePseudoClass`, `NumeralPseudoClass` and `StringPseudoClass` `override` it. Calling `Pseudo()` through a `PseudoClass` reference returns the pseudo-class text instead of throwing. **BREAKING** (source level, unlikely in practice): a type outside the library that derives from `PseudoClass` must now override `Pseudo()`.
- `Extensions.ToSign(SelectorType)` and `Extensions.ToSign(SelectorCombinatorTypes)` throw `ArgumentOutOfRangeException` for a value that is not a defined enum member (previously `SwitchExpressionException`).
- `MixedValue._mixedValue` becomes `ValueBase?`; `MixedValue.Value()` returns an empty string when no value was set (previously `NullReferenceException`).
- Rendered CSS for every valid input is unchanged.
- Version bumped from 1.0.0 to 1.1.0 (chosen by the owner).
- `rules.md` §12: the known-defect line about `PseudoClass.Pseudo()` is removed.

## Capabilities

### New Capabilities
- `pseudo-classes`: rendering of pseudo-classes through the `PseudoClass` base type.
- `selector-signs`: mapping of selector types and combinators to their CSS sign.
- `mixed-values`: rendering of `MixedValue` when no value was set.

### Modified Capabilities
- None (no specs exist yet in `openspec/specs/`).

## Impact

- Code: `src/Sabk.Css/Base/Pseudo/Classes/{PseudoClass,SimplePseudoClass,NumeralPseudoClass,StringPseudoClass}.cs`, `src/Sabk.Css/Base/Extensions.cs`, `src/Sabk.Css/Base/MixedValue.cs`, `src/Sabk.Css/Sabk.Css.csproj` (version).
- Tests: `test/Sabk.Css.Tests/Selectors/SelectorTests.cs`, `test/Sabk.Css.Tests/Base/ExtensionTests.cs`, a new `test/Sabk.Css.Tests/Base/MixedValueTests.cs`.
- Docs: `openspec/rules.md` §12.
- Public API: `PseudoClass.Pseudo()` becomes abstract (see BREAKING above); no other signature changes. No new dependencies.
