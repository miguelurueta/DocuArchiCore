# Casos de uso

```mermaid
flowchart LR
    U[Usuario autenticado] -->|GET imageUid/content| API[API Editor]
    API -->|defaulalias confiable| DB[(Base de empresa)]
    DB -->|imagen activa DB| API
    API -->|bytes + MIME| U
    API -->|error seguro| U
```
