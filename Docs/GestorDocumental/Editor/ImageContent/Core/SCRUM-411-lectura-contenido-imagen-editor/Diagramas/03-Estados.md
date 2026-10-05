# Estados

```mermaid
stateDiagram-v2
    [*] --> Validacion
    Validacion --> ValidationError: UID/claim inválido
    Validacion --> Consulta: válido
    Consulta --> NotFound: cero filas
    Consulta --> IntegrityError: duplicado/fallo de contenido
    Consulta --> InfrastructureError: fallo DB
    Consulta --> Storage: una fila
    Storage --> UnsupportedStorage: no DB
    Storage --> Success: DB + bytes + MIME válido
    Success --> NotModified: ETag coincide
    Success --> Binary200: ETag distinto
```
