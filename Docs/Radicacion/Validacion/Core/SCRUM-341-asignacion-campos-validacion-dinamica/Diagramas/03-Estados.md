```mermaid
stateDiagram-v2
  [*] --> RequestRecibido
  RequestRecibido --> ErrorValidacion: request/claim invalido
  RequestRecibido --> ScriptValidado
  ScriptValidado --> ErrorFuncional: script no existe o campo no corresponde
  ScriptValidado --> RelacionResuelta
  RelacionResuelta --> SuccessVacio: sin destinos
  RelacionResuelta --> DatosFuenteConsultados
  DatosFuenteConsultados --> ErrorFuncional: sin datos o destino no existe
  DatosFuenteConsultados --> ValoresNormalizados
  ValoresNormalizados --> Success
```
