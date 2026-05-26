## Context

- Jira issue key: SCRUM-220
- Jira summary: IMPLEMENTACION-TEST-DOCUMENTACION-ALIMINA-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-220

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Se requiere incorporar una nueva restriccion de eliminacion documental basada en inventario/radicado (logica legacy), sin romper reglas actuales del Restriction Pipeline ni introducir ambiguedad funcional.

La validacion debe bloquear eliminacion cuando el documento de gabinete esta ligado a un registro de inventario con radicado, excepto cuando el usuario tiene permiso master de eliminacion en ese gabinete.

## Existing Behavior (Must Keep)

1. `DeleteSourceModuleCatalog` solo admite `GD_PRODUCCION`.
2. `DeleteOwnershipRule` mantiene comportamiento actual y no debe cambiar su logica existente.
3. `DeleteWorkflowStateRule` bloquea documentos con workflow activo (`IdTareaWorkflow > 0`).
4. `DeleteExpedienteStateRule` bloquea expediente cerrado/inactivo.
5. `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule` mantienen sus bloqueos actuales.
6. Contratos API/AppResponses sin cambios incompatibles.

## Scope

### In Scope

1. Agregar regla de validacion `DeleteRadicadoInventarioRule` en pipeline.
2. Extender provider/repository para resolver:
- `MASTER_ELIMINAR_REGISTRO` por usuario+gabinete.
- `ID_INVENTARIO_DOCUMENTAL` en tabla del gabinete por `ID`.
- `RADICADO_DOCUMENTO` por `ID_REGISTRO_PRODUCION_DOCUMENTAL`.
3. Definir orden de ejecucion sin solape ambiguo con reglas actuales.
4. Agregar/actualizar pruebas unitarias e integracion de la nueva regla.
5. Actualizar documentacion tecnica SCRUM-216 con la nueva restriccion.

### Out of Scope

1. Cambiar contratos del endpoint delete.
2. Ejecutar side-effects de actualizacion en etapa de validacion.
3. Redisenar reglas existentes o modificar su semantica.

## Functional Design

### Rule Name

- `DeleteRadicadoInventarioRule`
- `Order = 45`
- `Code = DELETE_RADICADO_INVENTORY_BLOCKED`

### Applicability

- Solo aplica para `SourceModule = GD_PRODUCCION`.
- Para otros modulos, retorna `Allow()`.

### Decision Flow

1. Si `context` o `context.Snapshot` es nulo: `Allow()`.
2. Si `context.Snapshot.IdTareaWorkflow > 0`: `Allow()` para evitar doble causal con `DeleteWorkflowStateRule`.
3. Resolver `hasMasterDelete` por usuario+gabinete.
4. Si `hasMasterDelete = true`: `Allow()`.
5. Resolver `idInventario` desde tabla de gabinete (`ID_INVENTARIO_DOCUMENTAL`).
6. Si `idInventario` nulo o <= 0: `Allow()`.
7. Resolver `radicado` desde `registro_producion_documental.RADICADO_DOCUMENTO`.
8. Si `radicado` tiene valor no vacio: `Block(DELETE_RADICADO_INVENTORY_BLOCKED)`.
9. Si no hay radicado: `Allow()`.

## Compatibility and Ambiguity Controls

1. No modificar `DeleteOwnershipRule` actual.
2. No usar `logdocuarchi` como fuente de verdad para esta restriccion.
3. No ejecutar `UPDATE` en validacion (sin side-effects).
4. Delegar bloqueo de workflow activo exclusivamente a `DeleteWorkflowStateRule`.
5. Mantener mapping de bloqueos en `EliminarDocumentoUseCase` con estado `business` para el nuevo codigo.

## Architecture and Reuse

### Files to Edit

1. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs` (nuevo)
2. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`
3. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`
4. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs` (mapeo code->status)
5. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Program.cs` (registro DI de regla)

### Data Access Constraints

1. Obligatorio `DapperCrudEngine + QueryOptions`.
2. Sin SQL manual inseguro ni concatenacion no validada.
3. `nombreGabinete` validado con regex de identificador SQL antes de usarlo como `TableName`.

## Testing Strategy

1. Caso master delete habilitado -> allow.
2. Caso sin master + inventario sin radicado -> allow.
3. Caso sin master + inventario con radicado -> block con `DELETE_RADICADO_INVENTORY_BLOCKED`.
4. Caso workflow activo -> esta regla allow (bloqueo lo cubre regla workflow).
5. Caso sourceModule distinto -> allow.
6. Caso error repository/provider -> error controlado sin stacktrace expuesto.
7. Verificacion de no regresion en reglas existentes.

## Documentation Update (Mandatory)

Actualizar:

- `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`

Agregar:

1. Descripcion de `DeleteRadicadoInventarioRule`.
2. Matriz de coexistencia con `DeleteWorkflowStateRule`, `DeleteOwnershipRule`, `DeleteExpedienteStateRule`.
3. Fuente de verdad de datos (`gabinete` + `registro_producion_documental`).
4. Justificacion de no side-effects en fase de validacion.

## Technical Documentation Detail (Required Depth)

La actualizacion documental en SCRUM-216 debe incluir, como minimo, las siguientes secciones con nivel operativo:

1. Objetivo y alcance de la nueva regla:
- Que problema resuelve.
- Que modulos cubre y cuales no.
- Que comportamientos legacy se migran y cuales se descartan.

2. Contrato funcional de la regla:
- `Order`, `Code`, condicion de aplicabilidad por `SourceModule`.
- Inputs requeridos (`idAlmacen`, `nombreGabinete`, `usuarioId`, `defaultDbAlias`).
- Resultado esperado por rama (allow/block).

3. Secuencia de validacion (paso a paso):
- Secuencia textual tipo request -> pipeline -> rule -> provider -> repository -> decision.
- Punto exacto donde se evita ambiguedad con `DeleteWorkflowStateRule`.
- Punto exacto donde se aplica bypass por `MASTER_ELIMINAR_REGISTRO`.

4. Matriz de decisiones:
- Tabla por escenario con columnas: `SourceModule`, `WorkflowActivo`, `MasterDelete`, `IdInventario`, `Radicado`, `Decision`, `Code`.
- Debe cubrir al menos 10 escenarios (positivos, negativos y bordes).

5. Matriz de coexistencia de reglas:
- Cruce explicito con `DeleteOwnershipRule`, `DeleteWorkflowStateRule`, `DeleteExpedienteStateRule`, `DeleteSignedDocumentRule`, `DeleteSignedVersionsRule`.
- Para cada cruce: posible solape, control aplicado, resultado esperado.

6. Fuente de verdad y consultas:
- Tabla del gabinete para `ID_INVENTARIO_DOCUMENTAL`.
- `registro_producion_documental` para `RADICADO_DOCUMENTO`.
- `permisos_usuarios_gabinetes` para `MASTER_ELIMINAR_REGISTRO`.
- Regla expresa: no usar `logdocuarchi` como source-of-truth para esta validacion.

7. Seguridad y hardening:
- Validacion de `nombreGabinete` como identificador SQL.
- Restriccion de operaciones a lectura durante validacion.
- Manejo de errores controlado sin stacktrace expuesto.

8. Observabilidad:
- Campos minimos de log: `requestId`, `sourceModule`, `nombreGabinete`, `idAlmacen`, `usuarioId`, `hasMasterDelete`, `idInventario`, `radicadoPresent`, `decision`.
- Ejemplos de mensajes esperados para allow/block/error.

9. Pruebas y evidencia:
- Casos unitarios e integracion ejecutados para la regla.
- Evidencia de no-regresion sobre reglas existentes.
- Resultado de `dotnet build` y `dotnet test` con fecha de corrida.

10. Riesgos residuales y supuestos:
- Documentos historicos sin inventario.
- Datos incompletos o inconsistentes en gabinetes legacy.
- Impacto esperado y mitigaciones.

## Validation Command

- `openspec validate scrum-220-implementacion-test-documentacion-alimin --strict`
