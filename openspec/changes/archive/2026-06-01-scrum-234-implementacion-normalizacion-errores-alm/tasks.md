## 1. Discovery

- [x] 1.1 Revisar issue Jira SCRUM-234 y consolidar alcance: normalizacion de errores de AlmacenamientoDocumental.
- [x] 1.2 Confirmar rutas impactadas: controller, use case, DTO/AppError, modelos StorageError, tests y docs.
- [x] 1.3 Confirmar no-alcance: sin cambios funcionales de almacenamiento, sin DB, sin frontend, sin agente E2E.
- [x] 1.4 Antes de implementar, revisar `AppResponses`, `AppMeta`, `AppError`, `StorageError`, excepciones StorageEngine y tests actuales.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con problema, alcance, impacto y no-alcance.
- [x] 2.2 Refinar `design.md` con arquitectura del catalogo, normalizador, mapping, seguridad y documentacion.
- [x] 2.3 Refinar `specs/jira-scrum-234/spec.md` con requisitos testables.
- [x] 2.4 Refinar `tasks.md` con plan implementable.
- [x] 2.5 Ejecutar `openspec.cmd validate scrum-234-implementacion-normalizacion-errores-alm`.

## 3. Catalogo STO

- [x] 3.1 Crear catalogo centralizado `StorageErrorCatalog`/`StorageErrorCodes` para codigos `STO-*`.
- [x] 3.2 Crear descriptor de error con codigo, tipo, fase, mensaje tecnico, mensaje usuario, causa probable, HTTP sugerido, `meta.status` y accion sugerida.
- [x] 3.3 Incluir codigos minimos:
  - `STO-VAL-REQUEST-NULL`
  - `STO-AUTH-ALIAS-REQUIRED`
  - `STO-AUTH-USER-UNRESOLVED`
  - `STO-BIZ-FEATURE-DISABLED`
  - `STO-VAL-GABINETE-REQUIRED`
  - `STO-VAL-DOCUMENTOS-REQUIRED`
  - `STO-TMP-ROUTE-REQUIRED`
  - `STO-TMP-FILE-NOT-FOUND`
  - `STO-VAL-CAMPO-OBLIGATORIO`
  - `STO-META-CAMPO-TIPO-INVALIDO`
  - `STO-BIZ-EXTENSION-NOT-ALLOWED`
  - `STO-BIZ-TRD-REQUIRED`
  - `STO-BIZ-EXPEDIENTE-REQUIRED`
  - `STO-DB-TRANSACTION-FAILED`
  - `STO-FS-COPY-FAILED`
  - `STO-XML-WRITE-FAILED`
  - `STO-COMP-PERSISTED`
  - `STO-COMP-FAILED`
  - `STO-UNEXPECTED-ERROR`
- [x] 3.4 Agregar validacion interna/test para evitar codigos duplicados o descriptors incompletos.

## 4. Response Normalization

- [x] 4.1 Crear factory/normalizador para construir `AppResponses<AlmacenarDocumentoResponse?>` sin cambiar shape base.
- [x] 4.2 Garantizar `errors` no null, `errors[].Code` no null, `errors[].Message` amigable y `errors[].UserMessage` compatible.
- [x] 4.3 Garantizar `message` tecnico resumido, sanitizado y con `requestId`.
- [x] 4.4 Garantizar `meta.status` y `meta.requestId` cuando aplique.
- [x] 4.5 Agregar sanitizacion para rutas fisicas, stacktrace, SQL, connection strings, tokens/passwords y paths temporales completos.

## 5. UseCase Integration

- [x] 5.1 Actualizar `AlmacenarDocumentoUseCase` para usar catalogo/normalizador en runtime validations.
- [x] 5.2 Mapear `StorageValidationException` preservando errores de pipeline y normalizando codigos/mensajes a `STO-*`.
- [x] 5.3 Mapear `StorageTransactionException` a `STO-DB-TRANSACTION-FAILED`.
- [x] 5.4 Mapear `StoragePhysicalException` a `STO-FS-COPY-FAILED`, `STO-XML-WRITE-FAILED` o codigo seguro segun fase disponible.
- [x] 5.5 Mapear errores de compensacion a `STO-COMP-PERSISTED` o `STO-COMP-FAILED` cuando la informacion este disponible.
- [x] 5.6 Mapear excepciones no controladas a `STO-UNEXPECTED-ERROR`.
- [x] 5.7 Agregar logs estructurados con `requestId`, `usuarioId`, `nombreGabinete`, fase, `errorCode`, `metaStatus` y `durationMs`.

## 6. Controller Integration

- [x] 6.1 Actualizar `AlmacenamientoDocumentalController.AlmacenarDocumento` para normalizar alias faltante, feature flag, seguridad y catch global.
- [x] 6.2 Normalizar errores de upload temporal: init, chunk, status, complete y cancel.
- [x] 6.3 Mantener rutas, autorizacion, HTTP behavior y `AppResponses` existentes.
- [x] 6.4 No exponer `ex.Message` directo en respuestas publicas.

## 7. Tests

- [x] 7.1 Agregar tests de catalogo: codigos unicos, descriptors completos, causa probable y accion sugerida presentes.
- [x] 7.2 Agregar tests del normalizador: contrato `success/message/data/meta/errors`.
- [x] 7.3 Agregar tests de sanitizacion: no rutas fisicas, no SQL, no stacktrace, no secrets.
- [x] 7.4 Actualizar/agregar `AlmacenarDocumentoUseCaseTests` para runtime validations y exceptions.
- [x] 7.5 Actualizar/agregar `AlmacenamientoDocumentalControllerTests` para feature flag, seguridad, upload temporal y catch global.
- [x] 7.6 Validar casos minimos: `STO-VAL-REQUEST-NULL`, `STO-VAL-GABINETE-REQUIRED`, `STO-VAL-DOCUMENTOS-REQUIRED`, `STO-TMP-FILE-NOT-FOUND`, `STO-DB-TRANSACTION-FAILED`, `STO-FS-COPY-FAILED`, `STO-UNEXPECTED-ERROR`.
- [x] 7.7 Ejecutar pruebas focales.
- [x] 7.8 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 7.9 Ejecutar `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj` o documentar fallos preexistentes.

## 8. Documentation

- [x] 8.1 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Normalizacion-Errores-Almacenamiento.md`.
- [x] 8.2 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Catalogo-Codigos-Error-Almacenamiento.md`.
- [x] 8.3 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Integracion-Frontend-Errores-Almacenamiento.md`.
- [x] 8.4 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Pruebas-Errores-Almacenamiento.md`.
- [x] 8.5 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-234-Observabilidad-Errores-Almacenamiento.md`.
- [x] 8.6 Documentar por cada codigo: codigo, tipo, causa probable, mensaje tecnico, mensaje usuario, fase, HTTP, `meta.status` y accion sugerida.
- [x] 8.7 Actualizar referencias en `Docs/GestorDocumental/AlmacenamientoDocumental/Arquitectura-Final/README.md` si aplica.

## 9. Delivery

- [x] 9.1 Revisar `git diff` por repo impactado.
- [x] 9.2 Confirmar que no se modifico funcionalidad de almacenamiento fuera del contrato de error.
- [x] 9.3 Confirmar OpenSpec validate.
- [x] 9.4 Preparar resumen con archivos modificados, pruebas, warnings/fallos, riesgos residuales y compatibilidad frontend.
