# SCRUM-472 — Plan atómico de implementación

Fuente: design.md D-01..09 y spec.md RQ-01..12. Autorizado por la continuación de implementación; no se requiere ejecutar otros cortes. Sin migraciones ni escrituras de negocio.

## Contrato y fuentes

- [x] 1.1 [M] Concretar DTO/OpenAPI de preparación desde la sección contractual 01 disponible y el inventario. Área/archivos: `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-01, D-07, RQ-01, RQ-10. Verificación: nombres, tipos, nulabilidad, casing, HTTP y referencia documentados con ejemplo serializado compatible con consumidor 11A.
- [x] 1.2 [M] Cerrar matriz de valores de canal y firma. Área/archivos: `02-Matriz-Fuentes-Y-Politicas.md` y catálogo/escritores reales. Origen: D-05, RQ-09. Verificación: cada fila válida/desconocida tiene origen y resultado comprobables.
- [x] 1.3 [M] Registrar ausencia de vínculo verificable decisión-versión y política; resolver evidencia desconocida como bloqueo, sin aprobación implícita. Área/archivos: consultas de aprobación existentes. Origen: D-04, D-07, RQ-06, RQ-10. Verificación: catálogo/escritores justifican pendiente, positiva, anulada y desactualizada sin estados inventados.

## Lecturas

- [x] 2.1 [M] Preparar lectura de contexto autorizada sin fallback escritor. Área/archivos: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: rechazo de contexto cruzado y cero invocaciones de escritura.
- [x] 2.2 [M] Distinguir resultado vacío y fallo en lecturas de correo. Área/archivos: consulta existente `SolicitaCorreoElectronicoRemitenteRepository`. Origen: D-03, D-06, RQ-04, RQ-05. Verificación: falta de configuración/valor y error de proveedor producen resultados distintos sin romper consumidor existente.
- [x] 2.3 [M] Conservar causa en lectura de firmas. Área/archivos: consultas existentes `Repositorio/GestionCorrespondencia/Firmas/`. Origen: D-03, D-06, RQ-04, RQ-07. Verificación: fallo sin excepción no retorna candidatos vacíos exitosos.
- [x] 2.4 [S] Conservar causa en catálogo de tipos activos. Área/archivos: `SolicitaListaTiposRespuestaRepository`. Origen: D-03, RQ-04, RQ-08. Verificación: catálogo vacío vs fallo de consulta con regresión existente.

## Servicios

- [x] 3.1 [M] Implementar resolvedor puro de las tres políticas. Área/archivos: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-05, RQ-09. Verificación: suite parametrizada cubre todas las filas verificadas de la matriz.
- [x] 3.2 [M] Resolver aprobación previa sin operación durable. Área/archivos: servicio de preparación y lectura de solicitudes. Origen: D-04, RQ-06. Verificación: pendiente/anulada/desactualizada/múltiples/fallo no habilitan indebidamente formalización.
- [x] 3.3 [M] Componer firmantes y selección vigente. Área/archivos: servicios de firmas existentes y preparación. Origen: D-06, RQ-07. Verificación: sin aprobación no se envía 0; revocación/ambigüedad/cero candidatos se resuelven explícitamente.
- [x] 3.4 [M] Agregar contexto y referencia verificable. Área/archivos: servicio de preparación. Origen: D-06, D-07, RQ-05, RQ-10. Verificación: recarga tras corrección externa cambia datos/referencia y confirmación continúa deshabilitada.

## HTTP y diagnóstico

- [x] 4.1 [M] Exponer consulta y registrar DI modular. Área/archivos: controller nuevo y extensión `GestionCorrespondenciaRespuestaServiceCollectionExtensions`. Origen: D-01, D-02, D-09, RQ-01, RQ-02, RQ-12. Verificación: host HTTP resuelve servicio scoped y valida contrato autorizado acordado.
- [x] 4.2 [M] Preservar diagnóstico seguro y compatibilidad de frontera. Área/archivos: catálogo/factory focal y pruebas HTTP. Origen: D-08, RQ-04, RQ-11. Verificación: respuesta serializada y logs correlacionados en Production para fallo conocido/desconocido, datos sensibles y resultado fallido sin excepción.

## Verificación y publicación

- [x] 5.1 [M] Ejecutar regresión de consultas/consumidor existente. Área/archivos: pruebas de estructura/correo/firmas/tipos y cliente React inspeccionado. Origen: D-01, D-03, D-08, RQ-01, RQ-11. Verificación: ruta/casing/message/status anteriores preservados.
- [x] 5.2 [M] Ejecutar HTTP con consultas/datos reales y E2E independiente con login/JWT reales reutilizando infraestructura inventariada. Área/archivos: `Tests/TramiteDiasVencimiento.Tests/PreparacionRespuestaLiveReadTests.cs` y `Tools/e2e-agent/test/scrum472PreparacionRespuesta.live.e2e.test.js`. Origen: D-02, D-03, RQ-02, RQ-03, RQ-12. Verificación: lectura autorizada, recarga estable, rechazo 409/401 y ausencia de reasignación, sin activar ejecutores diferidos.
- [x] 5.3 [M] Completar documentación y revisión de implementación. Área/archivos: documentación SCRUM-472 y `architecture-review.json.apiErrorReview`. Origen: D-08, D-09, RQ-12. Verificación: ocho requisitos con hashes vigentes, commits y resultados reales; límites de aprobación/entorno declarados.
- [x] 5.4 [S] Reconstruir y validar el conjunto final. Área/archivos: Core y evidencia de validación. Origen: D-09, RQ-12. Verificación: build y API/Swagger sobre los repos hermanos con la implementación aplicada; recompilación API y pruebas tras separar filtro de model binding en infraestructura.
- [x] 5.5 [S] Publicar los PRs permitidos por la secuencia con medición. Área/archivos: composición y estado de orquestación SCRUM-472. Origen: D-09, RQ-12. Verificación: `orchestrate:publish -MeasurePublish` y URLs/estado de dependencias reales, con merges autorizados por el usuario, CI aprobado y restauración a privado; integración final del coordinador pendiente según estado persistido. <!-- opsxj:post-publish -->
