# Observabilidad

## Eventos Sugeridos

- `terceros_edicion_campos_modificados_detected`
- `terceros_edicion_reglas_filtradas`
- `terceros_edicion_regla_evaluada`
- `terceros_edicion_regla_omitida_sin_cambio`

## Fase

Fases recomendadas:

- `cargar_registro_actual`
- `fusionar_valores_efectivos`
- `detectar_campos_modificados`
- `filtrar_reglas_edicion`
- `evaluar_reglas_aplicables`
- `persistir_edicion`

## Log

Los logs deben ser estructurados por fase y permitir correlacion por `requestId` sin exponer valores sensibles.

## Campos

- `requestId`
- `usuarioId`
- `idScript`
- `idPlantillaValidacion`
- `idRegistro`
- `codigoRegla`
- `camposModificadosCount`
- `reglasEvaluadasCount`
- `reglasOmitidasCount`
- `durationMs`
- `errorCode`
- `metaStatus`

## Sanitizacion

No registrar:

- tokens
- passwords
- connection strings
- SQL sensible
- contenido documental
- valores completos sensibles
- stack traces completos en respuestas publicas
