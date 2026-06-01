## Context

- Jira issue key: `SCRUM-234`
- Jira summary: `IMPLEMENTACION-NORMALIZACION-ERRORES-ALMACENAMIENTO-DOCUMENTAL`
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-234
- Main endpoint: `POST /api/gestor-documental/almacenamiento`
- Controller: `../DocuArchi.Api/Controllers/GestorDocumental/AlmacenamientoDocumental/AlmacenamientoDocumentalController.cs`
- Use case: `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`
- `Docs/GestorDocumental/Documentos/VisualizacionDocumento/SCRUM-226-Multiruta-Errores-VisualizacionDocumento.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/06-Catalogo-Codigos-Error-Delete.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md`

## Problem Statement

El flujo actual de almacenamiento ya usa `AppResponses`, pero las respuestas de error no estan normalizadas de forma enterprise:

- Hay errores de validacion con `Code` ausente.
- Algunos errores agregan codigo dentro del texto del `Message`.
- Algunos errores tecnicos pueden terminar en `errors[].Message`.
- `meta.requestId` no esta garantizado de forma uniforme.
- La causa probable de cada error no esta documentada por codigo.
- Los endpoints de upload temporal usan mensajes variables y no un catalogo estable.

Esto dificulta UX, soporte y automatizacion de pruebas E2E porque el cliente no puede depender de codigos `STO-*` estables ni distinguir mensaje tecnico de mensaje usuario.

## Design Goals

- Mantener intacto el shape base `success/message/data/meta/errors`.
- Normalizar `message` como mensaje tecnico resumido, sanitizado y trazable.
- Normalizar `errors[].Message` como mensaje amigable para usuario.
- Poblar `errors[].Code` con codigos estables `STO-*`.
- Poblar `meta.status` con valores compatibles: `validation`, `business`, `forbidden`, `not_found`, `error`, `feature_disabled`.
- Poblar `meta.requestId` en el flujo principal y usar un requestId generado si el request llega sin valor.
- Centralizar codigos, mensajes y metadata del error en una unica fuente.
- Documentar cada codigo con causa probable, fase, HTTP, `meta.status` y accion sugerida.
- Agregar pruebas de contrato para impedir regresiones.

## Proposed Architecture

### Catalogo centralizado

Crear una fuente unica en capa de servicios o modelos, preferiblemente:

- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageErrorCatalog.cs`
- `../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/Errors/StorageErrorDescriptor.cs`

Responsabilidades:

- Exponer constantes `STO-*`.
- Resolver descriptor por codigo.
- Proveer tipo (`Validation`, `Business`, `Security`, `Infrastructure`, `Error`).
- Proveer fase (`Controller`, `UseCase`, `Validation`, `TemporaryUpload`, `Metadata`, `Transaction`, `Physical`, `Xml`, `Compensation`, `Unexpected`).
- Proveer mensaje tecnico base.
- Proveer mensaje usuario.
- Proveer `meta.status`.
- Proveer HTTP sugerido.
- Proveer causa probable y accion sugerida para documentacion.

No se deben dispersar strings de codigos en varias capas.

### Normalizador de respuesta

Crear helper/factory interno en servicios, por ejemplo:

- `StorageErrorResponseFactory`

Responsabilidades:

- Construir `AppResponses<AlmacenarDocumentoResponse?>`.
- Construir `AppError`.
- Garantizar `errors` no null.
- Garantizar `Code` no null.
- Separar `message` tecnico de `errors[].Message`.
- Copiar `UserMessage` con el mismo valor amigable para compatibilidad con consumidores que lo usen.
- Sanitizar texto tecnico.
- Resolver `meta.status` y `meta.requestId`.

### Mapping principal

| Caso | Codigo | HTTP | meta.status |
|---|---|---:|---|
| request null | `STO-VAL-REQUEST-NULL` | 400 | validation |
| claim/alias faltante | `STO-AUTH-ALIAS-REQUIRED` | 400 | validation |
| usuario no resoluble | `STO-AUTH-USER-UNRESOLVED` | 400 | validation |
| feature flag deshabilitado | `STO-BIZ-FEATURE-DISABLED` | 400 | feature_disabled |
| gabinete vacio | `STO-VAL-GABINETE-REQUIRED` | 400 | validation |
| documentos vacio | `STO-VAL-DOCUMENTOS-REQUIRED` | 400 | validation |
| ruta temporal faltante | `STO-TMP-ROUTE-REQUIRED` | 400 | validation |
| archivo temporal faltante/no encontrado | `STO-TMP-FILE-NOT-FOUND` | 400 | validation |
| campo obligatorio faltante | `STO-VAL-CAMPO-OBLIGATORIO` | 400 | validation |
| tipo campo invalido | `STO-META-CAMPO-TIPO-INVALIDO` | 400 | validation |
| extension no permitida | `STO-BIZ-EXTENSION-NOT-ALLOWED` | 409 | business |
| TRD requerida faltante | `STO-BIZ-TRD-REQUIRED` | 409 | business |
| expediente requerido faltante | `STO-BIZ-EXPEDIENTE-REQUIRED` | 409 | business |
| transaccion DB falla | `STO-DB-TRANSACTION-FAILED` | 500 | error |
| copia fisica falla | `STO-FS-COPY-FAILED` | 500 | error |
| XML falla | `STO-XML-WRITE-FAILED` | 500 | error |
| compensacion registrada | `STO-COMP-PERSISTED` | 500 | error |
| compensacion falla | `STO-COMP-FAILED` | 500 | error |
| error inesperado | `STO-UNEXPECTED-ERROR` | 500 | error |

### Seguridad y sanitizacion

El normalizador debe impedir en `message` y `errors[].Message`:

- rutas fisicas (`C:\`, `D:\`, `\\server\share`, `/mnt/`, `/var/`)
- stacktrace (` at Namespace.Class.Method`, `Exception:` con traza)
- SQL o fragments peligrosos (`SELECT`, `INSERT`, `UPDATE`, `DELETE`, `connection string`)
- tokens, passwords, authorization headers
- paths temporales completos

Los detalles tecnicos completos solo deben quedar en logs estructurados.

### Controller boundary

`AlmacenamientoDocumentalController` debe:

- Mantener rutas existentes.
- Mantener autorizacion actual.
- Usar el normalizador para:
  - alias faltante.
  - seguridad/current user.
  - feature flag.
  - errores inesperados.
  - upload temporal init/chunk/status/complete/cancel.
- Devolver `BadRequest`, `StatusCode(500)` u otro status segun el mapping sin cambiar el envelope.

### UseCase boundary

`AlmacenarDocumentoUseCase` debe:

- Validar runtime antes de armar `StorageContext`.
- Mapear `StorageValidationException` preservando errores reales de pipeline, pero reemplazando codigos legacy por `STO-*` cuando aplique.
- Mapear `StorageTransactionException`, `StoragePhysicalException` y `Exception` a codigos `STO-*` seguros.
- Loguear error tecnico con `requestId`, `usuarioId`, `nombreGabinete`, fase, codigo y `meta.status`.

### Compatibility

El frontend no debe cambiar obligatoriamente:

- Puede seguir leyendo `errors[0].message`.
- Puede leer `errors[0].code` para comportamiento futuro.
- `meta.status` conserva semantica de toast:
  - `validation`/`business`/`not_found`: warning.
  - `forbidden`/`error`: error.
  - `feature_disabled`: warning/error segun politica actual.

## Documentation Plan

Crear o actualizar:

- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Normalizacion-Errores-Almacenamiento.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Catalogo-Codigos-Error-Almacenamiento.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Integracion-Frontend-Errores-Almacenamiento.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Pruebas-Errores-Almacenamiento.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Observabilidad-Errores-Almacenamiento.md`

Actualizar si aplica:

- `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/README.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-189-Documento-Maestro-StorageEngine.md`
- `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/SCRUM-189-Arquitectura-Integral-StorageEngine.md`

Cada codigo documentado debe incluir:

| Codigo | Tipo | Causa probable | Mensaje tecnico | Mensaje usuario | Fase | HTTP | meta.status | Accion sugerida |
|---|---|---|---|---|---|---:|---|---|

## Test Strategy

- Unit tests de catalogo: no codigos duplicados, descriptors completos, mensajes usuario no vacios.
- Unit tests del normalizador: shape `AppResponses`, `Code`, `meta.status`, `requestId`, sanitizacion.
- Use case tests: runtime validations y exceptions tipadas.
- Controller tests: feature flag, seguridad, upload temporal y respuesta inesperada.
- Regression tests: `errors[].Message` no contiene detalles tecnicos y `message` no contiene rutas/SQL/stacktrace.
- Ejecutar pruebas focales y, si el tiempo lo permite, suite completa.

## Risks

- Algunos validadores existentes pueden emitir codigos legacy (`DOC_REQUIRED`, `TEST`, etc.). El cambio debe mapearlos sin romper pruebas existentes.
- `AppError` ya tiene `Code`, `Message` y `UserMessage`; se debe enriquecer sin cambiar contrato.
- `AppMeta` puede tener convenciones existentes; confirmar propiedades antes de implementar.
- Upload temporal comparte controller y debe quedar normalizado sin alterar su comportamiento funcional.
