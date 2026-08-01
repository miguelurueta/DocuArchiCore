# Secuencia

```mermaid
sequenceDiagram
  participant UI as Frontend
  participant API as Controller
  participant S as Service
  participant R as Repository
  participant M as Motor reglas
  participant DB as Base de datos

  UI->>API: Editar tercero
  API->>S: ActualizarAsync(request)
  S->>R: Cargar registro actual
  R->>DB: SELECT por metadata validada
  DB-->>R: Valores actuales
  R-->>S: Valores actuales
  S->>S: Fusionar valores y detectar cambios
  S->>M: Evaluar reglas aplicables
  M-->>S: Resultado duplicidad/homonimia
  S->>R: Persistir si aplica
  R->>DB: UPDATE transaccional
  S-->>API: Resultado
  API-->>UI: AppResponses<T>
```

