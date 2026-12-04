## Why

The value layer still misses the newer math functions (`round()`, `mod()`, `abs()`), the `env()` and `attr()` references, and its handling of CSS-wide keywords is inconsistent: `SetNormal()` exists on every declaration although `normal` is valid only for some properties, and several keyword enums carry CSS-wide keywords (`revert`, `unset`, `initial`, `inherit`) that `Declaration` already provides. `AlignItemsValues.revert__layer` even renders the invalid `revert layer`.

## What Changes

- `MathFunctions` gains `round`, `mod`, `abs` (appended). `MathValue` gains `Round(value, interval?)`, `Round(RoundingStrategies, value, interval?)`, `Mod(dividend, divisor)` and `Abs(value)`. New enum `RoundingStrategies` (`nearest`, `up`, `down`, `to-zero`).
- New `EnvValue` (`env(name[, fallback])`) built from the new `EnvironmentVariables` enum or a validated identifier string.
- New `AttrValue` (`attr(name[ type][, fallback])`) with factories `RawString`, `Type(AttrSyntaxTypes)` (`type(<length>)` and so on) and `Unit(LengthUnits)`. New enum `AttrSyntaxTypes`.
- `NumeralDeclaration` (and every subclass) and `Content` accept `EnvValue` and `AttrValue`.
- **BREAKING:** `SetNormal()` is removed from `Declaration` and from `AcceptInitials`. A new `AcceptNormal` interface provides it only on properties that accept `normal`: `font-style`, `font-variant`, `font-weight`, `letter-spacing`, `line-height`, `white-space`, `content`, `mix-blend-mode`, `background-blend-mode`, `align-items`, `justify-items`, `justify-content`, `gap`. `Declaration` keeps a protected `SetNormalBase()`.
- **BREAKING:** CSS-wide keyword members are removed from `AlignItemsValues`, `JustifyItemsValues` (`revert`, `revert__layer`, `unset`), `WidthValues`, `HeightValues` (`revert`, `revert_layer`, `unset`), `TextAlignValues`, `TextDirectionValues`, `BackgroundAttachmentValues` (`initial`, `inherit`). The numeric value of `overflow_alignment` changes.
- The version stays 1.3.0 (not yet released), by the owner's decision.

## Non-goals

- `rem()`, `sign()`, trigonometric and exponential math functions.
- Indexed `env()` arguments (`env(name 1)`), namespaced `attr()` names.
- Adding `normal` to keyword enums or to properties not listed above.

## Capabilities

### New Capabilities
- `environment-and-attribute-values`: `env()` and `attr()` values.

### Modified Capabilities
- `math-functions`: `round()`, `mod()`, `abs()` (added requirement).
- `global-keywords`: `SetNormal()` removed from the "CSS-wide keywords on every declaration" and "Keywords and var() on shorthands" requirements; `normal` restricted to accepting properties; no CSS-wide keywords in value enums.

Both capabilities are introduced by the not-yet-archived `add-value-infrastructure` change, so that change must be archived before this one.

## Impact

`Base/Declaration`, `Base/Interfaces` (`AcceptInitials`, new `AcceptNormal`), `Values` (new types, enums, `MathValue`, `MathFunctions`, keyword enums), 13 declarations, `NumeralDeclaration`, `Content`, tests, README, `openspec/rules.md`. Breaking public API changes as listed above.
