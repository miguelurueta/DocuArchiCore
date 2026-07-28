# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `ObtenerFormulario` expone API REST | `TerceroFormularioRequestDto`, claim `defaulalias` | `AppResponses<TerceroFormularioResponseDto>` | API nueva |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | `AddTercerosPlantillaValidacion` registra service y repository | `IServiceCollection` | servicios registrados | Composicion |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTOs | Contrato request/response y modelos de campos | JSON API | DTO tipado | Contrato publico |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | Valida request, orquesta metadata y valores | request, alias, requestId | respuesta funcional | Caso de uso |
| MiApp.Services | Errors | Error catalog/factory | Codigos, status HTTP y sanitizacion | codigo/error | `AppResponses<T>` seguro | Errores |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | Consulta script y valores por primary key | idScript, tabla resuelta, columnas resueltas | datos DB | Persistencia |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | `CamposPlantillaValidacionR` | Consulta metadata completa de plantilla | idScript, alias | campos configurados | Persistencia compartida |
| DocuArchiCore | tests | Tests | Unit/controller tests | mocks | 7 pruebas | Validacion focal |
| DocuArchiCore | Tools/e2e-agent | E2E | Prueba real crear/editar | API + MySQL | evidencia JSON | Validacion end to end |

## Actualizacion SCRUM-356

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTO | `TerceroCampoFormularioDto` agrega `MaxLength` y `ValidaCapitalText` | metadata mapeada | contrato enriquecido | Contrato publico |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | `MapCampo` y `ResolveMaxLength` | `Tipo_Campo`, `valida_capital_text` | reglas normalizadas | Mapeo |
| DocuArchiCore | tests | Tests | cobertura SCRUM-356 | metadata simulada | 62 tests focales PASS | Validacion focal |

No se modifica repository porque `CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr` ya retorna la metadata necesaria.

## Persistencia

Tablas usadas:

- `ra_script_actividades`: valida script activo.
- `relacion_script_plantilla`: resuelve plantilla de validacion del script.
- `plantilla_validacion`: obtiene nombre fisico de tabla de tercero.
- `campos_plantilla_validacion`: obtiene metadata de campos.
- Tabla dinamica resuelta desde `plantilla_validacion.Nombre_Plantilla`: obtiene valores en modo editar por primary key.

Todas las consultas nuevas usan `DapperCrudEngine` y `QueryOptions`; no se concatena SQL con datos del usuario.

### Resolucion De Campos Visibles

El formulario no consulta por una plantilla fija. El flujo resuelve primero la plantilla mediante:

```text
ra_script_actividades.Id_Script
relacion_script_plantilla.script_actividades_id_script
relacion_script_plantilla.Plantilla_Validacion_Id_Plantilla_Validacion
```

Luego `CamposPlantillaValidacionR.SolicitaCamposPlantillaValidacionPqr` consulta `campos_plantilla_validacion` sin filtrar visibilidad, porque este repository tambien alimenta flujos internos de radicacion que necesitan metadata tecnica como la primary key oculta.

El filtro de salida se aplica en `TercerosPlantillaValidacionService.ObtenerFormularioAsync`:

```text
Campos[] = camposMetadata.Where(x => x.Visible_Campo == 1)
```

La columna proyectada al DTO es:

```text
cpv.Visible_Campo AS Visible_Campo
```

No se usa `Visible_Campo_pqr` para decidir que campos retorna `POST /api/PlantillaRadicado/terceros/formulario`.

No mover el filtro `Visible_Campo = 1` al repository compartido: hacerlo rompe el autocomplete de plantilla de radicacion porque elimina de la metadata la primary key oculta requerida por TomSelect.

### Primary Key

`CampoPrimaryKey` es metadata tecnica del formulario y puede corresponder a un campo no visible. Por eso no debe depender de que la primary key venga dentro de `Campos[]`.

La resolucion vigente es:

- Si la metadata visible trae `IDENTI_CAMPO = 1`, se usa ese `Nombre_Campo`.
- Si la primary key no esta dentro de los campos visibles, el service invoca `RetornaCampoPrimarykeyPlantillaValidacion(idPlantillaValidacion, defaultDbAlias)`.
- `Campos[]` sigue retornando solo campos visibles; la primary key oculta no se expone como campo editable.

## Compatibilidad

No se modifica el contrato de `GET /api/PlantillaRadicado/listaPlantilla` ni `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.
