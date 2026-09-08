# Secuencia

```mermaid
sequenceDiagram
  participant UI as Frontend
  participant API as Controller
  participant S as Service
  participant D as DuplicidadService
  participant R as Repository
  UI->>API: POST/PUT tercero
  API->>S: CrearAsync/ActualizarAsync
  S->>D: EvaluarAsync
  D->>R: Obtener reglas y candidatos
  R-->>D: Reglas/candidatos
  D-->>S: Homonimia requiere revision
  S-->>API: AppResponses 409
  API-->>UI: Candidatos para revision
  UI->>API: Reenvio confirmado
  API->>S: CrearAsync/ActualizarAsync
  S-->>API: AppResponses 200
```
