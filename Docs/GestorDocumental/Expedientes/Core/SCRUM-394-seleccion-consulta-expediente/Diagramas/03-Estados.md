# Estados detallados de búsqueda y selección

```mermaid
stateDiagram-v2
    [*] --> Idle
    Idle --> Idle: texto < minLength
    Idle --> Debouncing: texto suficiente
    Debouncing --> Loading: vence debounce
    Debouncing --> Debouncing: cambia texto
    Loading --> Unauthorized: 401/403
    Loading --> InvalidRequest: 400
    Loading --> Empty: success y items vacíos
    Loading --> Ready: success e items
    Loading --> Error: fallo controlado

    Empty --> Debouncing: nueva búsqueda
    Ready --> Debouncing: cambia búsqueda
    Ready --> Selected: opción válida
    Ready --> Ready: Enter texto libre y allowCustomValue=false
    Selected --> LoadingDetail: consultar detalle
    Selected --> Idle: remover selección

    LoadingDetail --> Stale: 404
    LoadingDetail --> Validating: detalle existente
    LoadingDetail --> Error: fallo lectura
    Stale --> Idle: limpiar value/item

    Validating --> InvalidModule: módulo no permitido
    Validating --> NotSelectable: estado != 1
    Validating --> Selectable: estado = 1
    NotSelectable --> Ready: corregir selección
    InvalidModule --> Ready: corregir módulo
    Selectable --> Persisting: confirmar en módulo consumidor
    Persisting --> Completed: relación guardada por consumidor
    Persisting --> Error: error del consumidor

    Unauthorized --> Idle: sesión renovada
    InvalidRequest --> Debouncing: corregir request
    Error --> Debouncing: reintentar
    Completed --> [*]
```

`Persisting` pertenece al módulo consumidor; SCRUM-394 sólo habilita o bloquea esa transición.
