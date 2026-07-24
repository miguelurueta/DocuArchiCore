# Cambios Tecnicos

## DTOs

Ruta: `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs`

- `TerceroFormularioResponseDto.Ubicacion`
- `TerceroUbicacionMetadataDto`
- `TerceroCampoSeleccionDto`
- `TerceroCampoOpcionDto`
- `TerceroCampoDependenciaDto`

## Repository

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaUbicacionRepository.cs`

Usa `IDapperCrudEngine` y `QueryOptions` para:

- Leer `Habilita_Ubicacion` desde `relacion_script_plantilla` + `plantilla_validacion`.
- Leer paises desde `pais_radicacion` filtrando `Estado_Pais = 1`.
- Leer departamentos desde `depart_radicacion` filtrando `Pais_Radicacion_Id_Pais_Radicacion`.
- Leer municipios desde `municipio_radicacion` filtrando `Depart_Radicacion_Id_Depart_Radicacion`.

No se inventa `Estado_Departamento`; no fue columna confirmada.

## Services

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaUbicacionService.cs`

- Valida `idScript`, `idPais`, `idDepartamento` y `defaulalias`.
- Aplica gate `Habilita_Ubicacion`.
- Resuelve canonicos `pais`, `departamento`, `municipio`.
- Reconstruye seleccion actual por ID o texto visible guardado.

Ruta: `TercerosPlantillaValidacionService.cs`

- Enriquecimiento opcional del formulario con `ubicacion`.

## API/DI

Ruta: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`

Ruta DI: `DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs`

Se registran service y repository desde extension method modular.
