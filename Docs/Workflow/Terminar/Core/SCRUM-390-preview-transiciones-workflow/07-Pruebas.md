# SCRUM-390 — Pruebas y evidencia

## Ejecutado

| Comando | Resultado |
|---|---|
| `dotnet build DocuArchiCore.csproj --no-restore --verbosity minimal -clp:ErrorsOnly` | Exit 0; 0 errores; 187 advertencias preexistentes. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview" --verbosity minimal -clp:ErrorsOnly` | Exit 0; 21 superadas, 0 fallidas, 0 omitidas; 246 ms (ejecución previa a añadir el caso concurrente). |
| `dotnet test ... --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~Scrum390DocumentationContractTests"` | Exit 0; 24 superadas, 0 fallidas, 0 omitidas; 193 ms (antes del caso concurrente). |
| Mismo filtro, ejecución final con `TwentyConcurrentReaders` | Exit 0; 25 superadas, 0 fallidas, 0 omitidas; 213 ms. |
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "SCRUM-390 workflow preview transiciones" --format json` | Exit 0; 0 hallazgos; `specificCoverageFound=false`. |

Las pruebas focales cubren QueryOptions, allowlist, cancelación previa, 400/403/404/409/500, Ruta, Flujo, lista vacía, token opaco, mapeo, sanitización, atributos HTTP y DI scoped. El caso `TwentyConcurrentReaders` lanza 20 consultas simultáneas y comprueba aislamiento de `idTarea` y `tokenVersion`; usa dobles de repositorio, no MySQL real.

## E2E live y concurrencia

No se ejecutó una llamada live contra base de datos y no hubo registros ni escrituras: el endpoint es de solo lectura. Tampoco se declara una carga de usuarios real. El inventario confirmó que no existía runner específico, y el host Core no configura un esquema de autenticación; `[Authorize]` requiere que el despliegue/proxy proporcione el principal autenticado. Hasta disponer de una URL desplegada, credenciales autorizadas y una tarea fixture Ruta/Flujo, los escenarios 401/403/404/200 y la carga concurrente permanecen bloqueados, no aprobados.

La prueba automática de diagramas valida existencia, sintaxis Mermaid y correspondencia estructural de símbolos compilados. No demuestra por sí sola fidelidad conductual completa ni cobertura de todos los casos de uso.
