## 1. Alcance

**Corrección de alcance: solo backend.** Las tareas 4.6 y 4.7 son antecedentes de trabajo frontend externo y no deben ejecutarse dentro de SCRUM-427. La tarea 4.1 debe reconciliar únicamente repositorios backend. No marcar validación manual frontend como completada.

- [x] 1.1 [S] Confirmar defecto y consumidores. Area: Repository/ExpedienteWriteRepository y Services/CrearExpedienteUseCase/EditarExpedienteUseCase. Origen: D-01, RQ-01. Verificacion: proyeccion incorrecta y llamadas antes de transaccion.
- [x] 1.2 [S] Alinear plan multi-repo. Area: sync.md y orchestration-state.json. Origen: D-03, RQ-03. Verificacion: Repository implementation_required y Core final full_reconstruct.

## 2. Correccion y regresion

- [x] 2.1 [M] Incorporar regresion del lookup sobre MySQL aislado. Area: tests/TramiteDiasVencimiento.Tests/ExpedienteSubserieLookupMySqlTests.cs y Database/ExpedienteSubserieLookup. Origen: D-02, RQ-01, RQ-02. Verificacion: nombre valido, null y cinco rechazos con motor real.
- [x] 2.2 [S] Demostrar fallo antes del parche. Area: prueba MySQL y evidencia. Origen: D-02, RQ-03. Verificacion: EXPEDIENTE_LOOKUP_FAILED y columna inexistente.
- [x] 2.3 [S] Sustituir solo la proyeccion defectuosa. Area: MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs. Origen: D-01, RQ-01. Verificacion: diff de una linea y prueba MySQL aprobada.
- [x] 2.4 [S] Compilar y ejecutar regresiones de expedientes. Area: tests/TramiteDiasVencimiento.Tests. Origen: D-02, RQ-02. Verificacion: build y pruebas focales aprobados.

## 3. Validacion funcional y entrega

Las tareas completadas de las secciones 1 y 2 conservan su alcance original de subserie. La ampliación siguiente debe resolverse antes de la publicación/cierre; las 38 pruebas anteriores no la validan.

- [x] 3.1 [M] Verificar creacion autorizada con y sin subserie. Area: POST gestion-expedientes y evidencia. Origen: D-02, RQ-03. Verificacion: respuesta, datos, auditoria y XML. Evidencia real 2026-10-20: LUZ.AGUILERA, IDs 612/613, reporte SCRUM427-1792518939369-fa4bc7.
- [x] 3.2 [M] Verificar edicion autorizada con y sin subserie. Area: PUT gestion-expedientes y evidencia. Origen: D-02, D-06, RQ-03. Verificacion: guardado, auditoria y conservación de nombre/descripciones; renombrado pendiente de decisión explícita. Evidencia real: IDs 612/613, 68 columnas y concurrencia.
- [x] 3.3 [S] Documentar evidencia y revision arquitectonica. Area: Docs/GestorDocumental/Expedientes/Core/SCRUM-427-correccion-subserie-expediente y architecture-review.json. Origen: D-03, RQ-03. Verificacion: revision ligada a commits y pendientes explicitos.
- [x] 3.4 [S] Publicar con gates aprobados. Area: PR DTOs #198, Repository #207, Services #318 y Core #710. Origen: D-03, RQ-03. Verificacion: tres satelites mergeados con CI aprobado; integracion Core aprobada en run 39503548902. Los commits posteriores de cierre conservan el gate remoto antes del merge.
- [x] 3.5 [S] Entregar alcance, resultados y riesgos. Area: diagnostico y resumen. Origen: D-03, RQ-03. Verificacion: evidencia 05, revisión 06, pruebas 07 y descripción Core #710; React y despliegue separados, sin atribuir PASS a pruebas no ejecutadas.

## 4. Ampliación autorizada: nombre, tema y asunto

- [x] 4.1 [S] Reconciliar matriz y composición de PR con el frontend React real y los consumidores backend. Área: sync.md, orchestration-state.json y design.md. Origen: D-07, RQ-06. Verificación: ningún repo con cambios permanece traceability_only y se define una secuencia compatible.
- [x] 4.2 [S] Precisar tratamiento de tema/asunto omitidos o vacíos y edición. Área: contrato frontend/backend y diseño. Origen: D-05, D-06, RQ-05. Verificación: reglas explícitas sin duplicar nombre en descripciones ni regenerar códigos al editar.
- [x] 4.3 [M] Auditar consumidores de códigos repetidos y textuales. Área: búsquedas, selector, relaciones, XML y edición. Origen: D-06, RQ-04. Verificación: consumidores backend por ID; 11 referencias SQL entrantes apuntan a ID_EXPEDIENTE y ninguna a CODIGO_UNICO. Evidencia: 05-Validaciones-Y-E2E-Backend.md. Selector visual React fuera de alcance.
- [x] 4.4 [M] Adaptar contrato backend a nombre opcional de 70 caracteres y descripciones independientes. Área: MiApp.DTOs/ExpedienteCreateDtos.cs y Services/Expedientes. Origen: D-04, D-05, RQ-04, RQ-05. Verificación: validaciones y transporte de los tres valores.
- [x] 4.5 [M] Corregir asignación de creación en persistencia. Área: MiApp.Repository/Expedientes/ExpedienteWriteRepository.cs. Origen: D-04, D-05, RQ-04, RQ-05. Verificación: nombre manual o generado y tema/asunto independientes, sin cambiar contador ni CODIGO_LARGO.
- Excluida por instrucción del usuario; traspaso a PROMPT-18. 4.6 [M] Conectar controles existentes al request y ajustar validación frontend. Área: DocuArchiCore.react/src/modules/gestionExpedientes. Origen: D-04, D-05, RQ-04, RQ-05. Verificación: payload conserva tema/asunto y admite nombre ausente sin exceder 70 caracteres.
- Excluida por instrucción del usuario; traspaso a PROMPT-18. 4.7 [M] Actualizar pruebas frontend que excluyen tema y cubrir asunto. Área: ExpedienteForm.spec.test.tsx, validaciones y servicio. Origen: D-05, RQ-05. Verificación: tres valores distintos llegan al POST.
- [x] 4.8 [M] Verificar persistencia real y regresiones de la ampliación. Área: pruebas y evidencia SCRUM-427. Origen: D-04 a D-06, RQ-04 a RQ-06. Verificación: nombre informado/ausente, duplicados, límites 70/71, descripciones independientes y regresión de edición/subserie. Evidencia final: 137 pruebas .NET y E2E SCRUM427-1792527972160-60837e aprobado.

## 5. QA real encadenado autorizado para este SCRUM

- [x] 5.1 [M] Preparar escenario registro-consulta-edición-consulta con infraestructura existente. Área: Tools/e2e-agent/src/scrum427ExpedienteLifecycle.js y adaptador live. Origen: D-08, RQ-07. Verificación: mismo ID, mapa de todos los campos DTO, snapshots de todas las columnas, auditoría, XML y concurrencia; SQL solo SELECT.
- [x] 5.2 [M] Validar el oráculo sin tocar ambiente real. Área: Tools/e2e-agent/test/scrum427ExpedienteLifecycle.test.js. Origen: D-08, RQ-07. Verificación: 11 pruebas aprobadas, incluidas inyecciones de omisión, pérdida de columnas y escritura indebida tras 409.
- [x] 5.3 [S] Documentar fixtures, guardas y evidencia. Área: 03-QA-Registro-Edicion-Real.md y scrum427-fixtures.example.json. Origen: D-08, RQ-07. Verificación: instrucciones reproducibles, nueve registros propios, contratos pendientes separados.
- [x] 5.4 [M] Ejecutar escenario real en ambiente/cuenta autorizados. Área: npm run e2e:scrum427 y reportes. Origen: D-08, RQ-03, RQ-07. Verificación: E2E real aprobado 2026-10-20, 10 casos, IDs 612–620, HTTP/SQL/XML y 68 columnas; 0 fallos/omitidos tras adaptar helper a MySQL 5.1. Evidencia: 04-QA-Evidencia-Real-2026-10-20.md.

## 6. Corrección autorizada de validaciones y campos backend

Las evidencias anteriores son baseline y no acreditan esta ampliación. React permanece fuera de alcance.

- [x] 6.1 [M] Alinear nombre a 70, permitir renombrar por ID/version y diferenciar omisión/null en opcionales PUT. Área: DTOs/Services/Repository. Origen: D-09, RQ-08. Verificación: omitido conserva, explícito modifica/borra según campo, nombre vacío explícito rechaza.
- [x] 6.2 [M] Agregar tema/asunto, observación y solicitante a escritura/lectura; conservar contadores derivados. Área: DTOs/Services/Repository. Origen: D-09, RQ-08. Verificación: persistencia en columnas existentes, identificación máximo 60, propiedades desconocidas rechazadas.
- [x] 6.3 [M] Adaptar pruebas .NET/MySQL aislado y E2E existente. Área: tests y Tools/e2e-agent. Origen: D-09, RQ-08. Verificación: registro, renombrado, omisión, borrado explícito, límites y rechazo sin mutación.
- [x] 6.4 [M] Repetir E2E real con LUZ.AGUILERA en ambiente autorizado y documentar nuevos IDs. Área: evidencia QA. Origen: D-09, RQ-08. Verificación: 68 columnas, datos adicionales, auditoría/XML; 11 escenarios aprobados, IDs 630–638, 30 snapshots y 84 peticiones. Evidencia: 05-Validaciones-Y-E2E-Backend.md.
