# Estados

```mermaid
stateDiagram-v2
    [*] --> Recibido
    Recibido --> ValidandoContexto
    ValidandoContexto --> Directo: ids positivos
    ValidandoContexto --> ResolviendoWorkflow: IdTareaWf + IdRutaWf + NombreRutaWorkflow
    ValidandoContexto --> ResolviendoExterno: RadicadoExterno
    ValidandoContexto --> ResolviendoSii: Matricula + NombreGabinete
    Directo --> ConsultandoTipologias
    ResolviendoWorkflow --> ConsultandoTipologias: IdTipoTramite resuelto
    ResolviendoWorkflow --> ResolviendoExterno: tramite no resuelto
    ResolviendoExterno --> ConsultandoTipologias: IdExpediente resuelto
    ResolviendoExterno --> ResolviendoSii: expediente no resuelto
    ResolviendoSii --> ConsultandoTipologias: IdExpediente resuelto
    ResolviendoSii --> ErrorFuncional
    ConsultandoTipologias --> Exitoso
    ErrorFuncional --> [*]
    Exitoso --> [*]
```

## Estados terminales

- `Exitoso`: contexto resuelto y consulta ejecutada.
- `ErrorFuncional`: contexto no resuelto o parametro invalido.
