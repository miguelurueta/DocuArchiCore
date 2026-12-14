# Consumo frontend — SCRUM-508

No se implementa UI en este encargo. El consumidor debe cargar GET al abrir sesión, conservar revision junto al borrador y enviar ambos valores del par con expectedRevision al guardar. Los identificadores de catálogo son códigos, sin CSS ni URL.

Tras HTTP 200, reemplazar el estado local por data confirmada. Para restablecer usar PUT blue/none con la revisión conocida. Un 409 exige volver a consultar y resolver el borrador; no sustituir la revisión ni repetir automáticamente. En errores de red, 500/503 o commit incierto, un GET permite reconciliar el estado. Un mensaje funcional procede de errors[].UserMessage y el requestId permite correlacionar diagnóstico.

No enviar ids de cuenta, empresa, conexión o fechas. No asumir que updatedAt crece dentro del mismo segundo ni persistir una revisión antes del éxito confirmado. Logout/nueva sesión no debe borrar preferencias en backend. Respetar no-store; las respuestas son personales.

El contrato está detallado en [API](03-Contrato-API.md). No se acredita una prueba de navegador o integración React por las suites HTTP del backend.

## Objetivo y seguridad

Objetivo: especificar el consumo; no se implementa UI. Seguridad: usar la sesión JWT vigente, no enviar selectores de propietario/empresa/conexión ni guardar tokens en diagnóstico.

## Tabla De Flujo

| Acción | Request | Response | Estados UI |
|---|---|---|---|
| Abrir sesión | GET sin body/query | Par confirmado o defaults | Cargando, cargado, error |
| Guardar | PUT par completo y revisión | HTTP 200 confirmado | Guardando, guardado |
| Resolver conflicto | GET tras 409 | Estado más reciente | Conflicto, revisión del borrador |
| Restablecer | PUT blue/none y revisión | Misma regla de versión | Guardando, guardado |

## Manejo De Errores

Mostrar errors[].UserMessage y conservar requestId para soporte. 401 requiere autenticación, 403 impide acceso, 400 corrige solicitud, 409 exige reconciliar el borrador. Ante red/500/503 consultar el estado antes de repetir un guardado.

## Valores Que Frontend Debe Conservar

Par confirmado, revision y borrador local; updatedAt es informativo y no reemplaza la revisión. Evitar caché compartida y respetar no-store.

## Checklist de consumo

- Enviar exactamente los tres campos del PUT.
- Reemplazar estado solo por respuesta confirmada.
- No corregir expectedRevision automáticamente tras un 409.
- Reconciliar resultados inciertos mediante GET.
- No borrar la preferencia al cerrar sesión.
