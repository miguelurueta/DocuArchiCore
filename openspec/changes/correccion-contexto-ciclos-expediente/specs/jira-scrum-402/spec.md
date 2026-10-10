## ADDED Requirements

### Requirement: Ciclos contextualizados en el modelo de edición
El sistema MUST devolver en `GET /api/gestion-expedientes/{idExpediente}/edit-model` ciclos contextualizados con instrumentos visibles y MUST conservar sin confusión el `idCiclo` persistido del expediente.

#### Scenario: Expediente con instrumento y ciclo válidos
- **WHEN** el expediente referencia un instrumento autorizado y un ciclo configurado para el tipo de ese instrumento
- **THEN** `expediente.idInstrumento` y `expediente.idCiclo` coinciden con un elemento de `ciclos` identificado por `(idInstrumento, idCiclo)`
- **AND** el elemento contiene `idInstrumento > 0`, `idTipoInstrumento > 0` y `tipoInstrumento` no vacío

#### Scenario: Precarga distingue ciclo de tipo de instrumento
- **WHEN** `expediente.idCiclo` es diferente de `idTipoInstrumento`
- **THEN** el modelo conserva y permite seleccionar `expediente.idCiclo`
- **AND** nunca sustituye el ciclo persistido por `idTipoInstrumento`

#### Scenario: Contexto no autorizado o inconsistente
- **WHEN** el instrumento persistido no puede resolverse dentro del alcance autorizado o el ciclo no corresponde a su tipo
- **THEN** el sistema no fabrica identificadores ni expone contexto fuera de alcance
- **AND** responde mediante el error funcional o la capacidad de solo lectura definida para el modelo de edición

### Requirement: Contrato positivo de ciclos agregados
Todo elemento publicado en `ciclos` por los modelos de creación y edición MUST cumplir el contrato positivo completo de `CicloArchivoDto`.

#### Scenario: Validación del contrato serializado
- **WHEN** cualquiera de los dos endpoints responde exitosamente con uno o más ciclos
- **THEN** ningún ciclo contiene `idCiclo <= 0`, `idInstrumento <= 0`, `idTipoInstrumento <= 0`, `nombreCiclo` vacío o `tipoInstrumento` vacío
