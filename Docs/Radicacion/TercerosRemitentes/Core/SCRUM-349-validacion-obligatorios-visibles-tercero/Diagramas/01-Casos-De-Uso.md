# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario autenticado] --> Crear[Crear tercero]
    Usuario --> Editar[Actualizar tercero]
    Crear --> Validar[Validar campos dinamicos]
    Editar --> Validar
    Validar --> VisibleObli{Visible y obligatorio?}
    VisibleObli -->|Si| Exigir[Exigir valor]
    VisibleObli -->|No| Omitir[No bloquear por required]
    Exigir --> Persistir[Persistir si cumple]
    Omitir --> Persistir
```
