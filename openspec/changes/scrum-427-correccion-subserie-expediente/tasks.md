## 1. Alcance

- [x] 1.1 [S] Confirmar defecto y consumidores. Area: Repository/ExpedienteWriteRepository y Services/CrearExpedienteUseCase/EditarExpedienteUseCase. Origen: D-01, RQ-01. Verificacion: proyeccion incorrecta y llamadas antes de transaccion.
- [x] 1.2 [S] Alinear plan multi-repo. Area: sync.md y orchestration-state.json. Origen: D-03, RQ-03. Verificacion: Repository implementation_required y Core final full_reconstruct.

## 2. Correccion y regresion

- [x] 2.1 [M] Incorporar regresion del lookup sobre MySQL aislado. Area: tests/TramiteDiasVencimiento.Tests/ExpedienteSubserieLookupMySqlTests.cs y Database/ExpedienteSubserieLookup. Origen: D-02, RQ-01, RQ-02. Verificacion: nombre valido, null y cinco rechazos con motor real.
- [x] 2.2 [S] Demostrar fallo antes del parche. Area: prueba MySQL y evidencia. Origen: D-02, RQ-03. Verificacion: EXPEDIENTE_LOOKUP_FAILED y columna inexistente.
- [x] 2.3 [S] Sustituir solo la proyeccion defectuosa. Area: MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs. Origen: D-01, RQ-01. Verificacion: diff de una linea y prueba MySQL aprobada.
- [x] 2.4 [S] Compilar y ejecutar regresiones de expedientes. Area: tests/TramiteDiasVencimiento.Tests. Origen: D-02, RQ-02. Verificacion: build y pruebas focales aprobados.

## 3. Validacion funcional y entrega

- [ ] 3.1 [M] Verificar creacion autorizada con y sin subserie. Area: POST gestion-expedientes y evidencia. Origen: D-02, RQ-03. Verificacion: respuesta, datos, auditoria y XML.
- [ ] 3.2 [M] Verificar edicion autorizada con y sin subserie. Area: PUT gestion-expedientes y evidencia. Origen: D-02, RQ-03. Verificacion: guardado, auditoria y cambio solo de nombre.
- [ ] 3.3 [S] Documentar evidencia y revision arquitectonica. Area: Docs/GestorDocumental/Expedientes/Core/SCRUM-427-correccion-subserie-expediente y architecture-review.json. Origen: D-03, RQ-03. Verificacion: revision ligada a commits y pendientes explicitos.
- [ ] 3.4 [S] Publicar con gates aprobados. Area: PR Repository y Core #710. Origen: D-03, RQ-03. Verificacion: CI y publicacion observados. <!-- opsxj:post-publish -->
- [ ] 3.5 [S] Entregar alcance, resultados y riesgos. Area: diagnostico y resumen. Origen: D-03, RQ-03. Verificacion: no atribuir PASS a pruebas no ejecutadas. <!-- opsxj:post-publish -->
