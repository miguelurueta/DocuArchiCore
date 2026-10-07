## 1. Contrato y planificación

- [x] 1.1 [S] Confirmar alcance, rutas, esquema, legacy y repos impactados. Área/archivos: `PROMPT-11`, código AS-BUILT, legacy y `StorageEngine-Tables.md`. Origen: D-01, D-03, D-04, RQ-01, RQ-04, RQ-05. Verificación: decisiones registradas en `design.md`.
- [x] 1.2 [M] Refinar y validar propuesta, diseño, requisitos y topología. Área/archivos: cambio OpenSpec SCRUM-412. Origen: D-01..D-08, RQ-01..RQ-10. Verificación: `openspec validate scrum-412-implementacion-api-sub-series --strict` pasa.

## 2. Contrato y datos

- [ ] 2.1 [S] Añadir `InstrumentoArchivisticoSubSerieDto` con seis campos JSON. Área/archivos: `MiApp.DTOs/.../InstrumentoArchivisticoSerieDtos.cs`. Origen: D-01, D-03, RQ-01, RQ-04. Verificación: serialización contiene el conjunto exacto.
- [ ] 2.2 [M] Validar serie por instrumento/área y listar subseries por instrumento/serie con orden estable. Área/archivos: `MiApp.Repository/.../IInstrumentoArchivisticoRepository.cs`, `InstrumentoArchivisticoRepository.cs`. Origen: D-02, D-03, RQ-02, RQ-04, RQ-07. Verificación: tests inspeccionan `QueryOptions`, filtros, áreas, columnas y orden.
- [ ] 2.3 [M] Resolver responsable de edición por identificación activa y única. Área/archivos: `MiApp.Repository/.../ExpedienteWriteRepository.cs`. Origen: D-04, RQ-05. Verificación: tests cubren única, ausente y ambigua.

## 3. Servicios

- [ ] 3.1 [M] Implementar `ListSubSeriesAsync` con validación, scope, mapeo y errores. Área/archivos: `MiApp.Services/.../InstrumentoArchivisticoQueryService*`, `InstrumentoArchivisticoErrors.cs`. Origen: D-01, D-02, D-03, D-06, RQ-01..RQ-04, RQ-07. Verificación: tests cubren IDs, roles, relación, vacío, estados y excepción.
- [ ] 3.2 [M] Aplicar visibilidad de instrumento a ciclos. Área/archivos: `InstrumentoArchivisticoCicloService.cs`. Origen: D-05, RQ-06. Verificación: 404 invisible y éxito visible.
- [ ] 3.3 [M] Aplicar visibilidad de instrumento a retención. Área/archivos: `InstrumentoArchivisticoRetencionService.cs`. Origen: D-05, RQ-06. Verificación: 404 antes de consultar retención.
- [ ] 3.4 [S] Exponer `IdResponsable` resuelto conservando null seguro. Área/archivos: `EditarExpedienteUseCase.cs`. Origen: D-04, RQ-05. Verificación: tests confirman ID único y ausencia de sustitutos.

## 4. API y composición

- [ ] 4.1 [M] Añadir GET canónico con Swagger, status y log seguro. Área/archivos: `InstrumentosArchivisticosController.cs`. Origen: D-01, D-06, RQ-01..RQ-03, RQ-09. Verificación: tests validan ruta, firma, HTTP y log.
- [ ] 4.2 [S] Confirmar DI modular sin registros paralelos. Área/archivos: extensión DI y pruebas. Origen: D-01, RQ-07. Verificación: provider resuelve controller, service, policy y repository.
- [ ] 4.3 [M] Añadir pruebas OpenAPI y contrato autenticado. Área/archivos: tests SCRUM-412. Origen: D-06, D-08, RQ-01, RQ-03, RQ-09. Verificación: ruta, esquema, respuestas y DTO mínimo.

## 5. Documentación y E2E

- [ ] 5.1 [M] Crear paquete técnico SCRUM-412 con contratos, funciones, pruebas, observabilidad, riesgos y diagramas. Área/archivos: `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-412-instrumentos-subseries/`. Origen: D-03..D-08, RQ-01..RQ-10. Verificación: `opsxj:docs-review` sin faltantes bloqueantes.
- [ ] 5.2 [S] Corregir documentación previa de series/expedientes. Área/archivos: `SCRUM-396`, `SCRUM-400`, `SCRUM-401`, `SCRUM-402`. Origen: D-04, RQ-05, RQ-08, RQ-10. Verificación: no afirma que subseries vengan en create/edit-model.
- [ ] 5.3 [M] Inventariar y crear/ajustar E2E real con descubrimiento y evidencia sanitizada. Área/archivos: `Tools/e2e-agent/`. Origen: D-08, RQ-02, RQ-09. Verificación: inventario y escenario cubren alcance/relaciones/vacío o bloqueo reproducible.

## 6. Validación y publicación

- [ ] 6.1 [M] Ejecutar build y pruebas focales. Área/archivos: solución multi-repo y tests. Origen: D-08, RQ-01..RQ-09. Verificación: resultados en `05-Pruebas.md`.
- [ ] 6.2 [M] Ejecutar revisión arquitectónica y registrar evidencia ligada al HEAD. Área/archivos: cambio y `architecture-review.json`. Origen: D-07, D-08, RQ-07, RQ-09. Verificación: aprobada y vigente.
- [ ] 6.3 [S] Publicar repos con diff real en orden multi-repo. Área/archivos: `sync.md`, estado y PRs. Origen: D-07, RQ-07, RQ-09. Verificación: `orchestrate:publish` completa gates. <!-- opsxj:post-publish -->
- [ ] 6.4 [S] Entregar contrato, archivos, pruebas, E2E y riesgos. Área/archivos: cambio y PRs. Origen: D-08, RQ-09, RQ-10. Verificación: informe coincide con estado remoto. <!-- opsxj:post-publish -->
