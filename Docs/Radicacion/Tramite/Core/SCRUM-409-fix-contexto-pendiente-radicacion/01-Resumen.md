# SCRUM-409 - Fix contexto pendiente radicacion

## Resumen

SCRUM-409 extiende de forma aditiva `GET /api/radicacion/pendientes/estado-activo` para retornar `ContextoDocumental.TipoPlantillaTramite`. El campo representa la direccion persistida de la radicacion activa y permite que frontend consuma Tipologias V2 sin deducir la direccion desde plantilla default o estado visual.

## Alcance

- Agregar `TipoPlantillaTramite` a `RadicacionPendienteContextoDocumentalDto`.
- Mapear `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado` en `RadicacionPendienteEstadoActivoService`.
- Conservar `ContextoDocumental.IdTipoTramite` desde `tipo_doc_entrante.tipo_tramite`.
- Actualizar pruebas focales, contrato E2E read-only y documentacion tecnica.

## Fuera de Alcance

- No crea endpoints.
- No cambia estados de radicacion.
- No crea workflow.
- No consulta Tipologias V2 desde estado-activo.
- No cambia esquema de base de datos.
