## Why

The library covers about 91 CSS properties. `develope-step.md` §2 lists the longhands that are missing, and the most used ones (flex and box alignment, grid line placement, transitions, animations, outline, `cursor`, `visibility`, `aspect-ratio`) are needed before the shorthands and the at-rules. Several of them share the same value shape (comma lists of `<time>`, easing keywords, grid lines). The rules (§9.1) count new intermediate bases as non-trivial, so this change records them.

## What Changes

- 36 new longhand declarations, each registered in `AllDeclarations`:
  - flex and box alignment: `flex-grow`, `flex-shrink`, `flex-basis`, `order`, `align-content`, `align-self`, `justify-self`, `row-gap`, `column-gap`;
  - grid: `grid-auto-flow`, `grid-row-start`, `grid-row-end`, `grid-column-start`, `grid-column-end`;
  - transitions: `transition-property`, `transition-duration`, `transition-delay`, `transition-timing-function`, `transition-behavior`;
  - animations: `animation-name`, `animation-duration`, `animation-delay`, `animation-timing-function`, `animation-iteration-count`, `animation-direction`, `animation-fill-mode`, `animation-play-state`, `animation-composition`, `animation-timeline`;
  - outline and UI: `outline-color`, `outline-style`, `outline-width`, `outline-offset`, `cursor`, `visibility`, `aspect-ratio`.
- New keyword enums: `AlignContentValues`, `AlignSelfValues`, `JustifySelfValues`, `FlexBasisValues`, `GridAutoFlowValues`, `TimingFunctionValues`, `AnimationDirectionValues`, `AnimationFillModeValues`, `AnimationPlayStateValues`, `AnimationCompositionValues`, `TransitionBehaviorValues`, `OutlineStyleValues`, `CursorValues`, `VisibilityValues`.
- New public intermediate bases: `TimeListDeclaration` (a `<time>` or a comma list of them, with an `allowNegative` flag that is `false` for durations), `TimingFunctionDeclaration` (an easing keyword or a comma list of them), `GridLineDeclaration` (line number, line name, `span`, `auto`).
- New internal helper `DeclarationValues`: keyword rendering, comma-list building (rejects null, null items and empty lists), identifier validation with reserved words (`none`, `default` and the CSS-wide keywords, plus `auto` and `span` for grid line names), dashed-identifier validation, and finite, non-negative or positive number checks.
- `CssProperties` gains `animation_composition`, `animation_timeline`, `aspect_ratio`, `justify_self`, `row_gap`, `transition_behavior` in **alphabetical position** (§6.4), by the owner's decision. **BREAKING (binary):** the numeric value of the existing members after each insertion point changes. Consumers that store or compare the numeric value of a `CssProperties` member, or that run against the new assembly without recompiling, are affected. Emitted CSS does not change.
- `normal` is set only through `SetNormal()`, including on comma-list properties (`animation-direction`, `transition-behavior`), so `normal` cannot be an item of a list (owner's decision).
- Version 1.4.0. README and `openspec/rules.md` (§5 folders, §6.1 bases table) are updated.

## Non-goals

- Shorthands (`flex`, `flex-flow`, `place-*`, `grid*`, `outline`, `transition`, `animation`).
- Value types for complex syntaxes: `box-shadow`, `grid-template-*`, `grid-auto-rows/columns`, `cubic-bezier()`, `steps()`, `linear()`, `cursor: url()`, `scroll()`/`view()` timelines. These are listed with their problem in `develope-step.md` §2.1 and need their own change.

## Capabilities

### New Capabilities
- `box-alignment-properties`: flex item sizing, order, box alignment and gaps.
- `grid-line-properties`: grid auto-flow and line placement.
- `transition-and-animation-properties`: transition and animation longhands and their shared bases.
- `outline-and-ui-properties`: outline longhands, `cursor`, `visibility`, `aspect-ratio`.

## Impact

`Base/Enums/CssProperties`, new folders `Declarations/Definitions/{Animations,Grids,Interaction,Outlines,Transitions}` and `Values/Constants/{Animations,Grids,Interaction,Outlines,Transitions}`, `Declarations/Definitions/General` (new bases and helper), `AllDeclarations`, tests, README, `openspec/rules.md`, version 1.4.0.
