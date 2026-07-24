# Estados

```mermaid
stateDiagram-v2
    [*] --> SinUbicacion
    SinUbicacion --> UbicacionHabilitada: Habilita_Ubicacion = 1
    UbicacionHabilitada --> PaisSeleccionado: pais seleccionado
    PaisSeleccionado --> DepartamentoSeleccionado: departamento seleccionado
    DepartamentoSeleccionado --> MunicipioSeleccionado: municipio seleccionado
    UbicacionHabilitada --> SinUbicacion: Habilita_Ubicacion != 1
```
