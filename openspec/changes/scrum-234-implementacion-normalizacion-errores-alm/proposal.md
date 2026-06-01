## Why

La API de almacenamiento documental concentra un flujo critico de StorageEngineV2: validacion de request, archivos temporales, metadata dinamica de gabinete, inventario, TRD, expediente, workflow, transaccion DB, copia fisica, XML y compensacion. Cuando falla, algunos errores llegan al cliente con mensajes tecnicos o con codigos no normalizados, lo que dificulta que el frontend muestre mensajes entendibles y que soporte pueda diagnosticar por codigo estable.

SCRUM-234 normaliza el contrato de errores de `POST /api/gestor-documental/almacenamiento` y endpoints de upload temporal relacionados, manteniendo el shape `AppResponses` existente y separando claramente:

- `message`: diagnostico tecnico resumido para backend/soporte.
- `errors[].Message`: mensaje amigable y accionable para usuario.
- `errors[].Code`: codigo estable `STO-*`.
- `meta.status` y `meta.requestId`: compatibilidad frontend y trazabilidad.

## What Changes

- Crear catalogo centralizado de errores de almacenamiento con codigos `STO-*`, mensaje tecnico, mensaje de usuario, tipo, fase, HTTP esperado, `meta.status`, causa probable y accion sugerida.
- Normalizar respuestas del `AlmacenarDocumentoUseCase` para que validacion, negocio, DB, FS, XML, compensacion y errores inesperados regresen `AppResponses<AlmacenarDocumentoResponse?>` seguro y compatible.
- Normalizar errores del `AlmacenamientoDocumentalController`, incluyendo feature flag, seguridad/current user y upload temporal.
- Preservar el contrato base `success/message/data/meta/errors` sin cambios estructurales ni breaking changes para frontend.
- Garantizar que `errors` nunca sea null, que todo error controlado tenga `Code`, y que `meta.status`/`requestId` esten presentes cuando aplique.
- Sanitizar mensajes para no exponer rutas fisicas, stacktrace, SQL, connection strings, tokens, passwords ni paths temporales completos.
- Agregar contract tests y pruebas focales para codigos, mensajes, `meta.status`, seguridad y compatibilidad.
- Crear documentacion tecnica con catalogo oficial donde cada codigo describa su posible causa y accion sugerida.

## Capabilities

### New Capabilities

- `jira-scrum-234`: Normalizacion enterprise de errores de almacenamiento documental con catalogo `STO-*`.

### Modified Capabilities

- `almacenamiento-documental-storage-engine`: error contract, runtime validation, observabilidad y documentacion de errores.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-234
- OpenSpec change path: `openspec/changes/scrum-234-implementacion-normalizacion-errores-alm/`
- Backend rules reference: `openspec/context/OPSXJ_BACKEND_RULES.md`
- API boundary: `../DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`
- Service boundary: `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`
- DTO contract: `../MiApp.DTOs/DTOs/Errors/AppError.cs`, `../MiApp.DTOs/DTOs/Utilidades/AppResponses.cs`
- Model contract: `../MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/StorageError.cs`
- Tests: `tests/TramiteDiasVencimiento.Tests/*Almacenamiento*`, `*AlmacenarDocumentoUseCase*`, `*StorageValidation*`
- Documentation: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/`

## Non Goals

- No cambiar reglas funcionales de almacenamiento.
- No modificar esquema de base de datos.
- No redisenar StorageEngineV2.
- No cambiar frontend.
- No implementar concurrencia, carga o agente E2E.
- No reemplazar `AppResponses`; solo enriquecerlo de forma compatible.
