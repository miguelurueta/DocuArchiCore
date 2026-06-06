# SCRUM-215 - E2E Agent DeleteOverridePolicy

## Estado

No se agregaron fixtures E2E nuevos en este pase de implementacion. La validacion ejecutada fue unitaria, build de proyectos y build de solucion.

## Escenarios E2E recomendados

| Escenario | Dato requerido | Resultado esperado |
|---|---|---|
| Produccion inventario/radicado sin master | Documento con inventario y radicado activo | `409` con `DELETE_RADICADO_INVENTORY_BLOCKED`. |
| Produccion inventario/radicado con master por gabinete | Mismo documento + permiso master por gabinete | Delete permitido si no hay reglas previas. |
| Documento firmado sin permiso firma master | Documento firmado | `409` con `DELETE_SIGNED_DOCUMENT_BLOCKED`. |
| Documento firmado con permiso firma master | Documento firmado + permiso `gd.firma.master.elimina.documento` | Delete permitido si no hay reglas previas. |
| Workflow bloqueado con permisos master | Documento con relacion workflow funcional | Debe seguir bloqueado con `DELETE_WORKFLOW_BLOCKED`. |

## Criterio para crear fixtures

Los fixtures deben usar datos semilla controlados. No se deben ejecutar deletes destructivos contra documentos productivos o datos manuales no reproducibles.

