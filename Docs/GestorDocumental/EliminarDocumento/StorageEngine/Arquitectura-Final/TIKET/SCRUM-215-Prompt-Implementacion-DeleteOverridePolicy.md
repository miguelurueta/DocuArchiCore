# PROMPT IMPLEMENTACION - MATRIZ CENTRALIZADA DE OVERRIDES DE ELIMINACION DOCUMENTAL

SCRUM-215 - DeleteOverridePolicy + Authorization Matrix

(ENTERPRISE FINAL REFINADO - Centralized Override Policy + Runtime Validation + Auditability + E2E Restriction Coverage)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ROL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto Backend .NET + Maintainer Senior especialista en:

- Clean Architecture
- StorageEngineV2
- Restriction Pipelines
- Authorization Matrix
- Override Policy
- DapperCrudEngine
- QueryOptions
- Runtime Validation
- Observabilidad Enterprise
- Auditoria de permisos
- Sistemas documentales criticos
- Compatibilidad Frontend
- Compatibilidad E2E Agent

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OBJETIVO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Profesionalizar el sistema de overrides de eliminacion documental, sin romper el comportamiento funcional vigente.

Objetivos:

✔ centralizar decisiones de override reales
✔ eliminar logica dispersa de permisos especiales
✔ mantener compatibilidad funcional
✔ preservar ownership/autorizacion base existente
✔ preservar contrato HTTP y AppResponses
✔ facilitar auditoria
✔ facilitar pruebas unitarias, integracion y E2E
✔ facilitar extensibilidad futura

Resultado esperado:

Una unica autoridad para overrides reales:

IDeleteOverridePolicy

IMPORTANTE:

Override NO es lo mismo que autorizacion base.

Autorizacion base:
"¿El usuario normalmente puede eliminar este documento?"

Override:
"Existe un bloqueo especial, ¿este usuario puede saltarse ese bloqueo?"

Este SCRUM debe centralizar overrides reales sin romper ownership, permisos por gabinete ni reglas de modulo existentes.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CONTEXTO TECNICO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Revisar obligatoriamente:

DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/DeleteSourceModuleCatalog.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteOwnershipRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteDocuarchiGabinetePermissionRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteRadicadoInventarioRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedDocumentRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteSignedVersionsRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteWorkflowStateRule.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorCatalog.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Errors/DeleteErrorResponseFactory.cs

Docs/GestorDocumental/EliminarDocumento/StorageEngine/

Tools/e2e-agent/

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
RESTRICCIONES EXPLICITAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

NO incluir:

✘ correccion de DELETE_WORKFLOW_BLOCKED basada en logdocuarchi
✘ rediseno de mensajes tecnicos
✘ cambios endpoint HTTP
✘ cambios AppResponses
✘ cambios contratos frontend
✘ cambios en DeleteErrorResponseFactory salvo referencias/documentacion si son necesarias
✘ cambios en DeleteErrorCatalog salvo reutilizacion de constantes existentes
✘ refactor masivo de repositorios
✘ SQL manual nuevo
✘ cambio de semantica de ownership
✘ cambio de semantica de permisos DocuArchi por gabinete

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
MODULOS CANONICOS OBLIGATORIOS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Los valores oficiales internos y documentales son:

PRODUCCION
WORKFLOW
DOCUARCHI

PROHIBIDO usar como valores oficiales nuevos:

GD_PRODUCCION
DA_CONSULTA_LIBRE

Compatibilidad legacy:

GD_PRODUCCION debe seguir aceptandose unicamente como alias legacy de PRODUCCION.
DA_CONSULTA_LIBRE debe seguir aceptandose unicamente como alias legacy de DOCUARCHI.

Toda comparacion interna debe usar DeleteSourceModuleCatalog.TryNormalize.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLA ARQUITECTONICA PRINCIPAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Las reglas de restriccion deben detectar condiciones de negocio.

IDeleteOverridePolicy debe decidir unicamente si una restriccion bloqueante puede ser anulada por permisos especiales.

Permitido:

✔ la regla detecta documento firmado
✔ la regla pregunta a IDeleteOverridePolicy si DELETE_SIGNED_DOCUMENT_BLOCKED puede anularse
✔ la regla conserva el codigo de bloqueo si la policy deniega

Prohibido:

✘ que DeleteSignedDocumentRule consulte directamente gd.firma.master.elimina.documento
✘ que DeleteSignedVersionsRule consulte directamente gd.firma.master.elimina.documento
✘ que DeleteRadicadoInventarioRule consulte directamente MASTER_ELIMINAR_REGISTRO para override
✘ que la policy construya AppResponses
✘ que la policy construya AppError
✘ que la policy cambie HTTP status
✘ que la policy cambie mensajes de usuario
✘ que la policy cambie mensajes tecnicos
✘ que la policy cambie campos de error existentes

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ALCANCE QUIRURGICO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Adopcion obligatoria de IDeleteOverridePolicy en:

✔ DeleteRadicadoInventarioRule
✔ DeleteSignedDocumentRule
✔ DeleteSignedVersionsRule

Adopcion condicionada y segura:

DeleteOwnershipRule:
- NO mover completamente a IDeleteOverridePolicy.
- Preservar comportamiento actual de ownership.
- Preservar owner/login fallback en WORKFLOW.
- Preservar GA_ELIMINA_DOCUMENTOS para PRODUCCION si hace parte de autorizacion base.
- Si se extrae algo, debe ser hacia una politica separada y explicita de autorizacion, no hacia override.

DeleteDocuarchiGabinetePermissionRule:
- NO convertirla en override puro.
- Preservar resolucion de IdUsuarioDa, grupo DocuArchi, permiso por gabinete y master.
- Preservar campos de error existentes:
  - IdUsuarioDa
  - nombreGabinete
  - usuarioid
- Si se centraliza en el futuro, debe ser mediante IDeleteAuthorizationPolicy, no IDeleteOverridePolicy.

DeleteWorkflowStateRule:
- NO tocar logica workflow/logdocuarchi.
- DELETE_WORKFLOW_BLOCKED debe quedar en NeverOverride.
- Si existe permiso master, no debe anular DELETE_WORKFLOW_BLOCKED.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLA DB
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Todo nuevo acceso DB o acceso DB modificado debe usar abstracciones existentes.

Preferencia:

✔ IStorageDeleteRestrictionDataProvider
✔ repositorios existentes
✔ DapperCrudEngine
✔ QueryOptions

Prohibido:

✘ SQL manual nuevo
✘ ExecuteAsync directo nuevo
✘ QueryAsync directo nuevo
✘ concatenacion SQL
✘ interpolacion SQL

IMPORTANTE:

No reescribir repositorios fuera del alcance del SCRUM solo para cumplir esta regla.
Este SCRUM no debe convertirse en refactor masivo de infraestructura.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
UBICACION ESPERADA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Policy/

Archivos:

IDeleteOverridePolicy.cs
DeleteOverridePolicy.cs
DeleteRestrictionCode.cs
DeletePermissionCode.cs
DeleteOverrideDecision.cs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CONTRATO IDELETEOVERRIDEPOLICY
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

public interface IDeleteOverridePolicy
{
    Task<DeleteOverrideDecision> CanOverrideAsync(
        string ruleCode,
        StorageDeleteRestrictionContext context,
        CancellationToken cancellationToken = default);
}

Reglas:

✔ async obligatorio
✔ default deny
✔ no lanzar excepciones por validaciones de runtime
✔ ante error inesperado: deny + log error
✔ no construir AppResponses
✔ no construir AppError
✔ no conocer HTTP
✔ no cambiar mensajes de usuario
✔ no cambiar mensajes tecnicos

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DELETEOVERRIDEDECISION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

public sealed class DeleteOverrideDecision
{
    public bool Allowed { get; init; }

    public string RuleCode { get; init; } = string.Empty;

    public string SourceModule { get; init; } = string.Empty;

    public string? PermissionCode { get; init; }

    public string Reason { get; init; } = string.Empty;

    public static DeleteOverrideDecision Allow(
        string ruleCode,
        string sourceModule,
        string permissionCode,
        string reason)
        => new()
        {
            Allowed = true,
            RuleCode = ruleCode,
            SourceModule = sourceModule,
            PermissionCode = permissionCode,
            Reason = reason
        };

    public static DeleteOverrideDecision Deny(
        string ruleCode,
        string sourceModule,
        string reason)
        => new()
        {
            Allowed = false,
            RuleCode = ruleCode,
            SourceModule = sourceModule,
            PermissionCode = null,
            Reason = reason
        };
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DELETE RESTRICTION CODE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear constantes oficiales string.

NO usar enum porque existen codigos con guiones.

public static class DeleteRestrictionCode
{
    public const string DeleteNotFound = "DELETE_NOT_FOUND";
    public const string DeleteAlreadyRemoved = "DELETE_ALREADY_REMOVED";
    public const string SharedActive = "DEL-BIZ-SHARED-ACTIVE";
    public const string ProductionRadicadoActive = "DEL-BIZ-PRODUCTION-RADICADO-ACTIVE";
    public const string ForbiddenOwner = "DELETE_FORBIDDEN_OWNER";
    public const string WorkflowBlocked = "DELETE_WORKFLOW_BLOCKED";
    public const string RadicadoInventoryBlocked = "DELETE_RADICADO_INVENTORY_BLOCKED";
    public const string ExpedienteBlocked = "DELETE_EXPEDIENTE_BLOCKED";
    public const string SignedDocumentBlocked = "DELETE_SIGNED_DOCUMENT_BLOCKED";
    public const string SignedVersionsBlocked = "DELETE_SIGNED_VERSIONS_BLOCKED";
    public const string SnapshotInconsistent = "DELETE_SNAPSHOT_INCONSISTENT";
    public const string DbInconsistentState = "DELETE_DB_INCONSISTENT_STATE";
}

Regla:

Estos valores deben coincidir con DeleteErrorCatalog.
Prohibido crear codigos paralelos divergentes.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DELETE PERMISSION CODE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear constantes oficiales string.

public static class DeletePermissionCode
{
    public const string GdEliminaDocumentos = "GA_ELIMINA_DOCUMENTOS";
    public const string EliminarRegistro = "ELIMINAR_REGISTRO";
    public const string MasterEliminarRegistro = "MASTER_ELIMINAR_REGISTRO";
    public const string FirmaMasterEliminaDocumento = "gd.firma.master.elimina.documento";
}

Si el codigo real existente usa constantes como DocuArchiPermissionsGD o equivalentes,
DeletePermissionCode debe mapear a esas constantes, no duplicar valores inconsistentes.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
NEVER OVERRIDE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear en DeleteOverridePolicy una coleccion interna:

NeverOverride:

DELETE_NOT_FOUND
DELETE_ALREADY_REMOVED
DEL-BIZ-SHARED-ACTIVE
DEL-BIZ-PRODUCTION-RADICADO-ACTIVE
DELETE_WORKFLOW_BLOCKED
DELETE_EXPEDIENTE_BLOCKED
DELETE_SNAPSHOT_INCONSISTENT
DELETE_DB_INCONSISTENT_STATE

Regla:

Si ruleCode pertenece a NeverOverride:

→ Deny siempre

aunque el usuario tenga:

GA_ELIMINA_DOCUMENTOS
MASTER_ELIMINAR_REGISTRO
ELIMINAR_REGISTRO
gd.firma.master.elimina.documento

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
MATRIZ FUNCIONAL OFICIAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

| Restriccion | Codigo | Modulo | Permiso | Decision |
|---|---|---|---|---|
| Documento no existe | DELETE_NOT_FOUND | cualquiera | cualquiera | Deny |
| Ya eliminado | DELETE_ALREADY_REMOVED | cualquiera | cualquiera | Deny |
| Documento compartido activo | DEL-BIZ-SHARED-ACTIVE | cualquiera | cualquiera | Deny |
| Produccion + Radicado activo | DEL-BIZ-PRODUCTION-RADICADO-ACTIVE | PRODUCCION | cualquiera | Deny |
| Ownership | DELETE_FORBIDDEN_OWNER | PRODUCCION | GA_ELIMINA_DOCUMENTOS | Autorizacion base, no override |
| Ownership | DELETE_FORBIDDEN_OWNER | WORKFLOW | MASTER_ELIMINAR_REGISTRO | Autorizacion base, no override |
| Ownership | DELETE_FORBIDDEN_OWNER | WORKFLOW | owner login match | Autorizacion base, no override |
| Ownership | DELETE_FORBIDDEN_OWNER | DOCUARCHI | ELIMINAR_REGISTRO | Autorizacion base, no override |
| Ownership | DELETE_FORBIDDEN_OWNER | DOCUARCHI | MASTER_ELIMINAR_REGISTRO | Autorizacion base, no override |
| Workflow activo | DELETE_WORKFLOW_BLOCKED | cualquiera | cualquiera | Deny |
| Inventario/Radicado | DELETE_RADICADO_INVENTORY_BLOCKED | PRODUCCION | MASTER_ELIMINAR_REGISTRO | Allow |
| Expediente cerrado | DELETE_EXPEDIENTE_BLOCKED | cualquiera | cualquiera | Deny |
| Documento firmado | DELETE_SIGNED_DOCUMENT_BLOCKED | cualquiera | gd.firma.master.elimina.documento | Allow |
| Versiones firmadas | DELETE_SIGNED_VERSIONS_BLOCKED | cualquiera | gd.firma.master.elimina.documento | Allow |
| Snapshot inconsistente | DELETE_SNAPSHOT_INCONSISTENT | cualquiera | cualquiera | Deny |
| Estado DB inconsistente | DELETE_DB_INCONSISTENT_STATE | cualquiera | cualquiera | Deny |

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLAS DE DECISION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Orden obligatorio dentro de DeleteOverridePolicy:

1. Validar runtime input.
2. Normalizar sourceModule con DeleteSourceModuleCatalog.TryNormalize.
3. Si ruleCode esta vacio/null → Deny.
4. Si context es null → Deny.
5. Si requestId esta vacio/null → Deny.
6. Si sourceModule es invalido → Deny.
7. Si ruleCode ∈ NeverOverride → Deny.
8. Si ruleCode == DELETE_RADICADO_INVENTORY_BLOCKED:
   - sourceModule debe ser PRODUCCION.
   - permiso requerido: MASTER_ELIMINAR_REGISTRO.
   - si existe → Allow.
   - si no existe → Deny.
9. Si ruleCode == DELETE_SIGNED_DOCUMENT_BLOCKED:
   - permiso requerido: gd.firma.master.elimina.documento.
   - si existe → Allow.
   - si no existe → Deny.
10. Si ruleCode == DELETE_SIGNED_VERSIONS_BLOCKED:
   - permiso requerido: gd.firma.master.elimina.documento.
   - si existe → Allow.
   - si no existe → Deny.
11. Cualquier otro caso:
   - Deny.

DEFAULT:

DENY

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
VALIDACION RUNTIME OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

✔ ruleCode null
✔ ruleCode vacio
✔ ruleCode no catalogado
✔ sourceModule null
✔ sourceModule vacio
✔ sourceModule invalido
✔ context null
✔ usuario no resuelto si el permiso depende de usuario
✔ permissions null si se materializan permisos
✔ permissions inconsistentes
✔ requestId faltante
✔ nombreGabinete faltante si el permiso requiere gabinete
✔ idAlmacen invalido si el permiso requiere documento

Si falla:

✔ override denegado
✔ logging warning/error
✔ no excepcion hacia pipeline
✔ no AppResponses desde policy

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OBSERVABILIDAD OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs Information:

✔ override solicitado
✔ descriptor/matriz de override resuelta
✔ override permitido
✔ override denegado por default deny

Logs Warning:

✔ permiso faltante
✔ override rechazado
✔ sourceModule invalido
✔ ruleCode no catalogado
✔ requestId faltante
✔ contexto insuficiente

Logs Error:

✔ error autorizacion
✔ inconsistencia permisos
✔ excepcion inesperada dentro de policy

Campos obligatorios:

requestId
sourceModule
ruleCode
permissionCode
overrideRequested
overrideGranted
overrideDenied
decisionReason
usuarioId
idAlmacen
nombreGabinete
durationMs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ADOPCION EN REGLAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

DeleteRadicadoInventarioRule:

Antes:
- La regla consulta directamente MASTER_ELIMINAR_REGISTRO.

Despues:
- La regla detecta inventario/radicado.
- Si hay bloqueo, llama:
  IDeleteOverridePolicy.CanOverrideAsync(DELETE_RADICADO_INVENTORY_BLOCKED, context)
- Si Allowed = true → Allow.
- Si Allowed = false → Block DELETE_RADICADO_INVENTORY_BLOCKED.
- Preservar comportamiento que deja pasar workflow activo para que DeleteWorkflowStateRule sea quien bloquee.

DeleteSignedDocumentRule:

Antes:
- La regla consulta directamente permiso master de firma.

Despues:
- La regla detecta IsSignedDocument.
- Si hay bloqueo, llama:
  IDeleteOverridePolicy.CanOverrideAsync(DELETE_SIGNED_DOCUMENT_BLOCKED, context)
- Si Allowed = true → Allow.
- Si Allowed = false → Block DELETE_SIGNED_DOCUMENT_BLOCKED.

DeleteSignedVersionsRule:

Antes:
- La regla consulta directamente permiso master de firma.

Despues:
- La regla detecta SignedVersionsCount > 1.
- Si hay bloqueo, llama:
  IDeleteOverridePolicy.CanOverrideAsync(DELETE_SIGNED_VERSIONS_BLOCKED, context)
- Si Allowed = true → Allow.
- Si Allowed = false → Block DELETE_SIGNED_VERSIONS_BLOCKED.

DeleteOwnershipRule:

- Preservar comportamiento actual.
- No perder owner/login fallback de WORKFLOW.
- No convertir ownership en override sin contrato separado.
- Si se detecta duplicidad menor, documentarla como deuda o futura IDeleteAuthorizationPolicy.

DeleteDocuarchiGabinetePermissionRule:

- Preservar comportamiento actual.
- No mover resolucion de grupo/gabinete a override.
- No perder campos de error.
- No perder autorizacion con ELIMINAR_REGISTRO y MASTER_ELIMINAR_REGISTRO.

DeleteWorkflowStateRule:

- No tocar.
- DELETE_WORKFLOW_BLOCKED sigue siendo NeverOverride.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DI
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar:

services.AddScoped<IDeleteOverridePolicy, DeleteOverridePolicy>();

Ubicacion esperada:

DocuArchi.Api/Program.cs

La inyeccion debe ser minima y consistente con el resto de reglas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRUEBAS UNITARIAS OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear/Ajustar:

DeleteOverridePolicyTests.cs

Casos minimos:

1. context null → Deny.
2. ruleCode null → Deny.
3. ruleCode vacio → Deny.
4. ruleCode desconocido → Deny.
5. sourceModule null → Deny.
6. sourceModule vacio → Deny.
7. sourceModule invalido → Deny.
8. requestId faltante → Deny.
9. DELETE_NOT_FOUND con cualquier permiso → Deny.
10. DELETE_ALREADY_REMOVED con cualquier permiso → Deny.
11. DEL-BIZ-SHARED-ACTIVE con cualquier permiso → Deny.
12. DEL-BIZ-PRODUCTION-RADICADO-ACTIVE con cualquier permiso → Deny.
13. DELETE_WORKFLOW_BLOCKED con MASTER_ELIMINAR_REGISTRO → Deny.
14. DELETE_WORKFLOW_BLOCKED con gd.firma.master.elimina.documento → Deny.
15. DELETE_EXPEDIENTE_BLOCKED con MASTER_ELIMINAR_REGISTRO → Deny.
16. DELETE_EXPEDIENTE_BLOCKED con gd.firma.master.elimina.documento → Deny.
17. DELETE_SNAPSHOT_INCONSISTENT con cualquier permiso → Deny.
18. DELETE_DB_INCONSISTENT_STATE con cualquier permiso → Deny.
19. DELETE_RADICADO_INVENTORY_BLOCKED + PRODUCCION + MASTER_ELIMINAR_REGISTRO → Allow.
20. DELETE_RADICADO_INVENTORY_BLOCKED + DOCUARCHI + MASTER_ELIMINAR_REGISTRO → Deny.
21. DELETE_RADICADO_INVENTORY_BLOCKED + WORKFLOW + MASTER_ELIMINAR_REGISTRO → Deny.
22. DELETE_RADICADO_INVENTORY_BLOCKED + PRODUCCION sin permiso → Deny.
23. DELETE_SIGNED_DOCUMENT_BLOCKED + gd.firma.master.elimina.documento → Allow.
24. DELETE_SIGNED_DOCUMENT_BLOCKED + MASTER_ELIMINAR_REGISTRO → Deny.
25. DELETE_SIGNED_VERSIONS_BLOCKED + gd.firma.master.elimina.documento → Allow.
26. DELETE_SIGNED_VERSIONS_BLOCKED + MASTER_ELIMINAR_REGISTRO → Deny.
27. Alias GD_PRODUCCION normaliza a PRODUCCION y aplica regla equivalente.
28. Alias DA_CONSULTA_LIBRE normaliza a DOCUARCHI y aplica regla equivalente.
29. Default deny para cualquier combinacion no definida.
30. Excepcion interna del provider → Deny + log Error.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRUEBAS DE REGLAS OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ajustar tests existentes de:

DeleteRadicadoInventarioRuleTests
DeleteSignedDocumentRuleTests
DeleteSignedVersionsRuleTests
DeleteOwnershipRuleTests
DeleteDocuarchiGabinetePermissionRuleTests
DeleteWorkflowStateRuleTests

Validar:

✔ las reglas adoptadas llaman IDeleteOverridePolicy
✔ las reglas no consultan directamente permisos especiales movidos a policy
✔ las reglas preservan codigos de bloqueo existentes
✔ las reglas preservan fields existentes
✔ workflow activo sigue bloqueando por DELETE_WORKFLOW_BLOCKED
✔ ownership WORKFLOW por owner/login sigue permitiendo sin master
✔ DOCUARCHI con ELIMINAR_REGISTRO sigue permitiendo
✔ DOCUARCHI con MASTER_ELIMINAR_REGISTRO sigue permitiendo
✔ DOCUARCHI sin IdUsuarioDa sigue bloqueando con field IdUsuarioDa
✔ permiso DocuArchi faltante sigue bloqueando con field nombreGabinete

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
MATRIZ COMPLETA OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear test:

DeleteOverridePolicyMatrixTests.cs

Debe cubrir:

Regla × Permiso × SourceModule

SourceModule:

PRODUCCION
WORKFLOW
DOCUARCHI
GD_PRODUCCION alias legacy
DA_CONSULTA_LIBRE alias legacy
RADICACION invalido

Permisos:

ninguno
GA_ELIMINA_DOCUMENTOS
ELIMINAR_REGISTRO
MASTER_ELIMINAR_REGISTRO
gd.firma.master.elimina.documento

Reglas:

DELETE_NOT_FOUND
DELETE_ALREADY_REMOVED
DEL-BIZ-SHARED-ACTIVE
DEL-BIZ-PRODUCTION-RADICADO-ACTIVE
DELETE_FORBIDDEN_OWNER
DELETE_WORKFLOW_BLOCKED
DELETE_RADICADO_INVENTORY_BLOCKED
DELETE_EXPEDIENTE_BLOCKED
DELETE_SIGNED_DOCUMENT_BLOCKED
DELETE_SIGNED_VERSIONS_BLOCKED
DELETE_SNAPSHOT_INCONSISTENT
DELETE_DB_INCONSISTENT_STATE

Objetivo:

Detectar regresiones futuras de autorizacion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRUEBAS COMPONENT E2E .NET OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear/Ajustar suite component-level:

DeleteDocumentoComponentE2ETests

Estas pruebas deben ejecutar:

✔ Controller real
✔ UseCase real
✔ RestrictionPipeline real
✔ reglas reales
✔ DeleteOverridePolicy real
✔ provider fakeado/controlado
✔ orchestrator fakeado/controlado
✔ feature flag fakeado/controlado
✔ filesystem/DB reales omitidos por diseno

Validar siempre:

✔ nunca ProblemDetails
✔ siempre AppResponses
✔ success correcto
✔ message contiene code y requestId
✔ meta existe
✔ meta.requestId existe
✔ errors existe
✔ errors[0].code existe
✔ errors[0].userMessage existe
✔ HTTP esperado
✔ no se ejecuta orquestador cuando la restriccion bloquea
✔ se ejecuta orquestador cuando override permite

Casos Component E2E minimos:

| Caso | Precondicion | Permiso | SourceModule | Esperado |
|---|---|---|---|---|
| C-E2E-001 | Documento no existe | cualquiera | PRODUCCION | 404 DELETE_NOT_FOUND |
| C-E2E-002 | Documento ya eliminado | cualquiera | PRODUCCION | 409 DELETE_ALREADY_REMOVED |
| C-E2E-003 | Compartido activo | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DEL-BIZ-SHARED-ACTIVE |
| C-E2E-004 | Produccion + radicado activo | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DEL-BIZ-PRODUCTION-RADICADO-ACTIVE |
| C-E2E-005 | Workflow activo | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DELETE_WORKFLOW_BLOCKED |
| C-E2E-006 | Workflow activo | gd.firma.master.elimina.documento | DOCUARCHI | 409 DELETE_WORKFLOW_BLOCKED |
| C-E2E-007 | Inventario/radicado | sin permiso | PRODUCCION | 409 DELETE_RADICADO_INVENTORY_BLOCKED |
| C-E2E-008 | Inventario/radicado | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 200 DELETE_OK |
| C-E2E-009 | Inventario/radicado | MASTER_ELIMINAR_REGISTRO | DOCUARCHI | Deny/no override |
| C-E2E-010 | Expediente cerrado | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DELETE_EXPEDIENTE_BLOCKED |
| C-E2E-011 | Expediente cerrado | gd.firma.master.elimina.documento | PRODUCCION | 409 DELETE_EXPEDIENTE_BLOCKED |
| C-E2E-012 | Documento firmado | sin permiso | PRODUCCION | 409 DELETE_SIGNED_DOCUMENT_BLOCKED |
| C-E2E-013 | Documento firmado | gd.firma.master.elimina.documento | PRODUCCION | 200 DELETE_OK |
| C-E2E-014 | Documento firmado | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DELETE_SIGNED_DOCUMENT_BLOCKED |
| C-E2E-015 | Versiones firmadas | sin permiso | PRODUCCION | 409 DELETE_SIGNED_VERSIONS_BLOCKED |
| C-E2E-016 | Versiones firmadas | gd.firma.master.elimina.documento | PRODUCCION | 200 DELETE_OK |
| C-E2E-017 | Versiones firmadas | MASTER_ELIMINAR_REGISTRO | PRODUCCION | 409 DELETE_SIGNED_VERSIONS_BLOCKED |
| C-E2E-018 | Snapshot inconsistente | cualquier permiso | PRODUCCION | 409 DELETE_SNAPSHOT_INCONSISTENT |
| C-E2E-019 | WORKFLOW owner login match | sin master | WORKFLOW | 200 DELETE_OK |
| C-E2E-020 | WORKFLOW no owner sin master | sin permiso | WORKFLOW | 403 DELETE_FORBIDDEN_OWNER |
| C-E2E-021 | DOCUARCHI con ELIMINAR_REGISTRO | ELIMINAR_REGISTRO | DOCUARCHI | 200 DELETE_OK |
| C-E2E-022 | DOCUARCHI con MASTER_ELIMINAR_REGISTRO | MASTER_ELIMINAR_REGISTRO | DOCUARCHI | 200 DELETE_OK |
| C-E2E-023 | DOCUARCHI sin IdUsuarioDa | cualquiera | DOCUARCHI | 403 DELETE_FORBIDDEN_OWNER field=IdUsuarioDa |
| C-E2E-024 | DOCUARCHI sin permiso gabinete | ninguno | DOCUARCHI | 403 DELETE_FORBIDDEN_OWNER field=nombreGabinete |
| C-E2E-025 | Alias GD_PRODUCCION | MASTER_ELIMINAR_REGISTRO | GD_PRODUCCION | normaliza a PRODUCCION |
| C-E2E-026 | Alias DA_CONSULTA_LIBRE | ELIMINAR_REGISTRO | DA_CONSULTA_LIBRE | normaliza a DOCUARCHI |
| C-E2E-027 | SourceModule invalido RADICACION | cualquiera | RADICACION | 400 DELETE_RUNTIME_INVALID |
| C-E2E-028 | requestId faltante | cualquiera | PRODUCCION | AppResponses con requestId generado/controlado |
| C-E2E-029 | Override policy lanza excepcion interna | cualquiera | PRODUCCION | Deny controlado, no 500 |
| C-E2E-030 | Orquestador no se ejecuta si NeverOverride bloquea | cualquier permiso | PRODUCCION | bloquea y no muta |

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
E2E AGENT OBLIGATORIO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Analizar y usar:

Tools/e2e-agent/

El agente actual soporta:

✔ fixtures JSON en Tools/e2e-agent/fixtures/
✔ ejecucion por target eliminar-documento
✔ validacion AppResponses basica
✔ clasificacion de errores
✔ reportes JSON/HTML
✔ businessRules configurables
✔ dry-run
✔ flow:auto
✔ flow:negative

Limitacion importante:

El agente no debe depender solo del planner automatico para cubrir reglas de negocio.
Para SCRUM-215 deben crearse fixtures explicitos por escenario de restriccion.

Crear fixtures bajo:

Tools/e2e-agent/fixtures/

Prefijo obligatorio:

scrum-215-delete-override-*.inputs.json

Cada fixture debe incluir:

{
  "flow": "auto",
  "mode": "inferred",
  "target": "eliminar-documento",
  "defaults": {
    "idAlmacen": "{{variableEscenario}}",
    "nombreGabinete": "{{gabineteEscenario}}",
    "sourceModule": "PRODUCCION|WORKFLOW|DOCUARCHI"
  },
  "requestDefaults": {
    "requestId": "scrum-215-{{scenario}}-{{runId}}-{{sequence}}"
  },
  "notes": [
    "Descripcion funcional del escenario",
    "Precondicion de datos",
    "Codigo esperado",
    "HTTP esperado",
    "Override esperado Allow/Deny"
  ]
}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
MATRIZ E2E AGENT OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear fixtures y ejecutar escenarios:

| Fixture | Escenario | SourceModule | Permiso usuario E2E | HTTP | Codigo esperado | Override |
|---|---|---|---|---|---|---|
| scrum-215-delete-not-found.inputs.json | Documento inexistente | PRODUCCION | cualquiera | 404 | DELETE_NOT_FOUND | Deny |
| scrum-215-delete-already-removed.inputs.json | Documento ya eliminado | PRODUCCION | cualquiera | 409 | DELETE_ALREADY_REMOVED | Deny |
| scrum-215-delete-shared-active.inputs.json | Compartido activo | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DEL-BIZ-SHARED-ACTIVE | Deny |
| scrum-215-delete-production-radicado-active.inputs.json | Produccion + radicado activo | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DEL-BIZ-PRODUCTION-RADICADO-ACTIVE | Deny |
| scrum-215-delete-workflow-blocked-produccion.inputs.json | Workflow activo desde produccion | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DELETE_WORKFLOW_BLOCKED | Deny |
| scrum-215-delete-workflow-blocked-docuarchi.inputs.json | Workflow activo desde DocuArchi | DOCUARCHI | gd.firma.master.elimina.documento | 409 | DELETE_WORKFLOW_BLOCKED | Deny |
| scrum-215-delete-radicado-inventory-deny.inputs.json | Inventario/radicado sin master | PRODUCCION | ninguno | 409 | DELETE_RADICADO_INVENTORY_BLOCKED | Deny |
| scrum-215-delete-radicado-inventory-allow.inputs.json | Inventario/radicado con master | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 200 | DELETE_OK | Allow |
| scrum-215-delete-radicado-inventory-docuarchi-deny.inputs.json | Inventario/radicado con master pero modulo incorrecto | DOCUARCHI | MASTER_ELIMINAR_REGISTRO | 409/403 segun regla previa | No debe permitir override | Deny |
| scrum-215-delete-expediente-blocked-master.inputs.json | Expediente cerrado con master | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DELETE_EXPEDIENTE_BLOCKED | Deny |
| scrum-215-delete-expediente-blocked-firma.inputs.json | Expediente cerrado con permiso firma | PRODUCCION | gd.firma.master.elimina.documento | 409 | DELETE_EXPEDIENTE_BLOCKED | Deny |
| scrum-215-delete-signed-document-deny.inputs.json | Documento firmado sin firma master | PRODUCCION | ninguno | 409 | DELETE_SIGNED_DOCUMENT_BLOCKED | Deny |
| scrum-215-delete-signed-document-allow.inputs.json | Documento firmado con firma master | PRODUCCION | gd.firma.master.elimina.documento | 200 | DELETE_OK | Allow |
| scrum-215-delete-signed-document-master-deny.inputs.json | Documento firmado con master registro | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DELETE_SIGNED_DOCUMENT_BLOCKED | Deny |
| scrum-215-delete-signed-versions-deny.inputs.json | Versiones firmadas sin firma master | PRODUCCION | ninguno | 409 | DELETE_SIGNED_VERSIONS_BLOCKED | Deny |
| scrum-215-delete-signed-versions-allow.inputs.json | Versiones firmadas con firma master | PRODUCCION | gd.firma.master.elimina.documento | 200 | DELETE_OK | Allow |
| scrum-215-delete-signed-versions-master-deny.inputs.json | Versiones firmadas con master registro | PRODUCCION | MASTER_ELIMINAR_REGISTRO | 409 | DELETE_SIGNED_VERSIONS_BLOCKED | Deny |
| scrum-215-delete-snapshot-inconsistent.inputs.json | Snapshot inconsistente | PRODUCCION | cualquier permiso | 409 | DELETE_SNAPSHOT_INCONSISTENT | Deny |
| scrum-215-delete-workflow-owner-allow.inputs.json | WORKFLOW owner login match | WORKFLOW | sin master | 200 | DELETE_OK | No aplica |
| scrum-215-delete-workflow-owner-deny.inputs.json | WORKFLOW no owner sin master | WORKFLOW | sin permiso | 403 | DELETE_FORBIDDEN_OWNER | No aplica |
| scrum-215-delete-docuarchi-eliminar-registro.inputs.json | DOCUARCHI permiso normal | DOCUARCHI | ELIMINAR_REGISTRO | 200 | DELETE_OK | No aplica |
| scrum-215-delete-docuarchi-master.inputs.json | DOCUARCHI master registro | DOCUARCHI | MASTER_ELIMINAR_REGISTRO | 200 | DELETE_OK | No aplica |
| scrum-215-delete-docuarchi-no-idusuario.inputs.json | DOCUARCHI sin IdUsuarioDa | DOCUARCHI | cualquiera | 403 | DELETE_FORBIDDEN_OWNER | No aplica |
| scrum-215-delete-docuarchi-no-gabinete-permission.inputs.json | DOCUARCHI sin permiso gabinete | DOCUARCHI | ninguno | 403 | DELETE_FORBIDDEN_OWNER | No aplica |
| scrum-215-delete-produccion-alias.inputs.json | Alias legacy produccion | GD_PRODUCCION | permiso equivalente | mismo resultado que PRODUCCION | normalizado | Compat |
| scrum-215-delete-docuarchi-alias.inputs.json | Alias legacy DocuArchi | DA_CONSULTA_LIBRE | permiso equivalente | mismo resultado que DOCUARCHI | normalizado | Compat |
| scrum-215-delete-source-invalid-radicacion.inputs.json | Modulo invalido | RADICACION | cualquiera | 400 | DELETE_RUNTIME_INVALID | Deny |

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRECONDICIONES E2E AGENT
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Cada fixture debe documentar el origen del dato:

- idAlmacen
- nombreGabinete
- sourceModule
- usuario E2E requerido
- permisos requeridos
- estado del documento
- relacion workflow si aplica
- relacion radicado/inventario si aplica
- expediente cerrado si aplica
- firma documental si aplica
- versiones firmadas si aplica
- snapshot inconsistente si aplica
- si el documento es destructivo/disposable
- si requiere seed previo

Prohibido ejecutar DELETE exitoso sobre datos no desechables.

Los casos Allow que retornan 200 deben usar documentos semilla descartables o creados por flujo previo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
COMANDOS E2E AGENT
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar validacion local del agente:

npm.cmd --prefix Tools/e2e-agent test

Ejecutar dry-run por fixture:

npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-radicado-inventory-deny.inputs.json

Ejecutar real por fixture:

npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-radicado-inventory-deny.inputs.json --allow-mutations

Ejecutar negativas:

npm.cmd --prefix Tools/e2e-agent run flow:negative -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-215-delete-source-invalid-radicacion.inputs.json --allow-mutations

Para fixtures Allow destructivos:

✔ confirmar que el documento es semilla disposable
✔ registrar evidencia del idAlmacen
✔ registrar reporte generado
✔ no reutilizar el mismo idAlmacen eliminado para multiples casos

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
VALIDACIONES E2E OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Cada ejecucion E2E debe validar:

✔ HTTP status esperado
✔ success esperado
✔ message contiene code
✔ message contiene requestId
✔ meta existe
✔ meta.requestId existe
✔ meta.status esperado
✔ errors existe cuando success=false
✔ errors[0].code esperado
✔ errors[0].message existe
✔ errors[0].userMessage existe
✔ no ProblemDetails
✔ no unexpected_500
✔ no stacktrace
✔ no SQL expuesto
✔ no paths expuestos
✔ requestId del request coincide con response meta.requestId
✔ clasificacion E2E estable

Para Allow:

✔ HTTP 200
✔ success=true
✔ no codigo de bloqueo
✔ auditoria/logdocuarchi compatible con sourceModule canonico
✔ si entro alias legacy, persistencia/auditoria debe usar canonico

Para Deny:

✔ no se elimina documento
✔ no muta fisico
✔ no muta DB
✔ no ejecuta orquestador final
✔ codigo coincide con la primera regla aplicable por prioridad

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ACTUALIZACION E2E AGENT SI ES NECESARIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Si el agente no permite validar codigo/meta/status por fixture de forma automatica, ampliar quirurgicamente:

Tools/e2e-agent/src/contractValidator.js
Tools/e2e-agent/src/businessRules.js
Tools/e2e-agent/src/reporter.js
Tools/e2e-agent/test/contractValidator.test.js
Tools/e2e-agent/test/businessRules.test.js

Agregar soporte opcional para expectedResponse:

{
  "expectedResponse": {
    "httpStatus": 409,
    "success": false,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "metaStatus": "business",
    "requireRequestId": true,
    "forbidProblemDetails": true
  }
}

Regla:

No romper fixtures existentes.
Mantener compatibilidad hacia atras.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DOCUMENTACION TECNICA OBLIGATORIA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar/crear en:

Docs/GestorDocumental/EliminarDocumento/StorageEngine/

Archivos obligatorios:

1. SCRUM-215-DeleteOverridePolicy.md

Debe incluir:

✔ objetivo
✔ alcance quirurgico
✔ diferencia autorizacion base vs override
✔ diagrama de decision
✔ contrato IDeleteOverridePolicy
✔ default deny
✔ NeverOverride
✔ DI
✔ riesgos residuales

2. SCRUM-215-Matriz-Overrides-Delete.md

Debe incluir tabla:

| Restriccion | Codigo | SourceModule | Permiso | Allow/Deny | Motivo |

3. SCRUM-215-Pruebas-OverridePolicy-Delete.md

Debe incluir:

✔ unit tests
✔ matrix tests
✔ rule tests
✔ component E2E .NET
✔ E2E Agent
✔ comandos ejecutados
✔ resultados passed/failed/skipped

4. SCRUM-215-E2E-Agent-DeleteOverridePolicy.md

Debe incluir:

✔ ruta Tools/e2e-agent
✔ fixtures creados
✔ matriz completa E2E
✔ precondiciones de datos
✔ comandos
✔ reportes generados
✔ clasificacion E2E
✔ riesgos por datos destructivos

5. SCRUM-215-Observabilidad-OverridePolicy-Delete.md

Debe incluir:

✔ logs esperados
✔ campos obligatorios
✔ niveles Information/Warning/Error
✔ ejemplos de log
✔ correlacion requestId
✔ evidencia de override Allow/Deny

6. SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md

Debe incluir:

✔ no cambia AppResponses
✔ no cambia endpoint
✔ no cambia codigos
✔ no cambia meta.status
✔ sourceModule canonico
✔ aliases legacy solo compatibilidad

7. SCRUM-215-ADR-DeleteOverridePolicy.md

Debe incluir:

✔ decision arquitectonica
✔ alternativas evaluadas
✔ por que IDeleteOverridePolicy no reemplaza ownership
✔ por que no se toca workflow/logdocuarchi
✔ por que default deny
✔ consecuencias

Actualizar si aplica:

Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Pruebas-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Observabilidad-Delete-StorageEngine.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-237-E2E-Compatibility-DeleteErrors.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/05-Matriz-Reglas-Prioridad-NoAmbiguedad.md
Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DIAGRAMA OBLIGATORIO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Incluir Mermaid:

flowchart TD
    A[Restriction Rule detecta condicion] --> B{Es bloqueo anulable?}
    B -- No --> C[Block con codigo existente]
    B -- Si --> D[IDeleteOverridePolicy.CanOverrideAsync]
    D --> E{NeverOverride?}
    E -- Si --> F[Deny]
    E -- No --> G{Permiso y modulo cumplen matriz?}
    G -- Si --> H[Allow]
    G -- No --> F[Deny]
    H --> I[Rule retorna Allow]
    F --> J[Rule retorna Block con codigo original]

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
BUILD / TEST
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

dotnet build

dotnet test

npm.cmd --prefix Tools/e2e-agent test

E2E Agent dry-run para todos los fixtures SCRUM-215.

E2E Agent real para todos los fixtures con datos disponibles y seguros.

Reportar:

✔ passed
✔ failed
✔ skipped
✔ warnings relevantes
✔ fixtures omitidos por falta de datos semilla
✔ razon de cada omision
✔ reportes E2E generados
✔ evidencia de no regresion en AppResponses
✔ evidencia de no ProblemDetails
✔ evidencia de no unexpected_500

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ENTREGABLES
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Codigo:

✔ IDeleteOverridePolicy
✔ DeleteOverridePolicy
✔ DeleteOverrideDecision
✔ DeleteRestrictionCode
✔ DeletePermissionCode
✔ DI
✔ reglas actualizadas quirurgicamente
✔ tests unitarios
✔ matrix tests
✔ rule tests
✔ component E2E .NET
✔ fixtures E2E Agent

Documentacion:

✔ arquitectura
✔ matriz override
✔ pruebas
✔ observabilidad
✔ frontend compatibility
✔ E2E Agent
✔ ADR

Reporte final:

✔ archivos modificados
✔ build/tests
✔ E2E ejecutadas
✔ E2E omitidas y motivo
✔ warnings
✔ riesgos residuales
✔ compatibilidad confirmada
✔ regresiones evitadas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CRITERIOS DE ACEPTACION
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ Unica politica central para overrides reales
✔ No se rompe ownership
✔ No se rompe DocuArchi gabinete permission
✔ No se toca workflow/logdocuarchi
✔ DELETE_WORKFLOW_BLOCKED nunca override
✔ NeverOverride respetado
✔ Default deny
✔ Runtime validation completa
✔ Compatibilidad total HTTP/AppResponses/frontend
✔ sourceModule canonico PRODUCCION/WORKFLOW/DOCUARCHI
✔ aliases legacy solo compatibilidad
✔ No SQL manual nuevo
✔ Matriz cubierta por tests
✔ E2E Agent cubre todas las reglas observables
✔ Documentacion actualizada en StorageEngine
✔ No unexpected_500
✔ No ProblemDetails

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
INSTRUCCION FINAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una autoridad central de overrides mediante:

✔ IDeleteOverridePolicy
✔ DeleteOverridePolicy

sin convertir ownership ni permisos DocuArchi por gabinete en override.

Garantizar:

✔ centralizacion de overrides reales
✔ auditabilidad
✔ extensibilidad
✔ runtime validation
✔ default deny
✔ NeverOverride
✔ compatibilidad legacy
✔ observabilidad enterprise
✔ documentacion audit-ready
✔ cobertura E2E completa de reglas de restriccion
