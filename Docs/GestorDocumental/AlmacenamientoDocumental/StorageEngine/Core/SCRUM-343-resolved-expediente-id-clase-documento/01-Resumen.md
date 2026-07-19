# SCRUM-343 - IdClaseDocumento en expediente resuelto por provider

## Resumen

Gestion Respuesta/Workflow puede adjuntar anexos usando `CabinetIndexSeed.ProviderKey = RADICACION` sin enviar `Expediente` desde el cliente. En el caso real `CORRESPO / 2600466700021`, el provider resolvia `IdExpediente=576`, pero dejaba `IdClaseDocumento` vacio. Luego el validador de expediente rechazaba el almacenamiento con `EXP_CLASE_REQUIRED`.

## Objetivo

Completar en backend `StorageExpediente.IdClaseDocumento` desde `StorageTrd.IdTipoDocumento` cuando un provider CabinetIndex resuelve `IdExpediente` pero no resuelve la clase documental, manteniendo prioridad de datos explicitos y sin cambiar el contrato publico.

## Endpoint

`POST /api/gestor-documental/almacenamiento`

## Decision

Cuando un provider CabinetIndex resuelve `IdExpediente` y no resuelve `IdClaseDocumento`, almacenamiento completa `IdClaseDocumento` desde `StorageTrd.IdTipoDocumento` si el valor es valido.

El E2E real tambien evidencio que el caso es expediente-only: no trae unidad de conservacion. Por tanto, `UNIDAD_CONSERVA` solo se exige cuando existe `IdUnidadConservacion`; no se exige para actualizar folios del expediente sin unidad.

## No Alcance

- No cambia frontend.
- No cambia controller.
- No cambia DTO publico.
- No cambia repositorios ni consultas legacy.
- No crea ruta paralela de almacenamiento.
