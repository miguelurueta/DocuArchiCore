# Secuencia

```mermaid
sequenceDiagram
  participant FE as Frontend Radicacion
  participant API as RadicacionPendientesController
  participant S as RadicacionPendienteEstadoActivoService
  participant U as RemitDestInternoR
  participant P as SystemPlantillaRadicadoR
  participant R as RadicacionPendienteEstadoActivoRepository
  participant DB as MySQL
  participant W as WorkflowRouteLookupService

  FE->>API: GET /api/radicacion/pendientes/estado-activo
  API->>API: Valida defaulalias y usuarioid
  API->>S: SolicitaEstadoActivo(int usuarioid, string alias, string requestId, string? workflowAlias)
  S->>U: Resuelve usuario radicador
  S->>P: Resuelve plantilla default
  S->>R: SolicitaEstadoActivo(int idPlantilla, int idUsuarioRadicacion, string defaultDbAlias)
  R->>DB: QueryOptions parametrizado estado=0, usuario, plantilla
  DB-->>R: List<RadicacionPendienteEstadoActivoRow> maximo 2
  R-->>S: AppResponses<List<RadicacionPendienteEstadoActivoRow>>
  alt row == null
    S-->>API: AppResponses con TieneActivoEstado0=false y ContextoDocumental=null
  else row estado activo
    opt id_tarea_workflow > 0 y workflowAlias informado
      S->>W: ResolveByTaskAsync(long idTareaWorkflow, string workflowAlias, string requestId)
      W-->>S: int? ruta efectiva
    end
    S->>S: MapTipoPlantillaTramite(int? tipo_plantilla_radicado)
    S-->>API: AppResponses<RadicacionPendienteEstadoActivoDto>
  end
  API-->>FE: 200 OK
```
