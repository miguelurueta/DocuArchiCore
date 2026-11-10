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

El coordinador y el repositorio conservan la secuencia transaccional y el esquema de producción. D-11 preserva el diagnóstico interno y registra fallos con códigos y detalle controlados. El rollback y la compensación se informan por separado. Las pruebas HTTP inyectaron fallos de persistencia y las E2E confirmaron persistencia y rollback con MySQL y disco aislados. [Fase 6](Evidencias/08-Cierre-Fase6.json), [revisión ERR](Evidencias/16-Cierre-Revision-ERR.json).

## H-01 — resolución HTTP

El catálogo de anexos declara NOT_FOUND=404 e INACTIVE=409. El controlador usa `StorageErrorResponseFactory.ResolveHttpStatus`, que consulta el catálogo genérico. Las E2E-04 y E2E-05 observaron el fallback HTTP 500 con el código funcional correspondiente. Además, el método convierte los fallos con status inferior a 500 a BadRequest. El FIX de estado 0 conserva esta resolución y el resultado observado corresponde solo a los fixtures.

## Alcance documental

La tabla Roslyn de `04-Funciones.md` cubre los archivos enumerados en `documentation-local.json`. El recorrido externo se ha inspeccionado y hasheado en evidencia 03; no representa una auditoría exhaustiva del endpoint, autenticación global, Dapper, upload temporal o UI.
