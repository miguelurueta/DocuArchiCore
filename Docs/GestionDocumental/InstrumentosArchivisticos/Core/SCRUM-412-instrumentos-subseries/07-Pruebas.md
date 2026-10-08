# Pruebas y evidencia

| Evidencia | Comando | Resultado |
|---|---|---|
| Build | dotnet build DocuArchi.Api.csproj --no-restore | 0 errores |
| Unitarias | `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore --filter FullyQualifiedName~InstrumentoArchivistico` | 51 correctas, 0 fallidas; reconstrucción multi-repo completa; 2026-10-07 |
| Contrato documental | `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-build --no-restore --filter FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests` | 5 correctas, 0 fallidas; 2026-10-07 |
| Orden por nombre | `dotnet build ../MiApp.Repository/MiApp.Repository.csproj --configuration Release --no-restore` | correcto: 0 advertencias, 0 errores; la prueba `Repository_SubSeries_UsaRelacionCompletaYOrdenPorNombre` valida `Nombre_Subserie ASC` e `Id_SubSeries ASC` |
| Orden y contratos documentales | `dotnet test ... --filter "FullyQualifiedName~Repository_SubSeries_UsaRelacionCompletaYOrdenPorNombre\|FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests"` | 6 correctas, 0 fallidas; `MiApp.DTOs` alineado al commit SCRUM-412 `0cbdf7c`; 2026-10-07 |
| E2E inventario | npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-412 --format json | cobertura específica encontrada |
| E2E live | `$env:RUN_SCRUM412_LIVE_E2E='1'; npm.cmd --prefix Tools/e2e-agent run e2e:scrum412` | ejecutado contra API, autenticación y MySQL reales: 200/400/404/401; contrato y datos validados; evidencia sanitizada en `Evidencias/E2E-Real-Subseries-2026-10-07.json` |

## Qué valida automáticamente

`InstrumentosArchivisticosDocumentationContractTests` carga `Diagramas/diagram-contract.json`, no descubre implícitamente el conjunto requerido. Falla si falta uno de los cuatro archivos, si un bloque no pertenece a la gramática Mermaid/PlantUML admitida, si la secuencia PlantUML tiene lifelines, activaciones o fragmentos `alt` desbalanceados, si la convención no está declarada, si falta la ruta fuente o si reflection no encuentra el tipo, propietario, sobrecarga, parámetros, retorno o propiedades documentados. Los assemblies compilados son la fuente estructural; el texto fuente solo se usa para comprobar que el archivo trazado existe.

La clase ya está incluida en el filtro del paso `Validate documentation diagrams against compiled code` de `.github/workflows/reusable-multirepo-backend-build.yml`, bajo el perfil `docs`. CI reconstruye el workspace multi-repo inmutable antes de compilar y ejecutar la prueba.

La prueba de repositorio `Repository_SubSeries_UsaRelacionCompletaYOrdenPorNombre` inspecciona estructuralmente los `OrderByFields` enviados a `IDapperCrudEngine` y exige `Nombre_Subserie ASC`, seguido por `Id_SubSeries ASC`. El checkout activo de `MiApp.DTOs` quedó alineado con SCRUM-412 mediante la rama local recuperable `scrum-412-workspace-aligned`, basada en `0cbdf7c`.

## Límites

La prueba documental valida existencia, sintaxis dentro de los subconjuntos Mermaid y PlantUML soportados y correspondencia estructural. No demuestra por sí sola fidelidad completa del comportamiento, exhaustividad de casos de uso, corrección de consultas SQL/datos ni que un frontend consuma el contrato adecuadamente. Esa limitación se complementa para el endpoint de subseries con el E2E live real documentado en [Evidencias/README.md](Evidencias/README.md); no equivale a certificar todos los ambientes ni el consumo efectivo del frontend.
