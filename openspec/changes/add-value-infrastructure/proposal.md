## Why

The library covers about 90 CSS properties, but the value layer underneath is too thin for modern CSS: only four length units exist, there are no angle, time, flex or resolution values, no `calc()`/`min()`/`max()`/`clamp()`, no custom properties or `var()`, no comma/space value lists, only `initial`/`inherit` as global keywords, and only `rgb()`/`hsl()` as color functions. In addition `FunctionValue` writes enum names with `_` (`linear_gradient(...)`, `drop_shadow(...)`), which is invalid CSS. Every later step (new properties, transitions, grid, at-rules) depends on these values, so they are added first, on their own.

## What Changes

- `LengthUnits` gains the remaining CSS length units (font-relative, viewport, container and absolute), appended after the existing members; `NumeralLengthValue` gains `Em`, `Rem`, `Ch`, `Vw`, `Vh`, `Vmin`, `Vmax` factories.
- New `DimensionValue<TUnit>` base with `AngleValue` (`deg`, `rad`, `grad`, `turn`), `TimeValue` (`s`, `ms`) and `ResolutionValue` (`dpi`, `dpcm`, `dppx`, `x`); new `FlexValue` (`fr`). New unit enums `AngleUnits`, `TimeUnits`, `ResolutionUnits` in `Base/Enums`.
- `Declaration` gains `SetUnset()`, `SetRevert()`, `SetRevertLayer()` and `SetVar(...)`. The `AcceptInitials` interface is unchanged.
- New `MathValue` (`calc`, `min`, `max`, `clamp`) with `MathFunctions` and `MathOperators` enums; `NumeralDeclaration` accepts it.
- New `VarValue` (`var(--name[, fallback])`) and a new `CustomProperty` declaration (`--name : value;`), reachable through `AllDeclarations.CustomProperty(name)`.
- New `ValueList` with `Comma(...)` and `Space(...)` factories that skip empty values.
- `ColorFunctions` gains `rgba`, `hsla`, `hwb`, `lab`, `lch`, `oklab`, `oklch`, `color`, `color_mix`, `light_dark`; `CssColorValues` gains `currentcolor` and `transparent`; `RgbColorValue` accepts 3-, 4- and 8-digit hex and gains an `(r, g, b, alpha)` constructor.
- **Output change (bug fix):** `FunctionValue` renders `_` in function names as `-`. `linear_gradient(...)` becomes `linear-gradient(...)`, `drop_shadow(...)` becomes `drop-shadow(...)`, and so on. Output that was invalid CSS becomes valid; no valid output changes.
- **Output change (bug fix):** 4- and 8-digit hex strings such as `#99aa` passed to `RgbColorValue` are now valid and no longer get the ` invalid !` suffix.
- **Output change (bug fix):** shorthands (`margin`, `padding`, `border*`, `border-radius`, `background`, `font`) now render `initial`/`inherit`/`normal`/`unset`/`revert`/`revert-layer`/`var()` instead of an empty value (`margin : ;`).
- Version 1.1.0 → 1.2.0 (decided by the owner).

## Non-goals

- New CSS properties, selectors, pseudo-classes or at-rules.
- `env()`, `attr()`, `round()`, `mod()`, `rem()`, `abs()`, `sign()`.
- Removing `revert`/`unset` members from existing keyword enums, or `initial`/`inherit` from `TextAlignValues`.
- Accepting `MathValue` in shorthands or `MixedValue` subclasses.
- Changing how `RgbColorValue` reports invalid input.

## Capabilities

### New Capabilities
- `length-units`: CSS length units and their factories.
- `dimension-values`: angle, time, resolution and flex values.
- `global-keywords`: CSS-wide keywords and `var()` on every declaration.
- `math-functions`: `calc()`, `min()`, `max()`, `clamp()`.
- `custom-properties`: `--name` declarations and `var()` values.
- `value-lists`: comma- and space-separated value lists.
- `color-values`: color functions, `currentcolor`/`transparent`, hex forms.
- `function-values`: rendering of function names.

### Modified Capabilities
- None.

## Impact

- Code: `Base/Enums/{LengthUnits,AngleUnits,TimeUnits,ResolutionUnits}.cs`, `Base/Declaration.cs`, `Values/Types/{NumeralLengthValue,DimensionValue,AngleValue,TimeValue,ResolutionValue,FlexValue,MathValue,VarValue,ValueList,RgbColorValue,FunctionValue}.cs`, `Values/Functions/{ColorFunctions,MathFunctions}.cs`, `Values/Constants/General/{CssColorValues,MathOperators}.cs`, `Declarations/Definitions/General/{NumeralDeclaration,CustomProperty}.cs`, `Declarations/AllDeclarations.cs`, `Declarations/Shorthands/{FourDirectionShortHand,Background,Font}.cs`, `Declarations/Shorthands/Borders/{Border,BorderRadius}.cs`, `Sabk.Css.csproj` (version).
- Tests: new `Values/{DimensionValueTests,MathValueTests,VarValueTests,ValueListTests}.cs`, `Base/DeclarationTests.cs`; updated `Values/{ColorValueTest,FunctionValueTests}.cs`, `Declarations/GeneralTests.cs`.
- Docs: `openspec/rules.md` (§4.3, §5, §6.3, §6.5, §12), `README.md`.
- Tests: `Values/CultureInvariantTests.cs` expectation updated for the dashed function name.
- Public API: additive only. No new dependencies.
