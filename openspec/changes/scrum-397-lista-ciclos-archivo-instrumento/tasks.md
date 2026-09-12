## 1. Descubrimiento verificable

- [ ] 1.1 [S] Inventariar los símbolos reutilizables de instrumentos archivísticos y sus firmas actuales. Área/archivos: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/`, `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/`, `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-01, D-02, D-07, RQ-02, RQ-03, RQ-07. Verificación: tabla de rutas, clases, interfaces, métodos y firmas revisada contra código.
- [ ] 1.2 [S] Documentar la consulta real de `ClassGaExpediente.Lista_ciclo_archivo_instrumento`. Área/archivos: repo legacy `Gestion/ClassGaExpediente.vb` y evidencia SCRUM-397. Origen: D-03, RQ-04. Verificación: evidencia registra parámetros, tabla, columnas y condición `estado_ciclo_archivo = id_tipo_instrumento`.
- [ ] 1.3 [M] Confirmar en esquema/metadata la fuente y semántica de cada campo público, especialmente `Activo`. Área/archivos: esquema MySQL de `ra_de_tipos_ciclos_archivo`, `MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-05, D-08, RQ-06. Verificación: matriz propiedad→columna/cálculo; ningún campo queda sustentado por una constante inventada.
- [ ] 1.4 [S] Confirmar repositorios impactados y actualizar su clasificación. Área/archivos: `sync.md`. Origen: D-07, D-09, D-10, RQ-01, RQ-07, RQ-09, RQ-10. Verificación: DTO, Repository, Services, API y Core quedan `implementation_required`; Models queda `no_code_change` salvo evidencia contraria.

## 2. Contratos

- [ ] 2.1 [S] Crear el DTO definitivo con propiedades respaldadas por la matriz de fuentes. Área/archivos: `MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/CicloArchivoDtos.cs`. Origen: D-05, D-08, RQ-06. Verificación: contract test comprueba nombres JSON, tipos, nulabilidad y fuente documentada.
- [ ] 2.2 [S] Extender el contrato de aplicación para listar ciclos por instrumento y contexto backend. Área/archivos: interfaz focal en `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-01, D-02, RQ-02, RQ-03, RQ-06. Verificación: compilación y test estructural confirman que la firma no acepta alias ni tipo desde frontend.
- [ ] 2.3 [S] Definir el contrato de repository para resolver instrumento/tipo y consultar ciclos parametrizados. Área/archivos: interfaz focal en `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-02, D-03, D-08, RQ-03, RQ-04, RQ-07. Verificación: firmas tipadas distinguen resolución de instrumento y listado por tipo.

## 3. Repository

- [ ] 3.1 [M] Resolver existencia y tipo del instrumento dentro del alias empresarial autenticado. Área/archivos: repository de instrumentos archivísticos. Origen: D-02, D-08, RQ-03. Verificación: tests incluyen existente TRD, existente TVD, inexistente y aislamiento por alias.
- [ ] 3.2 [M] Consultar ciclos mediante `DapperCrudEngine`, `QueryOptions` y parámetros según la regla legacy verificada. Área/archivos: `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloRepository.cs`. Origen: D-03, D-07, D-08, RQ-04, RQ-07. Verificación: tests inspeccionan tabla, proyección, condición parametrizada y ausencia de concatenación.
- [ ] 3.3 [S] Retornar colección vacía cuando el tipo no tenga filas y omitir el elemento visual vacío del legacy. Área/archivos: repository focal. Origen: D-04, RQ-05. Verificación: test retorna cero filas sin elemento sintético.
- [ ] 3.4 [S] Sanitizar los fallos de acceso a datos. Área/archivos: repository y catálogo de errores de instrumentos. Origen: D-06, D-08, RQ-08. Verificación: test demuestra ausencia de SQL, conexión y excepción cruda.

## 4. Servicio

- [ ] 4.1 [M] Validar el identificador y orquestar resolución de instrumento antes de consultar ciclos. Área/archivos: `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoCicloService.cs`. Origen: D-01, D-02, D-06, RQ-02, RQ-03. Verificación: tests distinguen `400`, `404` y continuación con el tipo resuelto.
- [ ] 4.2 [M] Mapear filas reales al DTO sin inventar ciclos ni propiedades. Área/archivos: servicio focal y DTO. Origen: D-03, D-04, D-05, RQ-04, RQ-05, RQ-06. Verificación: tests TRD/TVD comparan todos los campos y validan colección vacía.
- [ ] 4.3 [S] Aplicar respuestas y observabilidad sanitizadas. Área/archivos: servicio, catálogo y fábrica de errores focales. Origen: D-06, RQ-08. Verificación: test comprueba `requestId`, `Code`, `UserMessage`, `metaStatus`, etapa y ausencia de secretos.

## 5. API y DI

- [ ] 5.1 [M] Agregar el GET autorizado de ciclos con Swagger y wrapper tipado. Área/archivos: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`. Origen: D-01, D-06, D-07, RQ-02, RQ-06, RQ-08. Verificación: controller contract test valida verbo, ruta, autorización, firma y estados declarados.
- [ ] 5.2 [S] Registrar service y repository mediante la extensión modular existente. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs`. Origen: D-07, D-09, RQ-07, RQ-09. Verificación: DI test resuelve el grafo completo sin registrar implementaciones directamente en `Program.cs`.
- [ ] 5.3 [S] Validar el contrato OpenAPI del endpoint. Área/archivos: Swagger y tests de contrato API. Origen: D-01, D-06, RQ-02, RQ-06, RQ-08. Verificación: documento OpenAPI contiene ruta, parámetro entero, seguridad, wrapper y códigos 200/400/401/404/500.

## 6. Pruebas automáticas focales

- [ ] 6.1 [M] Crear tests de repository para resolución de tipo, TRD, TVD, vacío, alias y parametrización. Área/archivos: `tests/TramiteDiasVencimiento.Tests/InstrumentoArchivisticoCiclo*Tests.cs`. Origen: D-02, D-03, D-04, D-08, RQ-03, RQ-04, RQ-05, RQ-07, RQ-09. Verificación: filtro `InstrumentoArchivisticoCiclo` cubre cada rama.
- [ ] 6.2 [M] Crear tests de servicio para 400, 404, 200 con datos, 200 vacío y 500 sanitizado. Área/archivos: tests focales de servicio. Origen: D-02, D-04, D-06, D-09, RQ-02, RQ-03, RQ-05, RQ-08, RQ-09. Verificación: aserciones validan status y cuerpo completo de cada respuesta.
- [ ] 6.3 [M] Crear tests de contrato JSON, controller, arquitectura y DI. Área/archivos: tests focales `InstrumentoArchivisticoCiclo*`. Origen: D-01, D-05, D-07, D-09, RQ-02, RQ-06, RQ-07, RQ-09. Verificación: fallan ante firma incompatible, campo sin fuente, controller→repository o registro DI ausente.

## 7. E2E real obligatoria

- [ ] 7.1 [S] Inventariar runner, autenticación, configuración y consultas MySQL reutilizables. Área/archivos: `Tools/e2e-agent/`, escenario live de SCRUM-396 y documentación SCRUM-397. Origen: D-10, RQ-10. Verificación: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope scrum-397 --format json` registra capacidades y precondiciones sin secretos.
- [ ] 7.2 [M] Crear un runner PowerShell que compile y levante una API integrada aislada, espere salud y retire credenciales/proceso en `finally`. Área/archivos: `Tools/e2e-agent/run-scrum397-real.ps1`. Origen: D-10, RQ-10. Verificación: el runner usa puerto aislado, no imprime secretos y siempre detiene la API.
- [ ] 7.3 [M] Implementar descubrimiento real de instrumentos TRD y TVD y de sus tipos desde MySQL. Área/archivos: `Tools/e2e-agent/test/scrum397Ciclos.live.e2e.test.js` y helper MySQL existente. Origen: D-02, D-03, D-10, RQ-03, RQ-04, RQ-10. Verificación: la prueba falla o queda bloqueada si falta cualquiera de los dos instrumentos obligatorios.
- [ ] 7.4 [M] Comparar el resultado HTTP completo de TRD contra las filas reales configuradas por tipo. Área/archivos: test live y reporte SCRUM-397. Origen: D-03, D-10, RQ-04, RQ-06, RQ-10. Verificación: IDs, nombres, tipo, instrumento, cantidad y demás campos aprobados coinciden con MySQL.
- [ ] 7.5 [M] Comparar el resultado HTTP completo de TVD contra las filas reales configuradas por tipo. Área/archivos: test live y reporte SCRUM-397. Origen: D-03, D-10, RQ-04, RQ-06, RQ-10. Verificación: IDs, nombres, tipo, instrumento, cantidad y demás campos aprobados coinciden con MySQL.
- [ ] 7.6 [M] Validar con datos reales un instrumento cuyo tipo no tenga ciclos configurados. Área/archivos: test live y fixture reversible solo si es imprescindible. Origen: D-04, D-10, RQ-05, RQ-10. Verificación: observa `200` y colección vacía; si se crea fixture, registra preestado, restaura en `finally` y confirma restauración.
- [ ] 7.7 [S] Ejecutar contratos alternativos reales 400, 401 y 404. Área/archivos: test live SCRUM-397. Origen: D-06, D-10, RQ-02, RQ-03, RQ-10. Verificación: observa identificador inválido, solicitud sin token e instrumento inexistente sin aceptar resultados ambiguos.
- [ ] 7.8 [M] Emitir un contrato JSON de salida con datos reales y trazabilidad de consultas. Área/archivos: `Tools/e2e-agent/reports/scrum-397-ciclos-live/summary.json`. Origen: D-10, RQ-01, RQ-10. Verificación: contiene fecha, estado, fixture, TRD/TVD, conteos, ciclos esperados/recibidos y códigos alternativos; no contiene credenciales ni cadenas de conexión.
- [ ] 7.9 [S] Hacer obligatoria la aprobación E2E antes de publicar. Área/archivos: `tasks.md`, evidencia y flujo de publicación. Origen: D-10, RQ-10. Verificación: cualquier mismatch, precondición ausente, cleanup fallido o estado distinto de passed bloquea `orchestrate:publish`.

## 8. Documentación y cierre

- [ ] 8.1 [M] Crear documentación técnica, contrato frontend, inventario y diagramas trazados al código implementado. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-397-instrumentos-ciclos-archivo/`. Origen: D-01 a D-08, RQ-01 a RQ-09. Verificación: prueba documental valida inventario explícito, sintaxis y referencias estructurales.
- [ ] 8.2 [S] Ejecutar build y suite focal. Área/archivos: solución y proyectos afectados. Origen: D-09, RQ-09. Verificación: `dotnet build DocuArchiCore.sln` y `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter InstrumentoArchivisticoCiclo` pasan.
- [ ] 8.3 [S] Ejecutar revisión arquitectónica y registrar evidencia ligada a HEAD. Área/archivos: `architecture-review.json`. Origen: D-07, D-08, D-09, RQ-07, RQ-08, RQ-09. Verificación: revisión vigente sin hallazgos bloqueantes.
- [ ] 8.4 [S] Ejecutar reconstrucción completa antes del PR final de integración. Área/archivos: workspace multi-repo y evidencia OPSXJ. Origen: D-09, D-10, RQ-09, RQ-10. Verificación: build, API/Swagger y validación focal quedan aprobados.
- [ ] 8.5 [S] Publicar en orden DTO→Repository→Services→API→Core únicamente con suite focal, documentación y E2E real aprobadas. Área/archivos: repos y orquestación SCRUM-397. Origen: D-10, RQ-01, RQ-09, RQ-10. Verificación: evidencia final enumera PRs, commits, reporte E2E y riesgos residuales. <!-- opsxj:post-publish -->
