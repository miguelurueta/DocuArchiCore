# Contrato lógico y traspaso a repos hermanos

Antecedente de diseño/traspaso sobre la sección contractual de preparación 01 / SCRUM-473 disponible en [01-BE](../../../../Architecture/GestionRespuesta/Respuestas/Core/Implementacion/BackEnd/01-BE-contratos-estados-permisos.md), commit `b7dd8e81`. B-01 cerrado. El contrato implementado vigente está en [05-Contratos-Api.md](05-Contratos-Api.md); el plan ejecutable y su progreso están en tasks.md del cambio OpenSpec.

## Frontera propuesta

Candidata: `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf=...`. El inventario de controllers del componente no mostró esa ruta. Acordar ruta, obligatoriedad/semántica de ambos IDs, casing, estados HTTP y errores con 01 antes de crear DTO/controller.

| Grupo lógico | Contenido requerido | Autoridad |
|---|---|---|
| Contexto | respuesta, radicado, tarea, vencimiento y destinatario real | servidor tras validar pertenencia y alcance |
| Principal | correo registrado y condición ausente/inválida/configuración insuficiente | plantilla y destinatario resueltos en servidor; solo lectura |
| Aprobación | requerimiento, solicitudes aplicables, decisión, vigencia/documento y motivos | lecturas de solicitudes y versión; no fecha aislada |
| Firmantes | ID/nombre/cargo y selección inicial justificada | autorización vigente y solicitud positiva cuando corresponda |
| Tipos | activos reales, distinguiendo catálogo vacío de fallo | catálogo `ra_tipo_respuesta` |
| Política | correo, firma PDF y centro con inicial/aplicable/obligatoria/editable/razón | resolvedor único y matriz verificada |
| Referencia | identidad/versión verificable de datos/documento/política/aprobación | mecanismo existente acordado con 01 |
| Capacidad | requisitos y motivos; confirmación no operativa en esta entrega | servidor; no confundir elegibilidad con endpoint implementado |

No incluir adjuntos ni cantidad, claves privadas, rutas físicas, SQL, datos sensibles de diagnóstico o snapshot cliente autoritativo. No exigir expediente/PDF definitivo para preparar. No introducir endpoint de confirmación.

## Autorización y errores pendientes de contrato

Validar claims reales `defaulalias`/`usuarioid`, empresa/área/objeto y relación respuesta-radicado-tarea. No copiar la validación mínima del endpoint legacy como garantía de autorización completa. No seleccionar 400/403/404/409/5xx por conveniencia: acordar semántica con 01 y demostrar que no divulga existencia/datos fuera del alcance.

El envelope usa AppResponses y preserva significado de message. Antes del DTO público inspeccionar serializer, consumidor y selección del estado HTTP. Fallos técnicos no se convierten en bloqueos funcionales exitosos; bloqueos esperables pueden mostrar formulario según contrato. Registrar causa disponible sin inventarla.

## Instrucciones obligatorias para cada traspaso

Este traspaso cubre solo SCRUM-472 / preparación 06A. Revalidar AGENTS/checkouts y crear ramas del ticket antes de editar; el coordinador contiene docs/OpenSpec/pruebas y el código funcional pertenece a su repo. No modificar `DocuArchi.Api.csproj.user` ajeno al alcance. No publicar, desplegar ni modificar Jira por la sola ejecución de este documento.

Aplicar las obligaciones del [AGENTS del coordinador](../../../../../AGENTS.md), que **no se heredan** a repos hermanos, y [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Controller -> Service -> Repository; DapperCrudEngine + QueryOptions, valores parametrizados, tablas dinámicas de catálogo confiable. DI modular mediante `GestionCorrespondenciaRespuestaServiceCollectionExtensions`, lifetimes scoped. No encadenar controllers ni HTTP interno. No actualizar tarea por fallback.

ERR-01/02: Code estable, UserMessage funcional, message compatible y requestId; diagnóstico seguro disponible Stage/Operation/TechnicalCode/TechnicalDetail. ERR-03: conservar causa por todas las capas, incluso Success=false sin excepción; distinguir principal y secundaria cuando exista. ERR-04: sanitizar antes de truncar, sin ex.Message crudo, SQL, secretos, rutas, stack ni datos personales/documentales. ERR-05: correlacionar respuesta/logs, con stage/operation/errorCode/metaStatus/durationMs/usuario pertinente y sin payload sensible. ERR-06: observar diagnóstico seguro en Production y HTTP, sin depender de stdout. ERR-07: inventariar consumidores/serializadores/HTTP status y probar compatibilidad; no migración general. ERR-08: ejecutar HTTP serializado, propagación, sanitización, correlación, Production y regresión existente.

Registrar commits revisados y evidencia por requisito en `openspec/changes/archive/2026-10-25-scrum-472-formalizar-respuesta-inicio-formulario/architecture-review.json.apiErrorReview`, con rutas resolubles desde Core y SHA256 de código, pruebas y resultados sanitizados bajo esta carpeta SCRUM. No declarar cumplimiento por build, Swagger, lista de campos o prompt-review. Este archivo no aprueba código ni contiene hashes ficticios.

## Plan de trabajo propuesto tras cerrar contrato

Mapa D/RQ para sustituir tareas genéricas tras concretar DTO/OpenAPI contra la fuente 01 disponible y la matriz real; no se declara implementado:

- [ ] 1.1 [M] Concretar DTO/OpenAPI de preparación desde la sección contractual 01 disponible y el inventario. Área/archivos: `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-01, D-07, RQ-01, RQ-10. Verificación: nombres, tipos, nulabilidad, casing, HTTP y referencia documentados con ejemplo serializado compatible con consumidor 11A.
- [ ] 1.2 [M] Cerrar matriz de valores de canal y firma. Área/archivos: `02-Matriz-Fuentes-Y-Politicas.md` y catálogo/escritores reales. Origen: D-05, RQ-09. Verificación: cada fila válida/desconocida tiene origen y resultado comprobables.
- [ ] 1.3 [M] Cerrar vínculo decisión-vigencia-versión y agregación de solicitudes. Área/archivos: consultas de aprobación existentes. Origen: D-04, D-07, RQ-06, RQ-10. Verificación: catálogo/escritores justifican pendiente, positiva, anulada y desactualizada sin estados inventados.
- [ ] 2.1 [M] Preparar lectura de contexto autorizada sin fallback escritor. Área/archivos: `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: rechazo de contexto cruzado y cero invocaciones de escritura.
- [ ] 2.2 [M] Distinguir resultado vacío y fallo en lecturas de correo. Área/archivos: consulta existente `SolicitaCorreoElectronicoRemitenteRepository`. Origen: D-03, D-06, RQ-04, RQ-05. Verificación: falta de configuración/valor y error de proveedor producen resultados distintos sin romper consumidor existente.
- [ ] 2.3 [M] Conservar causa en lectura de firmas. Área/archivos: consultas existentes `Repositorio/GestionCorrespondencia/Firmas/`. Origen: D-03, D-06, RQ-04, RQ-07. Verificación: fallo sin excepción no retorna candidatos vacíos exitosos.
- [ ] 2.4 [S] Conservar causa en catálogo de tipos activos. Área/archivos: `SolicitaListaTiposRespuestaRepository`. Origen: D-03, RQ-04, RQ-08. Verificación: catálogo vacío vs fallo de consulta con regresión existente.
- [ ] 3.1 [M] Implementar resolvedor puro de las tres políticas. Área/archivos: `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/`. Origen: D-05, RQ-09. Verificación: suite parametrizada cubre todas las filas verificadas de la matriz.
- [ ] 3.2 [M] Resolver aprobación previa sin operación durable. Área/archivos: servicio de preparación y lectura de solicitudes. Origen: D-04, RQ-06. Verificación: pendiente/anulada/desactualizada/múltiples/fallo no habilitan indebidamente formalización.
- [ ] 3.3 [M] Componer firmantes y selección vigente. Área/archivos: servicios de firmas existentes y preparación. Origen: D-06, RQ-07. Verificación: sin aprobación no se envía 0; revocación/ambigüedad/cero candidatos se resuelven explícitamente.
- [ ] 3.4 [M] Agregar contexto y referencia verificable. Área/archivos: servicio de preparación. Origen: D-06, D-07, RQ-05, RQ-10. Verificación: recarga tras corrección externa cambia datos/referencia y confirmación continúa deshabilitada.
- [ ] 4.1 [M] Exponer consulta y registrar DI modular. Área/archivos: controller nuevo y extensión `GestionCorrespondenciaRespuestaServiceCollectionExtensions`. Origen: D-01, D-02, D-09, RQ-01, RQ-02, RQ-12. Verificación: host HTTP resuelve servicio scoped y valida contrato autorizado acordado.
- [ ] 4.2 [M] Preservar diagnóstico seguro y compatibilidad de frontera. Área/archivos: catálogo/factory focal y pruebas HTTP. Origen: D-08, RQ-04, RQ-11. Verificación: respuesta serializada y logs correlacionados en Production para fallo conocido/desconocido, datos sensibles y resultado fallido sin excepción.
- [ ] 5.1 [M] Ejecutar regresión de consultas/consumidor existente. Área/archivos: pruebas de estructura/correo/firmas/tipos y cliente React inspeccionado. Origen: D-01, D-03, D-08, RQ-01, RQ-11. Verificación: ruta/casing/message/status anteriores preservados.
- [ ] 5.2 [M] Extender escenario E2E de lectura reutilizando infraestructura inventariada. Área/archivos: `Tools/e2e-agent/`. Origen: D-02, D-03, RQ-02, RQ-03, RQ-12. Verificación: aislamiento y ausencia de cambios antes/después en entorno autorizado, sin activar ejecutores diferidos.
- [ ] 5.3 [M] Completar documentación y revisión de implementación. Área/archivos: documentación SCRUM-472 y `architecture-review.json.apiErrorReview`. Origen: D-08, D-09, RQ-12. Verificación: ocho requisitos con hashes vigentes, commits y resultados reales, sin pendientes críticos ocultos.
- [ ] 5.4 [S] Reconstruir conjunto final y publicar con medición cuando pase revisión. Área/archivos: Core, composición de PRs y evidencia de validación. Origen: D-09, RQ-12. Verificación: build/API del conjunto final y gates vigentes antes de `orchestrate:publish -MeasurePublish`.
