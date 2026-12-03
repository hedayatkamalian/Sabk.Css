## Context

All values render through `ValueBase.Value()`. Lengths are rounded to 2 decimals and every number is formatted with the invariant culture. Enums are the way keywords enter the library; existing enum members keep their numeric values.

## Decisions

- **Enum members are appended, not inserted.** `LengthUnits`, `CssColorValues` and `ColorFunctions` get their new members at the end so the numeric value of every existing member stays the same (consumers may have persisted them).
- **`DimensionValue<TUnit>`** is a new generic base (`Values/Types`) holding a `double` number and an enum unit, rendering `{round(number, 2)}{unit}` with the invariant culture. `AngleValue`, `TimeValue` and `ResolutionValue` derive from it and add static factories. `NumeralLengthValue` is **not** rebased on it, to leave its public shape untouched. `FlexValue` is a small standalone `ValueBase` (`fr` is the only flex unit).
- **Unit enums** (`AngleUnits`, `TimeUnits`, `ResolutionUnits`) live in `Base/Enums` next to `LengthUnits`. The `in` unit is written `@in`.
- **`MathValue`** is a standalone `ValueBase`, not a `FunctionValue<MathFunctions>`, because `calc()` separates operands with spaced operators while `min`/`max`/`clamp` separate arguments with `, `. Factories: `Calc(string expression)`, `Calc(ValueBase left, MathOperators op, ValueBase right)`, `Min(params ValueBase[])`, `Max(params ValueBase[])`, `Clamp(min, preferred, max)`. `Min`/`Max` with no values throw `ArgumentException`. `MathOperators` (`add`, `subtract`, `multiply`, `divide`) lives in `Values/Constants/General`.
- **Global keywords and `var()` on `Declaration`**: `var()` and the CSS-wide keywords are valid for every property, so they are methods of `Declaration` (`SetUnset`, `SetRevert`, `SetRevertLayer`, `SetVar(VarValue)`, `SetVar(string name)`). They are not added to `AcceptInitials`, so external implementers of that interface do not break. This makes `Base/Declaration` depend on `Values.Types.VarValue`, in addition to `SimpleValue`; rules §4.3 is updated to allow it.
- **Keywords on shorthands** (owner decision, review 3): shorthands rebuild `Value` in `ToString()`, which used to wipe out `SetInitial()`/`SetInherit()` and would wipe out the new keywords and `SetVar`. `Declaration` now keeps a `protected OverrideValue`, set by every keyword method and `SetVar`; shorthands render `OverrideValue ?? MakeValue()`, and their own `SetValue`/`Set` call the protected `ClearOverride()`. `Background` and `Font` parts are separate declarations, so setting a part does not clear the keyword. This also fixes the existing `SetInitial()`/`SetInherit()`/`SetNormal()` on shorthands.
- **Custom property names** are normalized: trimmed, and `--` is prepended when missing. The result must match `^--[A-Za-z0-9_\-\u0080-\uFFFF]+\z` (`\z`, not `$`, so a trailing newline is rejected), otherwise `ArgumentException` is thrown, so a name can never break out of the declaration (`;`, `}`, `)`, whitespace). `VarValue` uses the same normalization.
- **Argument checks**: `MathValue` throws `ArgumentNullException` for null operands and `ArgumentException` for an empty `Calc(string)` expression; `Declaration.SetVar(null)` throws `ArgumentNullException`. `ValueList` intentionally skips nulls, because it is meant for optional parts.
- **`AllDeclarations.CustomProperty(string name)`** is a static *method*, the one exception to "a static property per declaration" (rules §6.5), because a custom property has no fixed name. It still returns a new instance per call.
- **`ValueList`** has a private constructor and `Comma`/`Space` factories (params and `IEnumerable<ValueBase>` overloads); null values and values rendering an empty string are skipped.
- **`FunctionValue`** applies `DashReplace()` to the function name. CSS function names never contain `_`, so this cannot break a valid output.
- **`RgbColorValue`** accepts 3, 4, 6 or 8 hex digits, with or without `#`. The new `(byte red, byte green, byte blue, byte alpha)` constructor renders 8 digits.

## Risks / Trade-offs

- Rendered output changes for function names containing `_` and for 4- and 8-digit hex input. Both were invalid CSS before; accepted by the owner as a bug fix in a minor version.
- `MathValue` and `VarValue` take any `ValueBase`, so a nonsensical expression (for example a color inside `calc()`) still compiles. Typing the inside of `calc()` is out of scope.
