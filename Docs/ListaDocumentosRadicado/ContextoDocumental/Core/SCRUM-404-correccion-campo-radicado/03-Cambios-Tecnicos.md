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

El Controller conserva rutas, DTO, autorización y mapeo HTTP. No contiene la política ENLASE ni acceso a datos.

## Arquitectura

Models es dueño de la política; Repository verifica metadata parametrizada; Services orquesta y revalida; Core compone y prueba. La secuencia de despliegue es Models → Repository → Services → Core.

No se modifican DTOs públicos, rutas, tablas ni datos.
