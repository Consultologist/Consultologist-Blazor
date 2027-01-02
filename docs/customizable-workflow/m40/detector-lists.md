# The detector's lists for `health_findings`

Written 2027-01-02 in planning (`design-rulings.md`, R1018 and R1027). Plan 16 copies the closed
lists from here. Sources: Microsoft's public reference for Text Analytics for health, read
2027-01-02 (the pages "Supported Text Analytics for health entity categories", "Assertion
detection" and "Relation extraction"; the pages name no model version), and the six recordings
at model version `2023-12-01` in `detector-recordings/`. No service was called to write this.

Each word is written as `health_findings` holds it, in snake_case, with the service's own
spelling beside it. The service answers in PascalCase (`SymptomOrSign`) for a category, a
relation kind and a role, and in camelCase (`negativePossible`) for an assertion value.

## Closed lists (R234; R1027 keeps them closed)

The reference and the recordings agree on every one of these. A value outside a list is an
invalid reply.

### `category`, 36

All 36 are the reference's; the recordings hold 25 of them, marked *seen*.

| `health_findings` | The service's word | |
|---|---|---|
| `body_structure` | `BodyStructure` | seen |
| `age` | `Age` | seen |
| `ethnicity` | `Ethnicity` |  |
| `gender` | `Gender` | seen |
| `examination_name` | `ExaminationName` | seen |
| `allergen` | `Allergen` | seen |
| `course` | `Course` | seen |
| `date` | `Date` |  |
| `direction` | `Direction` | seen |
| `frequency` | `Frequency` | seen |
| `time` | `Time` | seen |
| `measurement_unit` | `MeasurementUnit` | seen |
| `measurement_value` | `MeasurementValue` | seen |
| `relational_operator` | `RelationalOperator` | seen |
| `variant` | `Variant` |  |
| `gene_or_protein` | `GeneOrProtein` | seen |
| `mutation_type` | `MutationType` |  |
| `expression` | `Expression` | seen |
| `administrative_event` | `AdministrativeEvent` | seen |
| `care_environment` | `CareEnvironment` |  |
| `healthcare_profession` | `HealthcareProfession` | seen |
| `diagnosis` | `Diagnosis` | seen |
| `symptom_or_sign` | `SymptomOrSign` | seen |
| `condition_qualifier` | `ConditionQualifier` | seen |
| `condition_scale` | `ConditionScale` | seen |
| `medication_class` | `MedicationClass` | seen |
| `medication_name` | `MedicationName` | seen |
| `dosage` | `Dosage` | seen |
| `medication_form` | `MedicationForm` |  |
| `medication_route` | `MedicationRoute` |  |
| `family_relation` | `FamilyRelation` | seen |
| `employment` | `Employment` |  |
| `living_status` | `LivingStatus` |  |
| `substance_use` | `SubstanceUse` |  |
| `substance_use_amount` | `SubstanceUseAmount` |  |
| `treatment_name` | `TreatmentName` | seen |

### The four assertions

The service leaves the default out; `health_findings` writes it (plan 16).

| Member | Values, the default first | The service's words |
|---|---|---|
| `certainty`, 5 | `positive`, `negative`, `positive_possible`, `negative_possible`, `neutral_possible` | `positive`, `negative`, `positivePossible`, `negativePossible`, `neutralPossible` |
| `conditionality`, 3 | `none`, `hypothetical`, `conditional` | the same words |
| `association`, 2 | `subject`, `other` | the same words |
| `temporality`, 3 | `current`, `past`, `future` | the same words |

Seen in the recordings: `negative`, `negativePossible`, `neutralPossible`; `conditional`,
`hypothetical`; `other`. No recording holds a temporality.

## Open members (R1027, changing R234 for these two)

A relation's `kind` and a member's `role` are **not** closed lists. Each is the service's word
in snake_case and is held to the id pattern (`^[a-z][a-z0-9_]*$`) and nothing more. The reason,
measured: the reference lists 37 relation kinds and does not list `BodySiteOfExamination`,
which the recordings hold; and no list of roles is published. A closed list would fail a job on
the first word it lacks.

What follows is for an author's information and for tests. It is no list the engine checks.

### Relation kinds known: 38

The reference's 37, and one seen only in the recordings. The recordings hold 23, marked *seen*.

| `kind` | The service's word | |
|---|---|---|
| `abbreviation` | `Abbreviation` |  |
| `amount_of_substance_use` | `AmountOfSubstanceUse` |  |
| `body_site_of_condition` | `BodySiteOfCondition` | seen |
| `body_site_of_examination` | `BodySiteOfExamination` | seen; not in the reference |
| `body_site_of_treatment` | `BodySiteOfTreatment` |  |
| `course_of_condition` | `CourseOfCondition` | seen |
| `course_of_examination` | `CourseOfExamination` | seen |
| `course_of_medication` | `CourseOfMedication` | seen |
| `course_of_treatment` | `CourseOfTreatment` | seen |
| `direction_of_body_structure` | `DirectionOfBodyStructure` | seen |
| `direction_of_condition` | `DirectionOfCondition` | seen |
| `direction_of_examination` | `DirectionOfExamination` |  |
| `direction_of_treatment` | `DirectionOfTreatment` | seen |
| `dosage_of_medication` | `DosageOfMedication` | seen |
| `examination_finds_condition` | `ExaminationFindsCondition` | seen |
| `expression_of_gene` | `ExpressionOfGene` | seen |
| `expression_of_variant` | `ExpressionOfVariant` |  |
| `form_of_medication` | `FormOfMedication` |  |
| `frequency_of_condition` | `FrequencyOfCondition` |  |
| `frequency_of_medication` | `FrequencyOfMedication` | seen |
| `frequency_of_substance_use` | `FrequencyOfSubstanceUse` |  |
| `frequency_of_treatment` | `FrequencyOfTreatment` |  |
| `mutation_type_of_gene` | `MutationTypeOfGene` |  |
| `mutation_type_of_variant` | `MutationTypeOfVariant` |  |
| `qualifier_of_condition` | `QualifierOfCondition` | seen |
| `relation_of_examination` | `RelationOfExamination` |  |
| `route_of_medication` | `RouteOfMedication` |  |
| `scale_of_condition` | `ScaleOfCondition` | seen |
| `time_of_condition` | `TimeOfCondition` | seen |
| `time_of_event` | `TimeOfEvent` | seen |
| `time_of_examination` | `TimeOfExamination` | seen |
| `time_of_medication` | `TimeOfMedication` | seen |
| `time_of_treatment` | `TimeOfTreatment` | seen |
| `unit_of_condition` | `UnitOfCondition` | seen |
| `unit_of_examination` | `UnitOfExamination` |  |
| `value_of_condition` | `ValueOfCondition` | seen |
| `value_of_examination` | `ValueOfExamination` | seen |
| `variant_of_gene` | `VariantOfGene` |  |

### Roles seen: 17

No list is published. These are the roles of the 23 kinds the recordings hold; the other
kinds have roles the recordings never show (the reference's own example gives `Route` for
`RouteOfMedication`).

`body_structure`, `condition`, `course`, `direction`, `dosage`, `event`, `examination`, `expression`, `frequency`, `gene`, `medication`, `qualifier`, `scale`, `time`, `treatment`, `unit`, `value`.
