# Secuencia

```mermaid
sequenceDiagram
  actor G as Gestor
  participant C as Controller
  participant S as Servicio preparación
  participant R as Repositorios de lectura
  participant P as Política pura
  G->>C: GET respuesta y tarea
  C->>S: IDs y actor de claims
  S->>R: Identidad y contexto
  R-->>S: Pertenencia empresa área y propietario
  S->>R: Política solicitudes correo firmas tipos y versión
  R-->>S: Datos o causa distinguible
  S->>P: Configuración verificada
  P-->>S: Reglas y bloqueos
  S-->>C: AppResponses y referencia
  C-->>G: HTTP correlacionado y no-store
```
