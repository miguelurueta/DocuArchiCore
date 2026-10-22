# 02-Secuencia — SCRUM-426

Vista del diagnóstico. El [diagrama del componente](../../SCRUM-401-crear-expediente/Diagramas/02-Secuencia.md) conserva sus referencias CODE-REF y contrato de reflexión.

```mermaid
sequenceDiagram
  participant C as Cliente
  participant U as CrearExpedienteUseCase
  participant R as ExpedienteWriteRepository
  participant F as ErrorResponseFactory
  participant L as Logger
  C->>U: POST autorizado
  U->>R: CreateAsync
  R->>R: Capturar operación y causa principal
  opt Fallo con recursos adquiridos
    R->>R: Intentar rollback, compensación y liberación
    Note over R: Conservar fallos secundarios; commit puede ser incierto
  end
  R-->>U: ExpedienteWriteException interna
  U->>U: Proyectar contexto seguro
  U->>L: Campos seguros y RequestId, sin Exception
  U->>F: Build con diagnóstico opcional
  F-->>C: Código público estable, UserMessage y Metadata
```
