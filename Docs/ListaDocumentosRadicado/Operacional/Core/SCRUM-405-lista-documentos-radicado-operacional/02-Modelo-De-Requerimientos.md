# Modelo de requerimientos

## Aplicación vigente tras SCRUM-503

El listado conserva sus fronteras y acceso existente, incorpora referencias propias PRODUCCION/DOCUARCHI/MIGRACION además de WF/RA, y negocia cinco opciones operacionales con `DocumentActionsVersion=2`. No evalúa permisos de firma/versiones/reemplazo para mostrar el menú. Las reglas y aceptación de esa ampliación están en [el plan propio SCRUM-503](../SCRUM-503-listado-documental-permisos-acciones/13-Plan-Tareas-Y-Aceptacion.md) y [casos de uso vigentes](../SCRUM-503-listado-documental-permisos-acciones/20-Casos-De-Uso.md).

WF/RA conservan radicado/ENLASE; PR/DA/MIG resuelven el documento persistido sin radicado ficticio ni exigencia de ENLASE. Producción utiliza el contexto con expediente de su módulo. El ámbito canónico se aplica tanto a filas como a total y no es sustituible por filtros del cliente. El contexto/origen permanece aunque `CanDelete=false`; cada ejecutor conserva autorización propia.

Los RQ-01..09 y apartados siguientes documentan la entrega original SCRUM-405/SCRUM-407. Sus condiciones de radicado/ENLASE se aplican a WF/RA, no se convierten en requisitos de PR/DA/MIG. Evidencias y requerimientos nuevos se mantienen separados en SCRUM-503.

## Objetivo y actores

Permitir que Radicación y Workflow consulten documentos asociados a un radicado desde una frontera operacional autenticada, sin debilitar CONSULTA ni duplicar el núcleo documental. Participan el cliente autenticado, middleware JWT, controller operacional, servicio operacional, servicio de contexto, repositories de contexto/listado y pipeline de restricciones de eliminación.

## Precondiciones y postcondiciones

- El JWT debe aportar `usuarioid`, `defaulalias` y `login`; Radicación exige además `IdUsuarioRadicador`, y Workflow `defaulaliaswf`.
- La solicitud debe identificar `Radicado`, `ResolutionSource`, `SourceModule` y `DocumentRelationScope=documentsOnly`; Workflow exige ruta y tarea.
- El backend debe resolver un único gabinete autorizado y confirmar el campo `ENLASE` antes de listar.
- Una respuesta 200 entrega tabla o filas Dynamic UI; cada fila incluye una capacidad calculada de forma independiente.
- Un fallo de preautorización nunca habilita acciones: la capacidad queda en falso y el DELETE especializado conserva la decisión final.

## Reglas de negocio

- `RADICACION` no admite `SourceModule=WORKFLOW`; `WORKFLOW` exige ese módulo.
- `NombreGabinete`, `CampoRadicado`, radicado, ruta y tarea del browser son contexto no confiable y se contrastan con el contexto canónico.
- Inexistencia y falta de acceso se distinguen como 404 y 403; conflicto o ambigüedad se expresa como 409.
- Sólo `documentsOnly` está soportado; otro scope finaliza en 422.
- Cero documentos es un éxito con colección vacía, no un error de infraestructura.
- CONSULTA fuerza `CONSULTA/documentsOnly` y `CanDelete=false`, aun ante datos operacionales manipulados.

| ID | Requerimiento implementado | Evidencia |
|---|---|---|
| RQ-01 | API operacional separada y autenticada | `ListaDocumentosRadicadosOperacionalController.Query` |
| RQ-02 | CONSULTA impone `CONSULTA/documentsOnly` | `ListaDocumentosRadicadoService.SolicitaListaDocumentosRadicadosTreeAsync` |
| RQ-03 | RADICACION autoriza por `IdUsuarioRadicador` | `ContextoDocumentalRepository.ResolveRadicacionAsync` |
| RQ-04 / SCRUM-407 | WORKFLOW autoriza por identidad derivada de `usuarioid`, tarea vigente y `WorkflowAccessMode`; el historial no concede acceso | `WorkflowContextResolver.ResolveAsync`, `ContextoDocumentalRepository.ResolveWorkflowTaskAsync` y `ResolveWorkflowCabinetAsync` |
| RQ-05 | Gabinete y `ENLASE` se resuelven en backend | resolvers de `ContextoDocumentalService.cs` |
| RQ-06 | `CanDelete` se calcula por fila y falla cerrado | `IStorageDeleteRestrictionPipeline.EvaluateAsync` |
| RQ-07 | Sólo `documentsOnly` está soportado en v1 | HTTP 422 `GD_OPERATIONAL_DOCUMENT_SCOPE_UNSUPPORTED` |
| RQ-08 | Respuestas usan `AppResponses<object>` sanitizado | servicio operacional y Controller |
| RQ-09 | E2E live cubre RADICACION y WORKFLOW | `scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js` |

No implementado: consumidor React y DELETE destructivo E2E. React fue excluido expresamente; no existe fixture descartable creado por la corrida para autorizar el DELETE.

## Criterios de aceptación y trazabilidad

Los RQ-01 a RQ-09 se verifican mediante las pruebas focales y contractuales descritas en `07-Pruebas.md`. El flujo detallado está en `03-Flujo-Tecnico-Detallado.md`; contratos y códigos en `05-Contratos-Api.md`; controles de confianza en `06-Seguridad.md`. La aceptación no implica integración UI ni certificación del borrado destructivo.

## Dependencias y fuera de alcance

Se modifican Repository, Services y API; Core coordina documentación y pruebas. Se reutilizan DTOs, Models, listado, Dynamic UI y pipeline DELETE. No hay modelo persistente nuevo, migración, segundo DELETE, cambio de JSON global, permisos decididos en frontend ni fallback entre resolvers.
