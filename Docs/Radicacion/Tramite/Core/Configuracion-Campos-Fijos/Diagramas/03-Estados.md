# Estados

```mermaid
stateDiagram-v2
    [*] --> ConfiguracionLeida
    ConfiguracionLeida --> CampoGobernado: nombre o equivalente coincide
    ConfiguracionLeida --> CampoNoGobernado: sin coincidencia
    CampoGobernado --> MaxLengthConfigurado: MaxLength > 0
    CampoGobernado --> DefaultSeguro: MaxLength ausente o invalido
    MaxLengthConfigurado --> LongitudEfectiva
    DefaultSeguro --> LongitudEfectiva
    CampoNoGobernado --> LongitudExistente
    LongitudEfectiva --> ValidacionOk: valor <= limite
    LongitudEfectiva --> ValidacionFallida: valor > limite
    LongitudExistente --> ValidacionOk
    LongitudExistente --> ValidacionFallida
```
