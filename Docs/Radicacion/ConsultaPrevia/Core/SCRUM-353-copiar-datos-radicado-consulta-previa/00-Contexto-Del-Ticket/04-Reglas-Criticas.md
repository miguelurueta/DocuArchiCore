# Reglas Criticas

- La API solo prepara payload; no persiste.
- El backend no decide la sobrescritura final; solo informa `sobrescribeValorExistente` y `requiereConfirmacionSobrescritura`.
- Solo se copian campos visibles y compatibles por `nombreCanonico`.
- No se copian campos operativos: `radicado`, `codigoBarras`, `fechaRadicacion`, `idRadicado`, `idPlantilla`, `tipo`, `idExpedienteActual`, `idEstadoRadicado`, `idTarea`, `acciones`.
- Se reportan campos no mapeados con motivo.
- Requiere JWT con claims `defaulalias` y `usuarioid`.
- Errores deben incluir `requestId`, codigo funcional y mensaje sanitizado.
- No se expone SQL, connection strings, rutas fisicas, tokens ni contenido sensible.

