## ADDED Requirements

### Requirement: Ciclos contextualizados en el modelo de creación
El sistema MUST devolver en `GET /api/gestion-expedientes/create-model` únicamente ciclos asociados a instrumentos visibles para el usuario y cada elemento MUST contener `idCiclo`, `nombreCiclo`, `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento` válidos.

#### Scenario: Ciclo contextualizado correctamente
- **WHEN** un instrumento visible tiene ciclos configurados para su tipo
- **THEN** cada ciclo retornado contiene `idCiclo > 0`, `idInstrumento > 0`, `idTipoInstrumento > 0`, `nombreCiclo` no vacío y `tipoInstrumento` no vacío
- **AND** `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento` corresponden al mismo instrumento visible

#### Scenario: Mismo ciclo aplicable a varios instrumentos
- **WHEN** dos instrumentos visibles comparten el mismo tipo y por ello el mismo ciclo configurado
- **THEN** la respuesta contiene un elemento contextualizado por cada instrumento
- **AND** la identidad funcional de cada elemento es la pareja `(idInstrumento, idCiclo)`

#### Scenario: Instrumento sin ciclos configurados
- **WHEN** un instrumento visible no tiene ciclos configurados para su tipo
- **THEN** el sistema no inventa ciclos ni identificadores para ese instrumento

#### Scenario: Ausencia de instrumentos visibles
- **WHEN** el usuario no tiene instrumentos visibles
- **THEN** `ciclos` e `instrumentosIniciales` son colecciones vacías y la respuesta no contiene identificadores sintéticos

### Requirement: Correspondencia legacy sin ambigüedad por nombre
La asociación de ciclos MUST conservar la regla funcional legacy que filtra ciclos por el tipo resuelto del instrumento y MUST NOT resolver la relación únicamente por el nombre del ciclo.

#### Scenario: Instrumento TRD o TVD
- **WHEN** se compone el modelo de creación para un instrumento TRD o TVD
- **THEN** sólo se incluyen los ciclos configurados para el tipo real de ese instrumento
- **AND** `idTipoInstrumento` no se utiliza como sustituto de `idCiclo`
