# Documento técnico frontend

El cliente envía `idInstrumento`, `idSerie`, `idSubSerie` opcional y `fechaBase` en formato `yyyy-MM-dd`. No envía alias, usuario, tipo de instrumento ni años de retención.

Debe tratar `meta.Status=warning` como respuesta 200 válida y mostrar `warnings` sin inventar fechas nulas. Debe conservar `X-Correlation-ID` para soporte. Los errores funcionales se consumen desde `errors[].Code`, `Field` y `UserMessage`.
