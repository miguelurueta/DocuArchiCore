# SCRUM-215 - Observabilidad Delete StorageEngine (API Boundary)

## Campos mínimos de trazabilidad
- `requestId`
- `idAlmacen`
- `usuarioId`
- `defaulalias` (alias)
- `ipAddress`
- `featureToggleState`
- `durationMs`

## Eventos de log implementados
- Inicio de request delete boundary.
- Error de seguridad por claim inválido.
- Error inesperado del endpoint.
- Fin de request con duración en ms.
- Ejecución de use case boundary.
- Inicio/fin de `StorageDeleteRestrictionPipeline`.
- Evaluacion por regla con `ruleCode`, `ruleOrder`, `canDelete`, `errorCount`, `durationMs`.
- Resolucion de relacion workflow funcional con `idTareaWorkflow`, `idRutaWorkflow`, `nombreRuta`.
- Bloqueo cross-module workflow con `DELETE_WORKFLOW_BLOCKED`.
- Reemplazo workflow transaccional con `replacementId`.

## Principios aplicados
- No exponer stacktrace al cliente.
- Mantener detalle técnico en logs internos.
- Reutilizar mecanismo de logging existente (`ILogger<T>`).

## Troubleshooting rápido
1. Validar claim `defaulalias`.
2. Validar claim `usuarioid` numérico.
3. Confirmar `FeatureFlags:DELETE_STORAGE_ENGINE_V2`.
4. Verificar propagación de `X-Request-Id`.
5. Si responde `DELETE_NOT_IMPLEMENTED`, confirmar que el ticket solo cubre boundary API.
6. Si responde `DELETE_WORKFLOW_BLOCKED`, revisar:
   - `sourceModule`;
   - existencia de fila funcional en `dat_adic_tar{nombreRuta}`;
   - permiso `MASTER_ELIMINAR_REGISTRO`;
   - si el documento principal tiene sustituto.

## Campos workflow SCRUM-238
- `idTareaWorkflow`
- `idRutaWorkflow`
- `nombreRuta`
- `workflowRelationResolved`
- `replacementDocumentId`
- `replacementUpdateExecuted`
- `sourceModule`
