# Casos De Uso

```mermaid
flowchart LR
    Frontend[Frontend] --> API[Configuracion Upload API]
    API --> Claims[Validar defaulalias]
    API --> Query[Validar nameProceso]
    API --> Service[Service ConfiguracionUpload]
    Service --> Repository[Repository]
    Repository --> BD[(ra_config_upload_gestion)]
```
