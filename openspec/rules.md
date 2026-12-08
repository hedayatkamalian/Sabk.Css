# RULES FOR AI COLLABORATION, ARCHITECTURE AND OpenSpec — Sabk.Css

## 1. Purpose
`Sabk.Css` is a **small, dependency-free .NET class library** that builds CSS in memory through a strongly-typed, fluent object model and renders it to text (or writes it to a `.css` file). It is published on nuget.org as the package `Sabk.Css`.

It is **not** an application: there is no host, no DI container, no database, no HTTP layer, no configuration. Everything in this file is shaped by that fact — the public API *is* the product, and the exact text the library emits is its contract.

Development is coordinated through **OpenSpec**. A single OpenSpec instance lives at the repository root (`openspec/`) and is the shared source of truth for human and AI collaboration.

---

## 2. Required Context
Before writing code, every developer and AI agent **must** read:

1. `openspec/rules.md` → architecture, structure, conventions and workflow (this file)
2. `openspec/specs/<capability>/spec.md` → canonical specs, if any exist for the area being touched
3. `openspec/changes/` → in-progress changes that may overlap with the work

This file is intentionally self-contained: unlike a full application, the library does not need separate architecture and design-guideline documents. If those are ever split out, this section must be updated to list them.

---

## 3. Tech Stack & Solution Layout

| Item | Value |
|---|---|
| Language / runtime | C# (`LangVersion` latest), library targets `netstandard2.0;net10.0`, `ImplicitUsings` and `Nullable` enabled |
| Library project | `src/Sabk.Css/Sabk.Css.csproj` — assembly, root namespace and package id `Sabk.Css` |
| Test project | `test/Sabk.Css.Tests/Sabk.Css.Tests.csproj` — `net10.0`, xUnit + Shouldly, references the library |
| Solution | `Sabk.Css.sln` (repository root) |
| Runtime dependencies | **None.** The library references only the BCL. |
| CI | `.github/workflows/ci.yml` — Build → Test → Pack on every push/PR to `main`; on a `v*` tag a `publish` job pushes the package and symbols to nuget.org via Trusted Publishing |
| License | MIT (`LICENSE`) |

Running tests locally requires the **.NET 10 SDK** (`dotnet test Sabk.Css.sln`).

Code must compile for **both** target frameworks: do not use APIs that are missing from `netstandard2.0` (for example `string.Contains(char)` overloads, `HashCode`, `Index`/`Range`, `init` accessors or records without a polyfill).

---

## 4. Architecture

### 4.1 Object model
The library is a tree of plain objects whose `ToString()` produces CSS. Each level only knows the level directly below it.

```
CssFile                         file name + ordered list of Rules; ToString() / Save(path)
 └─ Rule                        list of Selectors (+ comma-separated SelectorGroups)
     │                          + list of Declarations + NestedRules
     ├─ Selector                type (Tag/Id/Class/All/Nesting/Attribute) + name
     │   ├─ AttributeSelector    + compound parts (classes, ids, attributes)
     │   ├─ PseudoClass          + PseudoClasses + optional PseudoElement + Combinator
     │   └─ PseudoElement / FunctionalPseudoElement
     └─ Declaration             one CSS property + one ValueBase (+ !important)
         ├─ <Concrete property>  e.g. Color, Width, Display …   (Declarations/Definitions)
         └─ ShortHandBase        composes several longhands       (Declarations/Shorthands)
              └─ ValueBase       renders a single CSS value        (Values/…)
```

### 4.2 Rendering pipeline
- Rendering is **pull-based and lazy**: nothing is formatted until `ToString()` is called.
- `ValueBase.Value()` returns the textual CSS value; `ValueBase.ToString()` delegates to it.
- `Declaration.ToString()` → `"{property} : {value}{ !important};"`.
- Shorthands (`ShortHandBase` subclasses) compute their `Value` inside their `ToString()` override from their parts, then call `base.ToString()`.
- `Rule.ToString()` → concatenated selectors (each `AddGroup` chain appended after `, `), newline, `{`, newline, one declaration per line, each non-empty nested rule followed by a newline, `}`. A rule with no selectors renders as an empty string.
- `CssFile.ToString()` → each rule followed by a newline; `CssFile.Save(path)` writes it to `Path.Combine(path, FileName)`. This is the **only** I/O in the library.

### 4.3 Layers and dependency direction
```
Declarations  ──►  Values  ──►  Base
      └──────────────────────►  Base
```
- `Base` contains the abstractions and core model. It must not depend on concrete declarations, and should depend on `Values` only for the primitive value types it already uses (`SimpleValue`, and `VarValue` for `Declaration.SetVar`).
- `Values` contains value types, value enums and function enums. It must not depend on `Declarations`.
- `Declarations` contains the concrete CSS properties and the `AllDeclarations` registry. It may use everything else.
- Tests depend on the public API only.

---

## 5. Project Structure

```
src/Sabk.Css/
├── Base/                         Sabk.Css.Base
│   ├── CssFile.cs, Rule.cs, Selector.cs
│   ├── Attributes/               AttributeSelector
│   ├── Declaration.cs            base class of every property
│   ├── ShortHandBase.cs          base class of every shorthand
│   ├── ValueBase.cs, MixedValue.cs
│   ├── Extensions.cs             DashReplace, SpaceReplace, ToSign, declaration-list helpers
│   ├── Enums/                    CssProperties, LengthUnits, AngleUnits, TimeUnits,
│   │                             ResolutionUnits, SelectorType, SelectorCombinatorTypes,
│   │                             AttributeMatchTypes, AttributeCaseTypes
│   ├── Interfaces/               Accept<T>, AcceptFirstOrBoth<T1,T2>, AcceptInitials, AcceptNormal
│   └── Pseudo/                   pseudo-classes, pseudo-elements and their enums
├── Declarations/                 Sabk.Css.Declarations
│   ├── AllDeclarations.cs        static registry: one property per CSS declaration
│   ├── Definitions/<Group>/      longhand properties (Animations, Backgrounds, Borders, Color,
│   │                             Display, Flexes, Fonts, General, Grids, Interaction, Lists,
│   │                             Margins, Outlines, Paddings, Positions, Sizes, Texts/<Sub>,
│   │                             Transitions)
│   └── Shorthands/               Background, Font, Margin, Padding, Borders/…
└── Values/                       Sabk.Css.Values
    ├── Constants/<Group>/        keyword enums: <Property>Values (e.g. DisplayValues)
    ├── Functions/                function-name enums: <Area>Functions (e.g. TransformFunctions)
    ├── Mixed/                    MixedValue subclasses accepting more than one value kind
    └── Types/                    SimpleValue, NumeralValue, NumeralLengthValue, PercentValue,
                                  RgbColorValue, FontFamilyValue, FunctionValue<T>, DoubleValue,
                                  DimensionValue<TUnit> (AngleValue, TimeValue, ResolutionValue),
                                  FlexValue, MathValue, VarValue, EnvValue, AttrValue, ValueList

test/Sabk.Css.Tests/
├── GlobalUsings.cs
├── Base/, Rules/, Selectors/, Values/
└── Declarations/<Group>Tests.cs  one test class per declaration group
```

**Folder = namespace.** A file in `Declarations/Definitions/Texts/Transform/` declares `namespace Sabk.Css.Declarations.Definitions.Texts.Transform;`. New code must follow this; see §12 for the existing exceptions.

---

## 6. Core Concepts & Conventions

### 6.1 Declarations (CSS properties)
- One concrete class per CSS property, named after the property in PascalCase (`text-transform` → `TextTransform`).
- It inherits `Declaration` (or a shared intermediate base, see below) and passes the matching `CssProperties` member to the base constructor. The one exception is `CustomProperty`, which passes its normalized `--name` string.
- It exposes `SetValue(...)` overloads only for the value kinds that are valid for that property. Each typed overload is backed by an `Accept<T>` (or `AcceptFirstOrBoth<T1,T2>`) interface on the class.
- `SetValue` returns `Declaration` so calls can be chained (`.SetValue(...).SetImportant()`). Shorthands return their own type.
- Values are stored only through the protected `SetValueBase(...)` helpers. Do not assign `Value` directly except inside a shorthand's render step.
- Every declaration gets `SetInitial()`, `SetInherit()`, `SetUnset()`, `SetRevert()`, `SetRevertLayer()`, `SetVar(...)` and `SetImportant()` from `Declaration`; do not re-implement them.
- `normal` is not CSS-wide: only a property that accepts `normal` implements `AcceptNormal` with a `public Declaration SetNormal()` that returns `SetNormalBase()` (see `LineHeight`, `FontWeight`, `Gap`).

Reuse the shared intermediate bases instead of duplicating overloads:

| Base | Use for |
|---|---|
| `NumeralDeclaration` | properties that take a length / percent / number (margins, paddings, sizes, positions, `gap`, `letter-spacing`, …) |
| `ColorDeclaration` | properties that take a color (`color`, `*-color`) |
| `BorderXWidth`, `BorderXStyle`, `BorderXRadius` | per-side border longhands |
| `FourDirectionShortHand` | 1–4 value box shorthands (`margin`, `padding`) |
| `Transform(CssProperties)` | vendor-prefixed variants (`WebkitTransform`) |
| `TimeListDeclaration` | comma-separated `<time>` lists (`transition-duration/-delay`, `animation-duration/-delay`); pass `allowNegative: false` for durations |
| `TimingFunctionDeclaration` | easing keyword lists (`transition-timing-function`, `animation-timing-function`) |
| `GridLineDeclaration` | grid line placement (`grid-row-start/-end`, `grid-column-start/-end`) |

Shared validation and comma-list building for declarations lives in the internal `DeclarationValues` helper (`Declarations/Definitions/General`); use it instead of re-implementing range, identifier or list checks.

If a new property fits one of these, its class should be a constructor-only subclass (see `LetterSpacing`, `MarginTop`, `BorderTopWidth`).

### 6.2 Shorthands
- Inherit `ShortHandBase`.
- Hold their parts either as typed longhand properties (`Font.Size`, `Background.Color`) or as private fields set by `SetValue`.
- Build the value in a private `MakeValue()`/`MakeStyle()` and assign it to `Value` inside `ToString()` before calling `base.ToString()` — unless `OverrideValue` is set (by a CSS-wide keyword or `SetVar`), in which case render it instead (`Value = OverrideValue ?? MakeValue();`).
- The shorthand's own `SetValue`/`Set` methods call `ClearOverride()` so a later value replaces an earlier keyword.
- Empty parts must be skipped (use `JoinValues`, which drops null/empty values) so no double spaces are emitted.

### 6.3 Values
- Every value is a `ValueBase` with `Value()` returning the exact CSS text.
- Pick the most specific existing type: `NumeralLengthValue` (number + `LengthUnits`), `PercentValue`, `NumeralValue` (unitless), `RgbColorValue`, `FontFamilyValue`, `FunctionValue<TEnum>`, `DoubleValue`, `SimpleValue` (raw text).
- Other units: `AngleValue` (`deg`…), `TimeValue` (`s`, `ms`), `ResolutionValue` (`dpi`…), all `DimensionValue<TUnit>` with a unit enum in `Base/Enums`; `FlexValue` (`fr`).
- Expressions and lists: `MathValue` (`calc`, `min`, `max`, `clamp`, `round`, `mod`, `abs`), `VarValue` (`var(--x[, fallback])`), `EnvValue` (`env(name[, fallback])`), `AttrValue` (`attr(name[ type][, fallback])`), `ValueList.Comma/Space` for multi-value properties.
- CSS-wide keywords (`initial`, `inherit`, `unset`, `revert`, `revert-layer`) and `var()` are set through `Declaration` (`SetUnset()`, `SetVar(...)`, …); keyword enums must not contain them, and `normal` is set through `AcceptNormal.SetNormal()` (§6.1).
- New members of an existing enum are **appended**, so the numeric value of existing members never changes.
- `FunctionValue` renders `_` in function names as `-` (`linear_gradient` → `linear-gradient`).
- A value that may be one of several kinds is a `MixedValue` subclass in `Values/Mixed`, with one constructor per accepted kind.
- Prefer static factories already present (`NumeralLengthValue.Pixel/Point`, `PercentValue.Make`, `NumeralValue.Make`) and add new ones in the same style rather than new public constructors with ambiguous overloads.

### 6.4 Enum naming → CSS text
Enums are the main way keywords enter the library. The rendering rules are mechanical and must be respected:

| Enum member | Emitted CSS | Mechanism |
|---|---|---|
| `fit_content` | `fit-content` | `_` → `-` (`DashReplace`, applied by `SetValueBase(string)` by default) |
| `_webkit_transform` | `-webkit-transform` | leading `_` becomes the vendor-prefix dash |
| `first__baseline` | `first baseline` | `__` → space (`SpaceReplace`, call it explicitly before `SetValueBase`) |
| `@float` | `float` | C# keyword escaped with `@` |

- Keyword enums: `Values/Constants/<Group>/<Property>Values.cs`, members in lower snake_case exactly matching the CSS keyword.
- Function enums: `Values/Functions/<Area>Functions.cs`, used through `FunctionValue<TEnum>`.
- New properties must be added to `Base/Enums/CssProperties.cs` (lower snake_case, alphabetical position) if not already there.
- When a keyword contains a space, the declaration must call `.SpaceReplace()` (see `AlignItems`, `TextTransform`, `TextDecorationLine`).

### 6.5 The `AllDeclarations` registry
- Every public declaration and shorthand **must** have a static property in `Declarations/AllDeclarations.cs`, returning a **new instance on every access** (`{ get { return new X(); } }`) — never a cached/shared instance, because declarations are mutable.
- Exception: `CustomProperty` has no fixed name, so it is a static method, `AllDeclarations.CustomProperty(name)`, still returning a new instance per call.
- Keep entries grouped alphabetically by first letter, as the file already is.

### 6.6 Selectors, pseudo-classes and pseudo-elements
- Create selectors through the static factories `Selector.Id/Class/Tag/Attribute/Nesting` or `new Selector(name, SelectorType)`. Attribute selectors are created only through `Selector.Attribute(...)`; the public constructor throws for `SelectorType.Attribute`.
- Compound selectors add parts with `AddClass`, `AddId` and `AddAttribute` (`AttributeSelector`); parts render in insertion order after the type and name, then the pseudo-classes, then the pseudo-element, then the combinator.
- `AddPseudoClass` appends a pseudo-class; `SetPseudoClass` replaces all of them with one (`null` removes them all). `PseudoClass` returns the first.
- Pseudo-classes are `SimplePseudoClass`, `NumeralPseudoClass` (numeric argument), `StringPseudoClass` (string argument, e.g. `:lang`, `:dir`), `NthPseudoClass` (`an+b`, `odd`/`even`, `of S`) or `SelectorListPseudoClass` (`:is/:where/:has/:not` with a selector list, `:host()/:host-context()` with exactly one selector), each driven by its enum in `Base/Pseudo/Enums/Classes`. Pseudo-elements use `PseudoElement` with `PseudoElementsTypes`, or `FunctionalPseudoElement` (a `PseudoElement` subclass) with `FunctionalPseudoElementTypes`.
- Selector combinators are expressed with `SetCombinator(SelectorCombinatorTypes)` on the left-hand selector (including the column combinator `||`); selectors in a `Rule` are concatenated in order. Comma-separated selectors are added with `Rule.AddGroup(...)`; nested rules (CSS nesting with `&`) with `Rule.AddNestedRule(...)`.
- `Selector.Clone()` copies every part, including the combinator.

---

## 7. Recipe: Adding a New CSS Property
This is the most common change. A complete addition touches these places and nothing else:

1. **Property name** — ensure the member exists in `Base/Enums/CssProperties.cs`.
2. **Keyword values** (if any) — add `Values/Constants/<Group>/<Property>Values.cs` following §6.4.
3. **Function values** (if any) — add or extend an enum in `Values/Functions/`.
4. **Declaration** — add `Declarations/Definitions/<Group>/<Property>.cs` (or `Declarations/Shorthands/…` for a shorthand), reusing an intermediate base from §6.1 when possible, with an `Accept<T>` interface for each typed `SetValue`.
5. **Registry** — add the static property to `AllDeclarations`.
6. **Tests** — add `[Fact]`s to `test/Sabk.Css.Tests/Declarations/<Group>Tests.cs` covering every `SetValue` overload and every keyword with `_` / `__` in its name.
7. **Version** — bump the version per §10.

Use an existing sibling as the template (e.g. `LetterSpacing` for a numeral property, `TextTransform` for a keyword property, `Filter`/`Transform` for a function property, `Font`/`Background` for a composed shorthand).

---

## 8. Output Contract
The emitted text is the library's public contract. Consumers diff, cache and embed it.

- Declaration: `property : value;` — one space on each side of `:`, terminating `;`, optional ` !important` before `;`.
- Rule: selectors, `Environment.NewLine`, `{`, `Environment.NewLine`, each declaration followed by `Environment.NewLine`, `}`.
- File: each rule followed by `Environment.NewLine`.
- Numeric lengths are rounded to 2 decimal places.
- Every number is formatted with `CultureInfo.InvariantCulture` (`.` decimal separator, ASCII `-`), whatever the current culture is. Never format a number with a culture-sensitive `ToString()` or plain string interpolation.

Any change to separators, spacing, ordering, rounding, quoting or casing is a **behavioral, breaking change** and is always non-trivial (§9.1).

---

## 9. Development Workflow (OpenSpec)

### 9.1 Trivial, standard and non-trivial changes

**Trivial — no spec, existing tests must still pass:**
- typo fixes in non-public code, formatting, removal of unused `using`s or dead private code
- test-only changes that do not alter library behavior
- package/tooling version bumps in the test project

**Standard addition — no spec required, tests required (§11):**
- adding a new CSS property, keyword enum, keyword member, function enum or pseudo enum member that follows the §7 recipe exactly, with no change to `Base/` other than adding to `CssProperties`, and no change to existing output

**Non-trivial — spec required (`openspec/changes/<change-name>/`):**
- any change under `Base/` beyond adding an enum member (`Declaration`, `ShortHandBase`, `Rule`, `Selector`, `CssFile`, `ValueBase`, `Extensions`, interfaces)
- any change to the output contract (§8) or to existing rendered output
- any removal, rename or signature change of a public type or member (breaking API change)
- new value-type families, new abstractions, new intermediate bases, or new top-level folders
- adding a runtime dependency, changing the target framework, packaging or CI pipeline
- fixing one of the known issues in §12 when the fix changes output or public API

If you are unsure which category a change belongs to, treat it as non-trivial and ask (§13.3).

### 9.2 Steps for non-trivial changes
1. **Describe** — the change is described by a developer or AI via chat or CLI.
2. **Draft spec** — create `openspec/changes/<change-name>/` (proposal, tasks, delta specs) via `openspec propose` / the `openspec-propose` skill.
3. **Approval** — the human owner reviews and explicitly approves the spec (§13.4).
4. **Implementation** — code only what the spec defines, following this file.
5. **Validation** — build the solution, run all tests, review the diff.
6. **Archive & merge** — after the implementation is approved, run `openspec archive <change>` and merge. The current-state description lives in `openspec/specs/<capability>/spec.md`; archived changes under `openspec/changes/archive/` are immutable.

---

## 10. Versioning, Packaging & Public API
- The library follows **Semantic Versioning**. The version is set only in `src/Sabk.Css/Sabk.Css.csproj` (`Version`, `PackageVersion`, `AssemblyVersion`, `FileVersion` — keep all four equal).
  - Additive change (new property / value / overload) → minor bump.
  - Bug fix with no API change → patch bump.
  - Breaking change (§8 or removed/renamed public API) → requires explicit approval, bumps the major version and must be called out in the PR.
- Releasing:
  1. One-time setup — publishing uses nuget.org **Trusted Publishing** (GitHub OIDC); there is no long-lived API key:
     - On nuget.org → *Trusted Publishing*, add a policy: repository owner `hedayatkamalian`, repository `Sabk.Css`, workflow file `ci.yml` (file name only), environment empty.
     - Store the nuget.org **username** (profile name, not the e-mail) as the GitHub repository secret `NUGET_USER` (Settings → Secrets and variables → Actions).
     - A policy for a private repository starts as temporarily active for 7 days and becomes permanent after the first successful publish; if it lapses, restart the window on nuget.org.
  2. Bump the four version properties in the library project file and merge to `main` through a PR.
  3. Push a tag `v<version>` from the merged commit on `main`: `git tag v1.0.0 && git push origin v1.0.0`.
  4. The CI workflow builds, tests, checks that the tag matches the project version (it fails otherwise) and packs; then the separate `publish` job (the only job with `id-token: write`) exchanges the GitHub OIDC token for a one-hour nuget.org key with `NuGet/login` and pushes the `.nupkg` and `.snupkg` to nuget.org (`--skip-duplicate`, so re-running a tag is harmless). nuget.org then validates and indexes the package, which can take a few minutes up to an hour before it is installable.
  5. A published version cannot be overwritten or deleted, only unlisted on nuget.org. To fix a bad release, publish a new patch version.
- Every push and PR to `main` builds, tests and packs without publishing; the packages are kept as the `packages` workflow artifact.
- Package metadata (`PackageId`, description, tags, license, README, icon, repository URL, symbols) lives in the library project file. The repository `README.md` is packed into the package and is its nuget.org page. The package icon is `assets/icon.png` (128×128 PNG); `assets/icon.svg` is its source and `assets/icon-512.png` a large export, neither is packed.
- Everything `public` is API. Keep new helpers `private`/`protected` unless consumers need them.
- Do not change `RootNamespace`, `PackageId`, authorship or copyright metadata without approval.
- The library must stay free of third-party runtime dependencies.

---

## 11. Testing Requirements
- Framework: **xUnit** with **Shouldly** assertions (`actual.ShouldBe(expected)`). Do not introduce another assertion or mocking library.
- Location mirrors the library: `Declarations/<Group>Tests.cs`, `Values/…`, `Rules/RuleTests.cs`, `Selectors/SelectorTests.cs`, `Base/…`.
- Namespace: `Sabk.Css.Tests.<Folder>`; common namespaces are in `GlobalUsings.cs` — add to it only when a namespace is used across many test files.
- Naming: `<Subject>_Should_Has_Correct_Output` (or a descriptive `<Subject>_<Condition>_Should_<Result>`), matching the existing style.
- Each test asserts the **exact** emitted string, including `!important`, separators and newlines.
- Every standard or non-trivial change must add tests for each new or modified declaration/value, covering every `SetValue` overload and every keyword whose name contains `_` or `__`. Bug fixes must add a test that fails before the fix.
- A change is not complete — and a spec cannot be archived — while required tests are missing or any test fails.

---

## 12. Known Issues and Legacy Names
These exist in the codebase today. **Do not "fix" them silently as a side effect of other work** — most are public API or output changes and therefore non-trivial (§9.1). Raise them, and fix them only in a dedicated, approved change.

**Legacy names (keep as-is; they are public API / namespaces):**
`IPseudo` living in `IPseudoClass.cs`, `ZIndex` declaration living in `Values/Constants/Displays` (namespace `Sabk.Css.Values.Constants.Displays`) instead of `Declarations/Definitions`.
New type names use correct spelling.

**Known defects / debt:**
- Tests expect `\r\n` while the library emits `Environment.NewLine`; they pass only on Windows, so CI runs on `windows-latest`.
- `BorderRadius.Set(PercentValue topLeft, PercentValue topRight)` uses `topRight` twice.
- `RgbColorValue` does not reject invalid input; it appends `" invalid !"` to the output.

When a known issue is fixed, remove it from this list in the same change.

---

## 13. Behavioral Rules for AI Agents

### 13.1 General
- Read this file and any relevant specs/changes before any standard or non-trivial change.
- Check whether a spec already exists before creating a new one.
- Implement **exactly** what was asked or specified — no unrequested properties, refactors or renames.
- Do not modify files outside the scope of the change; a new property touches only the files listed in §7.
- Follow the existing patterns in §6 and copy the closest sibling rather than inventing a new shape.
- If a request would violate a rule in this file, warn the user, name the rule, and get explicit approval before continuing.
- If a request would materially change the architecture (§4), structure (§5) or conventions (§6), warn the user, get explicit approval, and update this file in the same change.

### 13.2 Code style
- File-scoped namespaces (`namespace X.Y;`), one public type per file, file name = type name.
- Rely on `ImplicitUsings`; do not add unused `using`s (e.g. `System.Linq`, `System.Threading.Tasks`).
- Respect nullable annotations; do not suppress warnings with `!` without reason.
- Fluent setters return the receiving object (or `Declaration`) so calls can chain.
- Keep classes small; a declaration is usually a constructor plus a few one-line `SetValue` overloads.

### 13.3 No comments in code
The codebase carries its intent in names, small types and the OpenSpec documents. AI agents **must not** add:
- XML documentation comments (`///`)
- comments that restate the code
- banner, section or step comments
- commented-out code

Exceptions: `//TODO:` markers for known follow-up work, and a one-line note recording a non-obvious external fact (e.g. a CSS spec or browser quirk) that the code cannot show. Longer rationale belongs in the change's `design.md`. Do not remove or rewrite existing comments in code you did not otherwise touch.

### 13.4 Approval before implementing a spec
Drafting a spec is not permission to build it. After drafting an OpenSpec change, the AI **must stop**, present the proposal, tasks and affected areas, and wait for explicit approval. Approval covers that spec's scope only; if implementation shows the spec is wrong or incomplete, stop, report, update the change and get approval again. Standard additions and trivial changes (§9.1) are outside this gate.

### 13.5 Clarification and authority
- If instructions are unclear, pause and ask.
- Humans have final decision-making authority.
- Discussions that lead to a design decision are summarized in the relevant OpenSpec change.

---

## 14. Commit & PR Policy
- Branches: `features/<short-name>` for additions, `bugs/<short-name>` for fixes, branched from `main`; changes reach `main` through pull requests.
- Commit messages follow the existing style: one line per item, prefixed with a tag such as `#ADD`, `#UPDATE`, `#FIX` (e.g. `#ADD text-transform`).
- For non-trivial changes, reference the OpenSpec change (`openspec/changes/<change-name>/`) in the commit body and PR description.
- PRs that change output or public API must say so explicitly in the description, together with the version bump.

---

## 15. Documentation
Keep `README.md` up to date whenever a change affects usage, supported properties, the output contract, setup or the development workflow. When a change alters anything described in this file, update this file in the same change.

---

## Remember
- This is a **library**: the public API and the exact emitted CSS are the contract — never change them implicitly.
- New CSS property → follow §7 exactly, register it in `AllDeclarations`, add tests.
- Anything touching `Base/`, output format or public signatures needs an approved spec first (§9.1, §13.4).
- No comments, no new dependencies, no silent fixes of §12 items.
