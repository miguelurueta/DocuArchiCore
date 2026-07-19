# Modelo De Requerimientos

## Objetivo

Permitir que StorageEngine almacene anexos de Gestion Respuesta/Workflow cuando el cliente no envia `Expediente`, siempre que `CabinetIndexSeed` permita al backend resolver `IdExpediente` y el request incluya `Trd.IdTipoDocumento`.

## Actores

- Frontend de Gestion Respuesta.
- Workflow.
- API de almacenamiento documental.
- Provider CabinetIndex `RADICACION`.
- Base de datos legacy de expediente, gabinete, inventario e indice electronico.

## Precondiciones

- El request trae `NombreGabinete`, upload temporal completo, `Trd.IdTipoDocumento`, `Trd.NombreTipoDocumento` y `CabinetIndexSeed`.
- El provider `RADICACION` puede resolver `IdExpediente` por radicado, workflow, respuesta radicado, proveedor externo o documento origen.
- El cliente no envia `StorageExpediente`.

## Postcondiciones

- El command efectivo tiene `StorageExpediente.IdExpediente`.
- Si el provider no entrega `IdClaseDocumento`, el backend usa `StorageTrd.IdTipoDocumento`.
- El almacenamiento persiste gabinete, inventario, indice electronico y anexo respuesta cuando aplica.

## Reglas

- No sobrescribir `StorageExpediente.IdClaseDocumento` si venia explicito en el request.
- No sobrescribir `ResolvedExpediente.IdClaseDocumento` si lo resolvio el provider.
- Usar `StorageTrd.IdTipoDocumento` solo como fallback cuando `IdExpediente > 0` y no hay clase documental efectiva.
- No inventar `IdClaseDocumento` si no existe TRD valido.
- No exigir `UNIDAD_CONSERVA` cuando no existe `IdUnidadConservacion`.

## Flujo

1. API recibe `POST /api/gestor-documental/almacenamiento`.
2. Use case ejecuta CabinetIndex antes de validar almacenamiento.
3. Provider `RADICACION` resuelve expediente e indices heredables.
4. Use case completa clase documental desde TRD si aplica.
5. Validadores revisan command efectivo.
6. Orquestador ejecuta reserva, transaccion, fisico y XML de indice.

## Criterios

- E2E real con datos `CORRESPO / 2600466700021` pasa.
- `POST /api/gestor-documental/almacenamiento` retorna HTTP 200.
- No aparece `EXP_CLASE_REQUIRED`.
- Log muestra `source=StorageTrd.IdTipoDocumento`.

## Fuera De Alcance

- Cambios en frontend.
- Cambios en controller.
- Cambios en DTO publico.
- Crear providers nuevos como `WORKFLOW`.
- Cambiar semantica de `ID_TIPODOCUMENTO` o `ID_CLASE_DOCUMENTO`.
