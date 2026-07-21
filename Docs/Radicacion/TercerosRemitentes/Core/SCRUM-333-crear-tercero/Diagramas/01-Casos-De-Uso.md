# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario Radicacion] --> UI[Frontend Radicacion]
    UI --> API[POST /api/PlantillaRadicado/terceros]
    API --> Permiso[Validar defaulalias y permiso adicionar]
    API --> Service[Crear tercero]
    Service --> Repo[Persistir plantilla dinamica]
    Repo --> DB[(Base de datos)]
    Service --> RowTom[Construir rowTom]
    API --> UI
```

