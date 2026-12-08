## Why

`rules.md` §12 lists four known issues that should be fixed before the library grows further (step 1 of the plan in `develope-step.md`). Each fix changes rendered output, public API or the CI pipeline, so §9.1 makes them non-trivial and they could not be fixed as a side effect of other work.

## What Changes

- **Output change (bug fix):** `BorderRadius.Set(PercentValue topLeft, PercentValue topRight)` uses `topLeft` for the first value. Before: `Set(10%, 20%)` rendered `border-radius : 20% 20%;`. After: `border-radius : 10% 20%;`.
- **BREAKING (behavior):** `RgbColorValue(string)` throws `ArgumentException` for a string that is not 3, 4, 6 or 8 hexadecimal digits with an optional leading `#`, and `ArgumentNullException` for `null`. It no longer renders the input with an ` invalid !` suffix. The same applies to the public `RgbColorValue.ValidateRGB(string)`, and so to every API that builds an `RgbColorValue` from a string (`ColorDeclaration`, `BorderColor`, `ColorMixedValue`).
- **BREAKING (source and binary):** the `ZIndex` declaration moves from `Values/Constants/Displays` (namespace `Sabk.Css.Values.Constants.Displays`) to `Declarations/Definitions/Positions` (namespace `Sabk.Css.Declarations.Definitions.Positions`), next to `Top`, `Left` and the other position declarations. `AllDeclarations.ZIndex` keeps its name and output. No type is left in the old namespace.
- Tests build expected multi-line output with `Environment.NewLine` instead of a hard-coded `\r\n`, so they pass on every OS.
- CI runs build and tests on `windows-latest` and `ubuntu-latest` (a matrix on the `build` job). Tag verification, pack and the `packages` artifact upload run only on the Windows leg, so publishing is unchanged.
- `rules.md`: §12 loses all three known defects and the `ZIndex` legacy-name entry; §5 is updated if it lists `ZIndex` under `Values`.
- Version 1.4.0 → 2.0.0, because of the two breaking items (§10). The owner decides the final number.

## Non-goals

- Any other change to `RgbColorValue` (for example the public `_colorCode` property, or lowercasing input).
- Renaming `IPseudo` / `IPseudoClass.cs` (the other §12 legacy name).
- A type-forwarding shim or `[Obsolete]` alias for the old `ZIndex` namespace: a second `ZIndex` type would make `ZIndex` ambiguous for anyone who imports both namespaces, and `Sabk.Css.Values.Constants.Displays` is commonly imported for `DisplayValues`.
- Changing the output contract (§8). Output stays `Environment.NewLine`-based.

## Capabilities

### New Capabilities
- `border-radius`: rendering of the `border-radius` shorthand overloads.
- `z-index-declaration`: location and output of the `z-index` declaration.

### Modified Capabilities
- `color-values`: the "Hex color forms" requirement rejects invalid input instead of rendering ` invalid !`.

## Impact

- Code: `src/Sabk.Css/Declarations/Shorthands/Borders/BorderRadius.cs`, `src/Sabk.Css/Values/Types/RgbColorValue.cs`, `src/Sabk.Css/Values/Constants/Displays/ZIndex.cs` → `src/Sabk.Css/Declarations/Definitions/Positions/ZIndex.cs`, `src/Sabk.Css/Declarations/AllDeclarations.cs` (using), `src/Sabk.Css/Sabk.Css.csproj` (version).
- Tests: `Values/ColorValueTest.cs`, the border tests, the `z-index` test, and the 31 `\r\n` literals in `Rules/RuleTests.cs`, `Rules/RuleGroupAndNestingTests.cs` and `Selectors/CompoundSelectorTests.cs`.
- CI: `.github/workflows/ci.yml`.
- Docs: `openspec/rules.md` §5 and §12, `README.md` if it mentions `ZIndex`'s namespace or the ` invalid !` behavior.
- Public API: `ZIndex` namespace (breaking); `RgbColorValue(string)` and `ValidateRGB` throw (breaking behavior). No new dependencies.
