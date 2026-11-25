## Why

El listado documental existente permite sobrescribir el filtro de relación autorizado mediante StructuredFilters, pierde el origen de filas Workflow cuando no se puede borrar y representa principalmente capacidades de eliminación. Los claims agregados de versiones tampoco distinguen las concesiones de cada módulo. SCRUM-503 actualiza ese componente para entregar contexto íntegro, autorización por acción y estructuras Dynamic UI completas, con tipología integrada a SCRUM-500.

## What Changes

- Proteger el predicado canónico de relación en filas y total; conservar identidad y origen independientemente de CanDelete.
- Definir un contrato aditivo sobre las tablas/acciones actuales, separando autorización, elegibilidad y disponibilidad de integración.
- Mapear concesiones JWT específicas desde sus fuentes reales, conservar compatibilidad y corregir las divergencias acreditadas de metadata.
- Reutilizar la política de tipología como lectura sin ejecutar el preparador transaccional; conservar el PATCH y sus revalidaciones.
- Preparar firma, historial, reemplazo y operaciones de versión hasta sus puertos de integración; no inventar ejecutores ni implementar React en este cambio backend.
- Resolver Q-01/Q-02/Q-03 y las fuentes de historial antes de cerrar las combinaciones dependientes. El refinamiento actual no aprueba nuevas concesiones, DDL o comportamiento de eliminación.

## Capabilities

### New Capabilities
- jira-scrum-503: Actualización compatible del listado documental, sus permisos, capacidades y preparación de acciones. No representa una API paralela de listado.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-503
- OpenSpec change path: openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Legibilidad de metodos: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08).
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Multi-repo context: openspec/context/multi-repo-context.md.
- Antecedentes: Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/ y documentación propia de SCRUM-500.
- Documentación propia: Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/.
- Estado: descubrimiento estático y contrato candidato; sin cambios productivos ni aceptación runtime. ERR-01..08 aplica al contrato/errores afectados; LEG-01..08 y DOC-01..08 se verificarán con evidencia vigente durante implementación/cierre.
