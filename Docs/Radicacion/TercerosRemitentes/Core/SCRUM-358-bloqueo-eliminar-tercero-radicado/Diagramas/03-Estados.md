# Estados

```mermaid
stateDiagram-v2
    [*] --> SolicitudDelete
    SolicitudDelete --> ValidandoRegistro
    ValidandoRegistro --> BloqueadoGuias: ra_guia_interna
    ValidandoRegistro --> ValidandoRadicacion: sin guias
    ValidandoRadicacion --> BloqueadoRadicacion: Destinatario_Externo_id_Dest_Ext encontrado
    ValidandoRadicacion --> ValidandoRelacion: sin radicacion
    ValidandoRelacion --> BloqueadoRelacion: relacion validacion-radicacion
    ValidandoRelacion --> Eliminado: sin restricciones
    BloqueadoGuias --> [*]
    BloqueadoRadicacion --> [*]
    BloqueadoRelacion --> [*]
    Eliminado --> [*]
```
