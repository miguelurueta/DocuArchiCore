# Casos De Uso

```mermaid
flowchart LR
    Usuario[Usuario Radicacion] --> UI[Frontend Radicacion]
    UI --> API[POST /api/PlantillaRadicado/terceros]
    API --> Permiso[Validar defaulalias y permiso adicionar]
    API --> Service[Crear tercero]
    Service --> Metadata[Resolver metadata y primary key]
    Service --> Validar[Validar campos obligatorios tipos correo]
    Service --> Reglas[Evaluar duplicidad homonimia]
    Reglas --> Bloqueo[Bloquear duplicidad]
    Reglas --> Revision[Solicitar revision homonimia]
    Service --> Repo[Persistir plantilla dinamica]
    Repo --> DB[(Base de datos)]
    Service --> RowTom[Construir rowTom]
    API --> UI
```

