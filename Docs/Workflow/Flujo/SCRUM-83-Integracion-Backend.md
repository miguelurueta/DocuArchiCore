# SCRUM-83 Integracion Backend

## Rutas destino aplicadas

- `MiApp.Repository/Repositorio/Workflow/Flujo`
- `MiApp.DTOs/DTOs/Workflow/Flujo`
- `MiApp.Models/Models/Workflow/Flujo`
- `DocuArchiCore/Docs/Workflow/Flujo`

## Contrato implementado

```csharp
Task<AppResponses<SolicitaDatosActividadInicioFlujo>> SolicitaDatosActividadInicioFlujoAsync(
    int idFlujoTrabajo,
    string defaultDbAlias)
```

## Respuesta funcional

- `success = true`, `message = "YES"` cuando existe registro.
- `success = true`, `message = "Sin resultados"` cuando no existe registro.
- `success = false` cuando la entrada es invalida o falla la consulta.

## Evidencia

- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~SolicitaDatosActividadInicioFlujoRepositoryTests`

## Actualizacion SCRUM-338

SCRUM-338 corrige un error SQL de la consulta migrada `Solicita_datos_actividad_inicio_flujo`.

El repository `MiApp.Repository/Repositorio/Workflow/Flujo/SolicitaDatosActividadInicioFlujoRepository.cs` debe usar `QueryOptions.RawSelect` para proyectar:

```sql
COALESCE(ID_USUARIO_WORKFLOW, 0) AS IdUsuarioWorkflowFlujoTrabajo
```

No se modifican contratos, DTOs, modelos, servicios, controllers ni DI. La correccion preserva filtros, tabla, `Limit = 1`, alias y comportamiento legacy `ID_USUARIO_WORKFLOW NULL -> 0`.
- Resultado: `4` pruebas exitosas, `0` fallidas, `0` omitidas.
