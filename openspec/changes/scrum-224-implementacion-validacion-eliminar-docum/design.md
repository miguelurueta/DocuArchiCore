## Context

- Jira issue key: SCRUM-224
- Jira summary: IMPLEMENTACION-VALIDACION-ELIMINAR-DOCUMETO-RADICADO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-224

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

PROMPT IMPLEMENTACIÓN — VALIDACIÓN RADICADO RELACIONADO EN DELETE DOCUMENTAL (SIN SIDE EFFECTS) SCRUM-216 — Extensión Restriction Pipeline (Producción/Radicado Guard) (ENTERPRISE FINAL — Read-Only Validation + Compatibilidad Legacy + Clean Architecture) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Senior .NET Maintainer + Arquitecto Backend especialista en: Clean Architecture StorageEngineV2 restriction pipelines reglas de validación documental DapperCrudEngine QueryOptions runtime validation observabilidad enterprise sistemas ECM/documentales críticos compatibilidad legacy ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar una validación nueva para detectar relación “documento de producción ↔ radicado interno” durante el flujo de eliminación documental, basada en legacy, con estas condiciones: La validación es read-only (solo consulta y decide estado). NO ejecutar actualizaciones ( UPDATE ) en etapa de reglas. Reutilizar al máximo componentes existentes. No romper comportamiento vigente del pipeline SCRUM-216. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO (NO ROMPER) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NO romper: DeleteSourceModuleCatalog y reglas de módulos ya implementadas. DeleteOwnershipRule y demás reglas existentes. StorageDeleteRestrictionPipeline y su orden base. contrato endpoint actual de delete. contratos AppResponses . mapping de códigos/status en EliminarDocumentoUseCase . principio actual: reglas de validación sin side effects. Archivos relevantes: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\StorageDeleteRestrictionPipeline.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\IStorageDeleteRestrictionDataProvider.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository\\Repositorio\\GestorDocumental\\EliminarDocumento\\IStorageDeleteLookupRepository.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Models\\Models\\GestorDocumental\\EliminarDocumento\\StorageDeleteSnapshot.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Program.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\EliminarDocumentoUseCase.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA FUNCIONAL LEGACY A TRADUCIR ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Legacy observado: Busca ID_REGISTRO_PRODUCION_DOCUMENTAL en registro_producion_documental por: ID_DOCUMENTO_DOCUARCHI_ALMACEN = id_imagen NOMBRE_GABINETE = nombre_gabinete Si no hay registro producción -> permite. Si hay registro producción, consulta RADICADO en ra_pro_relacion_rad_interno por: registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL = id_registro Si hay radicado relacionado, legacy ejecuta: UPDATE registro_producion_documental SET ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1 Si no hay radicado, permite. Traducción en arquitectura nueva: Implementar solo pasos 1-3 como validación. No ejecutar paso 4 en reglas. Guardar estado en snapshot/context para decisión posterior. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA CRÍTICA DE ARQUITECTURA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO en esta implementación (etapa validación): UPDATE registro_producion_documental ... cualquier escritura DB efectos colaterales en filesystem compensaciones Esta implementación es estrictamente: evaluar marcar estado permitir/bloquear según política definida sin mutar datos. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DISEÑO FUNCIONAL OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear regla nueva: DeleteProductionRadicadoRule Código sugerido: DELETE_PRODUCCION_RADICADO_RELATED Orden sugerido: después de DeleteDocumentExistsRule y antes de reglas finales de consistencia/firmas (ajustar sin romper orden relativo existente). Comportamiento de regla: Si context.Snapshot no existe, resolver snapshot primero con provider (si aplica patrón actual). Evaluar: HasProduccionRecord ProduccionRecordId HasRadicadoRelacion RadicadoRelacionado Política recomendada en este ticket: NO bloquear automáticamente. Permitir y dejar flags en snapshot para ejecución posterior. Si hay inconsistencia técnica, devolver error controlado. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ EXTENSIÓN DE SNAPSHOT (OBLIGATORIA) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Extender: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Models\\Models\\GestorDocumental\\EliminarDocumento\\StorageDeleteSnapshot.cs Agregar campos mínimos: public bool HasProduccionRecord { get; init; }
public long ProduccionRecordId { get; init; } // 0 si no existe
public bool HasRadicadoRelacion { get; init; }
public string? RadicadoRelacionado { get; init; } // null/empty si no existe

Semántica:

- HasProduccionRecord=true solo si existe fila en registro_producion_documental.
- HasRadicadoRelacion=true solo si existe fila relacionada en ra_pro_relacion_rad_interno.
- RadicadoRelacionado debe contener radicado (trim) si aplica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REUTILIZACIÓN OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Reutilizar:

1. IStorageDeleteLookupRepository existente para agregar métodos, no crear repositorio paralelo innecesario.
2. StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync(...) como punto de ensamblaje de snapshot.
3. validación actual de gabinete/alias/ID y regex ya existentes.
4. pipeline y factoría de resultados (StorageDeleteRuleResultFactory) existentes.

PROHIBIDO:

- duplicar validaciones ya presentes en pipeline sin necesidad.
- crear bypasses fuera del patrón actual.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACIÓN ESPERADA (ARCHIVOS Y COMPONENTES)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### MiApp.Repository (editar)

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\EliminarDocumento\IStorageDeleteLookupRepository.cs

Agregar métodos nuevos:

Task<long?> GetProduccionRecordIdByDocumentoGabineteAsync(
    long idAlmacen,
    string nombreGabinete,
    string defaultDbAlias);

Task<string?> GetRadicadoByProduccionRecordIdAsync(
    long idRegistroProduccionDocumental,
    string defaultDbAlias);

### MiApp.Services (editar/agregar)

- Editar:
  D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\IStorageDeleteRestrictionDataProvider.cs
- Agregar regla:
  D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\DeleteProductionRadicadoRule.cs
- Ajustar (si corresponde):
  D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\StorageDeleteRestrictionPipeline.cs

### MiApp.Models (editar)

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\Models\GestorDocumental\EliminarDocumento\StorageDeleteSnapshot.cs

### API DI (editar)

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Program.cs
- registrar DeleteProductionRadicadoRule.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONSULTAS OBJETIVO (READ-ONLY)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

1. registro_producion_documental

- columnas: ID_REGISTRO_PRODUCION_DOCUMENTAL
- filtros:
    - ID_DOCUMENTO_DOCUARCHI_ALMACEN = idAlmacen
    - NOMBRE_GABINETE = nombreGabinete
- Limit = 1

2. ra_pro_relacion_rad_interno

- columna: RADICADO
- filtro:
    - registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL = idRegistro
- Limit = 1

Todo vía DapperCrudEngine + QueryOptions.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN SEGURIDAD Y RUNTIME

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Mantener validaciones de pipeline:

- idAlmacen > 0
- usuarioId > 0
- nombreGabinete requerido + regex
- defaultDbAlias requerido
- sourceModule válido
- requestId requerido

Para esta regla:

- si no hay ProduccionRecordId => no relación, allow.
- si hay ProduccionRecordId y no hay Radicado => allow.
- si hay ambos => marcar flags en snapshot (sin side effect).

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## COMPATIBILIDAD CON OTRAS RESTRICCIONES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

1. No alterar semántica de DeleteWorkflowStateRule.
2. No alterar ownership ni permisos por módulo ya implementados.
3. No reemplazar reglas; solo sumar validación complementaria.
4. No cambiar códigos existentes salvo agregar código nuevo de esta regla si se requiere.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Logs Information:

- inicio de validación producción/radicado
- producción encontrada/no encontrada
- radicado relacionado encontrado/no encontrado
- decisión final de regla

Logs Warning:

- inconsistencias de datos (registro producción inválido, radicado vacío inesperado)

Logs Error:

- fallos de consulta repository/provider

Campos mínimos:

- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- produccionRecordId
- hasProduccionRecord
- hasRadicadoRelacion
- radicadoRelacionado
- ruleDecision
- durationMs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Agregar/actualizar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteProductionRadicadoRuleTests.cs
- si aplica, ajustar:
  StorageDeleteRestrictionPipelineTests.cs
  y tests del provider.

Casos mínimos:

1. Sin registro producción => allow.
2. Con registro producción, sin radicado => allow.
3. Con registro producción y radicado => allow + flags snapshot correctos.
4. Error repository => error controlado (sin excepción no manejada).
5. Compatibilidad: reglas previas siguen comportándose igual.
6. Verificar explícitamente que no se ejecutan updates en esta etapa.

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

Agregar secciones:

1. Nueva validación DeleteProductionRadicadoRule.
2. Alcance read-only (sin side effects en pipeline).
3. Traducción legacy -> diseño actual.
4. Nuevos campos de snapshot.
5. Consultas sobre registro_producion_documental y ra_pro_relacion_rad_interno.
6. Interacción con otras reglas.
7. Riesgo/nota: ESTADO_ELIMINA_PRODUCION_DOCUMENTAL queda para fase de ejecución posterior.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTO DE PRUEBAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Actualizar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Pruebas-Validacion-Delete-
  StorageEngine.md

Agregar:

- escenarios producción/radicado
- evidencia de no side effects
- resultados de pruebas unitarias

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Código:

- DeleteProductionRadicadoRule nuevo
- provider extendido
- repository extendido
- snapshot extendido
- DI actualizado
- tests actualizados/agregados

Documentación:

- implementación técnica actualizada (SCRUM-216)
- pruebas actualizadas
- matriz de escenarios actualizada

Reporte final:

- archivos modificados
- decisiones de compatibilidad
- riesgos residuales
- resultados build/test

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
✔ validación producción/radicado implementada
✔ consultas read-only implementadas
✔ cero side effects en etapa de validación
✔ compatibilidad total con reglas existentes
✔ DapperCrudEngine + QueryOptions obligatorios
✔ tests completos
✔ documentación técnica SCRUM-216 actualizada

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- NO romper GD_PRODUCCION
- NO romper reglas actuales del pipeline
- NO cambiar endpoint delete
- NO cambiar contratos AppResponses
- NO ejecutar UPDATE en validación
- NO SQL inseguro/manual
- NO duplicar lógica existente sin necesidad

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Implementar la validación de “documento de producción relacionado con radicado” como regla read-only del pipeline de SCRUM-216, respetando arquitectura limpia,
reutilizando componentes existentes, evitando side effects en validación y actualizando en detalle la documentación técnica obligatoria en la ruta indicada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-224-implementacion-validacion-eliminar-docum.