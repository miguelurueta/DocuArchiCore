# SCRUM-221 - Metadata

## Identificación
- Ticket: `SCRUM-221`
- Tema: Implementa validación usuario propietario para eliminar documento en WORKFLOW
- Fecha: `2026-05-26`

## Repos impactados
- `MiApp.Services`
- `MiApp.Repository`
- `DocuArchiCore` (tests + openspec + docs)

## Cambios principales
- `WORKFLOW` agregado en `DeleteSourceModuleCatalog`.
- `DeleteOwnershipRule` extendida con rama WORKFLOW.
- Nuevas consultas en provider/repository para owner por gabinete y master delete.
- Pruebas unitarias ampliadas para WORKFLOW.

## Compatibilidad
- Rama `GD_PRODUCCION` preservada.
- `DeleteWorkflowStateRule` preservada.
- Contrato API delete y mapping AppResponses preservados.

## Riesgos residuales
- Dependencia de calidad de datos legacy en columna `USER` del gabinete.
- Sensibilidad a claim `login` ausente o inconsistente en tokens antiguos.

## Documentos asociados
- `SCRUM-221-Implementacion-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
- `SCRUM-221-Pruebas-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
- `SCRUM-221-Observabilidad-Validacion-Ownership-Workflow-Delete-StorageEngine.md`
