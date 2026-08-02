# Casos De Uso

```mermaid
flowchart LR
    U[Usuario con permiso editar] --> A[Editar tercero]
    A --> B[Validar defaulalias]
    A --> C[Validar TerceroEditar]
    A --> D[Resolver registro actual]
    D --> E[Validar campos enviados]
    E --> F[Calcular valores efectivos]
    F --> G[Detectar campos modificados]
    G --> H[Evaluar reglas aplicables]
    H --> I[Persistir solo cambios reales]
    I --> J[Retornar rowTom actualizado]
    H --> K[Requiere revision homonimia]
    K --> L[Confirmar con candidatos revisados]
```
