# Cambios Tecnicos

## Tabla general

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Repository` | `Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs` | Repository | `SolicitaDatosActividadInicioFlujoAsync` consulta actividad inicial de flujo | `idFlujoTrabajo`, `defaultDbAlias` | `AppResponses<SolicitaDatosActividadInicioFlujo>` | Cambiar `Columns` por `RawSelect` para `COALESCE`. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/SolicitaDatosActividadInicioFlujoRepositoryTests.cs` | Test | Capturar `QueryOptions` enviado a `GetAllAsync` | Mock `IDapperCrudEngine` | Validacion focal | Cubrir `RawSelect`, filtros, alias y `Limit`. |

## Detalle repository

Nombre: `SolicitaDatosActividadInicioFlujoAsync`

Repo: `MiApp.Repository`

Ruta: `Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs`

Namespace: `MiApp.Repository.Repositorio.Workflow.Flujo`

Responsabilidad: consultar la fila de actividad inicial para un flujo workflow y preservar la normalizacion legacy `ID_USUARIO_WORKFLOW NULL -> 0`.

Parametros:

- `idFlujoTrabajo`: identificador del flujo workflow.
- `defaultDbAlias`: alias de conexion workflow, trimmeado antes de enviarse a `QueryOptions`.

Retorno:

- `AppResponses<SolicitaDatosActividadInicioFlujo>`.

Errores:

- Validacion cuando `idFlujoTrabajo <= 0`.
- Validacion cuando `defaultDbAlias` esta vacio.
- Error controlado cuando `DapperCrudEngine` falla o retorna sin exito.
- Error controlado ante excepcion.

Cambio:

```csharp
RawSelect = string.Join(", ",
[
    "ID_REGISTRO_ACTIVIDAD_FLUJO_TRABAJO AS IdRegistroActividadFlujoTrabajo",
    "listado_actividades_workflow_Id_Actividad AS IdActividadFlujoTrabajo",
    "COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo"
])
```

Motivo:

`QueryOptions.Columns` es sanitizado por `DapperCrudEngine` y no debe transportar funciones SQL como `COALESCE(...)`.

## Compatibilidad

No cambia:

- tabla `wf_registro_actividaes_flujos_trabajo`;
- filtros `wf_flujos_trabajo_ID_WF_FLUJOS_TRABAJO` y `ACTIVIDAD_INICIO`;
- `Limit = 1`;
- alias de salida;
- contrato de retorno;
- modelos o DTOs.
