# 03-Estados — SCRUM-426

Vista del diagnóstico. El [diagrama del componente](../../SCRUM-401-crear-expediente/Diagramas/03-Estados.md) conserva sus referencias CODE-REF y contrato de reflexión.

Representa el procesamiento del error; no agrega estados persistidos del dominio.

```mermaid
stateDiagram-v2
  [*] --> Operacion
  Operacion --> CausaPreservada: fallo
  CausaPreservada --> LimpiezaIntentada: recursos adquiridos
  LimpiezaIntentada --> DiagnosticoSeguro: conservar secundarios
  CausaPreservada --> DiagnosticoSeguro: sin recursos
  DiagnosticoSeguro --> RespuestaYLog: mismo RequestId
  RespuestaYLog --> [*]
  Operacion --> ResultadoPorVerificar: commit incierto
  ResultadoPorVerificar --> CausaPreservada
```
