## Context

- Jira issue key: SCRUM-221
- Jira summary: IMPLEMENTA-VALIDACION-USUARIO-PROPIETARIO-ELIMNAR-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-221

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Se requiere extender la validacion de ownership para delete documental en modulo WORKFLOW, manteniendo intacto el comportamiento actual de GD_PRODUCCION y evitando ambiguedades con reglas existentes del restriction pipeline.

La validacion debe usar como fuente de verdad de propietario la tabla real del gabinete (campo `USER` por `ID`) y no `logdocuarchi`.

## Existing Behavior (Must Keep)

1. Contrato API actual de delete sin cambios incompatibles.
2. `DeleteOwnershipRule` actual para GD_PRODUCCION se mantiene semanticamente igual.
3. `StorageDeleteRestrictionPipeline` conserva orden por `Order` y validacion runtime.
4. `DeleteWorkflowStateRule` mantiene su semantica actual.
5. Mapping AppResponses/meta.status actual se conserva.

## Scope

### In Scope

1. Habilitar `WORKFLOW` en catalogo de source modules.
2. Extender `DeleteOwnershipRule` con rama especifica para `WORKFLOW`.
3. Incorporar consultas para:
- `MASTER_ELIMINAR_REGISTRO` en `permisos_usuarios_gabinetes`.
- propietario (`USER`) en tabla dinamica del gabinete por `ID`.
4. Resolver login actual desde claim `login` y comparar con propietario (case-insensitive, trim).
5. Actualizar pruebas y documentacion tecnica/pruebas del paquete SCRUM-216 en StorageEngine.

### Out of Scope

1. Cambiar semantica de `DeleteWorkflowStateRule`.
2. Cambiar endpoint o AppResponses.
3. Introducir reglas nuevas no relacionadas con ownership WORKFLOW.
4. Ejecutar side-effects de datos durante validacion.

## Functional Design

### SourceModule Catalog

- `DeleteSourceModuleCatalog` debe aceptar:
  - `GD_PRODUCCION`
  - `WORKFLOW`

### Ownership Rule by Module

#### GD_PRODUCCION

- Se mantiene exactamente la logica existente basada en permiso actual (`GA_ELIMINA_DOCUMENTOS`).

#### WORKFLOW

1. Validar `sourceModule` normalizado = `WORKFLOW`.
2. Consultar `MASTER_ELIMINAR_REGISTRO` por (`usuarioId`, `nombreGabinete`).
3. Si master = 1 -> allow.
4. Si master = 0/null/sin fila -> resolver propietario real del documento en gabinete:
   - `SELECT USER FROM <gabinete> WHERE ID=@id` (via QueryOptions).
5. Resolver login actual desde claim `login`.
6. Normalizar ambos valores (trim + upper invariant).
7. Si login y propietario coinciden -> allow.
8. Si no coinciden o falta dato critico -> block `DELETE_FORBIDDEN_OWNER`.

## Source of Truth

### Allowed

1. `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO`
2. `<gabinete>.USER` por `ID = idAlmacen`

### Forbidden

1. `logdocuarchi` como verdad de ownership en WORKFLOW.
2. Owner enviado desde frontend como fuente primaria.

## Security and Data Access Constraints

1. Uso obligatorio de `DapperCrudEngine + QueryOptions`.
2. `nombreGabinete` debe validarse con regex de identificador SQL (`^[A-Za-z0-9_]+$`) antes de TableName dinamico.
3. Sin SQL manual inseguro.
4. Sin concatenacion no validada.

## Compatibility and Ambiguity Controls

1. Rama GD_PRODUCCION intacta en `DeleteOwnershipRule`.
2. Rama WORKFLOW aislada y explicita.
3. No aplicar ownership WORKFLOW a otros modulos.
4. Coexistencia con `DeleteWorkflowStateRule` sin modificar esta regla.

## Observability

Agregar logs estructurados con campos minimos:

- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- usuarioId
- login
- hasMasterDelete
- ownerResolved
- ownershipDecision

## Implementation Paths

### MiApp.Services

1. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs`
2. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`
3. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs`

### MiApp.Repository

1. `D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs`

### DocuArchi.Api

1. Verificacion de compatibilidad en:
`D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`

## Testing Strategy

Casos minimos:

1. WORKFLOW + master=1 -> allow.
2. WORKFLOW + master=0 + owner==login -> allow.
3. WORKFLOW + master=0 + owner!=login -> `DELETE_FORBIDDEN_OWNER`.
4. WORKFLOW + owner no encontrado -> bloqueo controlado.
5. WORKFLOW + login vacio -> bloqueo controlado.
6. GD_PRODUCCION -> sin cambios de comportamiento.
7. sourceModule invalido -> validacion en borde runtime/controller.

## Documentation Update (Mandatory)

Actualizar:

1. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`
2. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`

Crear paquete documental propio de SCRUM-221 siguiendo estructura existente de StorageEngine:

1. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Implementacion-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
2. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Pruebas-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
3. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Observabilidad-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
4. `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-221-Metadata.md`

Contenido obligatorio:

1. Extensión WORKFLOW de ownership.
2. Matriz de escenarios por modulo.
3. Coexistencia con `DeleteWorkflowStateRule`.
4. Fuente de verdad y decisiones de compatibilidad.
5. Evidencia de pruebas.

Detalle mínimo por archivo:

1. `...Implementacion...md`:
- objetivo, alcance y no-alcance
- rutas exactas de archivos modificados (Services/Repository/Api/tests/docs)
- flujo de decisión paso a paso
- índice de ejecución y prioridad (globales vs módulo, por `Order`)
- controles anti-ambigüedad

2. `...Pruebas...md`:
- matriz escenario -> resultado -> code/status esperado
- evidencia de ejecución (`dotnet build`, `dotnet test`)
- no-regresión explícita de `GD_PRODUCCION`

3. `...Observabilidad...md`:
- campos de log obligatorios
- eventos info/warn/error esperados en ownership WORKFLOW
- guía de troubleshooting por fallas de claim/login/owner/master

4. `...Metadata.md`:
- ticket, fecha, repos impactados
- PRs relacionados
- riesgos residuales y decisiones técnicas

## Validation Command

- `openspec validate scrum-221-implementa-validacion-usuario-propietari --strict`
