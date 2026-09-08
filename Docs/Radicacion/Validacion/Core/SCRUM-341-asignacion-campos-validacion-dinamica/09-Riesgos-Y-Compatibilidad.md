# Riesgos Y Compatibilidad

## Compatibilidad

| Superficie | Estado |
|---|---|
| `listaPlantilla` | Compatible; metadata aditiva. |
| `autoCompleteTercero` | Sin cambios. |
| `solicitaAutoCompleteDestinatarioRestriccion` | Sin cambios. |
| Registro de radicacion | Sin cambios directos. |
| Swagger/OpenAPI | Endpoint documentado por action nueva en controller existente. |
| Base de datos | Sin migraciones ni cambios de schema. |

## Riesgos Residuales

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Metadata `rel_campos_val_radic` incorrecta | Destinos no se asignan o se asignan mal. | E2E real cubre escenario vivo; errores funcionales reportan configuracion. |
| Regla legacy visual `DESTINATARIO_COR -> REMITENTE_COR` no hardcodeada | Si negocio la exige sin metadata, faltaria paridad puntual. | Metadata sigue como fuente de verdad; agregar regla futura solo con aprobacion y prueba dedicada. |
| Frontend usa labels visibles en vez de ids | Request invalido o campo no permitido. | Documento frontend prohibe parseo de textos visibles. |
| Token sin `defaulalias` | API no puede resolver DB. | Error funcional `VALIDACION_DINAMICA_CLAIM_REQUIRED`. |

## Riesgos Cerrados

| Riesgo | Evidencia de cierre |
|---|---|
| E2E real no ejecutada | Cerrado. `RUN_SCRUM341_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum341ValidacionDinamicaRadicacion.live.e2e.test.js` paso 2/2. |
| `IDENTIFICACION_REMITENTE` marcado indebidamente | Cerrado. E2E final valida `dynamicDestinationNames=["CODIGOCLIENTE"]`. |

## Rollback

- Quitar metadata aditiva revierte el bloqueo visual desde `listaPlantilla`.
- Quitar endpoint y registro DI revierte la API nueva.
- No se requiere rollback de datos.

## Decision Pendiente Futura

Si negocio exige paridad exacta para la excepcion visual legacy `DESTINATARIO_COR -> REMITENTE_COR` aun cuando no exista metadata moderna, debe abrirse SCRUM separado con:

- Regla explicita aprobada.
- Test unitario dedicado.
- E2E real.
- Documentacion de impacto frontend.
