# Cambios técnicos y compatibilidad

| Área | Antes | Implementación SCRUM-498 |
|---|---|---|
| ValidateParent | EstadoRespuesta <= 0 causaba INACTIVE | Solo EstadoRespuesta < 0 es restrictivo por ese predicado |
| Identificador / existencia | ID no positivo o padre inexistente rechazados | Sin cambio |
| Aprobación | EstadoAprobacion negativo rechazado | Sin cambio; null, cero y positivo son compatibles |
| Estado null / positivo | Compatible salvo otra restricción | Sin cambio |
| Detalle | null o cero podían describirse como inactividad/anulación | Se identifica ID, estado negativo o aprobación negativa según la restricción efectiva |
| Firma pública | IStorageAnexoRespuestaValidator.ValidateParent | Se conserva por compatibilidad con StorageTransactionCoordinator y sus pruebas |
| Auxiliar privado | BuildParentNotEligibleUserDetail | DescribirRestriccionDelPadre, sin contrato externo |

## Límites transaccionales

El coordinador lee el padre mediante `ValidateRespuestaRadicadoAsync` usando la conexión y transacción existentes. El repositorio conserva `QueryLockMode.ForUpdate` y `OptionForUpdate: true`. Después de validar padre y esquema se consulta duplicado y se inserta una relación antes del commit. Fallos independientes mantienen rollback y su reporte; la fase física y su compensación permanecen en la orquestación existente.

Este SCRUM no reescribe coordinador, repositorio ni esquema. Las pruebas focales verifican la interacción transaccional con interfaces simuladas; la comprobación de persistencia física y MySQL real se realizará en fase 6.

## H-01 — resolución HTTP

El catálogo de anexos declara NOT_FOUND=404 e INACTIVE=409. El controlador usa `StorageErrorResponseFactory.ResolveHttpStatus`, que consulta el catálogo genérico; para estos códigos el fallback inspeccionado es 500. Además, los fallos con status inferior a 500 se convierten a BadRequest por ese método. La caracterización HTTP efectiva de fase 6 debe conservar esta distinción. No se cambia la resolución en el FIX de estado 0 ni se afirma un HTTP histórico del incidente.

## Alcance documental

La tabla Roslyn de `04-Funciones.md` cubre los archivos enumerados en `documentation-local.json`. El recorrido externo se ha inspeccionado y hasheado en evidencia 03; no representa una auditoría exhaustiva del endpoint, autenticación global, Dapper, upload temporal o UI.
