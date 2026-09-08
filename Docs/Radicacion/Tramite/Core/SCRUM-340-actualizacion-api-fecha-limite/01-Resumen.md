# SCRUM-340 - Actualizacion API Fecha Limite

## Objetivo

Extender el endpoint existente de fecha limite de respuesta para aceptar `fechaBase` opcional cuando se recalcula el plazo por cambio de tipo de tramite sobre un radicado existente.

## Alcance

- Endpoint existente: `GET /api/tramite/tramites/solicitaFechaLimiteRespuesta`.
- Parametro nuevo compatible: `fechaBase=yyyy-MM-dd`.
- Sin `fechaBase`, el comportamiento se conserva y usa la fecha actual del proveedor del servicio.
- Con `fechaBase`, el calculo inicia desde esa fecha y cuenta dias habiles desde el dia siguiente.

## Repos Impactados

| Repo | Impacto |
|---|---|
| `DocuArchi.Api` | Controller recibe query opcional y delega al service. |
| `MiApp.Services` | Service calcula con fecha base opcional y sanitiza errores. |
| `DocuArchiCore` | Tests, OpenSpec y documentacion. |

## Fuera De Alcance

- No se cambia `FechaLimiteRespuestaDto`.
- No se crean repositories.
- No se cambia la ruta base `api/tramite`.
- No se calculan feriados en frontend.

