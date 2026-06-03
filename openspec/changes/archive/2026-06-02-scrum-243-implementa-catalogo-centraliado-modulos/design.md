## Context

- Jira issue key: SCRUM-243
- Jira summary: IMPLEMENTA-CATALOGO-CENTRALIADO-MODULOS
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-243
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

Los modulos se registran y validan con nombres dispersos. Delete usa `GD_PRODUCCION`, `WORKFLOW` y `DA_CONSULTA_LIBRE`; almacenamiento workflow guarda `WORKFLOW`; reemplazo PDF acepta `ModuloRegistro` libre; radicacion usa `RADICACION`. Esta mezcla produce auditoria inconsistente, dificulta consultas por `MODULO_REGISTRO`, y hace riesgoso renombrar modulos porque algunos valores representan reglas de negocio.

SCRUM-243 debe separar dos conceptos:

- `sourceModule`: entrada funcional de Delete que activa reglas.
- `MODULO_REGISTRO`: valor de auditoria persistido en `logdocuarchi` u otros logs.

## Official Modules

Los modulos oficiales son:

| Oficial | Alias aceptados |
|---|---|
| `DOCUARCHI` | `DOCUARCHI`, `DA_CONSULTA_LIBRE`, `DOCUARCHI CONTENEDOR` |
| `WORKFLOW` | `WORKFLOW`, `Workflow`, `workflow`, `WORKFLOW DOCUMENTAL`, `WF` |
| `PRODUCCION` | `PRODUCCION`, `Produccion`, `produccion`, `GD_PRODUCCION`, `GD PRODUCCION`, `-GD PRODUCCION` |
| `RADICACION` | `RADICACION`, `Radicacion`, `radicacion`, `RADICACIÓN` |

La persistencia nueva debe guardar solo el valor oficial.

## Architecture

Crear una autoridad unica:

`MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs`

Contrato minimo:

```csharp
public static class AuditModuleCatalog
{
    public const string Docuarchi = "DOCUARCHI";
    public const string Workflow = "WORKFLOW";
    public const string Produccion = "PRODUCCION";
    public const string Radicacion = "RADICACION";

    public static bool TryNormalize(string? value, out string normalized);
    public static string NormalizeOrDefault(string? value, string defaultModule);
    public static bool IsOfficial(string? value);
    public static bool TryNormalizeDeleteSource(string? value, out string normalized);
    public static bool IsDeleteSourceAllowed(string? normalized);
}
```

Normalizacion obligatoria:

- `Trim`
- `ToUpperInvariant`
- remover acentos suficientes para `RADICACION`
- colapsar espacios internos
- soportar aliases legacy exactos
- rechazar valores invalidos cuando el valor fue enviado explicitamente

## Delete Semantics

Delete solo permite:

- `DOCUARCHI`
- `WORKFLOW`
- `PRODUCCION`

`RADICACION` no es `sourceModule` valido para Delete.

Equivalencias funcionales:

| Normalizado | Comportamiento legacy |
|---|---|
| `DOCUARCHI` | rama actual de `DA_CONSULTA_LIBRE` |
| `PRODUCCION` | rama actual de `GD_PRODUCCION` |
| `WORKFLOW` | rama actual de `WORKFLOW` |

Rutas a modificar:

- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs`
- `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/StorageDeleteRestrictionPipeline.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs`
- `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IWorkflowDeleteRelationResolver.cs`

Se pueden mantener propiedades legacy en `DeleteSourceModuleCatalog` para reducir cambios, pero deben devolver valores oficiales.

## logdocuarchi Persistence

Rutas a modificar:

- `MiApp.Repository/Repositorio/GestorDocumental/Common/Audit/ILogDocuarchiRepository.cs`
- `MiApp.Models/Models/GestorDocumental/Common/Audit/LogDocuarchiEntryModel.cs`
- `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteWriteRepository.cs`

Reglas:

- `LogDocuarchiRepository` es el cinturon de seguridad central.
- `BuildColumns` debe normalizar `model.ModuloRegistro` antes de agregar `MODULO_REGISTRO`.
- Valor vacio/null usa fallback `DOCUARCHI`.
- Valor invalido explicito debe fallar de forma controlada.
- Delete log no debe escribir `context.SourceModule.Trim()` directamente.

## Workflow Storage

Rutas a modificar:

- `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Workflow/WorkflowStorageLogBuilder.cs`
- `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/WorkflowStorageLogModel.cs`

Regla:

- Reemplazar literal `"WORKFLOW"` por `AuditModuleCatalog.Workflow`.
- No cambia comportamiento funcional.

## Reemplazo PDF

Rutas a revisar/modificar:

- `MiApp.Services/Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPdfService.cs`
- `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ReemplazoPdf/ReemplazarDocumentoPdfRequest.cs`
- `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs`

Reglas:

- `ModuloRegistro` no debe ser texto libre efectivo.
- `null` o vacio normaliza a `DOCUARCHI`.
- alias valido normaliza a oficial.
- invalido explicito falla con error controlado.
- no cambiar contrato HTTP.

## Radicacion

Rutas a revisar/modificar:

- `MiApp.Services/Service/Radicacion/Tramite/RegistroLogRespuestalBuilder.cs`
- `MiApp.Repository/Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs`

Regla:

- Aunque no escriba en `logdocuarchi`, debe normalizar `MODULO_REGISTRO` a `RADICACION` en `ra_log_respuesta_radicado`.

## Observability

Agregar logs estructurados en puntos donde se rechaza o normaliza modulo explicito:

- `requestId`, si existe
- `sourceModule`
- `moduloRegistroOriginal`
- `moduloRegistroNormalizado`
- `moduloOficial`
- `endpoint/flujo`
- `usuarioId`, si existe
- `idAlmacen` o `idDocumento`, si existe

No exponer stacktrace en respuestas.

## Restrictions

- No migrar datos historicos.
- No cambiar estructura de tabla.
- No cambiar endpoints, query params, AppResponses ni codigos de error.
- No relajar permisos.
- No tocar la logica SCRUM-238 de relacion workflow.
- No introducir SQL manual.
- No guardar aliases legacy en nueva auditoria.

## Test Strategy

Cobertura minima:

- `AuditModuleCatalogTests`
- `DeleteDocumentoControllerTests`
- `DeleteOwnershipRuleTests`
- `DeleteWorkflowStateRuleTests`
- `StorageDeleteWriteRepositoryTests`
- `LogDocuarchiRepositoryTests`
- `WorkflowStorageLogBuilderTests`
- `WorkflowStorageLogRepositoryTests`
- `ReemplazoPdfServiceTests`
- `RegistrarRadicacionEntranteRepositoryTransactionTests`

Ejecutar como minimo:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj -c Release --filter "AuditModuleCatalogTests|DeleteDocumentoControllerTests|DeleteOwnershipRuleTests|StorageDeleteWriteRepositoryTests|WorkflowStorageLogBuilderTests|WorkflowStorageLogRepositoryTests|ReemplazoPdfServiceTests|RegistrarRadicacionEntranteRepositoryTransactionTests"
```

## E2E Evidence

SCRUM-243 debe dejar evidencia E2E obligatoria porque el cambio cruza API, reglas funcionales y auditoria persistida.

Flujos minimos:

- `AlmacenamientoDocumental`: almacenamiento de documento workflow debe evidenciar `MODULO_REGISTRO=WORKFLOW`.
- `EliminarDocumento`: `sourceModule=GD_PRODUCCION` debe normalizar funcionalmente a `PRODUCCION`.
- `EliminarDocumento`: `sourceModule=DA_CONSULTA_LIBRE` debe normalizar funcionalmente a `DOCUARCHI`.
- `EliminarDocumento`: alias workflow (`Workflow`, `WF` o `WORKFLOW DOCUMENTAL`) debe normalizar a `WORKFLOW`.
- `EliminarDocumento`: `sourceModule=RADICACION` debe rechazarse sin ejecutar eliminacion.
- `EliminarDocumento`: documento relacionado a workflow desde otro modulo debe conservar las restricciones SCRUM-238.

La evidencia debe guardarse en:

- `Tools/e2e-agent/reports/`

Cada reporte debe incluir:

- request
- response
- modulo recibido
- modulo normalizado esperado
- resultado esperado
- resultado real
- observacion de datos semilla o carga manual si aplica

## Documentation

Crear:

- `Docs/GestorDocumental/Auditoria/SCRUM-243-Catalogo-Modulos-Auditoria.md`

Actualizar si aplica:

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-186-Arquitectura-LogdocuarchiWorkflow.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-186-Regresion-Legacy-LogdocuarchiWorkflow.md`

La documentacion tecnica existente que respalda los modulos tocados forma parte del alcance obligatorio, no es opcional. En integracion no deben quedar documentos recomendando valores legacy como canonicos.

Reglas documentales:

- Los ejemplos nuevos deben usar solo `DOCUARCHI`, `WORKFLOW`, `PRODUCCION` y `RADICACION`.
- `DA_CONSULTA_LIBRE`, `GD_PRODUCCION`, `GD PRODUCCION`, `-GD PRODUCCION`, `Workflow`, `workflow`, `WF` y `WORKFLOW DOCUMENTAL` solo pueden aparecer como aliases legacy aceptados.
- Las matrices de Delete deben explicar que `DOCUARCHI` conserva la semantica anterior de `DA_CONSULTA_LIBRE`.
- Las matrices de Delete deben explicar que `PRODUCCION` conserva la semantica anterior de `GD_PRODUCCION`.
- `RADICACION` debe documentarse como modulo oficial de auditoria/radicacion, pero invalido como `sourceModule` de Delete.
- Los documentos de `logdocuarchi` deben indicar que nuevas escrituras guardan solo valores oficiales y que historicos no se migran en SCRUM-243.
- Los documentos de Reemplazo PDF deben indicar que `ModuloRegistro` no es texto libre efectivo: null/vacio usa `DOCUARCHI`, alias valido se normaliza e invalido explicito se rechaza.
- Los documentos de Almacenamiento Workflow deben seguir mostrando `WORKFLOW` como modulo oficial y deben evitar variantes de casing.
- Los documentos de Radicacion deben mostrar `RADICACION` como modulo oficial y separado de las reglas funcionales de Delete.

## Residual Risk

Los datos historicos seguiran teniendo aliases anteriores. Reportes y consultas deben considerar convivencia historica hasta que exista un SCRUM separado de migracion de datos.
