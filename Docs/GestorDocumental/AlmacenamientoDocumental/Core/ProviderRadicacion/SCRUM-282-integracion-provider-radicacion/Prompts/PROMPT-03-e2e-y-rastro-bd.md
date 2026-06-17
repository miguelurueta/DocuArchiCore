# PROMPT-03 E2E Y Rastro BD

## Regla obligatoria

Las pruebas E2E son obligatorias y deben dejar registro real de datos en tablas. No basta con HTTP 200 ni con mocks.

## Semillas obligatorias

| Escenario | Gabinete | Debe validar |
|---|---|---|
| Radicado interno con anexo | `CORRESPO` | Provider resuelve expediente y registra `ra_anexos_respuesta`. |
| Radicado externo | `ESAL` | `ProviderSpecificExternalStrategy` resuelve expediente sin anexo si no se envia `IdRespuestaRadicado`. |
| Radicado-only | `CONTABIL` u otro gabinete valido | Provider infiere expediente sin `Expediente.IdExpediente` ni `IdRespuestaRadicado`. |
| Concurrencia | `CORRESPO` | IDs unicos, sin duplicados, sin deadlocks, sin rollback. |

## Campos esperados

Validar al menos:

- `RADICADO`, `NUMERORADICA` o equivalente del gabinete.
- `ENLASE`.
- `ID_EXPEDIENTE`.
- `EXPEDIENTE`.
- `ID_TIPO_EXPEDIENTE`.
- `ID_TIPO_UNIDAD_DOCUMENTAL`.
- `ID_AREA`, `ID_SERIE`, `ID_SUB_SERIE` cuando el gabinete los tenga.
- `ID_TIPODOCUMENTO`.
- `TIPODOCUMENTO`.
- `ID_CLASE_DOCUMENTO`.
- `CLASEDOCUMENTO` o `CLASEDOCUMENT`, segun nombre real del gabinete.
- `FECHAELABORACION` cuando exista.

## Evidencia minima

Cada E2E debe reportar:

- Summary JSON y HTML del agente.
- `RequestId`.
- Estrategia usada.
- Fuente final (`sourceName`).
- ID en tabla dinamica del gabinete.
- ID en `registro_producion_documental`.
- ID en `ra_anexos_respuesta` cuando aplique.
