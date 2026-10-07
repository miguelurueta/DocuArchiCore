# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | DTOs/GestorDocumental/InstrumentosArchivisticos | DTO | contrato de seis propiedades | filas mapeadas | JSON | público |
| MiApp.Repository | Repositorio/GestorDocumental | Repository | validar relación y consultar datos | IDs, áreas, alias | row models | datos |
| MiApp.Services | Service/GestorDocumental | Service | scope, mapeo y errores | IDs y contexto | AppResponses | aplicación |
| DocuArchi.Api | Controllers/GestionDocumental | Controller | GET, Swagger y log | route y claims | HTTP | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | reutilizar registros scoped | servicios | provider | composición |
| DocuArchiCore | tests, Docs, Tools/e2e-agent | Verificación | pruebas y evidencia | solución | resultados | integración |

No se modificó MiApp.Models; las lecturas usan row models del repositorio.
