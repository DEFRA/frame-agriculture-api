# Repository instructions

- Always check for applicable `.editorconfig` files before editing files and follow their formatting rules.
- Prefer `decimal` over `double` for numeric values and calculations. Use `double` only when required by an API without a decimal equivalent, keeping conversions local to that API call.
- Prefer full names over acronyms and abbreviations in identifiers, except for chemical symbols and formulas as specified below.
- When acronyms are used in identifiers, treat them as ordinary words and follow the identifier's casing convention; for example, write `Ipcc` instead of `IPCC` in PascalCase and `ipcc` at the start of a camelCase identifier. Preserve the casing of chemical symbols and formulas as specified below.
- Every acronym used must be defined in `DOMAIN_GLOSSARY.md`, including its full expansion and meaning in the domain.
- Use hyphens between words in endpoint paths, for example `/api/cover-crops/cover-crop-emissions`.
- Use plural nouns for endpoint resource paths.
- Name emissions using the structure `[Mitigated]<PathwayType>_<ChemicalFormula>`. Include the `Mitigated` prefix only when the emission is mitigated; omit it otherwise. Follow the prefix with the pathway type, such as `Direct`, `IndirectLeaching`, or `IndirectDeposition`, then the chemical formula separated by an underscore. For example, use `IndirectRedeposition_N2O_N` for an unmitigated emission and `MitigatedIndirectRedeposition_N2O_N` for a mitigated emission.
- Use chemical symbols or formulas rather than chemical names in identifiers. Separate each chemical symbol or formula from surrounding words with underscores, preserving its chemical casing and the existing casing of the surrounding words; for example, use `ManureManagement_CH4` instead of `ManureManagementMethane`, `Factor_N2O` instead of `FactorNitrousOxide`, and `NH3_ModelCoefficientUncertainty` instead of `AmmoniaModelCoefficientUncertainty`. Standalone formulas remain unchanged, for example `N2O`.

## Input and output values

- Prefer proportions over percentages for inputs and outputs; for example, represent 30% as `0.3m` rather than `30m`.