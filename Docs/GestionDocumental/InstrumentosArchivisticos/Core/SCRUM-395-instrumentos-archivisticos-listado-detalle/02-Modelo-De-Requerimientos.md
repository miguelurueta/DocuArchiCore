# SCRUM-395 — Modelo de requerimientos

## Objetivo

Consultar el listado y detalle de instrumentos archivísticos respetando el alcance efectivo derivado por el backend.

## Actores

- Manager documental con permiso `gd.manager.gestion` y alcance global.
- Usuario restringido al organigrama activo que el backend resuelve desde su alias autenticado.

## Precondiciones

- Token válido y alias autenticado disponible mediante `ICurrentUserService`.
- Tenant y organigrama activo resolubles por backend.

## Postcondiciones

- La respuesta usa `AppResponses<T>` y conserva `meta.requestId`.
- Ningún parámetro del cliente amplía el alcance autorizado.

## Reglas

| Requisito | Implementación | Evidencia |
|---|---|---|
| RQ-02 Listado contractual | `GET /api/instrumentos-archivisticos` | Prueba focal y E2E manager/restringido |
| RQ-03 Errores sanitizados | `ErrorCatalog` y `ErrorResponseFactory` | Pruebas 400/404 y excepción repository |
| RQ-04 Scope backend | `InstrumentoArchivisticoScopePolicy` | Policy manager/no manager y E2E real |
| RQ-05 Acceso seguro | Repository con `QueryOptions` | Captura de filtros en prueba unitaria |
| RQ-06 Detalle | `GET /api/instrumentos-archivisticos/{idInstrumento}` | ID inválido, inexistente y E2E |
| RQ-07 E2E real | Escenarios manager y organigrama | Reportes JSON/HTML con datos sanitizados |

## Flujo

El controller obtiene alias y `requestId`; la policy resuelve manager u organigrama activo; el service consulta el repository y mapea TRD/TVD; el controller traduce el código funcional a HTTP.

## Criterios de aceptación

- Manager recibe `scopeEfectivo=GLOBAL`.
- Usuario restringido recibe solo filas de su organigrama activo y `scopeEfectivo=ORGANIGRAMA`.
- `soloActivos=true` excluye inactivos.
- El detalle inválido o inexistente responde 400/404 sin información técnica sensible.

## Fuera de alcance

Series documentales, ciclos, retención, mutaciones y selección de scope u organigrama desde frontend.
