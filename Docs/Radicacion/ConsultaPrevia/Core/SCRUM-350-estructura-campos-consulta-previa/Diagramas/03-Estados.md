# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> ErrorValidacion: idPlantilla/tipo invalido
  RequestRecibido --> ErrorClaims: falta defaulalias/usuarioid
  RequestRecibido --> ConsultaMetadata: validacion ok
  ConsultaMetadata --> SinConfiguracion: sin campos
  ConsultaMetadata --> ErrorRepository: fallo persistencia
  ConsultaMetadata --> Mapeo: metadata encontrada
  Mapeo --> Success
  ErrorValidacion --> [*]
  ErrorClaims --> [*]
  SinConfiguracion --> [*]
  ErrorRepository --> [*]
  Success --> [*]
```

