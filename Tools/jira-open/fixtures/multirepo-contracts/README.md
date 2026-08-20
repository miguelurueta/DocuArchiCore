# Fixtures de contrato multi-repo

Estos fixtures son deterministas y no realizan llamadas de red. Las URLs bajo
`example.invalid` sólo describen la identidad autorizada; la suite las reemplaza en
memoria por repositorios bare temporales antes de probar Git.

| Contrato | Versión | Consumidor posterior |
|---|---:|---|
| `dependency-resolution` | `1.0` | Prompt 11 |
| `build-manifest` | `1` | Prompt 12 |
| `integration-validation-profile` | `1` | Prompt 12; el plan recibido se ejecuta en Prompt 13 |
| `validation-plan` | `1` | Prompts 13 y 14 |
| `validation-attestation` | `1` | Prompts 14 y 15 |

`repo-catalog.valid.json` representa exactamente los siete repositorios backend
requeridos más el Web opcional. Las muestras `invalid-*` deben producir un código
`OPSXJ_CONTRACT_*` y una siguiente acción legible. Ningún fixture contiene tokens,
rutas de usuario, fechas operativas ni respuestas crudas de GitHub.

La normalización ordena propiedades y colecciones no ordenadas, normaliza remotes y
SHA, y excluye metadatos volátiles/sensibles. Por ello, el orden incidental de
repositorios no altera el digest ni `validationUnitId`.
