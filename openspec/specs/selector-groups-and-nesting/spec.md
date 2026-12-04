# selector-groups-and-nesting Specification

## Purpose
How a rule renders comma-separated selector groups and nested rules.
## Requirements
### Requirement: Comma-separated selector groups
`SelectorGroups` and `NestedRules` SHALL be read-only views, so items are only added through `AddGroup` and `AddNestedRule`. `Rule.AddGroup(params Selector[])` SHALL add a complex selector whose selectors are concatenated like `Rule.Selectors`. The rule's selector text SHALL be the non-empty chains (`Selectors` first, then each group in order) joined with `, `. An empty array SHALL throw `ArgumentException`; a null selector SHALL throw `ArgumentNullException`. A rule without groups SHALL render exactly as before.

#### Scenario: h1, h2
- **WHEN** `new Rule(Selector.Tag("h1"), color red).AddGroup(Selector.Tag("h2")).ToString()` is called
- **THEN** it returns `h1, h2` + NL + `{` + NL + `color : red;` + NL + `}`

### Requirement: Nested rules
`Rule.AddNestedRule(Rule)` SHALL add a rule that renders inside the block after the declarations, each non-empty nested rule followed by `Environment.NewLine`. Adding the rule itself, or a rule that already contains it at any depth, SHALL throw `ArgumentException`; null SHALL throw `ArgumentNullException`.

#### Scenario: &:hover inside .button
- **WHEN** `.button { color : red; }` gets a nested rule `&:hover { color : blue; }`
- **THEN** it renders `.button` NL `{` NL `color : red;` NL `&:hover` NL `{` NL `color : blue;` NL `}` NL `}`

