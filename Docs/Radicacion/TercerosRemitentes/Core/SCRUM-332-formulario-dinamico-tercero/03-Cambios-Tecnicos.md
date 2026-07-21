# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `ObtenerFormulario` expone API REST | `TerceroFormularioRequestDto`, claim `defaulalias` | `AppResponses<TerceroFormularioResponseDto>` | API nueva |
| DocuArchi.Api | Infrastructure/DependencyInjection | DI | `AddTercerosPlantillaValidacion` registra service y repository | `IServiceCollection` | servicios registrados | Composicion |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTOs | Contrato request/response y modelos de campos | JSON API | DTO tipado | Contrato publico |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | Valida request, orquesta metadata y valores | request, alias, requestId | respuesta funcional | Caso de uso |
| MiApp.Services | Errors | Error catalog/factory | Codigos, status HTTP y sanitizacion | codigo/error | `AppResponses<T>` seguro | Errores |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | Consulta script y valores por primary key | idScript, tabla resuelta, columnas resueltas | datos DB | Persistencia |
| DocuArchiCore | tests | Tests | Unit/controller tests | mocks | 7 pruebas | Validacion focal |
| DocuArchiCore | Tools/e2e-agent | E2E | Prueba real crear/editar | API + MySQL | evidencia JSON | Validacion end to end |

## Persistencia

Tablas usadas:

- `ra_script_actividades`: valida script activo.
- `relacion_script_plantilla`: resuelve plantilla de validacion del script.
- `plantilla_validacion`: obtiene nombre fisico de tabla de tercero.
- `campos_plantilla_validacion`: obtiene metadata de campos.
- Tabla dinamica resuelta desde `plantilla_validacion.Nombre_Plantilla`: obtiene valores en modo editar por primary key.

Todas las consultas nuevas usan `DapperCrudEngine` y `QueryOptions`; no se concatena SQL con datos del usuario.

## Compatibilidad

No se modifica el contrato de `GET /api/PlantillaRadicado/listaPlantilla` ni `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.
