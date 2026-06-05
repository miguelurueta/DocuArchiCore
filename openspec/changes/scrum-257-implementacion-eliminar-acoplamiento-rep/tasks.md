## 1. Discovery e inventario

- [ ] 1.1 Revisar Jira SCRUM-257 y confirmar que el alcance es deuda Repository/Services, no nueva API funcional.
- [ ] 1.2 Inventariar todos los `Compile Include` desde `..\MiApp.Repository\MiApp.Repository.csproj` hacia `..\MiApp.Services\`.
- [ ] 1.3 Buscar otros `Compile Include`, `None Include`, `Content Include` o `Link` cruzados relacionados.
- [ ] 1.4 Localizar consumidores de cada builder/policy en Repository, Services, API, MVC y tests.
- [ ] 1.5 Completar matriz archivo-responsabilidad-destino en documento tecnico.

## 2. Diseno de frontera

- [ ] 2.1 Confirmar si cada builder pertenece a persistencia, aplicacion, dominio o helper puro.
- [ ] 2.2 Decidir destino final de `RegistroRadicacionPolicyService` con justificacion explicita.
- [ ] 2.3 Confirmar que no se creara `Shared`/`Shared.Domain` salvo decision explicita aprobada.
- [ ] 2.4 Confirmar que no se implementara `workspace:guard` completo en este ticket.

## 3. Characterization tests

- [ ] 3.1 Revisar pruebas existentes en `tests\TramiteDiasVencimiento.Tests`.
- [ ] 3.2 Agregar characterization tests para `RegistroPlantillaBuilder`.
- [ ] 3.3 Agregar characterization tests para `RegistroGeneralBuilder`.
- [ ] 3.4 Agregar characterization tests para `RegistroSolicitudRespuestaBuilder`.
- [ ] 3.5 Documentar cualquier cobertura alternativa si un builder no puede probarse directamente.

## 4. Refactor Repository/Services

- [ ] 4.1 Mover archivos aprobados a `MiApp.Repository\Repositorio\Radicador\Tramite\`.
- [ ] 4.2 Eliminar `Compile Include` cruzados de `MiApp.Repository.csproj`.
- [ ] 4.3 Eliminar `Compile Remove` innecesarios de `MiApp.Services.csproj` si los archivos salen fisicamente de Services.
- [ ] 4.4 Ajustar namespaces/usings sin introducir `ProjectReference MiApp.Repository -> MiApp.Services`.
- [ ] 4.5 Revisar DI en `DocuArchi.Api\Program.cs` para confirmar que las interfaces siguen resolviendo.
- [ ] 4.6 Confirmar que no queda duplicacion activa sin plan documentado.

## 5. Guardrail minimo

- [ ] 5.1 Crear script o validacion focalizada para detectar `Compile Include` desde Repository hacia Services.
- [ ] 5.2 Asegurar que la validacion devuelve exit code distinto de cero ante regresion.
- [ ] 5.3 Documentar como ejecutar el guardrail minimo.
- [ ] 5.4 Dejar `workspace:guard` completo como deuda/evolucion posterior, no parte de este ticket.

## 6. Documentacion

- [ ] 6.1 Crear `Docs/Architecture/MultiRepo/SCRUM-257-Repository-Services-Boundary-Fix.md`.
- [ ] 6.2 Incluir inventario completo, matriz archivo-destino, justificacion, dependencias antes/despues y riesgos.
- [ ] 6.3 Actualizar `Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md` con estado posterior y guardrail minimo.
- [ ] 6.4 Actualizar `sync.md` si durante el refactor `MiApp.Repository` o `MiApp.Services` pasan de traceability a implementation_required.

## 7. Validacion

- [ ] 7.1 Ejecutar `rg -n 'Compile Include="..\\MiApp.Services' ..\MiApp.Repository\MiApp.Repository.csproj` y confirmar cero resultados.
- [ ] 7.2 Ejecutar guardrail minimo.
- [ ] 7.3 Ejecutar `dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore`.
- [ ] 7.4 Ejecutar `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore`.
- [ ] 7.5 Ejecutar `dotnet build DocuArchiCore.sln --no-restore`.
- [ ] 7.6 Ejecutar `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore`.
- [ ] 7.7 Ejecutar `openspec.cmd validate scrum-257-implementacion-eliminar-acoplamiento-rep --strict`.

## 8. Reporte final

- [ ] 8.1 Reportar archivos movidos/modificados por repo.
- [ ] 8.2 Reportar builds, tests, warnings y cualquier skip.
- [ ] 8.3 Reportar deuda remanente y ticket recomendado para `workspace:guard` completo.
