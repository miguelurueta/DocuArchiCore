# Estados

```mermaid
stateDiagram-v2
    [*] --> RequestRecibido
    RequestRecibido --> ConfiguracionValidada
    ConfiguracionValidada --> ModalidadFuncionalConservada
    ModalidadFuncionalConservada --> ModuloAuditoriaCanonico
    ModuloAuditoriaCanonico --> Q07Persistido
    ConfiguracionValidada --> ErrorValidacion: descripcion vacia
    ModuloAuditoriaCanonico --> ErrorBuilder: modulo no radicacion
    Q07Persistido --> [*]
    ErrorValidacion --> [*]
    ErrorBuilder --> [*]
```

