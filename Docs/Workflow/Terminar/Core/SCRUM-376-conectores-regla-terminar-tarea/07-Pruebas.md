# Pruebas y evidencia E2E

## Pruebas ejecutadas

- `dotnet build MiApp.Repository/MiApp.Repository.csproj --no-restore`: 0 errores.
- `dotnet build MiApp.Services/MiApp.Services.csproj --no-restore`: 0 errores.
- `dotnet build DocuArchi.Api/DocuArchi.Api.csproj --no-restore`: 0 errores.
- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~Workflow.Terminar`: 3 pruebas correctas en la ejecución focal previa.

## Inventario E2E

- Comando: `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope scrum-376 --format json`.
- Ruta del agente: `Tools/e2e-agent/`.
- Resultado: `specificCoverageFound:false`; cuatro hallazgos documentales.
- Escenario: no aplica todavía; SCRUM-376 no expone endpoint HTTP ni modifica estados.
- Datos/evidencia: fixtures unitarios de Ruta y Flujo; no se usa MySQL de ambiente.
- Motivo de no ejecución E2E: el preview HTTP se difiere al Prompt 03; al crear ese endpoint, E2E será obligatorio.
- Limitación reproducible: una ejecución quedó bloqueada por `Access denied` al escribir `MiApp.DTOs/obj`; no es un fallo funcional del resolver.

## Regresión SCRUM-420

- Se capturan las opciones de consulta Ruta y Flujo y se verifica `Limit == null`,
  preservación de filtros y parametrización de `WorkflowUserId`.
- Se resuelven cuatro conectores por cada origen, se conserva el orden determinista,
  se colapsan duplicados exactos y no se consulta el origen alterno.
- La preparación acepta el cuarto conector autorizado y sigue rechazando uno ajeno.
- Ejecución focal en workspace multi-repo compatible: 10 correctas, 0 fallidas,
  0 omitidas.
