## MODIFIED Requirements

### Requirement: RQ-05 Resolución servidor-side compartida
Query y Autocomplete MUST resolver columnas mediante una política compartida y una allowlist servidor-side.

#### Scenario: Fuente histórica autorizada
- **WHEN** un campo `distinct_values` es válido
- **THEN** se consulta la tabla acreditada para la plantilla explícita, restringida por `idPlantilla` y con dirección contrastada desde configuración; la modalidad Nuevo/Anexo/Relacionado no se interpreta como dirección

#### Scenario: Columna no autorizada
- **WHEN** la columna no pertenece a la allowlist defensiva
- **THEN** no se ejecuta la consulta
