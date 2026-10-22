# SCRUM-429 — tareas refinadas

Plan aplicado a los artefactos por solicitud de refinamiento. [x] solo identifica exploración efectivamente realizada. Las implementaciones y pruebas siguen pendientes. D-01..10 y RQ-01..10 se definen en design.md y specs; no implica aprobación runtime.

## 1. Exploración y precondiciones

- [x] 1.1 [S] Contrastar el prompt/Jira con el recorrido de detalle y consumidor. Área/archivos: `refinement.md y evidencias/refinamiento/source-inspection.json`. Origen: D-01, D-06, RQ-01, RQ-06. Verificación: 31 propiedades y doce omisiones identificadas con fuentes/HEAD y sin confundir inspección con pruebas.
- [x] 1.2 [S] Verificar esquema y magnitud del cambio mediante consultas de lectura. Área/archivos: `evidencias/refinamiento/schema-readonly.json`. Origen: D-02, D-03, D-05, RQ-02, RQ-03, RQ-05. Verificación: FK RA y nulabilidad verificadas; 278 diferencias de tipo y 101 fechas ausentes sobre 468 registros, sin fila del incidente.
- [x] 1.3 [S] Inventariar suites y runners existentes para reutilización. Área/archivos: `Tools/e2e-agent y evidencias/refinamiento/e2e-inventory.json`. Origen: D-08, RQ-08. Verificación: inventario ejecutado con 502 hallazgos y 22 runners; selección 394/402/427/426 justificada sin atribuirles ejecución.
- [ ] 1.4 [M] Reconstruir las dependencias del workspace preservando cambios ajenos. Área/archivos: `Tools/jira-open workspace:reconstruct y repos hermanos`. Origen: D-10, RQ-10. Verificación: comando nativo y resultado registrados con commits; .csproj.user ajeno preservado y baseline apta para implementar.
- [ ] 1.5 [S] Registrar la revisión del diseño y el plan antes de implementar. Área/archivos: `design.md, refinement.md, tasks.md`. Origen: D-01, D-10, RQ-01, RQ-10. Verificación: decisiones D-01..10 revisadas; no presentar refinamiento como aprobación runtime.

## 2. Utilidades de lectura compatibles

- [ ] 2.1 [M] Reubicar el algoritmo único del token manteniendo la fachada Services. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRowVersionTokenCodec.cs y ../MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteRowVersionCodec.cs`. Origen: D-05, RQ-05. Verificación: mismos tokens y TryDecode que antes, incluida precisión y rechazo de entradas inválidas; sin dependencia Repository a Services.
- [ ] 2.2 [M] Construir las opciones y resolución puras compartidas de organigrama. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteOrganizationReadSupport.cs`. Origen: D-04, RQ-04. Verificación: consulta por área con IDs positivos DISTINCT antes de Limit=2; solo un candidato distinto produce ID.
- [ ] 2.3 [S] Incorporar la regla compartida en la lectura de edit-model. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs:GetForEditAsync`. Origen: D-04, RQ-04, RQ-08. Verificación: resultado normal y errores públicos existentes preservados; sin modificar UpdateAsync ni políticas de edición.

## 3. Proyección y mapping del detalle

- [ ] 3.1 [M] Completar Columns y ExpedienteDetailRow con las fuentes persistidas. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs:GetByIdAsync y ExpedienteDetailRow`. Origen: D-01, D-02, RQ-01, RQ-02. Verificación: QueryOptions usa las columnas reales, conserva alias/ID y representa los null de origen sin inventar valores.
- [ ] 3.2 [S] Corregir la fuente del tipo de expediente al catálogo. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs:IdTipoExpediente`. Origen: D-03, RQ-03. Verificación: fixture TIPO distinto de RA devuelve RA; RA null permanece null.
- [ ] 3.3 [M] Completar el mapping de las 31 propiedades del DTO existente. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs:GetByIdAsync`. Origen: D-01, D-02, RQ-01, RQ-02. Verificación: matriz propiedad por propiedad completa; estadoPublico leído y cero legítimo conservado, sin cambiar DTO/casing.
- [ ] 3.4 [M] Resolver idOrganigrama mediante la relación compartida. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs:GetByIdAsync`. Origen: D-04, RQ-04. Verificación: único positivo, ausente, ambigüedad y fallo de consulta producen los resultados definidos sin elegir First.
- [ ] 3.5 [S] Completar rowVersion con la fecha de registro persistida. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs:GetByIdAsync`. Origen: D-05, RQ-05. Verificación: fecha existente genera token idéntico a edit-model; fecha null produce null y no consulta escrituras.

## 4. Diagnóstico compatible del GET

- [ ] 4.1 [M] Preservar causa y contexto interno de las lecturas del detalle. Área/archivos: `../MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteDetailReadException.cs y ExpedienteRepository.cs`. Origen: D-07, RQ-07. Verificación: throw y QueryResult Success=false conservan causa disponible en consulta/relación/mapping, sin alterar Search/Autocomplete.
- [ ] 4.2 [M] Proyectar contexto técnico seguro a vocabulario controlado. Área/archivos: `../MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteDetailDiagnostic.cs`. Origen: D-07, RQ-07. Verificación: códigos/operaciones de diseño, causa conocida y fallback; sanitización antes del máximo de 300, sin texto crudo.
- [ ] 4.3 [M] Añadir Metadata y evento correlacionado solo al fallo de GetByIdAsync. Área/archivos: `../MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteService.cs:GetByIdAsync`. Origen: D-07, RQ-07. Verificación: message y errors existentes preservados, mismo RequestId HTTP/log y usuario solo si resuelto; sin Exception/payload en logger.
- [ ] 4.4 [S] Documentar el GET real en OpenAPI sin cambiar su resolución HTTP. Área/archivos: `../DocuArchi.Api/Controllers/GestorDocumental/Expedientes/DetalleExpedientesController.cs`. Origen: D-06, D-07, RQ-06, RQ-07. Verificación: ruta/firma y 200/400/404 preservados; 401 autenticación y Metadata descritos sin prometer 500.

## 5. Pruebas focales y de contrato

- [ ] 5.1 [M] Probar QueryOptions, fuentes y mapping completo del detalle. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailRepositoryTests.cs`. Origen: D-01, D-03, RQ-01, RQ-03. Verificación: capturar consultas y verificar las 31 propiedades con valores distintivos, incluido RA diferente de TIPO.
- [ ] 5.2 [M] Probar nulabilidad, estado público y ausencia de defaults. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailRepositoryTests.cs`. Origen: D-02, RQ-02. Verificación: null reales preservados, estado 0 y no cero exactos y sin valores actuales/catálogo inventados.
- [ ] 5.3 [M] Probar cardinalidad de organigrama y regresión de edit-model. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailOrganizationTests.cs y pruebas de edición existentes`. Origen: D-04, RQ-04, RQ-08. Verificación: único/ninguno/ambiguo/error y deduplicación previa al límite; edición conserva sus decisiones normales.
- [ ] 5.4 [M] Probar igualdad de tokens y fecha de registro ausente. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailVersionTests.cs y ../MiApp.Services/tests/MiApp.Services.Tests/ExpedienteEditIntegrityTests.cs`. Origen: D-05, RQ-05. Verificación: codec compatible, detalle/edit-model iguales si fecha existe; null de lectura no evita protección de edición.
- [ ] 5.5 [M] Probar fallos devueltos, excepciones y propagación del detalle. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailDiagnosticTests.cs`. Origen: D-07, RQ-07. Verificación: causa conocida/desconocida, Success=false sin excepción y fallo de relación conservan contexto real sin causa inventada.
- [ ] 5.6 [M] Probar sanitización de respuesta y argumentos del logger. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailDiagnosticTests.cs`. Origen: D-07, RQ-07. Verificación: secretos/rutas/SQL/datos documentales anidados y posteriores al carácter 300 ausentes de JSON y logger.
- [ ] 5.7 [M] Ejecutar contrato HTTP con Production sin Console. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailHttpTests.cs`. Origen: D-06, D-07, RQ-06, RQ-07. Verificación: MVC/serializador reales observan 200/400/404/401, Metadata y log correlacionado; dobles de persistencia se etiquetan.
- [ ] 5.8 [S] Verificar contrato de DTO y composición DI sin modificar sus registros. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedientesApiTests.cs y ../DocuArchi.Api/tests/DocuArchi.Api.Tests/GestionExpedientesApiContractTests.cs`. Origen: D-01, D-06, RQ-01, RQ-06. Verificación: 31 nombres/tipos/nulabilidad y resolución de IExpedienteService/IExpedienteRepository permanecen compatibles.

## 6. Persistencia real y E2E

- [ ] 6.1 [M] Preparar fixtures SQL mínimos desde el esquema representativo inspeccionado. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Fixtures/Scrum429/schema.sql y seed.sql`. Origen: D-02, D-08, RQ-02, RQ-08. Verificación: solo esquema aislado, campos distinguidos y casos null/RA distinto; sin datos personales ni DDL en origen.
- [ ] 6.2 [M] Ejecutar consulta y relación con DapperCrudEngine y MySQL reales. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ExpedienteDetailMySqlTests.cs`. Origen: D-01, D-04, D-05, RQ-01, RQ-04, RQ-05, RQ-08. Verificación: proveedor real comprueba proyección, fuente de tipo, nulabilidad, fechas y versión contra filas, no un DTO precargado.
- [ ] 6.3 [M] Adaptar el runner SCRUM-394 para comparar detalle completo contra SQL. Área/archivos: `Tools/e2e-agent/test/scrum394ExpedientesSeleccion.live.e2e.test.js y helpers existentes`. Origen: D-08, RQ-01, RQ-08. Verificación: login/JWT y GET reales; matriz de 31 propiedades contra SQL con reporte sanitizado y sin nuevas librerías paralelas.
- [ ] 6.4 [M] Preparar ejecución focal aislada de la API completa para SCRUM-429. Área/archivos: `Tools/e2e-agent/run-scrum429-real.cjs y helpers config/auth/httpClient/mysqlQuery existentes`. Origen: D-06, D-08, RQ-06, RQ-08. Verificación: reutilizar patrón SCRUM-426 con esquema desechable, JWT real y procesos propios; origen solo SELECT y sin copiar credenciales de usuarios.
- [ ] 6.5 [M] Ejecutar matriz E2E de valores y null con comprobación de solo lectura. Área/archivos: `Tools/e2e-agent/test/scrum394ExpedientesSeleccion.live.e2e.test.js bajo ejecución SCRUM-429`. Origen: D-01, D-02, D-03, D-05, D-08, RQ-01, RQ-02, RQ-03, RQ-05, RQ-08. Verificación: todos poblados, null, estado público, tipo distinto y tokens se comparan con SQL; snapshots de filas/fecha/auditoría/XML antes y después iguales.
- [ ] 6.6 [M] Ejecutar fallos reales de consulta y relación solo en el entorno desechable. Área/archivos: `Tools/e2e-agent/run-scrum429-real.cjs y fixtures aislados`. Origen: D-07, D-08, RQ-07, RQ-08. Verificación: error real de proveedor produce HTTP 400 READ_FAILED con operación/código/detalle seguros y RequestId de su log.
- [ ] 6.7 [M] Actualizar la aserción obsoleta del detalle en la regresión SCRUM-402. Área/archivos: `Tools/e2e-agent/test/scrum402EditarExpediente.live.e2e.test.js:regresion-detalle-general-sin-cambio-200`. Origen: D-01, D-05, D-08, RQ-01, RQ-05, RQ-08. Verificación: sustituir exigencia de rowVersion/idOrganigrama ausentes por fuentes/igualdad correctas y conservar las demás aserciones de edición.
- [ ] 6.8 [M] Verificar consumidores React reales contra el JSON HTTP capturado. Área/archivos: `src/modules/gestionExpedientes/adapters/expediente.adapter.ts y utils/gestionExpedientesError.ts en lectura`. Origen: D-03, D-07, D-08, RQ-03, RQ-07, RQ-08. Verificación: funciones actuales aceptan null/valores completos y Metadata, mantienen mensaje/código/referencia; no cambiar React ni afirmar navegador ejecutado.
- [ ] 6.9 [M] Ejecutar regresión de búsqueda, selección y edición compartida. Área/archivos: `Core/ExpedientesApiTests, pruebas de edición existentes y runner SCRUM-427`. Origen: D-06, D-08, RQ-06, RQ-08. Verificación: seleccionable depende del estado existente, codec/políticas/POST/PUT no cambian; ejecución con escrituras solo en entorno autorizado/aislado.

## 7. Documentación propia y manual del componente

- [ ] 7.1 [M] Documentar problema, requerimientos y cambios de SCRUM-429. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-429-expediente-actualizar-detalle/01-Resumen.md a 04-Funciones.md`. Origen: D-09, RQ-09. Verificación: antes/después, matriz RQ, archivos/funciones/parámetros/retorno/dependencias y efectos coinciden con implementación real.
- [ ] 7.2 [M] Documentar contrato, consumidor y catálogo de códigos de esta implementación. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-429-expediente-actualizar-detalle/05-Contratos-Api.md,06-Documento-Tecnico-Frontend.md,10-Catalogo-De-Codigos-De-Error.md`. Origen: D-07, D-09, RQ-07, RQ-09. Verificación: 31 fuentes/nombres/tipos/null, JSON real sanitizado y significado/causas/revisión por código público/técnico sin inventar causas.
- [ ] 7.3 [M] Documentar resultados, observabilidad, riesgos y diagramas. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-429-expediente-actualizar-detalle/07-Pruebas.md a 09-Riesgos-Y-Compatibilidad.md y Diagramas`. Origen: D-08, D-09, RQ-08, RQ-09. Verificación: comandos/commits/resultados/límites y secuencia/clases reales; casos de uso/estados revisados; sin PASS por inventario.
- [ ] 7.4 [S] Actualizar el manual canónico de detalle y sus referencias de edición. Área/archivos: `Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente y SCRUM-402-editar-expediente`. Origen: D-04, D-05, D-09, RQ-04, RQ-05, RQ-09. Verificación: cambios focales y enlaces a carpeta propia, sin concentrar ahí el nuevo dossier ni sobrescribir evidencia histórica.

## 8. Validación e integración verificables

- [ ] 8.1 [M] Compilar y ejecutar las suites afectadas sobre dependencias verificadas. Área/archivos: `solución Core y proyectos Repository/Services/API`. Origen: D-08, D-10, RQ-08, RQ-10. Verificación: build y suites con comandos/commits y resultados reales; skips/fallos/bloqueos no se declaran aceptación.
- [ ] 8.2 [M] Completar revisión arquitectónica con evidencia ejecutada ERR-01..08. Área/archivos: `openspec/changes/scrum-429-expediente-actualizar-detalle/architecture-review.json`. Origen: D-07, D-10, RQ-07, RQ-10. Verificación: scope existing_api_errors y ocho entradas con código/pruebas/resultados/sha/comandos revisados ligados al HEAD, sin aprobación textual ficticia.
- [ ] 8.3 [M] Preparar manifiesto inmutable con SHA reales y reconstrucción final. Área/archivos: `build-manifest.json, sync.md y orchestration-state.json del cambio`. Origen: D-10, RQ-10. Verificación: Repository→Services→API→Core consistentes, dependencias remotas verificadas y full_reconstruct final; sin PR vacíos de DTOs/Models.
- [ ] 8.4 [M] Publicar e integrar los PR reales en el orden diseñado. Área/archivos: `opsxj:orchestrate:publish y PR coordinador #723`. Origen: D-10, RQ-10. Verificación: solo con gates satisfechos, SHA revisados y política de visibilidad controlada si se requiere; no heredar la excepción sin CI de la publicación documental previa. <!-- opsxj:post-publish -->
- [ ] 8.5 [S] Entregar estado final, limitaciones y archivo verificados. Área/archivos: `informe SCRUM-429 y flujo nativo archive/Jira`. Origen: D-09, D-10, RQ-09, RQ-10. Verificación: merges, pruebas, documentación y estado Jira comprobados; no afirmar despliegue ni corregir incidentes no reproducidos. <!-- opsxj:post-publish -->

## Cobertura D/RQ

| Decisión / requisito | Tareas |
|---|---|
| D-01 / RQ-01 | 1.1, 1.5, 3.1, 3.3, 5.1, 5.8, 6.2, 6.5, 6.7 |
| D-02 / RQ-02 | 1.2, 3.1, 3.3, 5.2, 6.1, 6.5 |
| D-03 / RQ-03 | 1.2, 3.2, 5.1, 6.5, 6.8 |
| D-04 / RQ-04 | 2.2, 2.3, 3.4, 5.3, 6.2, 7.4 |
| D-05 / RQ-05 | 1.2, 2.1, 3.5, 5.4, 6.2, 6.5, 6.7, 7.4 |
| D-06 / RQ-06 | 1.1, 4.4, 5.7, 5.8, 6.4, 6.9 |
| D-07 / RQ-07 | 4.1, 4.2, 4.3, 4.4, 5.5, 5.6, 5.7, 6.6, 6.8, 7.2, 8.2 |
| D-08 / RQ-08 | 1.3, 6.1, 6.3, 6.4, 6.5, 6.6, 6.7, 6.8, 6.9, 7.3, 8.1 |
| D-09 / RQ-09 | 7.1, 7.2, 7.3, 7.4, 8.5 |
| D-10 / RQ-10 | 1.4, 1.5, 8.1, 8.2, 8.3, 8.4, 8.5 |
