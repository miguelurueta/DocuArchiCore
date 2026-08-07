# Clases y dependencias

```mermaid
classDiagram
    RadicacionPendientesController --> IRadicacionPendienteEstadoActivoService
    RadicacionPendienteEstadoActivoService --> IRadicacionPendienteEstadoActivoRepository
    RadicacionPendienteEstadoActivoService --> IWorkflowRouteLookupService
    WorkflowRouteLookupService --> IWorkflowRouteLookupRepository
    WorkflowRouteLookupRepository --> IDapperCrudEngine
    RadicacionPendienteEstadoActivoService --> RadicacionPendienteEstadoActivoDto
    RadicacionPendienteEstadoActivoRepository --> RadicacionPendienteEstadoActivoRow
```
