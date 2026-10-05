# SCRUM-411 — Cambios técnicos enterprise

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Repository | `Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs` | Interface, implementation, enum y result | Consulta focal activa, aislamiento por alias y detección de duplicados | UID, alias, cancelación | Resultado repository tipado | Nuevo |
| MiApp.Services | `Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs` | Interface, implementation, enum y result | Normalización y reglas de storage, bytes, MIME y tamaño | UID, alias, cancelación | Resultado service tipado | Nuevo |
| MiApp.Services | `Service/GestorDocumental/Editor/EditorImageContentErrors.cs` | Catálogo, descriptor, resolver y factory | Error público seguro y sanitización de detalle para log | Code, requestId, detalle técnico | `AppResponses<T>`, status o texto sanitizado | Nuevo |
| DocuArchi.Api | `Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs` | Controller | GET binario, claim, headers, ETag/304 y observabilidad | Route, JWT, headers, cancelación | `IActionResult` | Nuevo |
| DocuArchi.Api | `Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs` | `AddEditorImageContent` | Registros scoped de interface a implementación | `IServiceCollection` | `IServiceCollection` | Ampliación focal |
| MiApp.Models | `Models/GestorDocumental/Editor/RaEditorDocumentImage.cs` | Modelo persistente | Mapea campos proyectados | Fila DB | Objeto de persistencia | Reutilizado sin cambio |
| MiApp.DTOs | `DTOs/Utilidades/AppResponses.cs`, `DTOs/Errors/AppError.cs` | Envelope de error | Contrato JSON de error | Descriptor seguro | JSON tipado | Reutilizado sin cambio |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/Scrum411DocumentationContractTests.cs` | Prueba documental | Diagramas requeridos, Mermaid y símbolos compilados | JSON + Markdown + assemblies | Pass/fail con archivo/símbolo/motivo | Nuevo |
| DocuArchiCore | `Tools/e2e-agent/test/scrum411EditorImageContent.live.e2e.test.js` | E2E live | JWT, base empresarial, HTTP real, contenido, ETag, ausencia y concurrencia | Credenciales E2E y API aislada | Evidencia JSON/HTML y pass/fail | Nuevo |
| DocuArchiCore | `Tools/e2e-agent/run-scrum411-real.ps1` | Runner E2E | Compila/inicia API, ejecuta 20 solicitudes concurrentes y detiene el proceso | Puerto, API root y concurrencia | Exit code y logs | Nuevo |
| DocuArchiCore | `.github/workflows/reusable-multirepo-backend-build.yml` | Perfil CI docs | Ejecuta prueba documental en CI | Unidad inmutable reconstruida | Check remoto | Ampliación focal |

## Decisiones confirmadas contra código

- La query usa `DapperCrudEngine + QueryOptions`; `RawSelect` constante proyecta `snake_case AS PropiedadCSharp` y no incorpora valores del request.
- El filtro parametrizado usa `image_uid`; `AdvancedFilters` expresa `deleted_at IS NULL` y `Limit = 2` permite detectar duplicados.
- La cancelación no llega al engine porque su firma focal carece del token.
- El service devuelve el mismo arreglo `ImageBytes`; no crea Base64 ni copia funcional.
- Los headers de seguridad se fijan antes de validar claim; ETag y `Content-Disposition` sólo se fijan tras éxito.
- El controller registra un evento de inicio y otro de desenlace; el service añade logs de mismatch, duplicidad o infraestructura.
- `Program.cs` no se modifica para esta capacidad; `AddGestorDocumental` invoca el registro privado.

## Inconsistencias documentales corregidas

- Se reemplazaron participantes genéricos `Controller/Service/Repository` por tipos y métodos exactos.
- Se corrigió la afirmación de “una sola observación por desenlace”: existe log de inicio más desenlace.
- Se distinguió el `401` del middleware del `400` por claim producido por el controller.
- Se documentó que `403` está declarado, pero no existe política focal nueva.
- Se explicitó que la comprobación ETag es igualdad exacta, no un parser HTTP completo.
- Se separó el DTO binario inexistente de los modelos/resultados internos y del envelope DTO de error reutilizado.
- La ejecución E2E demostró que el esquema empresarial usa `image_id`, `image_uid`, `image_bytes`, etc.; se reemplazó la proyección PascalCase incorrecta por alias explícitos y se actualizó la prueba del repository.
