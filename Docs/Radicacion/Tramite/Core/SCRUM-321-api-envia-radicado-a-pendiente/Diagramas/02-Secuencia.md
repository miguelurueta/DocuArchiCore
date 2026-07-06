```mermaid
sequenceDiagram
  participant FE as Frontend
  participant C as RadicacionPendientesController
  participant S as EnviarRadicadoPendienteService
  participant R as EnviarRadicadoPendienteRepository
  participant DB as ra_rad_estados_modulo_radicacion

  FE->>C: POST /pendientes/{id}/enviar-pendiente
  C->>C: valida defaulalias y usuarioid
  C->>S: EnviaPendiente(id, usuarioGestion, alias)
  S->>S: resuelve usuario radicador y plantilla
  S->>R: SolicitaRegistro(id)
  R->>DB: SELECT parametrizado
  DB-->>R: registro
  S->>S: valida usuario, plantilla y estado 0
  S->>R: EnviaPendiente(id, plantilla, usuario)
  R->>DB: UPDATE estado=1 WHERE id AND estado=0 AND usuario AND plantilla
  DB-->>R: rowsAffected=1
  S-->>C: AppResponses success
  C-->>FE: 200 OK
```
