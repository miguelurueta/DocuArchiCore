## Context

- Jira issue key: SCRUM-223
- Jira summary: IMPLEMENTACION-VALIDACION-ELIMINA-DOCUMENTO-COMPARTIDO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-223

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

• # PROMPT IMPLEMENTACIÓN — VALIDACIÓN DOCUMENTO COMPARTIDO (SOLO ETAPA DE VALIDACIÓN) SCRUM-216 — Extensión Restriction Pipeline Shared Document Guard (ENTERPRISE FINAL — Shared Relation Validation + Zero Side Effects + Compatibilidad Legacy) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ ROL ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Actúa como Senior .NET Maintainer + Arquitecto Backend especialista en: Clean Architecture StorageEngineV2 restriction pipelines validación de reglas de negocio en delete documental DapperCrudEngine QueryOptions runtime validation observabilidad enterprise sistemas ECM/documentales críticos compatibilidad legacy ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ OBJETIVO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Implementar una nueva restricción de validación para documentos compartidos, basada en el comportamiento legacy: Detectar si el documento ( idAlmacen + nombreGabinete ) está relacionado en ra_cd_doumentos_gabinete_compartidos . Validar si el registro principal existe en ra_cd_documentos_compartidos . Marcar resultado funcional de restricción en el pipeline para que fases posteriores puedan decidir la acción. IMPORTANTE: Esta implementación es SOLO de validación. NO debe ejecutar updates/side effects en esta etapa. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ CONTEXTO OBLIGATORIO (NO ROMPER) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ NO romper: DeleteSourceModuleCatalog actual. DeleteOwnershipRule actual ( GD_PRODUCCION y extensiones vigentes). StorageDeleteRestrictionPipeline actual. DeleteWorkflowStateRule actual. contrato endpoint delete actual. contratos AppResponses actuales. mapping actual de errores ( EliminarDocumentoUseCase ). Archivos relevantes: D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\StorageDeleteRestrictionPipeline.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\Restriction\\IStorageDeleteRestrictionDataProvider.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Repository\\Repositorio\\GestorDocumental\\EliminarDocumento\\IStorageDeleteLookupRepository.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Models\\Models\\GestorDocumental\\EliminarDocumento\\StorageDeleteSnapshot.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\DocuArchi.Api\\Program.cs D:\\imagenesda\\GestorDocumental\\DocuArchiCore\\MiApp.Services\\Service\\GestorDocumental\\EliminarDocumento\\EliminarDocumentoUseCase.cs ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA FUNCIONAL CRÍTICA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La validación legacy “documento compartido” debe traducirse a este comportamiento: Buscar relación en ra_cd_doumentos_gabinete_compartidos : clave: ID_IMAGEN=idAlmacen + NOMBRE_GABINETE=nombreGabinete campo: RA_CD_DOCUMENTOS_COMPARTIDOS_ID_RA_CD_DOCUMENTOS_COMPARTIDOS Si no hay relación: documento NO compartido activo => permitir paso de la regla. Si hay relación: validar existencia del registro principal en ra_cd_documentos_compartidos por ID_RA_CD_DOCUMENTOS_COMPARTIDOS . Si principal no existe: tratar como relación huérfana => permitir paso de la regla. Si principal existe: marcar el documento como “compartido activo” en snapshot/contexto de validación. NO bloquear automáticamente en esta regla. NO ejecutar update aquí. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA DE ARQUITECTURA CRÍTICA (SIDE EFFECTS) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ PROHIBIDO en esta etapa de validación: UPDATE registro_producion_documental set ESTADO_ELIMINA_PRODUCION_DOCUMENTAL=1 cualquier escritura DB/FS compensaciones La regla solo evalúa y anota estado de negocio para fases posteriores. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ REGLA GLOBAL DB OBLIGATORIA ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Todo acceso DB debe usar: DapperCrudEngine QueryOptions PROHIBIDO: SQL manual inseguro ExecuteAsync directo QueryAsync directo concatenación/interpolación insegura ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ TRY/CATCH OBLIGATORIO ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Aplicar try/catch en: nueva regla de documento compartido nuevos métodos provider nuevos métodos repository Reglas: logging estructurado no exponer stacktrace en response detalles técnicos solo en logs respuesta funcional controlada ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ SOURCE MODULES Y ALCANCE ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ La regla puede ser: global (aplica para todos los módulos permitidos), o condicionada por SourceModule (si la política funcional lo exige). En ambos casos: no alterar aceptación/normalización de módulos ya vigente. no introducir bypass. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ DISEÑO FUNCIONAL OBLIGATORIO (VALIDACIÓN PURA) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Crear una regla nueva de pipeline: Nombre sugerido: DeleteSharedDocumentRule Código sugerido: DELETE_SHARED_ACTIVE Orden sugerido: posterior a DeleteDocumentExistsRule y antes de reglas que dependan de estado de negocio (ej. ownership avanzada). Resultado: nunca muta base de datos. en caso de compartido activo, puede: permitir con flag en snapshot, o bloquear con código de negocio (solo si política actual define bloqueo inmediato). por defecto recomendado en este ticket: permitir y marcar flag, sin side effects. ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ MODELO / SNAPSHOT (EXTENSIÓN OBLIGATORIA) ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━ Extender StorageDeleteSnapshot con campos mínimos: public bool HasSharedDocumentRelation { get; init; }
public long SharedDocumentRecordId { get; init; } // 0 si no aplica
public bool IsSharedDocumentRecordActive { get; init; }

Regla:

- HasSharedDocumentRelation = true si existe fila en ra_cd_doumentos_gabinete_compartidos.
- IsSharedDocumentRecordActive = true si existe fila principal en ra_cd_documentos_compartidos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACIÓN ESPERADA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### MiApp.Services (editar/agregar)

1. Editar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\IStorageDeleteRestrictionDataProvider.cs
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\StorageDeleteRestrictionPipeline.cs (si
  requiere orden/validaciones adicionales)
- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\StorageDeleteRuleResultFactory.cs (si
  requiere helper nuevo)

2. Agregar nuevo componente:

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\EliminarDocumento\Restriction\Rules\DeleteSharedDocumentRule.cs

### MiApp.Repository (editar)

3. Editar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\EliminarDocumento\IStorageDeleteLookupRepository.cs

### MiApp.Models (editar)

4. Editar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\Models\GestorDocumental\EliminarDocumento\StorageDeleteSnapshot.cs

### API DI (editar)

5. Editar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Program.cs
- registrar DeleteSharedDocumentRule en DI con AddScoped<IStorageDeleteRestriction,...>.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PROVIDER METHODS NUEVOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Exponer en IStorageDeleteRestrictionDataProvider (si no se resuelve todo en ResolveSnapshotAsync):

Task<SharedDocumentRestrictionState> ResolveSharedDocumentStateAsync(
    long idAlmacen,
    string nombreGabinete,
    string defaultDbAlias,
    CancellationToken cancellationToken = default);

DTO sugerido:

public sealed class SharedDocumentRestrictionState
{
    public bool HasRelation { get; init; }
    public long SharedRecordId { get; init; } // 0 si no hay
    public bool IsActiveSharedRecord { get; init; }
}

Alternativa recomendada:

- resolver esta información dentro de ResolveSnapshotAsync y no duplicar llamadas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORY METHODS NUEVOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Agregar en IStorageDeleteLookupRepository:

Task<long?> GetSharedDocumentRecordIdByImageAndGabineteAsync(
    long idAlmacen,
    string nombreGabinete,
    string defaultDbAlias);

Task<bool> ExistsSharedDocumentRecordAsync(
    long idRegistroDocumentoCompartido,
    string defaultDbAlias);

Tabla 1:

- ra_cd_doumentos_gabinete_compartidos
- columnas: ID_IMAGEN, NOMBRE_GABINETE, RA_CD_DOCUMENTOS_COMPARTIDOS_ID_RA_CD_DOCUMENTOS_COMPARTIDOS

Tabla 2:

- ra_cd_documentos_compartidos
- columna: ID_RA_CD_DOCUMENTOS_COMPARTIDOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN SEGURIDAD GABINETE

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
nombreGabinete:

- requerido
- trim obligatorio
- regex ^[A-Za-z0-9_]+$
- solo después de validar regex puede usarse como identificador lógico en consultas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIÓN RUNTIME OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Validar:

- idAlmacen <= 0
- nombreGabinete vacío o inválido
- defaultDbAlias vacío
- sourceModule inválido (validación actual del pipeline)

Si falla:

- respuesta controlada (validation/runtime invalid)
- no continuar evaluación de regla.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Logs Information:

- inicio validación documento compartido
- relación encontrada/no encontrada
- registro principal activo/no activo
- decisión de regla (allow/mark/block)

Logs Warning:

- relación huérfana detectada
- inconsistencias de datos

Logs Error:

- error repository/provider
- error al construir snapshot

Campos obligatorios:

- requestId
- sourceModule
- nombreGabinete
- idAlmacen
- sharedRecordId
- hasSharedRelation
- isSharedRecordActive
- ruleDecision
- durationMs

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MAPEO FUNCIONAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Mantener mapping existente en EliminarDocumentoUseCase.
Si introduces código nuevo de bloqueo, debes mapearlo sin romper contratos actuales.

Recomendación para este ticket:

- evitar nuevos bloqueos HTTP por ahora.
- registrar estado en snapshot y dejar decisión de acción para fase de ejecución.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Agregar/actualizar pruebas en:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\DeleteSharedDocumentRuleTests.cs
- ajustar StorageDeleteRestrictionPipelineTests.cs si cambia orden de reglas.
- ajustar pruebas de provider/repository asociadas.

Casos mínimos:

1. Sin relación en ra_cd_doumentos_gabinete_compartidos => allow, flags en false.
2. Con relación + principal inexistente => allow, relación huérfana.
3. Con relación + principal existente => allow con IsSharedDocumentRecordActive=true (sin side effect).
4. Error repo en lookup => error controlado.
5. nombreGabinete inválido => validation/runtime invalid.
6. Compatibilidad: GD_PRODUCCION no cambia comportamiento observable.
7. Compatibilidad: otras reglas actuales no se alteran.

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

Agregar sección detallada:

1. Nueva regla DeleteSharedDocumentRule.
2. Diferencia entre validación y ejecución (sin side effects en pipeline).
3. Flujo de resolución:
    - tabla relación gabinete compartido,
    - tabla principal de compartidos.
4. Campos nuevos de snapshot y significado.
5. Política para relaciones huérfanas.
6. Coexistencia con resto de reglas.
7. Riesgo funcional: update ESTADO_ELIMINA_PRODUCION_DOCUMENTAL queda fuera de esta etapa.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTO PRUEBAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Actualizar:

- D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\GestorDocumental\EliminarDocumento\StorageEngine\SCRUM-216-Pruebas-Validacion-Delete-
  StorageEngine.md

Agregar:

- matriz de escenarios documento compartido
- evidencias de test unitarios
- validación de no side effects en fase de reglas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Código:

- DeleteSharedDocumentRule nuevo
- provider actualizado
- repository actualizado
- snapshot extendido
- DI actualizado
- tests actualizados/agregados

Documentación:

- implementación técnica actualizada (SCRUM-216)
- pruebas actualizadas
- matriz de escenarios

Reporte final:

- archivos modificados
- decisiones de compatibilidad
- riesgos residuales
- resultados de build/test

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
✔ validación documento compartido implementada
✔ detección de relación y estado principal implementada
✔ cero side effects en etapa de validación
✔ compatibilidad total con reglas existentes
✔ DapperCrudEngine + QueryOptions obligatorios
✔ tests completos
✔ documentación SCRUM-216 actualizada

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- NO romper GD_PRODUCCION
- NO cambiar endpoint
- NO cambiar contratos AppResponses
- NO ejecutar UPDATE en etapa de validación
- NO SQL inseguro/manual
- NO duplicar lógica existente innecesaria

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Implementar la restricción de “documento compartido” como validación pura dentro del restriction pipeline de SCRUM-216, separando completamente evaluación de reglas
y efectos de ejecución, manteniendo compatibilidad legacy y actualizando la documentación técnica existente en la ruta indicada.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-223-implementacion-validacion-elimina-docume.