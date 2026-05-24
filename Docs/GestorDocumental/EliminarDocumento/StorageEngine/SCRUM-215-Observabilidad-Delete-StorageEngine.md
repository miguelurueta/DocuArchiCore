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
