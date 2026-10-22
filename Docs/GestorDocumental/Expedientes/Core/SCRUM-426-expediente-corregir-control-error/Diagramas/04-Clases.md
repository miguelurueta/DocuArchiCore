# 04-Clases — SCRUM-426

Vista del diagnóstico. El [diagrama del componente](../../SCRUM-401-crear-expediente/Diagramas/04-Clases.md) conserva sus referencias CODE-REF y contrato de reflexión.

Las clases nuevas son valores puros; no agregan registros DI ni un servicio de diagnóstico paralelo.

```mermaid
classDiagram
  class ExpedienteWriteException {
    Operation
    TechnicalCode
    InnerException
    RollbackFailure
    CompensationFailure
    CleanupFailures
  }
  class CrearExpedienteDiagnostic {
    From()
    ToMetadata()
  }
  class CrearExpedienteErrorResponseFactory {
    Build()
  }
  class AppMeta {
    RequestId
    Metadata
  }
  ExpedienteWriteException ..> CrearExpedienteDiagnostic : proyección segura
  CrearExpedienteDiagnostic ..> CrearExpedienteErrorResponseFactory : argumento opcional
  CrearExpedienteErrorResponseFactory --> AppMeta
```
