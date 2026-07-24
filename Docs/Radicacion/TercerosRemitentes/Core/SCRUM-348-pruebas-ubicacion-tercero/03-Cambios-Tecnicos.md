# Cambios Tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaUbicacionContractTests.cs` | Tests contrato | Verifica atributos controller, Swagger metadata y JSON AppResponses | Reflexion .NET, DTOs | Tests xUnit | implementation_required |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaUbicacionDebtGuardTests.cs` | Tests deuda | Bloquea WebForms/drowlist/Hidden/DropDownList en codigo productivo moderno | Archivos satelite | Tests xUnit | implementation_required |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaUbicacionServiceTests.cs` | Tests service | Cubre validaciones, metadata incompleta y valor historico sin ID inventado | Mocks repository | Tests xUnit | implementation_required |
| DocuArchiCore | `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-348-pruebas-ubicacion-tercero/` | Documentacion | Evidencia y alcance del endurecimiento de pruebas | SCRUM-348 | Markdown | implementation_required |

## Decisiones

- No se cambia codigo productivo porque SCRUM-347 ya habia incorporado ubicacion condicional y sus fixes E2E.
- Las pruebas nuevas viven en el repo coordinador para validar contratos multi-repo sin abrir PRs vacios en satelites.
- Las guardas de deuda escanean rutas productivas concretas, no documentacion ni tests, para permitir mencionar terminos legacy solo como evidencia.

## Rutas Productivas Bajo Prueba

- `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`
- `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`
- `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs`
- `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaUbicacionRepository.cs`
- `DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs`
