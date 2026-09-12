## 1. Descubrimiento verificable

- [x] 1.1 [S] Inventariar símbolos y puntos de extensión de SCRUM-395 sin duplicarlos. Área/archivos: `DocuArchi.Api/.../InstrumentosArchivisticos`, `MiApp.Services/.../InstrumentosArchivisticos`, `MiApp.Repository/.../InstrumentosArchivisticos`. Origen: D-02, D-09, RQ-03, RQ-08. Verificación: tabla de firmas/rutas revisada.
- [x] 1.2 [S] Confirmar tablas, columnas y relaciones reales de serie, instrumento, área principal y áreas adicionales. Área/archivos: base read-only y `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/03-Cambios-Tecnicos.md`. Origen: D-04, D-06, D-09, RQ-05, RQ-08. Verificación: inventario de tabla/campo/tipo/relación.

## 2. Contratos

- [x] 2.1 [S] Crear el DTO con los seis campos de D-08 junto al contrato existente. Área/archivos: `MiApp.DTOs/DTOs/GestorDocumental/InstrumentosArchivisticos/InstrumentoArchivisticoSerieDtos.cs`. Origen: D-08, RQ-07. Verificación: contract test de nombres, tipos y nulabilidad.
- [x] 2.2 [S] Extender el servicio con listado por `idInstrumento` sin `areaId`. Área/archivos: interfaz focal en `MiApp.Services/Service/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-01, D-02, RQ-02, RQ-07. Verificación: compilación y prueba estructural rechazan una firma pública con `areaId`.
- [x] 2.3 [S] Extender el repository para resolver alcance y listar series. Área/archivos: interfaz focal en `MiApp.Repository/Repositorio/GestorDocumental/InstrumentosArchivisticos/`. Origen: D-03, D-04, D-09, RQ-04, RQ-05. Verificación: firmas tipadas para instrumento, organigrama y áreas.

## 3. Repository

- [x] 3.1 [M] Resolver con parámetros área principal y adicionales permitidas dentro del organigrama. Área/archivos: repository de instrumentos. Origen: D-04, D-06, D-09, RQ-05, RQ-08. Verificación: test prueba unión sin duplicados y exclusión de otro contexto.
- [x] 3.2 [M] Consultar todas las series del instrumento para manager. Área/archivos: repository de instrumentos. Origen: D-03, D-06, RQ-04. Verificación: test incluye varias áreas y excluye otro instrumento.
- [x] 3.3 [M] Consultar series por instrumento y conjunto de áreas para restringido. Área/archivos: repository de instrumentos. Origen: D-04, D-05, D-06, RQ-05, RQ-06. Verificación: test incluye principal/adicional y excluye área no autorizada.
- [x] 3.4 [S] Sanitizar fallos del repository. Área/archivos: repository/error catalog de instrumentos. Origen: D-07, D-09, RQ-08. Verificación: test no expone SQL, conexión ni excepción cruda.

## 4. Servicio y policy

- [x] 4.1 [M] Calcular alcance manager/restringido solo desde contexto autenticado. Área/archivos: service/policy de instrumentos. Origen: D-01, D-02, D-03, D-04, RQ-02, RQ-04, RQ-05. Verificación: tests cubren manager, principal, adicional y sin alcance.
- [x] 4.2 [M] Implementar listado y mapear 400/403/404/200 vacío/200 con datos. Área/archivos: query service y error catalog focal. Origen: D-07, D-08, RQ-02, RQ-03, RQ-07. Verificación: unit tests distinguen cada resultado.
- [x] 4.3 [S] Aplicar idéntica autorización a TRD y TVD. Área/archivos: service/policy. Origen: D-05, RQ-06. Verificación: test parametrizado produce igual alcance para ambos tipos.

## 5. API y DI

- [x] 5.1 [M] Agregar el GET autorizado con Swagger, wrapper y sin `areaId`. Área/archivos: `DocuArchi.Api/Controllers/GestionDocumental/InstrumentosArchivisticos/InstrumentosArchivisticosController.cs`. Origen: D-01, D-07, D-08, D-09, RQ-02, RQ-03, RQ-07, RQ-08. Verificación: controller contract tests de ruta, firma, wrapper y estados.
- [x] 5.2 [S] Registrar dependencias mediante la extensión modular existente. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/InstrumentosArchivisticosServiceCollectionExtensions.cs`. Origen: D-09, RQ-08. Verificación: DI test resuelve todo el grafo.
- [x] 5.3 [S] Registrar observabilidad permitida y sanitizada. Área/archivos: API/service. Origen: D-07, D-09, RQ-08. Verificación: test comprueba requestId/usuario/etapa/duración/código y ausencia de secretos.

## 6. Pruebas automáticas

- [x] 6.1 [M] Crear tests de repository para manager, principal, adicional y exclusión. Área/archivos: `tests/TramiteDiasVencimiento.Tests/InstrumentoArchivisticoQueryTests.cs` y fixture focal. Origen: D-03, D-04, D-05, D-06, RQ-04, RQ-05, RQ-06, RQ-09. Verificación: filtro `InstrumentoArchivistico`.
- [x] 6.2 [M] Crear tests de policy/service para todas las ramas. Área/archivos: tests focales `InstrumentoArchivisticoSerie*Tests.cs`. Origen: D-01 a D-08, RQ-02 a RQ-09. Verificación: filtro `InstrumentoArchivisticoSerie`.
- [x] 6.3 [M] Crear tests de contrato, arquitectura y DI. Área/archivos: tests focales de controller/contract/DI. Origen: D-07, D-08, D-09, RQ-02, RQ-07, RQ-08, RQ-09. Verificación: detectan `areaId`, controller→repository, DI faltante o JSON incompatible.

## 7. E2E reales

- [x] 7.1 [S] Inventariar runner y precondiciones reales de manager, restringido, TRD, TVD y áreas adicionales. Área/archivos: `Tools/e2e-agent/` y `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/07-Pruebas.md`. Origen: D-10, RQ-10. Verificación: `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope scrum-396 --format json` y matriz de datos disponibles.
- [x] 7.2 [M] Crear escenario real manager que valide IDs, nombres y áreas. Área/archivos: `Tools/e2e-agent/scenarios/scrum-396-series-manager.scenario.json` y test live si requiere preconsulta. Origen: D-03, D-08, D-10, RQ-04, RQ-07, RQ-10. Verificación: reporte JSON/HTML demuestra datos reales y multiárea cuando exista.
- [x] 7.3 [M] Crear escenario real restringido que valide principal y área adicional. Área/archivos: `Tools/e2e-agent/scenarios/scrum-396-series-restringido.scenario.json` y test live. Origen: D-04, D-10, RQ-05, RQ-10. Verificación: E2E real compara respuesta con área principal 46 y permiso temporal reversible al área adicional 44.
- [x] 7.4 [M] Probar E2E que ninguna serie real de área no autorizada se filtre. Área/archivos: `Tools/e2e-agent/test/scrum396Series.live.e2e.test.js`. Origen: D-04, D-06, D-10, RQ-05, RQ-10. Verificación: identifica una serie negativa real y falla si aparece o si falta la precondición.
- [x] 7.5 [M] Ejecutar por separado TRD y TVD con la misma política. Área/archivos: escenarios/test live y reportes. Origen: D-05, D-10, RQ-06, RQ-10. Verificación: ambas variantes pasan o se documenta bloqueo, nunca falso aprobado.
- [x] 7.6 [S] Ejecutar instrumento inexistente y resultado autorizado vacío. Área/archivos: escenarios/evidencia SCRUM-396. Origen: D-07, D-10, RQ-03, RQ-07, RQ-10. Verificación: error contractual y `200 Data=[]` observados.

## 8. Documentación y cierre

- [x] 8.1 [M] Crear documentación, inventario y diagramas coherentes con el contrato sin `areaId`. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/`. Origen: D-01, D-04, D-05, D-08, D-09, RQ-01, RQ-02, RQ-05 a RQ-08. Verificación: contract test documental y revisión cruzada sin referencias al query eliminado.
- [x] 8.2 [S] Ejecutar build y suite focal. Área/archivos: solución y proyectos afectados. Origen: D-09, RQ-08, RQ-09. Verificación: `dotnet build DocuArchiCore.sln` y test con filtro `InstrumentoArchivisticoSerie`.
- [x] 8.3 [S] Ejecutar revisión arquitectónica y registrar evidencia ligada a HEAD. Área/archivos: `architecture-review.json`. Origen: D-09, RQ-08. Verificación: sin hallazgos bloqueantes.
- [x] 8.4 [S] Publicar solo tras aprobar pruebas focales y E2E, siguiendo DTO→Repository→Services→API→Core. Área/archivos: repos y orquestación SCRUM-396. Origen: D-10, RQ-01, RQ-09, RQ-10. Verificación: DTO #162, Repository #173, Services #278, API #217 y Core #593 fusionados; E2E y riesgos documentados. <!-- opsxj:post-publish -->
