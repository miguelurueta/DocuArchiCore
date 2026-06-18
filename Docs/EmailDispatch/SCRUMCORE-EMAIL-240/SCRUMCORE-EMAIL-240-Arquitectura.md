# SCRUMCORE-EMAIL-240 Arquitectura

## Alcance

SCRUM-240 define la base contractual del despachador de correos multi-proveedor. El ticket crea DTOs, contratos de cola, contratos DLQ, contratos webhook, contratos de evidencia certificada y modelos C# alineados a tablas MySQL administradas manualmente.

No crea controllers, services, repositories, workers, providers ni scripts SQL ejecutables.

## Repos

| Repo | Responsabilidad |
|---|---|
| MiApp.DTOs | Contratos Email publicos y versionados |
| MiApp.Models | Modelos C# de tablas Email |
| DocuArchiCore | OpenSpec, documentacion y coordinacion |
| DocuArchi.Api | Consumidor futuro de controllers |
| MiApp.Services | Consumidor futuro de services |
| MiApp.Repository | Consumidor futuro de repository |

## Semantica distribuida

El modulo se disena para entrega at-least-once. Los eventos pueden repetirse, llegar fuera de orden o terminar en DLQ. No se asume exactly-once.

- `MessageId`: identificador tecnico del correo.
- `CorrelationId`: trazabilidad distribuida del flujo.
- `IdempotencyKey`: prevencion de duplicidad funcional.
- `CodigoProceso`, `EntidadNegocio`, `IdEntidadNegocio`, `NumeroRadicado` y `ReferenciaFuncional`: trazabilidad funcional.

## Versionamiento

`EmailQueueMessageV1` es contrato estable. No se deben remover campos ni cambiar semantica sin crear una nueva version. Los campos nuevos deben ser opcionales cuando sea posible.

## Evidencia certificada

La evidencia juridica distingue estados `PENDIENTE`, `PARCIAL`, `COMPLETA` y `FALLIDA`. El estado `COMPLETA` requiere PDF, XML y hashes validos. Las rutas de evidencia no deben exponerse publicamente.
