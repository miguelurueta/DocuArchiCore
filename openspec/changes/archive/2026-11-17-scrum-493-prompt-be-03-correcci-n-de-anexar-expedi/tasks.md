Docs493 = `Docs/Architecture/Radicacion/Core/SCRUM-493-anexar-expediente-relacionar-radicados`. Complejidad relativa, no estimación de tiempo. Las tres primeras tareas acreditan análisis estático/inventario, no implementación ni pruebas de producto.

## 1. Inspección inicial

- [x] 1.1 [S] Registrar fuentes actuales y responsabilidades del cambio. Área/archivos: `Docs493/Evidencias/inspeccion-fuentes-planificacion.json`. Origen: D-01, D-02, D-09, D-11, RQ-01, RQ-02, RQ-10, RQ-12. Verificación: HEAD y hashes de fuentes reales, sin atribuir aceptación runtime al análisis.

- [x] 1.2 [S] Contrastar contratos y consumidores existentes. Área/archivos: `Controller, DTOs, ActionService y consumidor React de sólo lectura`. Origen: D-01, D-07, D-09, RQ-01, RQ-03, RQ-08, RQ-10. Verificación: Rutas, casing, permisos, agrega/remplaza y rechazo temporal identificados sin editar React.

- [x] 1.3 [S] Inventariar runners E2E y riesgos de autenticación/limpieza. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoAcciones.live.e2e.test.js; Docs493/Evidencias/inventario-e2e-inicial.json`. Origen: D-08, D-11, RQ-11, RQ-12. Verificación: Inventario local ejecutado; fallback JWT, rad_gestion y DELETE histórico detectados, sin ejecutar el runner vivo.

- [x] 1.4 [M] Levantar esquema y constraints reales del alcance. Área/archivos: `SQL de sólo lectura sobre configuración, tablas documentales y vínculos`. Origen: D-04, D-05, D-10, RQ-02, RQ-04, RQ-05, RQ-06. Verificación: Documentar PK/índices/FKs, nombres reales y affected/matched rows sin cambiar datos.

## 2. Baseline y entorno de prueba

- [x] 2.1 [M] Preparar checkouts aislados preservando cambios ajenos. Área/archivos: `Cuatro repos de implementación; implementation-checkouts.json`. Origen: D-09, D-12, RQ-10, RQ-13. Verificación: Raíces propias, bases/HEAD, interfaces y estado local registrados; DTO/Abstractions/React intactos.

- [x] 2.2 [M] Verificar checkpoint development de siete repositorios. Área/archivos: `opsxj:orchestrate:local-delivery SCRUM-493 -Stage development`. Origen: D-12, RQ-13. Verificación: Recibo y compilación reales antes de ensayar API; fallos conservados y recursos ajenos preservados.

- [x] 2.3 [M] Capturar baseline HTTP de confirmación y permisos. Área/archivos: `API Production; Docs493/Evidencias/baseline-http.json`. Origen: D-01, D-07, RQ-01, RQ-03, RQ-08. Verificación: Login real, requests válidos/negativos y preview sin cambios acreditados mediante SQL independiente.

- [x] 2.4 [M] Concretar fixtures de prueba y autorización de escrituras delimitadas. Área/archivos: `Plan E2E y esquema/seed propios`. Origen: D-08, D-10, RQ-06, RQ-11. Verificación: Identidades, propiedad, operaciones permitidas, oráculo y limpieza revisables; ninguna escritura histórica ni JWT sustituto.

## 3. Implementación por responsabilidad

- [x] 3.1 [M] Agregar contexto interno de identidades a acciones. Área/archivos: `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`. Origen: D-02, D-03, RQ-02, RQ-06. Verificación: Origen/destino/alias internos viajan hasta revalidación sin campos HTTP nuevos.

- [x] 3.2 [M] Adoptar resolución compartida en lecturas de acciones. Área/archivos: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`. Origen: D-02, D-03, RQ-02, RQ-08. Verificación: GetRadicado y existencia validan índice/tabla/fila de ambos extremos; ausente y ambiguo no se confunden con éxito.

- [x] 3.3 [M] Proyectar expediente desde la identidad acreditada. Área/archivos: `Repositorio de acciones, lecturas de expediente`. Origen: D-02, D-10, RQ-02, RQ-04. Verificación: Campos de expediente y columnas comprobadas del documento correcto; no tabla fija o SQL del cliente.

- [x] 3.4 [M] Revalidar anexo bajo la transacción propietaria. Área/archivos: `AnexarExpedienteAsync del repositorio de acciones`. Origen: D-04, D-10, RQ-04, RQ-06, RQ-09. Verificación: Misma conexión/transacción para identidad y expediente; preparación obsoleta no cambia de destino.

- [x] 3.5 [M] Limitar escritura de anexo y vínculo a su identidad. Área/archivos: `UPDATE documental y vínculo de expediente del repositorio de acciones`. Origen: D-04, D-10, RQ-04, RQ-06. Verificación: Un destino acreditado, vínculo coherente, cardinalidad controlada e idempotencia con proveedor real.

- [x] 3.6 [M] Resolver y bloquear ambos extremos de relación en transacción. Área/archivos: `RelacionarRadicadosAsync del repositorio de acciones`. Origen: D-02, D-04, D-05, RQ-02, RQ-05, RQ-06. Verificación: Identidades y conjunto del hijo acreditados dentro de recursos comunes, en orden de bloqueo estable.

- [x] 3.7 [M] Proteger agrega y duplicados concurrentes. Área/archivos: `Operación agrega y consultas de duplicados/conteos`. Origen: D-04, D-05, RQ-05, RQ-06. Verificación: Dos confirmaciones iguales no crean dos vínculos; filtros incluyen identidad completa y tipo autorizado.

- [x] 3.8 [M] Preservar remplaza y sus vínculos completos. Área/archivos: `Operación remplaza y parámetros padre/hijo`. Origen: D-05, D-10, RQ-05, RQ-06. Verificación: Sustitución compatible limitada al hijo real y consistente con constraints observados; sin cambios ajenos.

- [x] 3.9 [M] Conservar causa primaria y fallos secundarios transaccionales. Área/archivos: `Catch/rollback/limpieza del repositorio de acciones`. Origen: D-06, RQ-06, RQ-07, RQ-09. Verificación: Error original y secundarios observables internamente; no catch vacío usado como garantía.

- [x] 3.10 [M] Propagar cancelación y propiedad de recursos. Área/archivos: `Comandos Dapper y llamadas al resolvedor dentro de acciones`. Origen: D-04, D-07, RQ-06, RQ-09. Verificación: Cancelación no confirma cambios parciales y el resolvedor no libera recursos prestados.

- [x] 3.11 [M] Integrar identidades y resultado de acciones en el servicio. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/`. Origen: D-01, D-03, D-07, D-09, RQ-01, RQ-02, RQ-03, RQ-08, RQ-10. Verificación: Validaciones, confirmación, permisos, DTOs y métodos de copia conservan su comportamiento fuera del delta.

- [x] 3.12 [M] Proyectar diagnóstico seguro de acciones. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/`. Origen: D-06, D-11, RQ-07, RQ-12. Verificación: Code/status/message compatibles y metadata controlada; causa y secundarios preservados sin afectar otras fábricas.

- [x] 3.13 [M] Actualizar fronteras HTTP de las dos acciones. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`. Origen: D-01, D-06, D-07, RQ-01, RQ-07, RQ-08. Verificación: Controller delega, captura fallos con diagnóstico seguro y conserva rutas, autorización y estados.

- [x] 3.14 [S] Verificar composición modular y construcción de acciones. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: D-02, D-12, RQ-01, RQ-13. Verificación: Contenedor real resuelve las acciones y el resolvedor; modificar DI sólo si es necesario, sin registros en Program.cs.

## 4. Pruebas controladas e integración de persistencia

- [x] 4.1 [M] Cubrir validaciones y preview de acciones. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs y pruebas focales de acciones`. Origen: D-01, D-07, RQ-01, RQ-03, RQ-08, RQ-10. Verificación: Requests, permisos, temporal rechazado y Confirmar falso no persisten; ambos modos y tipos válidos contrastados.

- [x] 4.2 [M] Cubrir resolución y alcance de consultas/escrituras. Área/archivos: `Pruebas de repositorio de acciones e identidad SCRUM-493`. Origen: D-02, D-03, D-05, D-10, RQ-02, RQ-04, RQ-05. Verificación: Parámetros, identificadores permitidos, ausencia/ambigüedad y alcance de ambas identidades observados.

- [x] 4.3 [M] Probar rollback y concurrencia en MySQL propio. Área/archivos: `Pruebas MySQL de acciones; schema/seed de fixtures autorizados`. Origen: D-04, D-05, D-06, D-08, D-10, RQ-04, RQ-05, RQ-06, RQ-09, RQ-11. Verificación: Fallo por cada escritura/commit, intercalado y duplicados contrastados con SQL final, no sólo Commit mock.

- [x] 4.4 [M] Probar contrato HTTP y diagnóstico en Production. Área/archivos: `Pruebas HTTP serializadas de acciones SCRUM-493`. Origen: D-01, D-06, D-07, D-11, RQ-01, RQ-07, RQ-08, RQ-12. Verificación: Causa conocida/desconocida, fallo sin excepción, secundarios, datos sensibles, truncado y requestId/logs cubren ERR-01..08.

- [x] 4.5 [M] Ejecutar regresión de consumidores compartidos. Área/archivos: `Pruebas ConsultaPrevia de copiar-datos, lecturas y DI`. Origen: D-09, D-12, RQ-10, RQ-13. Verificación: Cambios en clase/modelos/constructor no alteran las operaciones excluidas ni el resolvedor compartido.

## 5. Aceptación E2E real

- [x] 5.1 [M] Adecuar el arnés live para fixtures propios y login real. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoAcciones.live.e2e.test.js y helpers del ticket`. Origen: D-08, RQ-11. Verificación: Sin fallback JWT ni discovery/DELETE histórico; flags explícitos, alcance comprobado y evidencia sanitizada.

- [x] 5.2 [M] Ejecutar E2E real de anexar expediente. Área/archivos: `API completa Production; MySQL local; Docs493/Evidencias/REAL-Anexar/`. Origen: D-01, D-04, D-08, D-10, RQ-01, RQ-03, RQ-04, RQ-06, RQ-11. Verificación: Preview y confirmación sobre tablas acreditadas, SQL independiente y única identidad/vínculo afectados.

- [x] 5.3 [M] Ejecutar E2E real de relacionar radicados. Área/archivos: `API completa Production; MySQL local; Docs493/Evidencias/REAL-Relacionar/`. Origen: D-04, D-05, D-08, RQ-02, RQ-03, RQ-05, RQ-06, RQ-11. Verificación: Agrega, duplicado, remplaza y tipos en identidades reales; conteos/columnas y vínculos ajenos contrastados.

- [x] 5.4 [M] Acreditar intercalado y fallos persistentes en fixtures. Área/archivos: `Pruebas de concurrencia/fallos controlados sobre MySQL delimitado`. Origen: D-04, D-06, D-08, RQ-06, RQ-07, RQ-09, RQ-11. Verificación: Cambio/eliminación entre preparación y escritura, rollback y causa primaria/secundaria observados sin mutar históricos.

- [x] 5.5 [M] Verificar integridad y limpieza del alcance. Área/archivos: `Docs493/Evidencias/integridad-fixtures.json`. Origen: D-08, D-11, RQ-11, RQ-12. Verificación: Limpieza limitada a IDs propios; comparación antes/después del alcance ajeno y hosts propios detenidos.

## 6. Documentación y revisión

- [x] 6.1 [M] Actualizar documentación técnica propia y enlaces anteriores. Área/archivos: `Docs493/01-Resumen.md; 02-Cambios-Tecnicos.md; 05-Pruebas.md; 05-Contratos-Api.md; 06-Documento-Tecnico-Frontend.md`. Origen: D-09, D-11, RQ-01, RQ-10, RQ-11, RQ-12. Verificación: Documentos distinguen implementación, baseline, pruebas y pendientes; enlace previo sin acumular otro SCRUM.

- [x] 6.2 [M] Contrastar inventario y casos con símbolos reales. Área/archivos: `Docs493/04-Funciones.md; 02-Modelo-De-Requerimientos.md; diagram-contract.json`. Origen: D-11, RQ-12. Verificación: Firmas, propiedades, autorización global, validaciones, DTOs y dos endpoints mapeados al código vigente.

- [x] 6.3 [M] Construir diagramas requeridos del alcance. Área/archivos: `Docs493/Diagramas/01-Casos-De-Uso.md; 02-Secuencia.md; 03-Estados.md; 04-Clases.md`. Origen: D-04, D-11, RQ-04, RQ-05, RQ-06, RQ-12. Verificación: Cuatro canónicos declarados independientemente, firmas reales y actores/conceptos justificados.

- [x] 6.4 [M] Validar documentación local vigente. Área/archivos: `Docs493/documentation-local.json; local-documentation.json del cambio`. Origen: D-11, RQ-12. Verificación: DOC-01..08 con sourceDigest y revisión semántica actuales, sin jobs nuevos en CI ni aprobación funcional implícita.

- [x] 6.5 [M] Revisar legibilidad por miembro afectado. Área/archivos: `architecture-review.json.codeReadabilityReview; inventario LEG`. Origen: D-11, RQ-12. Verificación: Nombres/XML útiles, excepciones por contrato justificadas y Verify sobre hashes actuales; sin renombrado general.

- [x] 6.6 [M] Registrar evidencia ejecutada por requisito de errores. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-06, D-11, RQ-07, RQ-12. Verificación: Ocho entradas ERR con código/prueba/resultado/comando/commit verificables; sin PASS por redacción o compilación.

- [x] 6.7 [M] Revisar arquitectura y aceptación del conjunto. Área/archivos: `architecture-review.json; evidencia E2E y revisión de código`. Origen: D-11, D-12, RQ-11, RQ-12, RQ-13. Verificación: Revisión ligada al commit probado, sin bloqueantes ni aceptación ficticia de escenarios no disponibles.

## 7. Publicación e integración

- [x] 7.1 [M] Fijar manifiesto de integración y evidencia de la unidad. Área/archivos: `build-manifest.json y snapshots propios`. Origen: D-12, RQ-13. Verificación: Siete repositorios fijados, snapshotKind functional_commit y fuentes compatibles revisadas antes del CI final.

- [x] 7.2 [M] Publicar implementación con medición y gates vigentes. Área/archivos: `opsxj:orchestrate:publish -- SCRUM-493 -NonInteractive -MeasurePublish`. Origen: D-11, D-12, RQ-12, RQ-13. Verificación: PRs de código real, sin PRs vacíos y con CI por dependencia; revisión/E2E vigentes antes de integrar. <!-- opsxj:post-publish -->

- [x] 7.3 [M] Verificar merges, entrega final, archivo y Jira. Área/archivos: `opsxj:orchestrate:archive y recibo final de siete repositorios`. Origen: D-11, D-12, RQ-11, RQ-12, RQ-13. Verificación: CI/gate aprobados, archivo sincronizado, entrega verificada y repositorios privados antes del cierre. <!-- opsxj:post-publish -->
