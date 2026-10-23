# 05 — Integrar contexto de solicitud con extracción común

## Instrucciones obligatorias

Leer y aplicar [contrato común](00-contrato-comun.md), incluyendo fuentes, invariantes, ERR-01..08, documentación independiente por SCRUM, evidencia y criterios de cierre. Este prompt no es ejecutable aisladamente de ese contrato.

## ROL ESPERADO

Actúa como arquitecto senior ASP.NET Core y desarrollador backend especializado en almacenamiento, workers, Dapper y contratos HTTP compatibles. Implementa únicamente el alcance de esta fase y demuestra su comportamiento con evidencia.

## CONTEXTO Y RUTAS

La integración amplía DocumentProcessing/OCR existentes. Revalidar código y commits antes de editar. Revisar AlmacenarDocumentoUseCase, DocumentStorageOrchestrator, StorageTransactionCoordinator y StoragePhysicalPhaseExecutor en ../MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/; DocumentProcessingServices.cs en ../MiApp.Services/Service/DocumentProcessing/Core/; lector OCR en ../MiApp.Services/Service/DocumentProcessing/Ocr/Artifacts/DocumentProcessingOcrTextReadService.cs. Revisar modelos/repositorios OCR, worker hosted y fuentes del contrato común.

Rutas canónicas por responsabilidad, sin crear componentes fuera de alcance:
- DocuArchi.Api/Controllers/<Dominio>/<Componente>/
- MiApp.DTOs/DTOs/<Dominio>/<Componente>/
- MiApp.Models/Models/<Dominio>/<Componente>/
- MiApp.Services/Service/<Dominio>/<Componente>/
- MiApp.Repository/Repositorio/<Dominio>/<Componente>/

Para núcleo, usar convención existente DocumentProcessing y componente IntegracionAlmacenamientoContextoSolicitud; para cambios de almacenamiento conservar GestorDocumental/AlmacenamientoDocumental; para adaptador usar GestionCorrespondencia/GestionSolicitud/AgentContext. No mover piezas existentes para ajustar artificialmente la plantilla.

## RESTRICCIONES CRÍTICAS

OCR siempre en segundo plano; no esperar extracción en HTTP, ni Task.Run olvidado, ni cola solo en memoria. Reutilizar motores y fragmentos existentes, identidad autorizada por base/gabinete/documento y versión del conjunto completo de archivos. No sobrescribir el original. No confundir política OCR con autorización documental.

Si esta fase toca la frontera HTTP, usar [ApiController], [Authorize] y AppResponses<T> según contrato real, con Swagger/OpenAPI de request/response y códigos HTTP. Controller: no SQL, no acceso directo a repositorios; delegar a service/use case. Esta regla no exige crear un controller en fases internas.

Reutilizar IDapperCrudEngine, DapperCrudEngine y QueryOptions con SQL parametrizado y motor compatible. No introducir Entity Framework. Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory y Sanitizacion existentes donde corresponda; no duplicar infraestructura ni migrar APIs ajenas.

Para DI, reutilizar extensión modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs o extensión existente equivalente documentada. Program.cs conserva solo builder.Services.Add<Modulo>(builder.Configuration). Comprobar lifetimes; no capturar servicio scoped dentro de singleton/worker.

## REQUISITOS EJECUTABLES DE ERRORES Y OBSERVABILIDAD

Aplicar [ERR-01 a ERR-08](../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) según la aplicabilidad de esta fase. Las reglas siguientes gobiernan las superficies HTTP afectadas y sus productores internos; no amplían el alcance a APIs ajenas.

- ERR-01/02: publicar en la respuesta HTTP diagnóstico técnico sanitizado disponible en meta.Metadata.Stage, Operation, TechnicalCode y TechnicalDetail. Separar código público errors[].Code y mensaje funcional errors[].UserMessage del diagnóstico; conservar el significado de message y meta.RequestId. No inventar causa desconocida ni presentar código genérico como causa precisa.
- ERR-03: preservar causa y cadena entre repositorio, servicio y frontera HTTP, incluidos resultados fallidos sin excepción. Distinguir fallo principal de errores secundarios de rollback/compensación; no reemplazar la causa primaria.
- ERR-04: exigir Sanitizacion antes de truncar. Prohibir ex.Message crudo hacia frontend, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales. Preferir códigos y descripciones controladas del proveedor. No exponer ex.Message crudo.
- ERR-05: correlacionar respuesta y logs mediante requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente, junto a identificadores de trabajo. Prohibir registrar tokens, passwords, connection strings, contenido documental y SQL sensible.
- ERR-06: mantener diagnóstico público seguro en Production, visible en Network, sin depender de stdout ni Development. La consola del navegador requiere integración frontend; no prometerla desde backend.
- ERR-07: inspeccionar consumidores, serializadores y resolución del HTTP status; conservar significado de message, Code y estados existentes con pruebas de compatibilidad. Revisar el consumidor real en D:/imagenesda/React/DocuArchiCore.react si se afecta su contrato. Un contrato alternativo equivalente exige evidencia y no debe duplicarse solo por esta plantilla.
- ERR-08: ejecutar pruebas de contrato y pruebas de sanitización, propagación de causa, compatibilidad y correlación. Inspeccionar respuesta HTTP serializada en Production: causa conocida/desconocida, resultado fallido sin excepción, fallo secundario de compensación cuando exista, limpieza antes del truncado y ausencia de datos sensibles.

Registrar architecture-review.json.apiErrorReview con scope justificado. Si afecta API, exigir exactamente ERR-01..08 con explicación, código/prueba/resultado y sus hashes, comando realmente ejecutado y resultado observado; solo ERR-07 admite not_applicable en API nueva. Para fase puramente interna declarar not_applicable y motivo verificable. Nunca atribuir cumplimiento runtime a un PASS textual. Incluir norma, obligaciones, rutas de evidencia y commits revisados en todo traspaso a repos hermanos.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente antes de editar; actualizar documentación existente afectada mediante enlaces y descripción del cambio, conservando evidencia histórica. Cada SCRUM mantiene su propia documentación. No inventar ticket: resolver su ID real antes del cierre.

Patrón obligatorio: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
Ruta concreta de este paquete: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-<ID>-<resumen>/.
El detalle de cada fase va en su ticket; no acumular cambios de tickets distintos en la carpeta original.

Para implementación interna, usar 01-Resumen.md, 02-Cambios-Tecnicos.md, 03-Funciones.md, 04-Contratos.md, 05-Pruebas.md y 06-Observabilidad.md.

Para API o cierre E2E, usar:
- 01-Resumen.md y 02-Modelo-De-Requerimientos.md.
- 03-Cambios-Tecnicos.md y 04-Funciones.md.
- 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md.
- 07-Pruebas.md, 08-Observabilidad.md y 09-Riesgos-Y-Compatibilidad.md.
- Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md con Mermaid.

No duplicar ambas numeraciones: la estructura ampliada reemplaza a la interna cuando corresponde; documentar equivalencia en el README del SCRUM. El documento frontend explica consumo y estados, no autoriza implementar React.

Documentar funciones, parámetros, retorno y errores, incluyendo firma, ruta, repo, validaciones, dependencias y pruebas. Cambios técnicos comienza con tabla Repo / Ubicación / Pieza / Responsabilidad / Entradas / Salida / Alcance. Registrar tablas/columnas, filtros, composición, contratos y riesgos. Incluir SQL/migraciones, OpenAPI cuando corresponda, operación y rollback.

## PRUEBAS OBLIGATORIAS

Ejecutar build de proyectos afectados, pruebas unit y pruebas focales de esta fase; agregar integración DB/archivos, contract y DI según impacto. Registrar comandos, resultado y motivo de cualquier prueba bloqueada, sin declarar éxito.

Antes de E2E realizar inventario local E2E en Tools/e2e-agent/ y documentar evidencia de qué se reutiliza/extiende; ejecutar el flujo real cuando la fase lo requiera. No sustituir proveedor/DB reales exclusivamente por mocks. Las fases iniciales prueban sus componentes; fase 6 completa el flujo integrado.

## CRITERIOS DE ACEPTACIÓN

Cumplir todos los requisitos funcionales y casos concretos descritos debajo para esta fase. Demostrar compatibilidad de contratos afectados, aislamiento por gabinete/base, idempotencia y estados coherentes donde correspondan. Documentación por SCRUM enlazada, commits identificados y pruebas con evidencia accesible. Pendientes o infraestructura ausente impiden declarar verificado el comportamiento correspondiente.

## ENTREGABLE FINAL

Informar archivos/repos modificados, decisiones justificadas, contratos afectados, resultados de pruebas y documentación por SCRUM. Separar implementado, verificado y bloqueado; entregar architecture-review.json y evidencias sanitizadas. No publicar ni activar OCR productivo como consecuencia automática de este prompt.

## OBJETIVO Y ALCANCE

Backend/API. Prerrequisitos: fases 1–4 y bases de ContextoSolicitud 01–03 implementadas/adaptadas. Completar la tool de solicitud usando evidencia extraída compartida. Esta fase sustituye extracción propia/OCR excluido del prompt anterior 04; conserva su dominio, no duplica parsers.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Primero comprobar si POST api/GestionCorrespondencia/solicitudes/contexto-documental existe. Si solo está documentado, clasificar la implementación como API nueva y registrar new_api. En ambos casos aplicar ERR-01..08; no declarar contrato existente por aparecer en un prompt.

## Trabajo requerido

1. Releer ContextoSolicitud/Prompts/01–06 y esquema SQL. Implementar las bases pendientes necesarias; registrar componentes encontrados y nuevos. Reutilizar ListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync con adapter de dominio para gabinete, RADICADO/ENLASE, radicado efectivo y paginación.
2. Mantener membresía de solicitud separada del índice genérico. Aplicar el diseño actualizado de Solicitud: UNIQUE(context_id, source_key) para una asociación actual por contexto/documento, con punteros source_version/extraction_ref y referencias de fragmentos actualizados atómicamente mediante revisión optimista. Auditar referencias anteriores; un mismo documento puede pertenecer a varios contextos sin duplicar extracción. Si persiste UNIQUE(stable_source_id) en una instalación legacy, migrarlo de manera aditiva y comprobada.
3. ra_contex_solic_context_index resume cobertura; document_index enlaza documentos/resultados; document_fragment se adapta mediante migración para referencias al resultado/fragmento común. Si existe texto legacy, conservarlo para transición auditada; evitar dos fuentes autoritativas. No añadir FK directa exclusiva a OCR que excluya Office.
4. Adaptador de solicitud consulta el lector común. Si ya hay resultado vigente lo usa; si falta, registra/suscribe preparación durable y retorna estado pendiente sin esperar. Política deshabilitada produce exclusión explícita y no dispara trabajo.
5. Completar contexto mediante notificación durable/reconciliación de resultados, idempotente y tolerante a eventos fuera de orden. La tool online solo lee contexto preparado y verifica autorización/vigencia; no extrae archivos ni espera workers.
6. Mantener SourceRef real compartido del agente y contrato público: identificación documental, versión, fragmento y página cuando disponible. Mapear DTO existente antes de agregar campos. No inventar SourceRef paralelo ni filtrar rutas físicas, tokens o texto ilimitado.
7. Presupuesto de fragmentos/tokens y selección reproducible. Mantener documentos encontrados, listos, pendientes, fallidos y excluidos coherentes. Un documento listo no equivale a solicitud lista. No equiparar excluido, no soportado o vacío con contexto completo.
8. Si faltan fuentes requeridas, informar cobertura parcial/no disponible al agente. No presentar borrador validado contra evidencia ausente; conservar el mecanismo existente de aclaración/validación y documentar la decisión sobre generación parcial.
9. Revocación de permisos, desvinculación de solicitud, reemplazo y borrado invalidan proyección. Retención de fragmentos referenciados/versionados permite auditoría sin habilitar lectura no autorizada.
10. Actualizar diseño, SQL y prompts 01–06 de ContextoSolicitud para reflejar el consumo compartido y retirar instrucciones incompatibles. Actualizar guía de orden del agente y enlazar este paquete. Conservar documentación histórica y registrar migración.

## Pruebas y aceptación

Mismo documento consumido por búsqueda y solicitud con mismo fragmento/versión y una sola extracción. Dos solicitudes comparten documento; múltiples gabinetes; solicitud con documento listo y otro pendiente/excluido; cambio de archivo durante indexación; permiso revocado; evento tardío de versión anterior; Office y OCR. Prueba HTTP/tool real del contexto y límites, sin motor llamado desde lectura. No cerrar con adapter vacío o solo mocks.
