## Context

- Jira issue key: SCRUM-222
- Jira summary: IMPLEMENTACION-VALIDAR-PERMISOS-ELIMINAR-GABINETE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-222

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT IMPLEMENTACIÓN — VALIDACIÓN PERMISOS GABINETE DOCUARCHI DELETE SCRUM-216 — Extensión Restriction Pipeline (DocuArchi Libre + Permisos Grupo/Usuario + Coexistencia Ownership/Reglas Globales) (ENTERPRISE FINAL — Gabinete Permission Gate + Runtime Validation + Legacy Compatibility) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Senior .NET Maintainer + Arquitecto Backend especialista en: Clean Architecture StorageEngineV2 restriction pipelines ownership validation autorización por gabinete (grupo/usuario) DapperCrudEngine QueryOptions runtime validation observabilidad enterprise sistemas ECM/documentales críticos compatibilidad legacy ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar extensión segura y trazable de validación para eliminación documental en módulo de consulta libre DocuArchi (elimina desde cualquier gabinete), con política legacy: permisos por grupo o usuario sobre gabinete, deny por defecto si no hay permisos, coexistencia con restricciones actuales del pipeline. Debe mantenerse intacta la lógica existente de: GD_PRODUCCION reglas actuales de SCRUM-216 y reutilizando al máximo: Restriction Pipeline servicios/repositorios existentes claims actuales ( usuarioid , IdUsuarioDa , login , defaulalias ) validadores SQL existentes repositorio existente RelacionUsuGrupR para resolver grupo DocuArchi. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO (NO ROMPER) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NO romper: DeleteSourceModuleCatalog actual. DeleteOwnershipRule actual para GD_PRODUCCION . StorageDeleteRestrictionPipeline actual. DeleteWorkflowStateRule actual. contrato endpoint actual ( DeleteDocumentoController ). contratos AppResponses actuales. mapping actual de códigos a status HTTP en EliminarDocumentoUseCase . orden de reglas en pipeline. Archivos relevantes: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\DeleteSourceModuleCatalog.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\Rules\\DeleteOwnershipRule.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\StorageDeleteRestrictionPipeline.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Controllers\\GestorDocumental\\EliminarDocumento\\DeleteDocumentoController.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\EliminarDocumentoUseCase.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA FUNCIONAL CRÍTICA (DOCUARCHI LIBRE) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Para este nuevo SourceModule (DocuArchi consulta libre), la autorización de eliminación debe resolverse por permisos del gabinete: primero permisos de grupo ( permisos_grupos_gabinetes ), si no existe fila de grupo, fallback a permisos de usuario ( permisos_usuarios_gabinetes ), si no hay fila en ninguno => DENY explícito. Campos mínimos a evaluar: ELIMINAR_REGISTRO MASTER_ELIMINAR_REGISTRO PROHIBIDO: permitir por ausencia de filas fallback silencioso a allow deducir permisos desde logdocuarchi . ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA GLOBAL OBLIGATORIA DB ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Todo acceso DB debe usar: DapperCrudEngine QueryOptions PROHIBIDO: SQL manual inseguro ExecuteAsync directo QueryAsync directo concatenación/interpolación SQL insegura Nota: TableName dinámico del gabinete permitido solo tras regex estricta. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TRY/CATCH OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Aplicar try/catch en: regla nueva de permisos DocuArchi provider methods nuevos repository methods nuevos validadores de permisos/ownership asociados al módulo Reglas: logging estructurado no exponer stacktrace en response errores controlados preservar detalle técnico solo en logs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SOURCE MODULES OFICIALES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Whitelist oficial debe incluir: GD_PRODUCCION (existente) WORKFLOW (si ya está en implementación previa) nuevo módulo DocuArchi libre (ejemplo recomendado: DA_CONSULTA_LIBRE ) PROHIBIDO: source modules arbitrarios bypass de restricción por módulo desconocido. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA DE COMPATIBILIDAD OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ GD_PRODUCCION : debe comportarse EXACTAMENTE igual que hoy. WORKFLOW : conservar comportamiento definido para ownership/política vigente. DA_CONSULTA_LIBRE (nuevo): aplicar validación de permisos por gabinete (grupo→usuario fallback + deny default). PROHIBIDO: degradar GD_PRODUCCION aplicar lógica DocuArchi libre a módulos no destinados. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DISEÑO FUNCIONAL OBLIGATORIO (DA_CONSULTA_LIBRE) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Para SourceModule = DA_CONSULTA_LIBRE : Resolver IdUsuarioDa : fuente primaria: claim IdUsuarioDa . si falta/<=0 => bloquea (forbidden/validation controlada). Resolver IdGrupoDocuarchi : consultar relacion_usu_grup por USUARIOS_DA_Clave_Usuario = IdUsuarioDa . si no hay fila => IdGrupoDocuarchi = 0 . Consultar permiso de grupo en permisos_grupos_gabinetes por: GRUPOS_DA_Clave_Grupo NOMBRE_GABINETE columnas mínimas: ELIMINAR_REGISTRO , MASTER_ELIMINAR_REGISTRO . Si existe fila de grupo: usar ese permiso como definitivo. Si NO existe fila de grupo: consultar permiso de usuario en permisos_usuarios_gabinetes por: USUARIOS_DA_Clave_Usuario , NOMBRE_GABINETE , columnas mínimas: ELIMINAR_REGISTRO , MASTER_ELIMINAR_REGISTRO . Decisión: si MASTER_ELIMINAR_REGISTRO = 1 => allow. si ELIMINAR_REGISTRO = 1 => allow. de lo contrario => DELETE_FORBIDDEN_OWNER (o código funcional equivalente de autorización). Política de ausencia total: sin fila grupo y sin fila usuario => DENY explícito. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ RELACIÓN CON OTRAS RESTRICCIONES ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Esta nueva restricción debe convivir con el pipeline existente: DeleteDocumentExistsRule sigue siendo puerta de entrada. regla de permisos DocuArchi libre aplica solo a DA_CONSULTA_LIBRE . regla de ownership (si aplica a otro módulo) no debe ejecutarse indebidamente sobre DA_CONSULTA_LIBRE salvo política explícita. reglas globales (firmas, expediente, workflow state) se mantienen según política actual y deben documentar coexistencia. no alterar DeleteWorkflowStateRule en este ticket. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ FUENTE DE VERDAD DE IDENTIDAD ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Identidades a usar: IdUsuarioDa : claim JWT IdUsuarioDa (ya emitido por TokenService ). login : claim login (si se requiere para trazabilidad). usuarioid : claim de usuario de gestión (no sustituye IdUsuarioDa para esta regla). Relación legacy confirmada: IdUsuarioDa corresponde al vínculo RELACION_DA en remit_dest_interno (flujo de autenticación actual). ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ UBICACIÓN ESPERADA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MiApp.Services (editar) D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\DeleteSourceModuleCatalog.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\IStorageDeleteRestrictionDataProvider.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\StorageDeleteRestrictionPipeline.cs (solo si requiere validaciones runtime adicionales) Agregar regla nueva en: D: \\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\Rules\\DeleteDocuarchiGabinetePermissionRule.cs MiApp.Repository (editar) D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository\\Repositorio\\GestorDocumental\\EliminarDocumento\\IStorageDeleteLookupRepository.cs Reutilización obligatoria Reusar IRelacionUsuGrupR / RelacionUsuGrupR existente: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository\\Repositorio\\Docuarchi\\Grupo\\RelacionUsuGrupR.cs Registro DI (verificar) D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Program.cs registrar nueva regla y dependencias sin romper reglas existentes. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROVIDER METHODS NUEVOS ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Exponer en IStorageDeleteRestrictionDataProvider e implementar: Task<int?> ResolveDocuarchiGroupIdAsync(long idUsuarioDa, string defaultDbAlias);
Task<StorageGabineteDeletePermission?> ResolveDocuarchiGabineteDeletePermissionAsync(
    long idUsuarioDa,
    int? idGrupoDocuarchi,
    string nombreGabinete,
    string defaultDbAlias);
bool TryGetIdUsuarioDa(out long idUsuarioDa);

Donde StorageGabineteDeletePermission debe contener mínimo:

- bool HasRow
- bool EliminarRegistro
- bool MasterEliminarRegistro
- string Source (GROUP / USER / NONE)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORY METHODS NUEVOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Agregar en IStorageDeleteLookupRepository:

Task<StorageGabineteDeletePermission?> GetGroupGabineteDeletePermissionAsync(
    int idGrupoDocuarchi,
    string nombreGabinete,
    string defaultDbAlias);

Task<StorageGabineteDeletePermission?> GetUserGabineteDeletePermissionAsync(
    long idUsuarioDa,
    string nombreGabinete,
    string defaultDbAlias);

Regla de consulta:

- leer únicamente campos necesarios (ELIMINAR_REGISTRO, MASTER_ELIMINAR_REGISTRO).
- no traer columnas masivas innecesarias.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN SEGURIDAD GABINETE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
nombreGabinete:

- requerido
- trim obligatorio
- regex SQL identifier obligatorio

Regex oficial:

- ^[A-Za-z0-9_]+$

PROHIBIDO:

- espacios, puntos, backticks, caracteres especiales, keywords embebidas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN RUNTIME OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Validar:

- SourceModule null/empty/invalid
- NombreGabinete null/empty/whitespace/regex inválido
- idAlmacen <= 0
- usuarioId <= 0
- IdUsuarioDa claim faltante/<=0 para módulo DocuArchi libre
- payload parcial
- inconsistencias de permisos

Si falla:

- bloquear delete
- validation o forbidden según naturaleza del fallo
- no continuar evaluación de regla específica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLA NUEVA (DeleteDocuarchiGabinetePermissionRule)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Comportamiento:

1. si SourceModule != DA_CONSULTA_LIBRE => Allow (no aplica).
2. si aplica módulo:
    - resolver IdUsuarioDa
    - resolver grupo (relacion_usu_grup)
    - resolver permiso gabinete (grupo o usuario fallback)
3. decidir allow/deny por MASTER_ELIMINAR_REGISTRO / ELIMINAR_REGISTRO.
4. ausencia total de permisos => DENY.

Reglas:

- no modificar comportamiento de otras reglas.
- no cambiar orden existente salvo incorporación explícita de esta regla con Order documentado.
- no tocar DeleteWorkflowStateRule.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Logs Information:

- inicio validación permisos DocuArchi libre
- grupo resuelto
- permiso resuelto (source group/user)
- decisión allow

Logs Warning:

- IdUsuarioDa ausente
- sin fila de permisos grupo y usuario
- permiso explícito deny

Logs Error:

- error en repositorio lookup permisos
- error al resolver grupo

Campos obligatorios:

- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- usuarioId
- idUsuarioDa
- idGrupoDocuarchi
- permissionSource
- canDeleteByPerm
- durationMs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MAPEO FUNCIONAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Mantener mapping existente.
Para bloqueos de autorización:

- usar DELETE_FORBIDDEN_OWNER (o código autorizado ya mapeado a 403) sin romper compatibilidad.

PROHIBIDO:

- cambiar endpoint
- cambiar contrato AppResponses
- introducir nuevos status sin justificación.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Crear/actualizar pruebas unitarias en:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteDocuarchiGabinetePermissionRuleTests.cs
- ajustar pipeline tests según corresponda.

Casos mínimos:

1. DA_CONSULTA_LIBRE + grupo con master=1 => allow
2. DA_CONSULTA_LIBRE + grupo con eliminar=1 => allow
3. DA_CONSULTA_LIBRE + grupo deny + usuario allow (solo si no hay fila grupo, fallback estricto) => validar precedencia
4. DA_CONSULTA_LIBRE + sin fila grupo + usuario master=1 => allow
5. DA_CONSULTA_LIBRE + sin fila grupo + usuario eliminar=1 => allow
6. DA_CONSULTA_LIBRE + sin fila grupo + sin fila usuario => deny
7. DA_CONSULTA_LIBRE + IdUsuarioDa faltante => deny/controlado
8. SourceModule inválido => validation
9. GD_PRODUCCION => comportamiento intacto
10. WORKFLOW => comportamiento intacto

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
Actualizar obligatoriamente:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Implementacion-Validacion-Delete-
  StorageEngine.md

Agregar:

- nuevo SourceModule DocuArchi libre
- política grupo→usuario fallback
- deny por ausencia total
- relación IdUsuarioDa/RELACION_DA
- uso de relacion_usu_grup
- consultas nuevas (permisos_grupos_gabinetes, permisos_usuarios_gabinetes)
- coexistencia con ownership/workflow/firmas/expediente
- matriz de escenarios consolidada por módulo

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTO DE PRUEBAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Actualizar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Pruebas-Validacion-Delete-
  StorageEngine.md

Agregar:

- casos de permisos por grupo
- fallback a usuario
- ausencia total => deny
- evidencia de pruebas y resultados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Código:

- DeleteSourceModuleCatalog actualizado
- nueva regla DeleteDocuarchiGabinetePermissionRule
- provider actualizado
- repository actualizado
- DI actualizado
- tests actualizados/agregados

Documentación:

- implementación técnica
- pruebas
- matriz de escenarios por módulo

Reporte final:

- archivos modificados
- decisiones de compatibilidad
- riesgos residuales
- resultados de build/tests

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
✔ SourceModule DocuArchi libre soportado
✔ permiso de eliminación por gabinete implementado
✔ prioridad grupo→usuario fallback implementada
✔ ausencia total de permiso = DENY
✔ GD_PRODUCCION intacto
✔ WORKFLOW intacto
✔ DapperCrudEngine + QueryOptions obligatorios
✔ validación runtime completa
✔ mapping 403 intacto para autorización
✔ tests completos
✔ documentación SCRUM-216 actualizada

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- NO romper GD_PRODUCCION
- NO romper WORKFLOW
- NO cambiar endpoint delete
- NO cambiar contratos AppResponses
- NO usar SQL inseguro/manual
- NO duplicar lógica ya existente
- NO bypass por ausencia de permisos
- NO alterar semántica de DeleteWorkflowStateRule en este ticket

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Implementar validación de eliminación por permisos de gabinete para DocuArchi libre (grupo→usuario, deny por defecto), integrada al restriction pipeline actual,
manteniendo compatibilidad legacy, seguridad SQL, observabilidad enterprise y actualización completa de documentación técnica existente en SCRUM-216.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-222-implementacion-validar-permisos-eliminar.