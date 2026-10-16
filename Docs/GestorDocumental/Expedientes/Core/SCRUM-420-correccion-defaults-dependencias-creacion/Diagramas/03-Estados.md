# Estados e invalidaciones

`Inicial → create-model cargado → organigrama → área → instrumento → ciclo/serie → subserie opcional → listo → enviando → creado|error`.

- cambia organigrama: vuelve a `organigrama` y limpia todos los descendientes;
- cambia área: vuelve a `área` y limpia instrumento/ciclo/serie/subserie;
- cambia instrumento: limpia ciclo/serie/subserie;
- cambia serie: limpia subserie;
- cambia tipo de expediente: reevalúa unidad de conservación.

```mermaid
stateDiagram-v2
    [*] --> Cargando
    Cargando --> ContextoListo: create-model 200
    Cargando --> SinPermiso: 403
    ContextoListo --> AreaSeleccionada: organigrama/área
    AreaSeleccionada --> InstrumentoSeleccionado
    InstrumentoSeleccionado --> ClasificacionLista: ciclo+serie
    ClasificacionLista --> Listo: subserie opcional + tipo/unidad
    Listo --> Enviando
    Enviando --> Creado: 201
    Enviando --> ErrorRecuperable: 400/404/422
    Enviando --> SinPermiso: 403
    ErrorRecuperable --> Listo
    AreaSeleccionada --> ContextoListo: cambia organigrama
    InstrumentoSeleccionado --> AreaSeleccionada: cambia área
    ClasificacionLista --> InstrumentoSeleccionado: cambia instrumento
    Creado --> [*]
```
