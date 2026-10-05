## Context

- Jira: SCRUM-411 — API-EDITOR-RECUPERA-IMAGEN.
- Topología vigente: `openspec/context/multi-repo-context.md`.
- Reglas backend: `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Revisión arquitectónica: `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- Código existente confirmado: upload persiste `ImageBytes`, genera UID formato N y mantiene `PublicUrl=null`; full-save sincroniza UIDs; resolve entrega HTML/metadata, no contenido binario.
- `RaEditorDocumentImage` ya expone los campos requeridos. No se requiere contrato nuevo en DTOs ni cambio de Models.

## Context Reference

- Contexto multirrepositorio regenerado: `openspec/context/multi-repo-context.md`.
- Gobierno backend aplicado: `openspec/context/OPSXJ_BACKEND_RULES.md`.

## Goals / Non-Goals

### Goals

- Entregar una lectura binaria autenticada, aislada por empresa y segura para PNG/JPEG/WebP.
- Distinguir validación, ausencia, storage incompatible, integridad e infraestructura.
- Mantener intactos upload, full-save, resolve y limpieza.
- Proveer pruebas y documentación suficientes para consumo frontend con Blob/ObjectURL.

### Non-Goals

- No crear URLs públicas, Base64, redirects, Range, tablas, índices ni migraciones.
- No exigir vínculo documental para imágenes pendientes entre upload y full-save.
- No aceptar alias, imageId, filename, path o documentId como autoridad del request.
- No refactorizar los registros legacy del editor fuera de las tres dependencias nuevas.

## Decisions

### D-01: Endpoint por caso de uso

Se crea `SolicitaEditorImageContentController` en `Controllers/GestorDocumental/Editor`, con `[ApiController]`, `[Authorize]` y ruta exacta. El controller valida el claim, delega negocio, aplica headers y traduce el resultado tipado.

### D-02: Resultado interno en Services

`ServiceSolicitaEditorImageContent` retorna `EditorImageContentResult`, no `IActionResult` ni envelope de éxito. El resultado contiene estado, UID normalizado, MIME, tamaños, storage y bytes sólo durante la respuesta.

### D-03: Reutilizar el modelo persistente

El repository proyecta los campos necesarios a `RaEditorDocumentImage`. No se modifica `MiApp.Models` porque el modelo vigente ya expresa UID, MIME, tamaño, storage, bytes y `DeletedAt`; no se modifica `MiApp.DTOs` porque no existe DTO público de éxito binario.

### D-04: Consulta focal y detección de duplicados

`SolicitaEditorImageContentRepository` usa `QueryOptions` con `RawSelect` constante que proyecta columnas `snake_case` a propiedades C#, filtro parametrizado `image_uid`, `AdvancedFilters` para `deleted_at IS NULL`, `DefaultAlias` confiable y `Limit = 2`. Cero filas es `NotFound`; más de una es integridad; un fallo del engine es infraestructura.

### D-05: Validación en Services

El service normaliza GUID, valida alias, storage `db`, bytes y MIME. `image/jpg` se normaliza a `image/jpeg`; el tamaño HTTP siempre proviene de `ImageBytes.LongLength`. El stack actual de `GetAllAsync` no acepta `CancellationToken`, por lo que repository/service lo comprueban antes y después de la llamada sin fingir cancelación nativa.

### D-06: Binario y cache condicional

En éxito el controller usa `FileContentResult`. Construye ETag desde el UID normalizado y sólo evalúa `If-None-Match` después de obtener un resultado autorizado y válido. No se implementa Range.

### D-07: Errores centralizados

`EditorImageContentErrors` contiene catálogo, descriptor, factory y sanitización. Los códigos son `GD_EDITOR_IMAGE_UID_INVALID`, `GD_EDITOR_IMAGE_NOT_FOUND`, `GD_EDITOR_IMAGE_STORAGE_UNSUPPORTED`, `GD_EDITOR_IMAGE_CONTENT_INVALID` y `GD_EDITOR_IMAGE_READ_FAILED`. El controller genera/propaga requestId y retorna `AppResponses<object?>` sólo en error.

### D-08: Seguridad y riesgo residual

La frontera v1 es JWT válido + claim `defaulalias` válido + base empresarial + UID opaco. No existe evidencia de una autorización por propietario/documento reutilizable que permita imágenes aún no vinculadas; se documenta el riesgo residual por empresa sin inventar una política.

### D-09: Observabilidad mínima

El controller registra una observación estructurada de inicio y otra por desenlace con requestId, usuario confiable si está disponible, hash del UID, storage, MIME, tamaños, status, errorCode, stage, duración y metaStatus. Nunca registra bytes, UID completo, alias, JWT, HTML o secretos.

### D-10: DI modular

Las tres dependencias nuevas se registran una vez en `GestorDocumentalServiceCollectionExtensions`. No se agregan registros del caso de uso directamente a `Program.cs`.

### D-11: Pruebas

Las pruebas viven en `tests/TramiteDiasVencimiento.Tests` y cubren contrato/controller, servicio, repository mediante fake del engine, factory/sanitización, DI y regresión. El E2E live usa `Tools/e2e-agent`, credenciales autorizadas y una API aislada; un impedimento o fallo se conserva como resultado fallido, no se reemplaza por cobertura simulada.

### D-12: Documentación canónica

Se actualiza `Docs/GestorDocumental/Editor/SCRUM-141-Integracion-Frontend.md` y se crea `Docs/GestorDocumental/Editor/ImageContent/Core/SCRUM-411-lectura-contenido-imagen-editor/` con resumen, cambios, funciones, contrato, pruebas, frontend, seguridad y cuatro diagramas Mermaid.

### D-13: Contrato documental compilado

`Diagramas/diagram-contract.json` es el inventario explícito de diagramas y referencias. `Scrum411DocumentationContractTests` reutiliza xUnit y los `ProjectReference` existentes para resolver tipos, métodos, sobrecargas, nulabilidad, retornos, propiedades e implementación de interfaces mediante reflexión sobre assemblies compilados. Un parser focal valida la estructura Mermaid usada por los cuatro diagramas. `[CODE]` se resuelve obligatoriamente; `[EXTERNAL]` y `[CONCEPT]` se validan como exclusiones declaradas. El filtro se incorpora al perfil CI `docs`; no se agrega dependencia de aplicación ni se modifica runtime.

### D-14: E2E live y carga concurrente

`scrum411EditorImageContent.live.e2e.test.js` autentica un usuario real, obtiene `defaulalias` sólo del JWT, inspecciona el esquema empresarial y compara longitud, MIME y huella de los bytes persistidos contra HTTP. Si no existe una imagen activa, crea una PNG reversible marcada `SCRUM411_E2E` y comprueba su eliminación en `finally`. El lote concurrente es configurable entre 2 y 50 solicitudes y alterna `200`/`304`. La primera ejecución detectó la proyección PascalCase incompatible; tras corregirla, la ejecución final validó 20 lecturas positivas concurrentes y 20 ausentes concurrentes, sin fallos ni escrituras de negocio residuales.

## Risks / Trade-offs

- El acceso por empresa permite leer una imagen pendiente de vínculo a cualquier usuario autenticado de esa empresa que conozca el UID. Es deliberado para no romper upload→full-save y requiere una mejora futura de propietario/estado temporal si el producto la demanda.
- La imagen completa ya reside en memoria por el modelo de almacenamiento y el límite de upload de 5 MiB; se evita crear copias adicionales en service/repository, aunque `FileContentResult` conserva el arreglo hasta completar la respuesta.
- `private, no-cache` obliga revalidación; ETag reduce transferencia con `304` sin convertir el recurso en público.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore, después de publicar y validar Repository, Services y API.

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | consulta focal parametrizada y duplicados comprobados |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | validación, resultado tipado y errores seguros comprobados |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Repository, MiApp.Services | contrato binario, autorización, headers y DI comprobados |
| 4 | DocuArchiCore | final_integration | full_reconstruct | all previous | OpenSpec, documentación, pruebas, revisión y reconstrucción completa |

## Open Questions

- Ninguna decisión de producto bloqueante. La autorización por recurso más granular queda explícitamente fuera de v1 hasta existir una política compatible con imágenes pendientes.
