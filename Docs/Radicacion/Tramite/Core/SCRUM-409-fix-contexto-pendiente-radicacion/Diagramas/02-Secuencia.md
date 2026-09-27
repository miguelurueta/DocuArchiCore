# Secuencia

```mermaid
sequenceDiagram
  actor FE as ACTOR: Frontend Radicacion
  participant C as CODE: RadicacionPendientesController.EstadoActivo()
  participant S as CODE: RadicacionPendienteEstadoActivoService.SolicitaEstadoActivo(int,string,string?,string?)
  participant R as CODE: IRadicacionPendienteEstadoActivoRepository.SolicitaEstadoActivo(int,int,string)
  participant DB as EXTERNAL: MySQL DA

  FE->>C: GET /api/radicacion/pendientes/estado-activo
  C->>C: valida claims defaulalias y usuarioid
  C->>S: SolicitaEstadoActivo(usuarioid, defaulalias, requestId, defaulaliaswf)
  S->>R: SolicitaEstadoActivo(idPlantilla, idUsuarioRadicacion, defaultDbAlias)
  R->>DB: SELECT estado=0 + tipo_plantilla_radicado + tde.tipo_tramite
  DB-->>R: RadicacionPendienteEstadoActivoRow
  alt sin activo
    S-->>C: AppResponses success, ContextoDocumental=null
  else activo canonico 1 o 2
    S->>S: MapTipoPlantillaTramite(row.tipo_plantilla_radicado)
    S-->>C: ContextoDocumental.TipoPlantillaTramite
  else activo no canonico
    S->>S: MapTipoPlantillaTramite(null/0/otro)
    S-->>C: TipoPlantillaTramite=null
  end
  C-->>FE: 200/400/500 segun resultado vigente
```
