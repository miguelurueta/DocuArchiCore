# 01-Casos-De-Uso — SCRUM-426

Vista del diagnóstico. El [diagrama del componente](../../SCRUM-401-crear-expediente/Diagramas/01-Casos-De-Uso.md) conserva sus referencias CODE-REF y contrato de reflexión.

```mermaid
flowchart LR
  Cliente --> POST[Crear expediente]
  POST --> Contexto[Capturar operación y preservar causa]
  Contexto --> Seguro[Proyectar diagnóstico seguro]
  Seguro --> HTTP[AppResponses con UserMessage y Metadata]
  Seguro --> Log[Evento correlacionado por RequestId]
```
