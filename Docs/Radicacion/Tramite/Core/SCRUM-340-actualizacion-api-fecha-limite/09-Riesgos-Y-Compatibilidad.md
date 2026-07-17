# Riesgos Y Compatibilidad

## Compatibilidad

- Compatible hacia atras porque `fechaBase` es opcional.
- El DTO de salida no cambia.
- La ruta HTTP no cambia.
- El wrapper `AppResponses<FechaLimiteRespuestaDto>` no cambia.

## Riesgos Residuales

- Si frontend envia una fecha con formato no parseable, model binding de ASP.NET Core puede marcar el request como invalido antes de entrar al controller.
- Si la base no tiene feriados actualizados, el calculo refleja esa configuracion.
- El endpoint conserva convencion legacy de ruta `api/tramite`.

