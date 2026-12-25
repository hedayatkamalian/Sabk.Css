## Why

Step 2 of the development plan: several existing keyword and function enums miss common CSS values, and a few declarations cannot express valid multi-value or numeric forms (`font-weight: 450`, `font-style: oblique 14deg`, `overflow: hidden auto`, `gap: 8px 16px`, `display: block flex`). `FilterFunctions.none` renders the invalid `none()`.

## What Changes

- Enum members appended at the end (rules §6.3), no existing numeric value changes:
  - `DisplayValues`: `flow_root`, `ruby`, `ruby_base`, `ruby_text`, `ruby_base_container`, `ruby_text_container`
  - `JustifyContentValues`: `start`, `end`, `left`, `right`, `stretch`, and `safe__`/`unsafe__` with `center`, `start`, `end`, `flex_start`, `flex_end`, `left`, `right`
  - `TextAlignValues`: `start`, `end`, `match_parent`
  - `GenericFontValues`: `system_ui`, `ui_serif`, `ui_sans_serif`, `ui_monospace`, `ui_rounded`, `math`, `emoji`, `fangsong`
  - `BackgroundImageFunctions`: `repeating_radial_gradient`, `repeating_conic_gradient`, `image_set`, `cross_fade`
  - `ContentFunctions`: `counters`
- `JustifyContent.SetValue` renders through `DeclarationValues.Keyword`, so `__` becomes a space (`safe center`). Output of the existing members is unchanged.
- New keyword enums `DisplayOutsideValues` (`block`, `inline`, `run_in`) and `DisplayInsideValues` (`flow`, `flow_root`, `table`, `flex`, `grid`, `ruby`).
- New overloads:
  - `Display.SetValue(DisplayOutsideValues)`, `Display.SetValue(DisplayOutsideValues, DisplayInsideValues)`, `Display.SetListItem(DisplayOutsideValues)`
  - `FontWeight.SetValue(NumeralValue)` for 1–1000
  - `FontStyle.SetOblique(AngleValue)` for -90deg–90deg (any angle unit, converted to degrees for the check)
  - `Overflow.SetValue(OverflowValues x, OverflowValues y)`. **BREAKING (source and binary):** `OverflowX` and `OverflowY` no longer derive from `Overflow`; all three derive from the new abstract intermediate base `OverflowDeclaration` (single-value `SetValue`), so only `overflow` has the two-value overload. `Overflow`'s protected `Overflow(CssProperties)` constructor is removed. Code that assigns an `OverflowX`/`OverflowY` to an `Overflow` variable no longer compiles.
  - `Gap.SetValue(row, column)` for every pair of `NumeralLengthValue` / `PercentValue`
  - `Filter.SetNone()`
- `FilterFunctions.none` is marked `[Obsolete]` (kept for compatibility).
- `DeclarationValues` (internal) gains `InRange(NumeralValue, …)` and `DegreesInRange(AngleValue, …)`.
- Version 2.0.0 → 2.1.0, as decided by the owner (the `OverflowX`/`OverflowY` base-class change is breaking but the owner chose a minor bump).

## Non-goals

- `inline-list-item` as a keyword (not valid CSS; covered by `SetListItem`).
- Removing `FilterFunctions.none`.
- Two-value `gap` with `MathValue`, `EnvValue`, `AttrValue` or `normal`.
- Multiple filter functions in one `filter` declaration.

## Capabilities

### New Capabilities
- `display-values`: keyword, two-keyword and list-item forms of `display`.
- `font-values`: numeric `font-weight`, `oblique <angle>`, new generic families.
- `box-multi-values`: two-value `overflow` and `gap`.
- `keyword-additions`: new `justify-content`, `text-align`, background-image and content keywords/functions, and `filter: none`.

## Impact

- Code: the enums above, `Display`, new `OverflowDeclaration`, `Overflow`, `OverflowX`, `OverflowY`, `Gap`, `FontWeight`, `FontStyle`, `Filter`, `JustifyContent`, `DeclarationValues`, two new enum files in `Values/Constants/Displays`.
- Tests: `DisplayTests`, `FlexTests`, `FontTests`, `BackgroundTests`, new `TextTests`.
- Docs: `README.md`.
- Public API: additive except the `OverflowX`/`OverflowY` base-class change (breaking, accepted by the owner); `FilterFunctions.none` produces an obsolete warning where used.
- Docs: `openspec/rules.md` §6.1 lists `OverflowDeclaration`.
