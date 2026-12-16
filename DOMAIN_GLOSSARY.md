# Domain glossary

Shared terminology for the Frame Agriculture API, based on the chemical names, identifiers, units, and lookup fields currently used in the repository.

## Chemical names and formulas

Chemical formulas are case-sensitive. The plain-text formula column contains text suitable for string values, such as returned JSON values or display labels. It does not define C# variable or property names, and its inclusion here does not mean the API currently returns these strings. Formulas containing parentheses or charges, such as `CO(NH2)2` or `NH4+`, cannot be used directly as C# identifiers. Ionic charges are shown in the chemical formula column even where existing identifiers omit them.

| Chemical name | Chemical formula | Plain-text formula (string value) | Meaning in this repository |
| --- | --- | --- | --- |
| Nitrogen | N | `N` | Elemental nitrogen used to express nitrogen applied and nitrogen mass in emissions. |
| Dinitrogen (nitrogen gas) | N₂ | `N2` | Molecular nitrogen emitted from nitrogen transformations. |
| Ammonia | NH₃ | `NH3` | Ammonia emissions from fertiliser and manure. |
| Ammonium | NH₄⁺ | `NH4+` | Ammonium ion; distinct from ammonia. |
| Nitrous oxide | N₂O | `N2O` | Direct and indirect nitrous oxide emissions. |
| Nitric oxide (nitrogen monoxide) | NO | `NO` | Nitric oxide emissions. |
| Nitrate | NO₃⁻ | `NO3-` | Nitrate nitrogen lost through leaching. |
| Methane | CH₄ | `CH4` | Enteric fermentation, manure management, and crop-burning emissions. |
| Carbon | C | `C` | Carbon content in agricultural materials and model parameters. |
| Carbon monoxide | CO | `CO` | Crop-burning emission factor `EF_CO`. |
| Sulphur dioxide | SO₂ | `SO2` | Crop-burning emission factor `EF_SO2`. |
| Urea | CO(NH₂)₂ | `CO(NH2)2` | Fertiliser represented by the existing `Urea` enum member. |
| Ammonium nitrate | NH₄NO₃ | `NH4NO3` | Fertiliser represented by the existing `AmmoniumNitrate` enum member. |
| Ammonium sulphate | (NH₄)₂SO₄ | `(NH4)2SO4` | One of the fertilisers grouped under `AmmoniumSulphate_DiammoniumPhosphate`. |
| Diammonium phosphate | (NH₄)₂HPO₄ | `(NH4)2HPO4` | The other fertiliser grouped under `AmmoniumSulphate_DiammoniumPhosphate`. |

Existing enum member names are retained here for reference. For example, `"CO(NH2)2"` can be a string value in a response:

```json
{ "chemicalFormula": "CO(NH2)2" }
```

This is an illustrative response, not an existing API contract. For C# identifiers, follow the naming conventions below; the identifier notation in the nitrogen reporting table is separate from these formula strings.

## Nitrogen reporting notation

The suffix `-N` means that the quantity is expressed as the mass of nitrogen contained in the named substance. It is a reporting basis, not an additional atom in the chemical formula. For example, kg N₂O-N measures nitrogen mass, while kg N₂O measures the mass of the whole compound.

| Reporting name | Display notation | Identifier notation |
| --- | --- | --- |
| Nitrous oxide expressed as nitrogen | N₂O-N | `N2O_N` |
| Ammonia expressed as nitrogen | NH₃-N | `NH3_N` |
| Nitric oxide expressed as nitrogen | NO-N | `NO_N` |
| Nitrate expressed as nitrogen | NO₃-N | `NO3_N` |
| Dinitrogen expressed as nitrogen | N₂-N | `N2_N` |
| Nitrogen oxides expressed as nitrogen | NOₓ-N | `NOx_N` |
| Combined ammonia and nitrogen oxides expressed as nitrogen | (NH₃-N + NOₓ-N) | `NH3_N_And_NOx_N` |

Lookup fields may use compact legacy labels such as `N2ON`, `NH3N`, or `NOxN` for the same reporting notation.

## Mixtures and pollutant groups

These terms occur in the repository but do not identify a single chemical compound with a unique molecular formula.

| Name | Existing notation | Description |
| --- | --- | --- |
| Urea ammonium nitrate | `UreaAmmoniumNitrate` | Fertiliser mixture containing urea and ammonium nitrate in solution; no single formula. |
| Calcium ammonium nitrate | `CalciumAmmoniumNitrate` | Fertiliser mixture; no single formula for the product category. |
| Ammonium sulphate or diammonium phosphate | `AmmoniumSulphate_DiammoniumPhosphate` | Shared model category for two different compounds, whose formulas are listed above. |
| Other nitrogen-containing fertilisers, including blends | `Other_N_IncludingCompoundBlends` | Product category with variable composition; no single formula. |
| Nitrogen oxides | `NOx` | Group notation for nitrogen oxides, commonly nitric oxide (NO) and nitrogen dioxide (NO₂). |
| Non-methane volatile organic compounds | `NMVOC` | Group of organic compounds excluding methane; no single formula. |
| Particulate matter up to 2.5 micrometres | `PM2_5`, `ParticulateMatter2500NanoMet` | Particle-size category; no single formula. |
| Particulate matter up to 10 micrometres | `PM10`, `ParticulateMatter10000NanoMet` | Particle-size category; no single formula. |
| Total suspended particles | `TSP`, `TotalSuspendedParticles` | Particle category with variable composition; no single formula. |

## Naming conventions

Use chemical symbols or formulas in identifiers as specified in [AGENTS.md](AGENTS.md). Separate chemical notation from surrounding words with underscores, preserving its casing, for example `NH3_ReductionFactor` and `IndirectRedeposition_N2O_N`.