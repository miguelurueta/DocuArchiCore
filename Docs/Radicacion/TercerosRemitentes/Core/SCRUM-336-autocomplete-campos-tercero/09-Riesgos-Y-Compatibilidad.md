# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia endpoints existentes de formulario, crear, editar o eliminar tercero.
- No modifica `rowTomSelect`.
- No modifica `ReturnAutoComplete`.
- No modifica `ParameterAutoComplete`.
- No consume ASMX.

## Riesgos Residuales

| Riesgo | Mitigacion |
|---|---|
| Metadata legacy marca autocomplete sin fuente real suficiente. | Service retorna `TERCEROS_AUTOCOMPLETE_NOT_APPLICABLE` si el campo no esta habilitado. |
| Busquedas frecuentes por tecla. | Limite backend fijo de 10 y busqueda por prefijo. |
| Campo tecnico malicioso enviado por cliente. | Service valida contra metadata y repository valida identificadores. |
| Diferencia entre base de datos real y mocks. | Se agrego E2E live ejecutable en `Tools/e2e-agent/test/scrum336TercerosAutocomplete.live.e2e.test.js`; queda pendiente corrida completa con `RUN_SCRUM336_LIVE_E2E=1`, `E2E_USER`, `E2E_PASSWORD` y BD real. |

## Rollback

- Remover accion `AutocompleteCampo` del controller.
- Remover metodo `AutocompleteCampoAsync` del service.
- Remover metodo `SolicitaOpcionesAutocompleteCampoAsync` del repository.
- Remover DTOs `TerceroCampoAutocompleteRequestDto` y `TerceroCampoAutocompleteOptionDto` si ningun consumidor los usa.
- Mantener intactos endpoints CRUD de terceros y `autoCompleteTercero` legacy.
