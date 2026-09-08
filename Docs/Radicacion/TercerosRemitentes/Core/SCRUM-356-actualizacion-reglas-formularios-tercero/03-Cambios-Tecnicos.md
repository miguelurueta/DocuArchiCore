# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs` | Controller | Conserva frontera HTTP existente | `TerceroFormularioRequestDto` | `AppResponses<TerceroFormularioResponseDto>` | Sin cambio de codigo |
| MiApp.DTOs | `DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs` | DTO | `TerceroCampoFormularioDto` | Metadata mapeada por service | `MaxLength`, `ValidaCapitalText` | Contrato API |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` | Service | `MapCampo` | `CAMPOS_PLANTILLA_VALIDACION_PQR` | Campo de formulario enriquecido | Mapeo |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs` | Helper | `ResolveMaxLength` | `Tipo_Campo` | `int?` | Normalizacion |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs` | Repository | Consulta metadata existente | `IdPlantillaValidacion` resuelto por flujo | `Tipo_Campo`, `Visible_Campo`, `Obligatorio_Campo`, `valida_capital_text` | Sin cambio de codigo |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs` | Tests | pruebas focales | metadata simulada | asserts de contrato | Validacion |

## Detalle

`MaxLength` se resuelve solo para tipos textuales con longitud declarada: `VARCHAR(n)`, `CHAR(n)` y `NVARCHAR(n)`.

`ValidaCapitalText` se resuelve desde `valida_capital_text == 1`.

No se agregan consultas porque `CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr` ya proyecta `Tipo_Campo`, `Obligatorio_Campo`, `Visible_Campo` y `valida_capital_text`.

No se modifica DI porque no se agregan services, repositories ni providers nuevos.
