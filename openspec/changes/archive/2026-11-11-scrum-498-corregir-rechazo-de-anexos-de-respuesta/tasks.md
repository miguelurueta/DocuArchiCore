# Plan por fases — SCRUM-498

Cada fase tiene su objetivo y criterio de cierre. Las tareas mantienen área, trazabilidad D/RQ, complejidad y verificación. Las fases de documentación y pruebas pueden prepararse antes del FIX; su cierre requiere validar el código final.

## Vista general

| Fase | Propósito | Estado actual |
|---|---|---|
| 1 | Descubrimiento | Completado |
| 2 | Validación arquitectónica inicial | Análisis inicial completado |
| 3 | Refinamiento y especificación | Refinado |
| 4 | Implementación por repositorio | Completada; 60 pruebas focales y LEG verificados |
| 5 | Documentación técnica | Completada; 61 símbolos, 4 casos y 4 diagramas validados |
| 6 | Pruebas y E2E reales | Completada; 483 regresiones, 7 HTTP Production y 5 E2E aprobadas |
| 7 | Revisión arquitectónica antes de publicar | Completada con DOC, LEG y ERR aprobados sobre D-11 |
| 8 | Publicación y entrega local | Pendiente |

La reproducción previa ejecutó 16 casos: diez compatibles pasaron y seis reprodujeron el rechazo de estado 0. La fase 4 corrigió el validador y verificó 60 pruebas focales. La fase 6 ejecutó cinco E2E reales con fixtures propios. Quedan la revisión final y la publicación.

## 1. Descubrimiento

**Objetivo:** Identificar causa, consumidores, antecedentes y recorrido reutilizable.

**Criterio de cierre:** Bases y cambios locales registrados; recorrido moderno y legacy contrastados e inventario E2E disponible.

- [x] 1.1 [S] Registrar bases y cambios locales antes de editar. Área/archivos: `evidence/baseline-repositories.json`. Origen: D-09, RQ-10. Verificación: SHAs reales y tres archivos API preexistentes identificados.
- [x] 1.2 [M] Contrastar elegibilidad y consumidores modernos con las cuatro funciones legacy. Área/archivos: `refinement.md y evidencia de descubrimiento`. Origen: D-01/D-02/D-04, RQ-01/RQ-02/RQ-08. Verificación: Condición <=0 y ausencia de precondición de formalización identificadas, sin ejecutar incidente.
- [x] 1.3 [S] Inventariar E2E y seleccionar recorrido reutilizable. Área/archivos: `Tools/e2e-agent y evidence/e2e-inventory.json`. Origen: D-06, RQ-07/RQ-08. Verificación: Inventario ejecutado y decisión de fixture aislado registrada.

## 2. Validación arquitectónica inicial

**Objetivo:** Delimitar responsabilidades, compatibilidad y normas antes de modificar producción.

**Criterio de cierre:** Traspaso de Services definido y discrepancia HTTP H-01 caracterizada estáticamente; validación HTTP ejecutada pendiente en fase 6.

- [x] 2.1 [S] Preparar traspaso explícito de Services con normas y commits revisados. Área/archivos: `evidence/handoff-services.md`. Origen: D-08/D-09, RQ-09/RQ-10. Verificación: Enlaces LEG/ERR/DOC y estándar, alcance mínimo y fuentes/base reales.
- [x] 2.2 [S] Caracterizar estáticamente la resolución HTTP y el contrato diagnóstico actual. Área/archivos: `Controller, UseCase y fábricas existentes`. Origen: D-05, RQ-05/RQ-06. Verificación: H-01 distingue catálogo de anexos de resolución efectiva y no cambia status.

## 3. Refinamiento y especificación

**Objetivo:** Convertir el ticket en decisiones, escenarios y tareas ejecutables.

**Criterio de cierre:** D-01..D-10 y RQ-01..RQ-10 trazables, impacto Services/Core coherente y validación OpenSpec estricta correcta.

- [x] 3.1 [M] Consolidar el refinamiento y los escenarios verificables del ticket. Área/archivos: `proposal.md`, `refinement.md`, `design.md` y `specs/jira-scrum-498/spec.md`. Origen: D-01..D-10, RQ-01..RQ-10. Verificación: diez decisiones y diez requisitos concretos, con matriz de estados y validación OpenSpec estricta correcta.
- [x] 3.2 [S] Corregir el impacto operativo conforme al alcance real. Área/archivos: `orchestration-state.json`, `sync.md` y `evidence/initial-plan/`. Origen: D-09, RQ-10. Verificación: Services y Core requieren implementación, los demás repos mantienen contexto, se conserva flowRunId y queda preservado el plan inicial.

## 4. Implementación por repositorio

**Objetivo:** Corregir la elegibilidad y su detalle en Services.

**Criterio de cierre:** Estado 0 aceptado, restricciones independientes conservadas, XML y compatibilidad de ValidateParent revisables.

- [x] 4.1 [S] Permitir estado 0 preservando los otros predicados. Área/archivos: `MiApp.Services/.../Validation/StorageAnexoRespuestaValidator.cs:ValidateParent`. Origen: D-01/D-02, RQ-01/RQ-02. Verificación: La matriz pasa sin debilitar ID, padre o aprobación negativa.
- [x] 4.2 [S] Describir restricciones reales sin llamar inactivo al estado inicial. Área/archivos: `StorageAnexoRespuestaValidator.cs:DescribirRestriccionDelPadre`. Origen: D-03, RQ-04. Verificación: Rechazos por aprobación y estado negativos tienen detalle controlado preciso.
- [x] 4.3 [S] Documentar XML y justificar la firma pública compatible. Área/archivos: `StorageAnexoRespuestaValidator.cs interfaz y métodos afectados`. Origen: D-03/D-08, RQ-09. Verificación: XML exacto y excepción ValidateParent ligada a su consumidor, sin renombrado histórico general.

## 5. Documentación técnica

**Objetivo:** Documentar SCRUM-498 y mantener sus antecedentes por separado.

**Criterio de cierre:** Documentos propios, enlaces históricos, inventario, casos y cuatro diagramas completos.

- [x] 5.1 [M] Documentar implementación, funciones y contrato en carpeta propia. Área/archivos: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial`. Origen: D-08, RQ-09. Verificación: Archivos técnicos requeridos, matriz, límites HTTP y consumidores corresponden al código.
- [x] 5.2 [S] Enlazar la corrección desde documentación previa preservando historia. Área/archivos: `Documentos SCRUM-250 y antecedentes SCRUM-330`. Origen: D-08, RQ-09. Verificación: Fuentes previas localizadas y enlazadas; evidencia propia separada.
- [x] 5.3 [M] Crear inventario, casos y cuatro diagramas con contrato local. Área/archivos: `documentation-local.json y diagram-contract.json de SCRUM-498`. Origen: D-08, RQ-09. Verificación: Símbolos y firmas reales; estados distinguen existencia, preparación y elegibilidad.

## 6. Pruebas y E2E reales

**Objetivo:** Demostrar corrección, compatibilidad, atomicidad y persistencia real.

**Criterio de cierre:** Regresiones y HTTP Production correctos; E2E-01..05 ejecutadas en recursos propios con snapshots, comprobación física y limpieza acreditados.

### Reproducción previa a la corrección

- [x] 6.1 [M] Agregar matriz focal de elegibilidad inicial y demostrar el fallo previo. Área/archivos: `StorageAnexoRespuestaValidatorTests.cs`. Origen: D-01/D-02, RQ-01/RQ-02. Verificación: 0/null, 0/0 y 0/positivo fallan por la condición antigua; controles independientes definidos.
- [x] 6.2 [M] Agregar prueba de inserción y commit para estado inicial. Área/archivos: `StorageTransactionCoordinatorAnexoRespuestaTests.cs`. Origen: D-04, RQ-03. Verificación: Prueba previa falla; una inserción con misma conexión/transacción precede commit y no rollback.

### Contrato, regresión e integración

- [x] 6.3 [M] Caracterizar errores HTTP serializados en Production. Área/archivos: `AlmacenamientoDocumentalControllerTests.cs y pruebas de contrato`. Origen: D-05, RQ-05/RQ-06. Verificación: Captura real del host acredita status/cuerpo/requestId compatibles para rechazos y causa conocida/desconocida.
- [x] 6.4 [M] Actualizar los fixtures antiguos que usan cero como rechazo. Área/archivos: `Pruebas Validator, Transaction y Error de AnexoRespuesta`. Origen: D-02/D-04, RQ-02/RQ-03/RQ-04. Verificación: Negativos emplean estados negativos; matriz y aserciones de duplicado/FK/rollback siguen pasando.
- [x] 6.5 [M] Ejecutar regresión focal de StorageEngine y contrato. Área/archivos: `tests/TramiteDiasVencimiento.Tests`. Origen: D-04/D-05, RQ-03/RQ-05/RQ-06. Verificación: Resultados, comando, SHAs y skips diferenciados; payload sin AnexoRespuesta intacto.
- [x] 6.6 [M] Comprobar transacción de anexos con MySQL aislado real. Área/archivos: `StorageAnexoRespuestaMySqlIntegrationTests.cs o arnés propio reutilizado`. Origen: D-04/D-06, RQ-03/RQ-07. Verificación: Padre inicial bloqueado y relación real persisten una vez; fallos no dejan escrituras parciales.

### E2E reales aisladas y limpieza

- [x] 6.7 [M] Preparar API Production, MySQL y disco propios con autenticación. Área/archivos: `Arnés SCRUM-498 sobre helpers existentes`. Origen: D-06/D-07, RQ-07/RQ-08. Verificación: Checkpoint local-delivery development verificado antes de arrancar la API; propiedad, alias, rutas y PDF sintéticos comprobados antes de escribir; trámite TUTELAS/Fallo o equivalente explícito.
- [x] 6.8 [M] Enlazar upload temporal y almacenamiento completo en un runner propio. Área/archivos: `Tools/e2e-agent/test/scrum498AnexosEstadoInicial.live.e2e.test.js`. Origen: D-06, RQ-07. Verificación: Runner usa init/chunk/status/complete/POST reales sin fixture del incidente ni dependencia de Docker.
- [x] 6.9 [M] Ejecutar E2E-01 con estado 0 y aprobación null. Área/archivos: `Runner y evidencia E2E-01`. Origen: D-06, RQ-07. Verificación: HTTP éxito, relación única, gabinete/inventario y archivo físico; padre conserva estado 0.
- [x] 6.10 [M] Ejecutar E2E-02 con estado 0 y aprobación 0. Área/archivos: `Runner y evidencia E2E-02`. Origen: D-06, RQ-07. Verificación: Otro fixture acredita persistencia completa sin alterar el padre para habilitar la carga.
- [x] 6.11 [M] Ejecutar E2E-03 con estado positivo compatible. Área/archivos: `Runner y evidencia E2E-03`. Origen: D-06, RQ-07. Verificación: El caso positivo previo conserva contrato y persistencia física/transaccional.
- [x] 6.12 [M] Ejecutar E2E-04 con estado 0 y aprobación negativa. Área/archivos: `Runner y evidencia E2E-04`. Origen: D-02/D-06, RQ-02/RQ-07. Verificación: Rechazo independiente con HTTP/código/requestId y snapshots sin restos transaccionales.
- [x] 6.13 [M] Ejecutar E2E-05 con padre inexistente. Área/archivos: `Runner y evidencia E2E-05`. Origen: D-06, RQ-07. Verificación: NOT_FOUND real, status observado y ausencia de gabinete/inventario/relación parciales.
- [x] 6.14 [S] Limpiar exclusivamente recursos propios después de validar persistencia. Área/archivos: `Arnés y evidencia de limpieza SCRUM-498`. Origen: D-06/D-07, RQ-07/RQ-08. Verificación: IDs/esquemas/rutas propios eliminados, resultados sanitizados conservados y API propia detenida.

## 7. Revisión arquitectónica antes de publicar

**Objetivo:** Comprobar código, contratos y documentación con evidencia vigente.

**Criterio de cierre:** DOC/LEG/ERR y revisión final aprobados por fuentes, pruebas y hashes; sin E2E omitidas declaradas como PASS.

- [x] 7.1 [M] Ejecutar DOC-01..08 y corregir hallazgos. Área/archivos: `local-documentation.json y evidencia documental`. Origen: D-08, RQ-09. Verificación: PASS local vigente por hashes y revisión semántica sin tareas nuevas CI.
- [x] 7.2 [M] Inventariar y aceptar miembros afectados con LEG-01..08. Área/archivos: `architecture-review.json.codeReadabilityReview`. Origen: D-03/D-08, RQ-09. Verificación: Validador -Verify acepta miembros, XML y excepción compatible por ID/hash.
- [x] 7.3 [M] Registrar compatibilidad y diagnóstico por ERR-01..08. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-05/D-08, RQ-05/RQ-06/RQ-09. Verificación: Ocho entradas apoyadas en código, pruebas HTTP Production, sanitización/correlación y resultados reales.
- [x] 7.3a [M] Preservar la causa disponible de persistencia de anexos en Repository. Origen D-11 y RQ-06.
- [x] 7.3b [M] Proyectar diagnóstico controlado y correlacionar los fallos de transacción y compensación en Services. Origen D-11 y RQ-06.
- [x] 7.3c [M] Revalidar contrato HTTP, entrega development y las cinco E2E reales con los commits corregidos. Origen D-10/D-11 y RQ-05/RQ-07.
- [x] 7.4 [S] Cerrar revisión arquitectónica después de E2E y documentación. Área/archivos: `architecture-review.json`. Origen: D-08/D-10, RQ-07/RQ-09/RQ-10. Verificación: Revisión ligada al commit, sin bloqueantes ni E2E omitidas convertidas en PASS.

## 8. Publicación y entrega local

**Objetivo:** Publicar el conjunto coherente y comprobarlo en los repositorios locales.

**Criterio de cierre:** Manifiesto y checkpoints de entrega verificados; PRs reales publicados con revisión vigente y estado remoto reconciliado.

- [x] 8.1 [M] Fijar los siete commits integrados y verificar entrega final. Área/archivos: `build-manifest.json y checkpoint local-delivery`. Origen: D-09/D-10, RQ-10. Verificación: El verificador final exige que cada SHA esté incluido en la rama base remota. Guardar el recibo final verified en checkouts principales antes del cierre. <!-- opsxj:post-publish -->
- [x] 8.2 [S] Publicar los diffs de Repository, Services y Core en el orden del PR Plan con revisión vigente. Área/archivos: `opsxj:orchestrate:publish y sync.md`. Origen: D-09/D-10, RQ-10. Verificación: Solo repos de implementación, CI y estado remoto reconciliados. <!-- opsxj:post-publish -->
- [x] 8.3 [S] Entregar evidencia, archivos y riesgos del cambio. Área/archivos: `Documentación SCRUM-498 y sync.md`. Origen: D-08/D-10, RQ-09/RQ-10. Verificación: Resultados distinguen implementación, pruebas, HTTP caracterizado y validación del incidente original. <!-- opsxj:post-publish -->

## Evidencia y continuidad

- Refinamiento: `refinement.md`; contrato: `specs/jira-scrum-498/spec.md`.
- Bases: `evidence/baseline-repositories.json`; reproducción: `.tmp/scrum498-tests/estado-inicial-before.trx`.
- El plan inicial del generador se conserva en `evidence/initial-plan/tasks.md`; la lista refinada anterior a esta organización está en `evidence/tasks-before-phase-layout.md`.
- La numeración anterior y su correspondencia están en `evidence/phase-layout.json`.

## Resultado de la fase 4

Services modifica únicamente StorageAnexoRespuestaValidator.cs. Las seis reproducciones previamente fallidas ahora pasan dentro de 60 pruebas focales correctas; tres miembros cumplen LEG con excepción compatible documentada. Evidencia: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/01-Fase4-Implementacion.json`. La siguiente fase es documentación técnica; las pruebas HTTP Production, MySQL y E2E conservan su cierre independiente en fase 6.

## Resultado de la fase 5

Documentación propia contrastada con producción y consumidores; cuatro antecedentes de SCRUM-250 enlazados sin trasladar las evidencias de SCRUM-498. El control local pasó con 61 símbolos, cuatro casos y cuatro diagramas; hashes de contexto, producción y archivos API preexistentes verificados. Evidencia: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/05-Validacion-Documental-Fase5.json`. La siguiente fase es pruebas y E2E reales. La revisión DOC final de fase 7 permanece pendiente para incorporar los resultados de fase 6.

## Resultado de la fase 6

Entrega local development verificada en siete checkouts antes de la API. Regresión: 483 aprobadas, cero fallidas y 30 omitidas; contrato HTTP Production: siete aprobadas. Cinco E2E reales con login, MySQL y disco aislados: tres persistencias completas y dos rechazos HTTP 500 sin restos transaccionales. Schemas y rutas propias eliminados después de comprobar persistencia. Evidencia: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/08-Cierre-Fase6.json`. Sigue fase 7, revisión DOC/LEG/ERR con evidencia vigente.

## Resultado de la primera revisión de fase 7

DOC aprobó 61 símbolos, cuatro diagramas y cuatro casos de uso. LEG validó los tres miembros del commit de Services probado en fase 6. Las entradas ERR detallan la pérdida de causa y la exposición de detalle del proveedor. El informe registra las correcciones necesarias para aprobar la publicación. Evidencia en `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/09-Revision-Arquitectonica-Fase7.json`.

## Cierre de fase 7 con D-11

ERR aprobó sus ocho requisitos con doce pruebas de contrato HTTP Production y cinco E2E reales. La regresión aprobó 495 casos y registró 30 omitidos. LEG validó 21 miembros y DOC revisó 61 símbolos, cuatro diagramas y cuatro casos. La entrega development quedó verificada en siete repositorios y se confirmó la limpieza de los fixtures. Evidencia en `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-498-anexos-respuesta-estado-inicial/Evidencias/16-Cierre-Revision-ERR.json`.

## Cierre de fase 8

Los tres PR de implementación están integrados y la entrega final quedó verified en siete repositorios con compilación correcta. La evidencia final enlaza el manifiesto, los commits, las pruebas focales, las cinco E2E reales y la preservación de los archivos locales de la API. [Entrega final](evidence/final-delivery.json).
