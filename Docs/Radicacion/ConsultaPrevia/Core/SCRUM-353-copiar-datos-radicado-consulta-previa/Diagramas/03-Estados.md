# Estados

```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> ValidacionFallida: body/claims/request invalido
  RequestRecibido --> CargarOrigen: valido
  CargarOrigen --> OrigenNoExiste: 404
  CargarOrigen --> CargarDestino: origen encontrado
  CargarDestino --> DestinoInvalido: 400
  CargarDestino --> MapearCampos: destino encontrado
  MapearCampos --> SinCompatibles: 409
  MapearCampos --> ResolverReferencias: campos > 0
  ResolverReferencias --> PayloadPreparado: pares validos o no aplican
  ResolverReferencias --> ReferenciaOmitida: ID cero/inexistente/inactivo
  ReferenciaOmitida --> PayloadPreparado: conserva campo visible
  PayloadPreparado --> [*]
  ValidacionFallida --> [*]
  OrigenNoExiste --> [*]
  DestinoInvalido --> [*]
  SinCompatibles --> [*]
```

