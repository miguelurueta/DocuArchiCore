# Reglas Criticas

## Reglas SCRUM-391

- `referencia` es opcional y se omite del JSON; nunca se devuelve como `null`.
- El ID se obtiene únicamente de `rad_gestion` con alias autenticado, plantilla y tipo ya validados. `camposDestinoActuales` nunca lo alimenta ni lo reemplaza.
- El tercero externo debe existir en `destinatario_externo`; el interno debe existir y estar activo.
- No se registran valores visibles ni IDs de referencia en logs. El preview sigue siendo de solo lectura y propaga `CancellationToken`.

- La API solo prepara payload; no persiste.
- El backend no decide la sobrescritura final; solo informa `sobrescribeValorExistente` y `requiereConfirmacionSobrescritura`.
- Solo se copian campos visibles y compatibles por `nombreCanonico`.
- No se copian campos operativos: `radicado`, `codigoBarras`, `fechaRadicacion`, `idRadicado`, `idPlantilla`, `tipo`, `idExpedienteActual`, `idEstadoRadicado`, `idTarea`, `acciones`.
- Se reportan campos no mapeados con motivo.
- Requiere JWT con claims `defaulalias` y `usuarioid`.
- Errores deben incluir `requestId`, codigo funcional y mensaje sanitizado.
- No se expone SQL, connection strings, rutas fisicas, tokens ni contenido sensible.

