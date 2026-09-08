# Secuencia de consulta

```mermaid
sequenceDiagram
  participant UI as Frontend
  participant API as API
  participant S as Servicio Radicación
  participant DA as Datos Radicación
  participant WF as Puerto Workflow
  UI->>API: GET política
  API->>API: evaluar feature flag
  alt bandera apagada
    API-->>UI: 503 + código + requestId
  else bandera activa
    API->>S: claims validados + idEstado
    S->>DA: leer estado/configuración
    DA-->>S: una fila o no disponible
    opt modo Workflow
      S->>WF: validar tarea / resolver preview
      WF-->>S: preview o error controlado
    end
    S-->>API: política o error
    API-->>UI: AppResponses
  end
```
