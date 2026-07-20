| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs` | Controller | Expone `GET /plantilla-default`, valida claim y delega al service. | JWT, claim `defaulalias` | `AppResponses<PlantillaRadicacionDefaultDto>` | Aditivo |
| DocuArchi.Api | `Infrastructure/DependencyInjection/RadicacionServiceCollectionExtensions.cs` | DI | Registra `IPlantillaRadicacionDefaultService`. | `IServiceCollection` | Service resoluble | Aditivo |
| MiApp.DTOs | `DTOs/Radicacion/PlatillaRadicado/PlantillaRadicacionDefaultDto.cs` | DTO | Transporta id, nombre y tipo publicos. | Modelo mapeado | DTO publico | Aditivo |
| MiApp.Services | `Service/Radicacion/PlantillaRadicado/PlantillaRadicacionDefaultService.cs` | Service | Consulta repository, mapea DTO y normaliza errores. | Alias DB, requestId | `AppResponses<PlantillaRadicacionDefaultDto>` | Aditivo |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/PlantillaRadicacionDefaultServiceTests.cs` | Tests | Valida service, controller y DI. | Mocks y contratos | 12 tests passed | Aditivo |
| DocuArchiCore | `Tools/e2e-agent/test/scrum345PlantillaDefaultRadicacion.live.e2e.test.js` | E2E | Valida API, JWT, DB y uso del id en validacion dinamica. | API local, DB real, JWT | Summary JSON sanitizado | Aditivo |

## Archivos

La tabla anterior es la matriz enterprise de cambios por repo. No hay cambios directos en `Program.cs`, `MiApp.Models` ni `MiApp.Repository`.

## Flujo tecnico

1. Controller valida claim `defaulalias`.
2. Controller resuelve `requestId` desde `HttpContext.TraceIdentifier` o fallback controlado.
3. Service llama `ISystemPlantillaRadicadoR.SolicitaEstructuraPlantillaRadicacionDefault`.
4. Service mapea solo `id_Plantilla`, `Nombre_Plantilla_Radicado` y `Tipo_Plantilla`.
5. Service retorna `AppResponses<PlantillaRadicacionDefaultDto>`.

## Decisiones

| Decision | Motivo |
|---|---|
| Service intermedio | Evita controller acoplado a repository y permite pruebas unitarias limpias. |
| Sin SQL nuevo | El repository existente ya contiene la consulta correcta. |
| Ruta aditiva | Evita regresion sobre `listaPlantilla`. |
| Error funcional NotFound | Configuracion ausente no debe exponerse como excepcion tecnica. |
