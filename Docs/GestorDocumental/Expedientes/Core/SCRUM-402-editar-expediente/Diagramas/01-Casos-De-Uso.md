# Casos de uso

```mermaid
flowchart LR
    Usuario[Usuario autenticado] --> Cargar[Cargar edit-model]
    Usuario --> Editar[Editar expediente]
    Admin[Administrador gestion] --> Editar
    Cargar --> API[GestionExpedientes API]
    Editar --> API
    API --> Permisos[Permisos y capabilities]
    API --> Persistencia[expediente_archivo]
    API --> Log[ra_log_expediente]
    API --> Responsable[Resolver responsable activo unico]
```

SCRUM-423 mantiene los mismos actores y endpoints; sólo amplía el resultado edit-only y endurece la resolución de responsable.
