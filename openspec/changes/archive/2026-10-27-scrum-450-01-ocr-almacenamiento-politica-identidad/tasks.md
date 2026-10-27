# SCRUM-450 — Tareas de política, identidad y persistencia

Sustituye las 33 tareas genéricas pendientes; no había tareas completadas que conservar. Alcance: núcleo interno, persistencia y contratos futuros documentados. El disparo, la integración del worker, nuevas APIs y React corresponden a fases posteriores.

## Trazabilidad y dependencias

El diseño refinado declara D-01..D-09 y la especificación RQ-01..RQ-09. La tabla siguiente enlaza sus decisiones y requisitos. D-02 aplica la decisión del usuario: procesamiento por gabinete sin restricción individual y scope técnico de base configurado en servidor. D-08 incluye reintentos/backfill/seguimiento futuros.

| Origen | Punto de «Trabajo requerido» del diseño |
|---|---|
| D-01 / RQ-01 | 1: inventario, reutilización y jobs existentes |
| D-02 / RQ-02 | 2: identidad autenticada y autorización |
| D-03 / RQ-03 | 3: política, perfil, auditoría y pausa |
| D-04 / RQ-04 | 4: persistencia; aceptación de migraciones y rollback |
| D-05 / RQ-05 | 5: estados de intención y correspondencia OCR |
| D-06 / RQ-06 | 6: deduplicación, concurrencia e índices |
| D-07 / RQ-07 | 7: versión multiarchivo y preparación en background |
| D-08 / RQ-08 | 8: contratos futuros, compatibilidad y errores |
| D-09 / RQ-09 | 9: retención, reextracción y revocación |

Referencias: `design.md`, `specs/jira-scrum-450/spec.md`, `openspec/context/OPSXJ_BACKEND_RULES.md` y `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.

Las rutas de componentes nuevos corresponden al inventario y diccionario refinados; no autorizan duplicar equivalentes. Antes de editar repos hermanos, revalidar instrucciones y commits. Las pruebas de cada comportamiento forman parte de su tarea; la sección 4 registra su ejecución integrada. No iniciar Docker para preparar el plan. Sin entorno DB adecuado, registrar esa verificación como bloqueada y continuar tareas independientes, sin sustituirla por mocks.

Dependencias: completar contratos de sección 1 antes del comportamiento correspondiente; modelos y migraciones antes de pruebas de repositorios; 4.2 antes de verificación DB; revisión final después de evidencia real. No marcar tareas completas por estar escritas. No ejecutar publicación como consecuencia automática de este plan.

## 1. Cerrar contratos antes de implementar

- [x] 1.1 [M] Registrar matriz reutilizar/extender/nuevo de almacenamiento, PDF/A, DocumentProcessing y OCR, con rutas y commits. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/02-Cambios-Tecnicos.md`. Origen: D-01, RQ-01. Verificación: Cada tabla y componente propuesto tiene antecedente inspeccionado; la intención desemboca en jobs existentes sin otra cola/worker.

- [x] 1.2 [M] Descomponer los nueve puntos del diseño en requisitos funcionales y escenarios de aceptación. Área/archivos: `specs/jira-scrum-450/spec.md`. Origen: D-01, RQ-01. Verificación: Cada punto tiene requisito y escenario observable; la spec supera su contenido actual de trazabilidad y reglas generales.

- [x] 1.3 [M] Fijar el mecanismo real de ámbito autenticado/base y gabinete canónico, documentando la frontera de confianza. Área/archivos: `design.md; ../MiApp.Services/Service/Seguridad/Autorizacion/CurrentClaim/; ../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/`. Origen: D-02, RQ-02. Verificación: Código inspeccionado sustenta la resolución; alias configurado y BaseScopes delimitan base técnica; el procesamiento no consulta permisos de usuario.

- [x] 1.4 [M] Fijar diccionario SQL con nombres finales, tipos, claves, nulabilidad e índices después de descartar equivalentes existentes. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/02-Cambios-Tecnicos.md; design.md`. Origen: D-04, RQ-04. Verificación: Cada dato exigido en el punto 4 del diseño tiene tabla o referencia existente y tipo compatible con el motor identificado.

- [x] 1.5 [M] Fijar matriz de transiciones de intención y correspondencia con estados DocumentProcessing/OCR. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Diagramas/03-Estados.md; design.md`. Origen: D-05, RQ-05. Verificación: Cada transición tiene origen, destino y condición; no se renombra el catálogo existente.

- [x] 1.6 [M] Fijar serialización canónica de identidad y deduplicación, incluyendo comparación de identidad original ante conflictos de digest. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md; design.md`. Origen: D-06, RQ-06. Verificación: Vectores distinguen base, gabinete, documento, contenido, operación y perfil/versiones; el digest no sustituye la comprobación de identidad.

- [x] 1.7 [M] Diseñar preparación del manifiesto completo en background y revalidación del conjunto de archivos confirmados. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md`. Origen: D-07, RQ-07. Verificación: Secuencia define orden, hashes individuales y comprobación de cambios sin hashing grande dentro de HTTP ni extracción en esta fase.

- [x] 1.8 [M] Congelar propuestas de DTOs y rutas de administración/consulta según el patrón real del módulo. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md; ../DocuArchi.Api/Controllers/`. Origen: D-08, RQ-08. Verificación: Diseño especifica consulta, retry idempotente, backfill con checkpoint y seguimiento/resume, permisos administrativos, límites, estados y ERR-01..08 sin crear endpoints.

- [x] 1.9 [M] Fijar reglas de retención, referencias de contexto, reextracción y revocación/borrado. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/04-Contratos.md`. Origen: D-09, RQ-09. Verificación: Matriz distingue conservación de auditoría de permiso de lectura y prohíbe purga silenciosa de fragmentos referenciados.

## 2. Modelos y comportamiento interno

- [x] 2.1 [M] Implementar resolución de scope de base configurado y gabinete canónico sin dependencia de usuario. Área/archivos: `../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/; ../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIdentity.cs`. Origen: D-02, RQ-02. Verificación: Pruebas rechazan alias/scope ausente y gabinete ambiguo; distintos usuarios no alteran identidad y el mismo idDocumento queda aislado entre bases/gabinetes.

- [x] 2.2 [M] Implementar resolución de política base y override Heredar/Habilitar/Deshabilitar con perfil existente y límites. Área/archivos: `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyResolver.cs; ../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPersistenceModels.cs`. Origen: D-03, RQ-03. Verificación: Prueba tabulada cubre ausencia de configuración deshabilitada y combinaciones de herencia/override.

- [x] 2.3 [M] Implementar pausa operativa independiente de política. Área/archivos: `../MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyResolver.cs`. Origen: D-03, RQ-03. Verificación: Pruebas pausan pendientes sin borrar trabajo en curso y reactivan sin backfill; no se cambia Enabled del hosted service.

- [x] 2.4 [M] Implementar modelos de política, intención, manifiesto y vinculación de extracción según diccionario final. Área/archivos: `../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPersistenceModels.cs`. Origen: D-04, RQ-04. Verificación: Correspondencia modelo/diccionario cubre tenant/base, gabinete/documento, versiones, snapshots, correlación, intentos, lease, próximo intento y referencias.

- [x] 2.5 [M] Implementar validador de transiciones de intención según la matriz 1.5. Área/archivos: `../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIntentStateMachine.cs`. Origen: D-05, RQ-05. Verificación: Prueba tabulada acepta aristas válidas y rechaza las inválidas sin mutar estado.

- [x] 2.6 [M] Implementar clave canónica de deduplicación y comparación de identidad original ante conflicto. Área/archivos: `../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingCanonicalIdentity.cs`. Origen: D-06, RQ-06. Verificación: Vectores verifican estabilidad y separación por cada dimensión; conflicto no equivalente se rechaza.

- [x] 2.7 [M] Implementar cálculo de versión determinista desde el manifiesto completo y hashes individuales disponibles. Área/archivos: `../MiApp.Models/Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingManifestVersion.cs`. Origen: D-07, RQ-07. Verificación: Pruebas verifican orden canónico y cambio de versión al agregar, retirar o modificar un archivo, incluyendo versión de perfil/extractor.

## 3. Migraciones y repositorios

- [x] 3.1 [M] Crear migración de ra_docproc_storage_policy y ra_docproc_storage_policy_audit sin habilitar OCR por defecto. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/`. Origen: D-03, RQ-03. Verificación: Aplicación en base de prueba compatible crea el esquema acordado; configuración ausente conserva política deshabilitada.

- [x] 3.2 [M] Crear migración de ra_docproc_storage_intent con claves únicas admission_key/dedupe_key e índices de despacho/consulta. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/`. Origen: D-06, RQ-06. Verificación: Esquema aplicado confirma unicidad completa e índices por estado/fecha y gabinete/documento, sin JSON ni SKIP LOCKED.

- [x] 3.3 [M] Crear migración de ra_docproc_storage_manifest, manifest_file, extraction_link y retention_reference según diccionario, con vínculos RESTRICT. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/`. Origen: D-09, RQ-09. Verificación: Esquema aplicado conserva versiones/referencias y evita eliminación incompatible con vínculos retenidos.

- [x] 3.4 [M] Crear rollback acotado a objetos de SCRUM-450 con condiciones de seguridad explícitas. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/Sql/`. Origen: D-04, RQ-04. Verificación: Aplicar/revertir en base de prueba preserva filas y tablas ajenas; dependencias existentes reciben tratamiento documentado.

- [x] 3.5 [M] Implementar lectura/escritura versionada de política y su auditoría usando DapperCrudEngine y QueryOptions. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingPolicyRepository.cs`. Origen: D-03, RQ-03. Verificación: Prueba DB verifica versión, snapshot y auditoría persistidos mediante SQL parametrizado.

- [x] 3.6 [M] Implementar admisión idempotente por admission_key y materialización de dedupe_key con reconciliación hacia duplicate_of_id según 04-Contratos. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIntentRepository.cs`. Origen: D-06, RQ-06. Verificación: Prueba DB concurrente de solicitudes equivalentes produce una intención durable; identidad distinta no se acepta como duplicado.

- [x] 3.7 [M] Implementar consultas de intención filtradas por identidad completa. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIntentRepository.cs`. Origen: D-02, RQ-02. Verificación: Prueba DB con el mismo idDocumento entre bases/gabinetes devuelve solo el ámbito solicitado.

- [x] 3.8 [M] Implementar actualización condicional de estado y metadatos de lease/intentos sin ejecutar despacho. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingIntentRepository.cs`. Origen: D-05, RQ-05. Verificación: Prueba DB demuestra que actualizaciones competidoras no sobrescriben una transición ya aceptada.

- [x] 3.9 [M] Implementar persistencia y recuperación de manifiestos versionados. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingManifestRepository.cs`. Origen: D-07, RQ-07. Verificación: Prueba DB recupera todos los archivos y conserva manifiesto anterior al registrar nueva versión.

- [x] 3.10 [M] Implementar vinculación de extracción a jobs/artefactos existentes y referencias retenidas. Área/archivos: `../MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingExtractionLinkRepository.cs`. Origen: D-09, RQ-09. Verificación: Prueba DB conserva extracción previa al registrar reextracción y aplica restricciones de retención acordadas.

- [x] 3.11 [S] Registrar dependencias internas en la extensión modular existente respetando lifetimes. Área/archivos: `../DocuArchi.Api/Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`. Origen: D-01, RQ-01. Verificación: Prueba de composición resuelve servicios/repositorios scoped sin capturarlos en singleton ni registrar otro worker.

## 4. Ejecución de verificaciones

- [x] 4.1 [S] Registrar inventario E2E y decisión de infraestructura reutilizable para esta fase interna. Área/archivos: `Tools/e2e-agent/; Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/05-Pruebas.md`. Origen: D-01, RQ-01. Verificación: Ejecutar npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope SCRUM-450 --format json y registrar escenario/runner reutilizable o no aplicabilidad justificada.

- [x] 4.2 [S] Definir entorno aislado de integración DB compatible con el motor desplegado. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/05-Pruebas.md; tests/TramiteDiasVencimiento.Tests/`. Origen: D-04, RQ-04. Verificación: Registrar versión real, preparación y limpieza sin credenciales; Docker no es requisito y no se utiliza una base productiva.

- [x] 4.3 [M] Ejecutar pruebas DB de migración y rollback en el entorno definido en 4.2. Área/archivos: `tests/TramiteDiasVencimiento.Tests/; Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/05-Pruebas.md`. Origen: D-04, RQ-04. Verificación: Evidencia contiene comando, versión del motor y resultado observado de creación/reversión con datos ajenos preservados.

- [x] 4.4 [M] Ejecutar pruebas DB de concurrencia y aislamiento sobre repositorios reales. Área/archivos: `tests/TramiteDiasVencimiento.Tests/; Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/05-Pruebas.md`. Origen: D-06, RQ-06. Verificación: Resultado demuestra unicidad simultánea e intenciones independientes entre bases/gabinetes; no se acredita solo con mocks.

- [x] 4.5 [M] Ejecutar regresión focalizada DocumentProcessing/OCR y pruebas de composición. Área/archivos: `tests/TramiteDiasVencimiento.Tests/DocumentProcessingOcrIntegrationTests.cs; tests/TramiteDiasVencimiento.Tests/OcrDependencyInjectionTests.cs`. Origen: D-01, RQ-01. Verificación: Pruebas pasan y revisión del diff confirma ausencia de nuevo disparo desde almacenamiento, cambios HTTP o activación productiva.

- [x] 4.6 [S] Compilar proyectos afectados y registrar ejecución de pruebas de política, estados y manifiestos. Área/archivos: `tests/TramiteDiasVencimiento.Tests/; Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/05-Pruebas.md`. Origen: D-07, RQ-07. Verificación: Comandos y resultados reales quedan registrados; infraestructura ausente queda bloqueada y no como PASS.

## 5. Documentación, revisión y entrega

- [x] 5.1 [M] Completar documentación independiente de SCRUM-450 y enlazar antecedentes preservando evidencia histórica. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/README.md; 01-Resumen.md; 02-Cambios-Tecnicos.md; 03-Funciones.md; 04-Contratos.md; 05-Pruebas.md; 06-Observabilidad.md`. Origen: D-01, RQ-01. Verificación: README enlaza fuentes; funciones incluyen firma, repo, ruta, entradas, salida y errores; logs excluyen secretos y contenido documental.

- [x] 5.2 [S] Reconciliar impacto real y secuencia de integración de repos con el coordinador. Área/archivos: `design.md; Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/02-Cambios-Tecnicos.md`. Origen: D-01, RQ-01. Verificación: Repos con código dejan de figurar traceability_only; traspasos incluyen ERR-01..08, rutas de evidencia y commits inspeccionados.

- [x] 5.3 [M] Registrar revisión arquitectónica de código y evidencias ligada a commits revisados. Área/archivos: `architecture-review.json; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`. Origen: D-08, RQ-08. Verificación: apiErrorReview declara not_applicable con evidencia de ausencia de cambios HTTP; hashes, comandos y resultados corresponden al código revisado.

- [x] 5.4 [S] Resolver hallazgos bloqueantes y validar coherencia final OpenSpec. Área/archivos: `openspec/changes/scrum-450-01-ocr-almacenamiento-politica-identidad/`. Origen: D-01, RQ-01. Verificación: openspec.cmd validate scrum-450-01-ocr-almacenamiento-politica-identidad --strict pasa y cada requisito tiene evidencia de esta fase.

- [x] 5.5 [S] Publicar solo con autorización de publicación y revisión arquitectónica vigente. Área/archivos: `Tools/jira-open/opsxj.ps1`. Origen: D-01, RQ-01. Verificación: opsxj:orchestrate:publish registra resultado con revisión ligada a HEAD y no activa OCR productivo. <!-- opsxj:post-publish -->

- [x] 5.6 [S] Entregar relación de archivos/repos, pruebas, documentación y limitaciones. Área/archivos: `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-450-politica-identidad-persistencia/README.md`. Origen: D-01, RQ-01. Verificación: Entrega separa implementado, verificado y bloqueado con enlaces a evidencias y commits. <!-- opsxj:post-publish -->

## Estado de implementación

Implementación y verificación local terminadas: 39/39 tareas de implementación/publicación; CI e integración remota verificadas por PR. 123 pruebas aprobadas, incluyendo cinco pruebas DB reales en MySQL 5.1.37. Revisión arquitectónica ligada al commit de implementación; no equivale a publicación o merge.
