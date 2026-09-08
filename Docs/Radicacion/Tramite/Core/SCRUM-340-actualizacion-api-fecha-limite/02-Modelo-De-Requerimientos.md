# Modelo De Requerimientos

## Actores

- Frontend de radicacion.
- Usuario autenticado.
- API de tramite.

## Precondiciones

- El request tiene claim `defaulalias` valido.
- Existe plantilla default de radicacion para el alias.
- El tipo de tramite puede tener `numero_dias_vence` configurado.

## Reglas De Negocio

- `fechaBase` es opcional.
- Si `fechaBase` no viene, se usa `_todayProvider().Date`.
- Si `fechaBase` viene, se usa `fechaBase.Value.Date`.
- La fecha base no cuenta como dia habil.
- Se excluyen sabados, domingos y feriados activos.
- Si `numero_dias_vence <= 0`, se retorna `success=true` y `data=null`.
- `idTipoTramite <= 0` retorna error de validacion.

## Criterios De Aceptacion

- El endpoint sin `fechaBase` sigue funcionando.
- El endpoint con `fechaBase=2026-07-16` calcula desde `2026-07-16`.
- La respuesta mantiene `AppResponses<FechaLimiteRespuestaDto>`.
- Los errores inesperados no exponen `Exception.Message`.

