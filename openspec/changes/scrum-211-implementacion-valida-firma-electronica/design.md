## Context

- Jira issue key: SCRUM-211
- Jira summary: IMPLEMENTACION-VALIDA-FIRMA-ELECTRONICA-REMPLAZO-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-211

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

El endpoint `POST /api/gestor-documental/documentos/reemplazopdf` permite reemplazar archivos PDF.
Actualmente no existe una validacion obligatoria previa para bloquear el reemplazo cuando el documento ya tiene firma electronica.

## Goals

- Bloquear reemplazo de PDF cuando el documento este firmado digitalmente.
- Reutilizar la capacidad existente de FirmaElectronica (service/repository) sin duplicar logica.
- Mantener compatibilidad legacy (sin cambio de ruta ni contrato JSON).
- Entregar evidencia de no regresion con build y test.
- Actualizar documentacion tecnica funcional y de arquitectura.

## Non-Goals

- No cambiar ruta del endpoint de reemplazo.
- No cambiar request/response DTO de reemplazo.
- No modificar semantica de negocio para documentos no firmados.
- No introducir nuevos endpoints para esta validacion.

## Scope

Incluye:
- `MiApp.Services`: validacion temprana en `ReemplazoPdfService`.
- `MiApp.Repository` o `MiApp.Services` de FirmaElectronica: reutilizacion de consulta de firmado.
- `DocuArchi.Api`: solo DI si es necesario.
- `tests`: casos de firmado/no firmado/error consulta.
- `Docs/GestorDocumental/Documentos/ReemplazoPdf` y `Docs/GestorDocumental/Documentos/FirmaElectronica`.

Excluye:
- Cambios de frontend.
- Cambios de rutas o nuevos contratos.
- Refactor amplio de almacenamiento/reemplazo fuera de la validacion.

## Architecture Decision

Decision:
- Implementar la validacion en `ReemplazoPdfService` antes de cualquier `File.Copy` o respaldo.
- Reutilizar `IFirmaElectronicaDocumentoService` como punto primario de consulta.

Rationale:
- Centraliza regla de negocio en capa de servicio de reemplazo.
- Evita acoplar controller a detalles de persistencia de firma.
- Permite pruebas unitarias claras por mocks de dependencias.

## Runtime Flow

Orden obligatorio en `ReemplazoPdfService.ExecuteAsync`:
1. Validaciones basicas de request/claims.
2. Resolucion de documento destino.
3. Consulta de firma electronica por `idDocumento` + `nombreGabinete`.
4. Si firmado:
   - retornar `AppResponses` de validacion
   - no respaldo
   - no reemplazo fisico
   - no auditoria de reemplazo
5. Si no firmado:
   - continuar flujo actual sin cambios.

## Error and Response Semantics

Caso documento firmado:
- `success = false`
- `meta.status = "validation"`
- mensaje funcional: `No se permite reemplazar un documento firmado digitalmente`
- `errors[0].field = "idDocumento"` y `type = "Validation"`.

Caso error de consulta de firma:
- respuesta de error controlada (sin stacktrace al cliente)
- logging con severidad error.

## Observability

Logs esperados:
- `Information`: inicio validacion y continuidad de flujo no firmado.
- `Warning`: reemplazo bloqueado por firma.
- `Error`: excepcion en consulta de firma o validacion.

Campos de contexto:
- `requestId`, `usuario`, `usuarioId`, `defaultDbAlias`, `idDocumento`, `nombreGabinete`.

## Test Strategy

- Unit tests servicio reemplazo:
  - firmado => bloquea y no ejecuta copia/log de reemplazo.
  - no firmado => mantiene flujo exitoso.
  - error consulta firma => respuesta controlada.
- Tests existentes de controller deben seguir pasando sin cambio de contrato.
- Ejecutar `dotnet build` y `dotnet test` en suite impactada.

## Documentation Updates

- `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Implementacion-Reemplazo-PDF.md`
- `Docs/GestorDocumental/Documentos/ReemplazoPdf/SCRUM-202-Arquitectura-Final-ReemplazoPdf.md`
- `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Implementacion-Detallada.md`
- `Docs/GestorDocumental/Documentos/FirmaElectronica/SCRUM-208-Pruebas.md`

## Acceptance Criteria

- Documento firmado bloquea reemplazo.
- Documento no firmado conserva comportamiento actual.
- No hay cambios de ruta legacy.
- No hay cambios de contrato JSON.
- Validacion y errores mantienen formato `AppResponses`.
- Build y tests relevantes exitosos.
