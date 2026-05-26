## Context

- Jira issue key: SCRUM-221
- Jira summary: IMPLEMENTA-VALIDACION-USUARIO-PROPIETARIO-ELIMNAR-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-221

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

• # PROMPT IMPLEMENTACIÓN — VALIDACIÓN OWNERSHIP WORKFLOW DELETE SCRUM-216 — Extensión Restriction Pipeline Ownership WORKFLOW (ENTERPRISE FINAL — Ownership by Gabinete + Runtime Validation + Compatibilidad Legacy) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Senior .NET Maintainer + Arquitecto Backend especialista en: Clean Architecture StorageEngineV2 restriction pipelines ownership validation DapperCrudEngine QueryOptions runtime validation observabilidad enterprise sistemas ECM/documentales críticos compatibilidad legacy ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar extensión segura y trazable de validación de ownership documental para: SourceModule = WORKFLOW manteniendo intacta la lógica existente de: GD_PRODUCCION y reutilizando al máximo: Restriction Pipeline servicios/repositorios existentes claims actuales validadores SQL existentes ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO (NO ROMPER) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DeleteSourceModuleCatalog actual. DeleteOwnershipRule actual para GD_PRODUCCION . StorageDeleteRestrictionPipeline actual. DeleteWorkflowStateRule actual. Contrato endpoint actual. Contratos AppResponses actuales. Orden de reglas del pipeline. Mapping funcional ya existente de errores HTTP. Archivos clave: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\DeleteSourceModuleCatalog.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\Rules\\DeleteOwnershipRule.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\StorageDeleteRestrictionPipeline.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Controllers\\GestorDocumental\\EliminarDocumento\\DeleteDocumentoController.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\Rules\\DeleteWorkflowStateRule.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA FUNCIONAL CRÍTICA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Ownership WORKFLOW debe resolverse desde: gabinete dinámico (tabla real del gabinete) PROHIBIDO: usar logdocuarchi como source-of-truth de ownership. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA GLOBAL OBLIGATORIA DE ACCESO A DATOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Todo acceso DB debe usar: DapperCrudEngine QueryOptions PROHIBIDO: SQL manual concatenado inseguro ExecuteAsync directo QueryAsync directo interpolación SQL insegura Nota técnica permitida: TableName dinámico del gabinete solo después de validar nombreGabinete con regex oficial. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TRY/CATCH Y MANEJO DE ERRORES (CONSISTENTE) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Aplicar manejo controlado en: DeleteOwnershipRule métodos nuevos del provider métodos nuevos del repository validadores ownership Reglas: logging estructurado no exponer stacktrace al cliente errores funcionales controlados detalle técnico solo en logs evitar try/catch redundante si ya existe manejo superior equivalente (mantener patrón actual del proyecto) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SOURCE MODULES OFICIALES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Whitelist oficial: GD_PRODUCCION WORKFLOW PROHIBIDO: source modules arbitrarios fallback silencioso bypass ownership ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA DE COMPATIBILIDAD OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ GD_PRODUCCION : debe comportarse EXACTAMENTE igual que hoy. WORKFLOW : aplica nueva validación ownership. PROHIBIDO: degradar GD_PRODUCCION aplicar ownership WORKFLOW a otros módulos cambiar semántica de DeleteWorkflowStateRule en este ticket ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DISEÑO FUNCIONAL OBLIGATORIO (WORKFLOW) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Para SourceModule = WORKFLOW : Consultar MASTER_ELIMINAR_REGISTRO en permisos_usuarios_gabinetes . Si MASTER_ELIMINAR_REGISTRO = 1 : permitir. Si MASTER_ELIMINAR_REGISTRO = 0 o null o sin registro: tratar como NO master, consultar owner desde gabinete. Comparar: login actual vs owner gabinete. Si no coincide: bloquear con DELETE_FORBIDDEN_OWNER . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUENTE DE VERDAD OWNERSHIP ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Consulta funcional objetivo: SELECT USER FROM <gabinete> WHERE ID=@id Reglas: gabinete validado previamente ID parametrizado owner desde tabla real compare case-insensitive trim obligatorio PROHIBIDO: ownership desde logdocuarchi ownership cacheado inseguro ownership proveniente de frontend ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ UBICACIÓN EXACTA DE IMPLEMENTACIÓN ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MiApp.Services Editar: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\DeleteSourceModuleCatalog.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\Rules\\DeleteOwnershipRule.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\IStorageDeleteRestrictionDataProvider.cs MiApp.Repository Editar: 4. D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository\\Repositorio\\GestorDocumental\\EliminarDocumento\\IStorageDeleteLookupRepository.cs DocuArchi.Api (solo compatibilidad) Verificar sin romper contrato: 5. D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Controllers\\GestorDocumental\\EliminarDocumento\\DeleteDocumentoController.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROVIDER METHODS NUEVOS (OBLIGATORIOS) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Exponer en IStorageDeleteRestrictionDataProvider e implementar: Task<bool> HasMasterDeleteByGabineteAsync(
    long usuarioId,
    string nombreGabinete,
    string defaultDbAlias);

Task<string?> GetGabineteOwnerByIdAsync(
    string nombreGabinete,
    long idAlmacen,
    string defaultDbAlias);

string? GetCurrentLogin();

GetCurrentLogin():

- usar ICurrentUserService.GetClaimValue("login").

Normalización login:

- trim
- upper invariant

Si login vacío/null:

- bloquear ownership (DELETE_FORBIDDEN_OWNER).

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORY METHODS NUEVOS (OBLIGATORIOS)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Agregar en IStorageDeleteLookupRepository e implementar en la clase concreta:

Task<bool> HasMasterDeleteByGabineteAsync(
    long usuarioId,
    string nombreGabinete,
    string defaultDbAlias);

Task<string?> GetGabineteOwnerByIdAsync(
    string nombreGabinete,
    long idAlmacen,
    string defaultDbAlias);

Comportamiento:

- HasMasterDeleteByGabineteAsync: leer MASTER_ELIMINAR_REGISTRO desde permisos_usuarios_gabinetes por (USUARIOS_DA_Clave_Usuario, NOMBRE_GABINETE).
- GetGabineteOwnerByIdAsync: leer USER desde tabla dinámica del gabinete por ID.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN SEGURIDAD GABINETE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
nombreGabinete:

- requerido
- trim obligatorio
- regex SQL identifier obligatorio

Regex oficial:

- ^[A-Za-z0-9_]+$

SOLO después de validar regex:

- permitido usar como table name en QueryOptions.TableName.

PROHIBIDO:

- espacios
- puntos
- backticks
- concatenación insegura

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN RUNTIME OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Validar:

- SourceModule null/empty
- SourceModule inválido
- NombreGabinete null/empty/whitespace
- idAlmacen <= 0
- usuarioId <= 0
- login claim vacío/null
- owner vacío/null
- payload parcial
- inconsistencias de source-of-truth

Regla de origen de validación:

- SourceModule inválido y validaciones base deben mantenerse en controller/pipeline como validation.
- DeleteOwnershipRule se enfoca en autorización/ownership por módulo válido.

Si falla:

- bloquear delete con DELETE_FORBIDDEN_OWNER o validation según corresponda
- no continuar flujo de decisión de la regla.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DELETEOWNERSHIPRULE (DETALLE)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Mantener:

- rama GD_PRODUCCION intacta.

Agregar:

- rama WORKFLOW.

Reglas estrictas:

- no romper comportamiento actual
- no modificar códigos existentes salvo necesidad estricta
- no alterar orden pipeline
- no tocar DeleteWorkflowStateRule

Coexistencia explícita:

- la nueva validación ownership WORKFLOW convive con DeleteWorkflowStateRule.
- este ticket no redefine cuándo bloquear por IdTareaWorkflow > 0; solo documenta coexistencia.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Logs Information:

- ownership validation iniciada
- owner resuelto
- master delete detectado
- ownership permitido

Logs Warning:

- owner no encontrado
- login faltante
- ownership mismatch

Logs Error:

- error repository
- error lookup gabinete
- error validación ownership

Campos obligatorios:

- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- usuarioId
- login
- hasMasterDelete
- ownerResolved
- ownershipDecision
- durationMs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MAPEO FUNCIONAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
DELETE_FORBIDDEN_OWNER:

- HTTP 403

PROHIBIDO:

- cambiar mapping existente
- cambiar AppResponses
- cambiar endpoint

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Extender:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteOwnershipRuleTests.cs

Casos mínimos:

1. WORKFLOW + master=1 => allow
2. WORKFLOW + master=0 + owner==login => allow
3. WORKFLOW + master=0 + owner!=login => DELETE_FORBIDDEN_OWNER
4. owner no encontrado => bloqueo controlado
5. login vacío => bloqueo controlado
6. SourceModule inválido => validation (controller/pipeline)
7. nombreGabinete inválido => validation/controlado
8. MASTER_ELIMINAR_REGISTRO null/sin fila => tratado como no master
9. GD_PRODUCCION => comportamiento EXACTAMENTE igual
10. no SQL manual => verificado

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## BUILD/TEST OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Ejecutar:

- dotnet build
- dotnet test

Reportar:

- passed
- failed
- skipped
- warnings relevantes

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACIÓN TÉCNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Actualizar (obligatorio, detalle completo):

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Implementacion-Validacion-Delete-
  StorageEngine.md

Agregar:

- extensión WORKFLOW
- ownership por gabinete
- source-of-truth ownership
- consultas nuevas
- ruta exacta de implementación por archivo
- compatibilidad GD_PRODUCCION
- coexistencia con DeleteWorkflowStateRule
- matriz de escenarios (entrada/validación/resultado/code/status)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTO DE PRUEBAS OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Actualizar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Pruebas-Validacion-Delete-
  StorageEngine.md

Agregar:

- casos WORKFLOW
- master delete
- ownership mismatch
- login vacío
- gabinete inválido
- evidencia de ejecución test

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Código:

- DeleteSourceModuleCatalog actualizado
- DeleteOwnershipRule actualizado
- provider actualizado
- repository actualizado
- tests actualizados

Documentación:

- implementación técnica
- pruebas
- matrices de escenarios

Reporte final:

- archivos modificados
- decisiones de compatibilidad
- riesgos residuales
- resultado de pruebas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- WORKFLOW soportado
- ownership desde gabinete
- NO ownership desde logdocuarchi
- GD_PRODUCCION intacto
- DapperCrudEngine obligatorio
- QueryOptions obligatorio
- runtime validation completa
- DELETE_FORBIDDEN_OWNER -> 403
- tests completos
- documentación actualizada

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- NO romper GD_PRODUCCION
- NO cambiar endpoint
- NO cambiar AppResponses
- NO ownership desde logdocuarchi
- NO SQL manual inseguro
- NO duplicar lógica existente innecesaria
- NO alterar semántica de DeleteWorkflowStateRule en este ticket

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Implementar validación ownership WORKFLOW para SCRUM-216 garantizando:

- ownership desde gabinete
- runtime validation
- compatibilidad legacy
- observabilidad enterprise
- seguridad SQL
- documentación completa
- cero regresión funcional en GD_PRODUCCION

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-221-implementa-validacion-usuario-propietari.