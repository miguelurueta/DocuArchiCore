# Pruebas

## Unit tests requeridos

- Estado `ready`.
- Estado `partial`.
- Estado `empty`.
- Estado `stale`.
- Estado `failed`.
- Score bajo por documentos pendientes.
- Score bajo por extraccion fallida.
- Posible mala clasificacion por candidatos en otro tramite.
- Priorizacion por `idRespuestaRadicado`, `idTareaWf`, `radicado` y `TRAMITE_DOCUMENTO`.
- Retencion no borra registros sin politica aprobada.

## Repository tests requeridos

- Consultas con `DapperCrudEngine` y `QueryOptions`.
- Filtros parametrizados.
- Persistencia o lectura de eventos de gobierno.
- No introducir Entity Framework.

## Prueba focal

Ejecutar prueba focal de governance/service/repository cuando exista implementacion en satelites.

## E2E

Crear o extender pruebas en:

`Tools/e2e-agent/`

Escenarios:

- Contexto confiable: respuesta efectiva, documento procesado y anexos. Espera `ready` y scores altos.
- Contexto parcial: documento pendiente o extractor fallido. Espera `partial` y advertencias.
- Contexto atrasado: checkpoint atrasado o fuente mas nueva que read model. Espera `stale`.
- Mala clasificacion: historico relevante en otro `TRAMITE_DOCUMENTO`. Espera `possibleMisclassification` y `candidateTramites`.
- Seguridad: no exponer bytes, paths fisicos ni contenido documental completo.

## Evidencia pendiente

Al momento de crear esta documentacion, la implementacion y las pruebas de SCRUM-292 siguen pendientes. La evidencia debe registrarse con `opsxj:validation:evidence` sobre el commit HEAD del cambio.

