# Pruebas y evidencia

## Contrato documental automático

`WorkflowTerminationDocumentationDiagramsTests` usa el inventario explícito `Diagramas/diagram-contract.json`. Falla si falta uno de los seis diagramas o un documento requerido, si el subconjunto Mermaid no es válido, si falta un archivo fuente trazado, si un `CODE:` no está contratado, o si un tipo, propiedad o firma exacta (incluidas sobrecargas y nulabilidad) no coincide con los ensamblados compilados.

Comando focal:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Debug --no-restore --filter FullyQualifiedName~WorkflowTerminationDocumentationDiagramsTests
```

Resultado de esta revisión (2026-10-01): **4 aprobadas, 0 fallidas, 0 omitidas**. La compilación emitió advertencias preexistentes de nulabilidad/analyzers y NU1903 para `Microsoft.OpenApi 2.3.0`; no impidieron el gate.

También se ejecutó localmente el filtro agregado exacto de contratos documentales configurado en CI: **24 aprobadas, 0 fallidas, 0 omitidas**.

La workflow `.github/workflows/reusable-multirepo-backend-build.yml` incluye esta clase en el gate `Validate documentation diagrams against compiled code` del perfil `docs`.

Esta prueba valida existencia, sintaxis soportada y correspondencia estructural. No demuestra por sí sola la fidelidad completa del comportamiento ni cobertura de todos los casos de uso del producto.

## Evidencia funcional histórica de SCRUM-379

Regresión focal ejecutada el 2026-09-30: 195 aprobadas, 0 fallos y 8 omitidas por ausencia/inaccesibilidad de Docker, total 203.

```text
dotnet test ... --filter FullyQualifiedName~TramiteDiasVencimiento.Tests.Workflow.Terminar
Resultado: 195 aprobadas, 0 fallos, 8 omitidas, total 203
```

Builds ejecutados: `dotnet build` para Models, DTOs, Repository, Services, API y `DocuArchiCore.sln`; resultado cero errores en los seis gates.

Las ocho omisiones del gate ordinario corresponden a las seis pruebas MySQL, la prueba de integración SQL Server y el smoke SQL Server condicionados al entorno. El detector registra skip incluso cuando el pipe de Docker existe pero no es accesible.

La suite MySQL también se ejecutó físicamente, separada del gate ordinario, mediante una conexión administrativa configurada y dos esquemas desechables por fixture:

```text
dotnet test ... --filter FullyQualifiedName~WorkflowTerminationMySqlIntegrationTests
Resultado: 6 aprobadas, 0 fallos, 0 omitidas, total 6
```

Esa ejecución cubrió commit, replay, rollback y competencia con claves distintas para Normal y Final. Ante deadlock/timeout de lock, la unidad de trabajo revierte y traduce el error del proveedor a conflicto de concurrencia sanitizado; la matriz de servicio que incluye esa traducción pasó 26/26.

E2E real aprobado contra API local y MySQL configurado:

- HTTP 200 y replay 200.
- `tipo=Final`, `idTareaSucesora=null`, `idEstadoCreado=2596`.
- una cabecera antes/después; estados 1→2 bajo la misma tarea.
- idempotencia `COMPLETED`; cero intents porque no había eventos posteriores configurados.
- cleanup verificado: 0 cabeceras, estados, idempotencias y auditorías del fixture en la base usada.

Evidencia local de aquella ejecución: `Tools/e2e-agent/reports/scrum-379-conectores-finales-live/summary.json` (directorio ignorado por Git). Estas cifras son antecedentes de implementación, no el resultado de la prueba documental añadida en esta revisión.
