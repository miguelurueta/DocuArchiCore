# Casos De Uso

```mermaid
flowchart LR
    U[Usuario con permiso editar] --> A[Editar tercero]
    A --> B[Validar defaulalias]
    A --> C[Validar TerceroEditar]
    A --> D[Actualizar campos permitidos]
    D --> E[Retornar rowTom actualizado]
```
