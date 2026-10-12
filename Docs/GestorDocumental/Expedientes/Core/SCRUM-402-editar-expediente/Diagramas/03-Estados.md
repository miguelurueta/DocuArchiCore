# Estados

```mermaid
stateDiagram-v2
    [*] --> Cargado
    Cargado --> Editable: permiso y estado validos
    Cargado --> Bloqueado: sin permiso
    Cargado --> Bloqueado: auto-registro
    Cargado --> Bloqueado: estado no editable
    Cargado --> Bloqueado: propietario distinto
    Editable --> Actualizado: PUT valido
    Editable --> Conflicto: rowVersion diferente
    Editable --> Rechazado: referencia invalida
    Editable --> Rechazado: responsable positivo no resoluble (422)
    Actualizado --> [*]
    Bloqueado --> [*]
    Conflicto --> [*]
    Rechazado --> [*]
```
