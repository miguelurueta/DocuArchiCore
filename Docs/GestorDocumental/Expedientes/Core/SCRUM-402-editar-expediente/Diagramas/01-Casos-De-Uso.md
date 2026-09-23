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
```
