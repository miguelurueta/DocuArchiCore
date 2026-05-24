# SCRUM-215 - Arquitectura Delete StorageEngine (Fase API Boundary)

## Objetivo de la fase
Implementar la frontera de entrada HTTP para eliminar documento en dominio separado `EliminarDocumento`, sin ejecutar todavía la eliminación transaccional DB/FS.

## Alcance implementado
- Endpoint canónico:
  - `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen:long}`
- Controller:
  - `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/DeleteDocumentoController.cs`
- UseCase de frontera:
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/IEliminarDocumentoUseCase.cs`
  - `MiApp.Services/Service/GestorDocumental/EliminarDocumento/EliminarDocumentoUseCase.cs`
- Modelos internos:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteRequest.cs`
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteResult.cs`

## Flujo de arquitectura
1. API recibe `idAlmacen` por ruta.
2. Valida claims requeridos (`defaulalias`, `usuarioid`).
3. Valida feature toggle `DELETE_STORAGE_ENGINE_V2`.
4. Genera/propaga `requestId` y resuelve IP.
5. Construye `StorageDeleteRequest` interno.
6. Invoca `IEliminarDocumentoUseCase`.
7. Retorna `AppResponses<T>` con mapeo HTTP controlado.

## Separación de responsabilidades
- Controller: contrato HTTP, claims, toggle, requestId, IP, mapeo de respuesta.
- UseCase: validación de frontera y respuesta de negocio controlada.
- Fases pendientes (no incluidas aquí): restriction pipeline, snapshot, transacción DB, fase física, compensación.

## Decisiones de diseño
- Dominio separado de `AlmacenamientoDocumental` para evitar acoplamiento.
- Reutilización obligatoria sin mover ni duplicar:
  - `IClaimValidationService`
  - `IIpHelper`
  - `IFeatureToggleService`
- No SQL ni operaciones de repositorio en esta fase.
