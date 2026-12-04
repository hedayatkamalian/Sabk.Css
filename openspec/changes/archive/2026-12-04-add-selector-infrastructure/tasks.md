## 1. Selectors

- [x] 1.1 Append `Nesting`, `Attribute` to `SelectorType` and `column` to `SelectorCombinatorTypes`; extend `ToSign`
- [x] 1.2 Add `AttributeMatchTypes`, `AttributeCaseTypes` and `Attributes/AttributeSelector`
- [x] 1.3 Add `AddClass`, `AddId`, `AddAttribute`, `AddPseudoClass`, `PseudoClasses`, `Selector.Nesting()`, `Selector.Attribute(...)`
- [x] 1.4 `Clone()` copies the combinator, compound parts and pseudo-classes

## 2. Rules

- [x] 2.1 Add `Rule.AddGroup` / `SelectorGroups`
- [x] 2.2 Add `Rule.AddNestedRule` / `NestedRules` with cycle detection

## 3. Pseudo-classes and pseudo-elements

- [x] 3.1 Append the new members to `SimplePseudoClassTypes`, `StringPseudoClassTypes`, `PseudoElementsTypes`
- [x] 3.2 Add `SelectorListPseudoClassTypes` and `SelectorListPseudoClass`
- [x] 3.3 Add `NthPseudoClass`
- [x] 3.4 Add `FunctionalPseudoElementTypes` and `FunctionalPseudoElement` (subclass of `PseudoElement`)

## 4. Tests, docs, version

- [x] 4.1 Add `Selectors/CompoundSelectorTests.cs` and `Rules/RuleGroupAndNestingTests.cs`
- [x] 4.2 Update README
- [x] 4.3 Update `openspec/rules.md` (§4.1, §4.2, §5, §6.6, §12)
- [x] 4.4 Bump version to 1.3.0
