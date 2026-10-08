# Arquitectura y trazabilidad

| Repo | Ubicación | Pieza | Función/Responsabilidad | Entradas principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs` | DTO | contrato de seis propiedades de subserie | filas mapeadas | JSON | público |
| MiApp.Repository | `Repositorio/GestorDocumental/InstrumentosArchivisticos/*` | interfaz/implementación | validar relación y consultar datos parametrizados | IDs, áreas, alias | row models | datos |
| MiApp.Services | `Service/GestorDocumental/InstrumentosArchivisticos/*` | interfaz/implementación | scope, validación, mapeo y errores | IDs y contexto | `AppResponses<T>` | aplicación |
| DocuArchi.Api | `Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs` | controller | HTTP, claims, correlación, status y log | route y claims | HTTP | API |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/InstrumentosArchivisticosDocumentationContractTests.cs` | prueba documental | sintaxis restringida, presencia y metadatos compilados | contrato JSON + assemblies | aprobación/fallo | CI |

No se modificó `MiApp.Models`; las lecturas usan row models del repositorio. La composición reutiliza los registros DI existentes. Cada diagrama declara su evidencia en `Diagramas/diagram-contract.json`; para la versión 3 son obligatorios repositorio, ruta, tipo y, cuando aplica, firma exacta.
