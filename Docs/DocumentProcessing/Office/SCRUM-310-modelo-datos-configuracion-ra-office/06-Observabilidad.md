# Observabilidad

## Eventos / Logs

- Configuracion Office resuelta.
- Fallback Office usado cuando no hay perfil/motor DB compatible.
- Job Office preparado.
- Fallo de resolucion de configuracion.

## Campos Obligatorios

- `requestId`: no existe en todos los DTOs de SCRUM-310; se hereda del consumidor cuando exista.
- `usuarioId`: se registra como usuario tecnico/operativo al crear jobs cuando el consumidor lo entregue.
- `operationId`: obligatorio en requests.
- `stableSourceId`: obligatorio en requests.
- `profileKey`: perfil DB o fallback seleccionado.
- `provider`: proveedor efectivo.
- `durationMs`: recomendado para integracion posterior; SCRUM-310 registra eventos funcionales.
- `errorCode`: incluido en respuestas funcionales de error.
- `metaStatus`: se refleja como `Success`/error en DTOs internos y status de job.

## Auditoria Persistida

`ra_office_job.selected_config_json` conserva el snapshot efectivo con:

- provider,
- profile key,
- engine/profile id,
- extensiones,
- limites,
- politica de artefactos,
- fallback usado,
- razon de fallback,
- fecha de resolucion.

## Restricciones De Seguridad

No registrar:

- contenido documental,
- tokens,
- passwords,
- connection strings,
- SQL sensible,
- rutas de binarios como unica fuente de verdad.
