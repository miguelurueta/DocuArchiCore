| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.Models | `Models/GestorDocumental/ContextoDocumental/` | Policy | Define y valida el campo canónico `ENLASE` | nombre de campo | decisión booleana | dominio |
| MiApp.Repository | `Repositorio/GestorDocumental/ContextoDocumental/` | Repository | Verifica metadata física de `ENLASE` por gabinete | servidor, gabinete | existencia | persistencia |
| MiApp.Repository | `Repositorio/GestorDocumental/ListaDocumentosRadicados/` | Repository | Rechaza relaciones distintas de `ENLASE` | request normalizado | filas/total | persistencia |
| MiApp.Services | `Service/GestorDocumental/ContextoDocumental/` | Service | Resuelve, deduplica y clasifica configuración inválida | radicado, tipo, fuente | contexto canónico | aplicación |
| MiApp.Services | `Service/GestorDocumental/ListaDocumentosRadicados/` | Service | Revalida contexto y fuerza CONSULTA de solo lectura | contexto + paginación | documentos | aplicación/seguridad |
| DocuArchi.Api | `Controllers/GestorDocumental/` | Controller | Conserva ruta, autorización, envelope y mapeo HTTP | route/query/body/claims | respuesta HTTP | frontera HTTP |
| DocuArchiCore | `tests/`, `Tools/e2e-agent/` y `Docs/` | Verificación | Coordina pruebas, E2E y documentación | configuración local | evidencia | integración |

# Cambios técnicos

## Controller

El Controller conserva rutas, DTO, autorización y mapeo HTTP. No contiene la política del campo relacional ni acceso a datos.

## Implementación efectiva

El POST pasa por `ListaDocumentosRadicadoController` y `ListaDocumentosRadicadoService`. El servicio valida la fuente, scope y parámetros condicionales, reutiliza `IContextoDocumentalRadicadoService` y no confía en `NombreGabinete` ni `CampoRadicado` recibidos. `ContextoDocumentalService` selecciona exactamente `RadicacionContextoDocumentalResolver` o `WorkflowContextoDocumentalResolver`; no existe fallback entre ambos. El resolver obtiene el gabinete desde la fuente correspondiente y `ContextoDocumentalPolicyCatalog` entrega el campo relacional canónico configurado, que en este cambio se valida como `ENLASE`. La consulta documental se ejecuta únicamente con ese contexto revalidado.

Archivos de referencia: `MiApp.DTOs/DTOs/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoDtos.cs`, `MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs`, `MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs`, `MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/` y `DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs`.

## Arquitectura

Models es dueño de la política; Repository verifica metadata parametrizada; Services orquesta y revalida; Core compone y prueba. La secuencia de despliegue es Models → Repository → Services → Core.

Se agregaron al DTO del listado los campos de selección explícita (`ResolutionSource`, `Tipo`, `IdRutaWorkflow`, `IdTareaWorkflow`, `DocumentRelationScope` y `SourceModule`); se conservaron `NombreGabinete` y `CampoRadicado` sólo por compatibilidad de entrada. No se modifican tablas ni datos.
