## Why

El listado documental existente permite sobrescribir el filtro de relación autorizado mediante StructuredFilters, pierde el origen de filas Workflow cuando no se puede borrar y representa principalmente capacidades de eliminación. Los claims agregados de versiones tampoco distinguen las concesiones de cada módulo. SCRUM-503 actualiza ese componente para entregar contexto íntegro, autorización por acción y estructuras Dynamic UI completas, con tipología integrada a SCRUM-500.

## What Changes

- Proteger el predicado canónico de relación en filas y total; conservar identidad y origen independientemente de CanDelete.
- Definir un contrato aditivo sobre las tablas/acciones actuales, separando autorización, elegibilidad y disponibilidad de integración.
- Incorporar la propuesta contrastada con React como base técnica del refinamiento: versión opcional de acciones, Meta.DocumentContext/DocumentActions y metadata de configuración existente. Desglosar tareas y aceptación con trazabilidad D-01..12 y RQ-01..17; no equivale a aceptación HTTP ni a implementar React.
- Mapear concesiones JWT específicas desde sus fuentes reales, conservar compatibilidad y corregir las divergencias acreditadas de metadata.
- Reutilizar la política de tipología como lectura sin ejecutar el preparador transaccional; conservar el PATCH y sus revalidaciones.
- Preparar firma, historial, reemplazo y operaciones de versión hasta sus puertos de integración; no inventar ejecutores ni implementar React en este cambio backend.
- Incorporar los resolutores independientes de Producción, DocuArchi y Migración, aprobados por el usuario en Q-01. Caracterizar sus referencias y acceso propios, conservando WF/RA y el modo CONSULTA.
- Conservar eliminación RA según Q-02 e incorporar permisos propios de firma RA/MIG/COR según Q-03, denegados por defecto y sin herencia WF/GD. Cerrar fuentes físicas/SQL, historial y maestros antes de implementar las combinaciones dependientes. Estas decisiones no aplican DDL ni conceden permisos a usuarios.
- Mantener los perfiles y administración de permisos actuales. Por Q-04, diferir la normalización RBAC de permisos documentales a una segunda versión; conservar la exploración como antecedente, sin migraciones ni nuevo proveedor documental RBAC en SCRUM-503.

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
