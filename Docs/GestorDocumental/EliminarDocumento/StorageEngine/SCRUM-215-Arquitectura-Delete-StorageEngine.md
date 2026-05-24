# SCRUM-215 - Arquitectura Delete StorageEngine (API Boundary)

## Objetivo
Definir e implementar la capa de entrada HTTP para eliminación documental en dominio separado `EliminarDocumento`, preservando reutilización de servicios existentes y sin ejecutar todavía la mutación real de delete.

## Contexto técnico
- Ticket: `SCRUM-215`
- Dependencia conceptual: baseline de arquitectura `SCRUM-214` (fases completas delete).
- Alcance de esta fase: `Controller + UseCase + Modelos internos + DI + pruebas de boundary`.

## Vista de componentes
- API:
  - `DeleteDocumentoController`
- Application:
  - `IEliminarDocumentoUseCase`
  - `EliminarDocumentoUseCase`
- Shared services reutilizados:
  - `IClaimValidationService`
  - `IFeatureToggleService`
  - `IIpHelper`
- Modelos:
  - `StorageDeleteRequest`
  - `StorageDeleteResult`

## Secuencia operativa real (SCRUM-215)
1. Cliente llama `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`.
2. Controller valida `idAlmacen`.
3. Controller valida claims `defaulalias` y `usuarioid`.
4. Controller valida feature toggle `DELETE_STORAGE_ENGINE_V2`.
5. Controller resuelve/genera `requestId` y captura IP.
6. Controller construye `StorageDeleteRequest`.
7. Controller invoca `IEliminarDocumentoUseCase`.
8. UseCase valida frontera y devuelve respuesta controlada.
9. Controller mapea estado lógico a HTTP (`400/403/404/409/500`).

## Contratos de borde
- Request interno:
  - `IdAlmacen`
  - `DefaultDbAlias`
  - `UsuarioId`
  - `RequestId`
  - `IpAddress`
- Response:
  - `AppResponses<StorageDeleteResult?>`

## Reglas y restricciones aplicadas
- Sin SQL manual.
- Sin repositorios.
- Sin transacción DB.
- Sin eliminación física.
- Sin duplicar/mover componentes existentes.

## Resultado de negocio en esta fase
- La eliminación real aún no ocurre.
- Se retorna estado de negocio controlado:
  - `meta.status = business`
  - código `DELETE_NOT_IMPLEMENTED`

## Riesgo residual
- Riesgo funcional controlado: endpoint existe, pero delete final no.
- Mitigación: toggle `DELETE_STORAGE_ENGINE_V2` y mensajes explícitos para cliente.
