# 04 — Administración y consulta documental por gabinete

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

Aplicar [LEG-01 a LEG-08](../../Core/REGLA-LEGIBILIDAD-METODOS.md) a métodos C# nuevos o modificados, firmas de interfaces y constructores explícitos/primarios: nombres descriptivos en español con verbo y objeto/finalidad, conservando Async; XML útil en español sobre cada miembro, con summary del comportamiento real, param no vacíos para los parámetros reales y returns del resultado cuando corresponde. Justificar por miembro nombres impuestos por framework, dependencia o contrato compatible; no ordenar un renombrado general histórico. Inspeccionar inventario y código, ejecutar code-readability y registrar revisión semántica por miembro con sourceHash vigente en architecture-review.json.codeReadabilityReview; un control estructural no aprueba significado. Incluir explícitamente AGENTS.md, esta norma, ERR-01..08 y DOC-01..08 en los traspasos a repos hermanos.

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

Backend/API. Prerrequisitos: fases 1–3. Exponer administración de política, estados/reintentos/backfill y consulta de texto por gabinete sobre extracción común. No implementar React ni API de motor OCR separada.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva. Aplicar ERR-01..08 del contrato común. Si se amplían endpoints existentes, documentar adicionalmente compatibilidad y usar el scope apropiado por superficie revisada.

## Trabajo requerido

1. Implementar rutas/DTOs congelados en fase 1 siguiendo Controller -> UseCase/Service -> Repository, autenticación y autorización reales. No añadir operaciones solapadas con endpoints existentes.
2. Administrar valor por base y override por gabinete con rol específico, concurrencia optimista y auditoría antes/después. Separar pausa operativa, reintento de job y backfill; devolver aceptación/identificador para trabajo asíncrono.
3. Consulta requiere gabinete canónico autorizado. Resolver base desde sesión; no aceptar SQL, nombre arbitrario de tabla ni alias libre. Autorización también por documento cuando exista ACL más fina.
4. Búsqueda inicial textual paginada y acotada; elegir estrategia SQL/índice compatible con MySQL real. No prometer búsqueda semántica ni FULLTEXT sobre motor no comprobado. Parámetros y escape de comodines si la semántica es literal; límites para consulta corta/costosa.
5. Aplicar filtros de autorización y versión vigente antes de ranking/paginación/conteos. No filtrar después de traer una página ni revelar coincidencias, conteos o snippets de otro gabinete/documento.
6. Retornar identificador documental público, gabinete permitido, versión de extracción, referencia de fragmento, extracto limitado, archivo lógico/página conocida y disponibilidad. Apertura del original reutiliza visualización autorizada; no devolver rutas o enlaces internos.
7. Disponibilidad distingue pendiente, excluido por política, procesando, listo, parcial, fallido, no soportado y obsoleto con mapeo explícito a DTOs existentes. No marcar documento ausente como cero coincidencias procesadas.
8. API de consulta no dispara OCR al leer; cualquier solicitud de preparación es operación asíncrona explícita sujeta a la misma política.
9. Deshabilitar OCR no elimina acceso a texto ya extraído si sigue vigente y autorizado. Revocar permiso sí impide consulta aunque exista índice. No ofrecer búsqueda general en esta primera entrega.

## Pruebas y aceptación

HTTP serializado/Production: admin autorizado/no autorizado, cruce de bases, mismo id en gabinetes diferentes, ACL por documento, revocación, paginación/conteos sin filtración, inyección y consultas costosas. Verificar errores según norma, estados reales con worker detenido y reintentos duplicados. OpenAPI con ejemplos sanitizados y límites concretos medidos; no resultados de rendimiento inventados.

### Salida del núcleo — SCRUM-453

Antes de integrar consumidores de Solicitud, demostrar el recorrido completo almacenamiento → intención durable → extracción OCR/Office real → consulta HTTP autorizada del texto y sus referencias de versión. Incluir PDF escaneado, PDF textual y DOCX, preservación de originales, ausencia de trabajos duplicados, revocación, aislamiento de base/gabinete y sustitución del conjunto de archivos. Verificar que la lectura de una extracción vigente sigue autorizada con OCR deshabilitado y que ningún GET inicia extracción ni altera intenciones. Ejecutar sobre API en Production y persistencia/proveedores reales con base de prueba aislada; conservar resultados sanitizados y verificar su limpieza. El baseline de SCRUM-452 cubre extracción, no acredita por sí solo las nuevas APIs de SCRUM-453. No diferir estas pruebas hasta SCRUM-455.
