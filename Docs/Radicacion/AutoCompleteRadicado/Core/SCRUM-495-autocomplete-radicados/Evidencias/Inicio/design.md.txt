## Context

- Jira issue key: SCRUM-495
- Jira summary: Prompt BE-05 — API nueva de autocomplete, contrato y errores
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-495

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-db2a0c800b82171585d4e0576ff7c107 Fuente: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-05-autocomplete-radicados.md <!-- opsxj: {"dependsOn":["Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md"]} -->

# Prompt BE-05 — API nueva de autocomplete, contrato y errores

Fecha: 2026-11-06. Estado: prompt de implementación preparado, pendiente de ejecución y con dependencias/verificaciones indicadas. Su redacción no acredita implementación ni pruebas de aceptación. Leer el [índice y reglas de coordinación](../README.md) y las fuentes obligatorias de este archivo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador senior .NET. Trabaja en los repositorios backend realmente afectados: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api, MiApp.Repository, MiApp.Services, MiApp.DTOs y MiApp.Models bajo el mismo directorio padre. El coordinador y sus pruebas/documentación están en D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore. Inspeccionar instrucciones y estado de cada checkout antes de editar; usar los repositorios solo para la responsabilidad de este prompt.

## OBJETIVO

Crear una API de lectura independiente para buscar por consecutivo en la plantilla seleccionada y devolver identidades documentales y contexto reconocible, con su contrato y errores completos.

## ALCANCE

Crear funciones C# de controller, servicio y repositorio propios de búsqueda de radicados, DTOs/modelos y registro DI según convenciones actuales. Este prompt implementa juntos endpoint, contrato, validaciones y errores; no crea un GET de detalle nuevo.

## FUENTES Y DEPENDENCIAS

Reutilizar [BE-01](BE-01-resolucion-documental-compartida.md). Leer íntegro el [contrato v1](../../Exploracion/02-Contrato-Autocomplete-Radicados.md), la [exploración](../../Exploracion/01-Exploracion-Consolidada.md) y la [guía de consumo](../../Exploracion/03-Guia-Integracion-Frontend.md). Entregar contrato implementado a [FE-01](../Frontend/FE-01-integracion-autocomplete.md) y [FE-02](../Frontend/FE-02-presentacion-y-relaciones.md), coordinando garantías con FE-05.

Inspeccionar AppResponses/AppMeta/AppError, Program.cs, autenticación/claims, composición DI, mecanismos de consultas y diagnóstico ya usados. No reutilizar el query de Consulta Previa ni su autocomplete de campos: CONSECUTIVO_RADICADO puede no estar habilitado allí.

## CONTRATO Y REGLAS OBLIGATORIAS

POST /api/radicacion/radicados/autocomplete recibe idPlantilla, texto, tipo y limite opcional. React enviará plantilla.IdPlantillaRadicado; backend valida contexto y resuelve tabla. Consultar exclusivamente esa tabla y filtrar también idPlantilla cuando la tabla sea compartida.

Aplicar trim; texto de 2 a 60 caracteres; limite omitido 10, entero de 1 a 20 y null explícito inválido. Búsqueda literal contiene sobre consecutivo parametrizado, escapando %, _ y escape. Conservar ceros iniciales; no buscar por asunto/remitente. El límite de 60 es del contrato nuevo; verificar que las identidades encontradas sean consultables por el detalle actual, sin truncar consecutivos ni modificar su contrato implícitamente.

tipo es dirección entrante/saliente validada, no interna/externa ni Nuevo/Anexo/Relacionado. Aplicar con BE-01 la política de exploración 7.1: Tipo_Plantilla=RADICACION ENTRANTE/SALIENTE, Estado_Plantilla=1 y coherencia de util_default_radicado=1. Validar una única activa por dirección antes de filtrar la marca; dos activas son inválidas aunque solo una esté marcada default. La seleccionada debe coincidir con la activa válida del tipo solicitado; no sustituir su idPlantilla ni copiar el filtro erróneo de Consulta Previa. La configuración ausente, duplicada o incoherente utiliza el error HTTP 500 RADICADOS_AUTOCOMPLETE_CONFIGURACION_INVALIDA ya definido en v1, con diagnóstico seguro y correlación; no convertirla en items vacíos. Conservar la resolución histórica de documentos en sus consumidores existentes.

Devolver items con idRadicado documental, idPlantilla, radicado, label igual a radicado, tipo, asunto completo, remitente y fechaRadicacion. Campos de contexto ausentes válidamente son null; errores de esquema o proveedor no se ocultan como null. Fecha civil YYYY-MM-DD sin inventar zona ni cambiar el día por UTC. No exponer nombres de tablas como nombre visible de plantilla.

Orden por consecutivo ascendente según comparación del proveedor, desempate por idPlantilla/idRadicado. Obtener limite+1 identidades válidas/únicas y devolver hasta limite con hasMore correcto. Ambigüedad o identidad contradictoria produce error, no parcial silencioso. Vacío es HTTP 200/items vacío/hasMore=false.

## TAREAS

1. Acreditar fuente de dirección, tabla y columnas de contexto de la plantilla; documentar cómo se validan y cómo se distingue ausencia legítima de esquema incompatible.
2. Implementar DTOs nuevos con nombres JSON explícitos según contrato. Reutilizar AppResponses; conservar AppMeta/AppError PascalCase y PropertyNamingPolicy global. No tocar el JSON público del detalle.
3. Implementar controller autenticado con contexto desde claims, requestId, validación/binding consistente y cancelación; no aceptar tabla/alias/columnas del cliente ni inventar políticas por propietario.
4. Implementar servicio/repositorio de lectura propios reutilizando el resolver y acceso a datos existentes; evitar consultas adicionales por item.
5. Implementar catálogo/errores según estados del contrato, causa segura disponible y correlación; conservar tratamiento central de 401/403, cuyo cuerpo no se presupone AppResponses.
6. Registrar DI/OpenAPI según convenciones existentes; entregar muestras HTTP reales de éxito, vacío, validación, inconsistencia, configuración y fallos.
7. Medir plan/coste de contiene con dos caracteres y datos representativos; limitar respuesta no garantiza una consulta barata.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Cubrir las Pruebas BE-01..10, BE-14..17 y FE-03/FE-13 de la exploración según frontera. Mínimos: tablas distintas/compartidas, contexto distinto, extremos de longitud/límite, tipos/binding inválidos, ceros iniciales, comodines literales, coincidencia inicio/medio/final, 0/limite/limite+1 resultados válidos y orden estable.

Ejecutar repetidamente y comprobar ausencia de escrituras, relaciones nuevas o consumo de consecutivos. Verificar independencia cuando el consecutivo no sea filtro consultable de Consulta Previa. Probar respuesta HTTP serializada de todos los campos y null, números enteros seguros, tipos, fecha y correlación Production.

Incluir configuración activa por tipo, ausencia de activa, default inactiva, activa sin marca y dos activas con una o ambas marcadas. Contrastar dirección de la plantilla con tipo solicitado y acreditar que una selección incompatible no consulta otra plantilla. Las configuraciones inválidas deben fallar; los fixtures de dos plantillas en tablas distintas/compartidas se ajustan a la política aprobada.

Entregar el endpoint y su contrato como una sola capacidad verificable. No declarar listo un autocomplete que dependa de tabla fija, errores genéricos sin causa o un detalle incompatible aún sin resolver.

## RESTRICCIONES CRÍTICAS Y ARQUITECTURA

Mantener responsabilidad por capa y rutas canónicas del componente. Para piezas nuevas, usar estos patrones y concretar el dominio/subcarpeta desde el módulo actual antes de editar:

    DocuArchi.Api/Controllers/<Dominio>/<Componente>/
    MiApp.DTOs/DTOs/<Dominio>/<Componente>/
    MiApp.Models/Models/<Dominio>/<Componente>/
    MiApp.Services/Service/<Dominio>/<Componente>/
    MiApp.Repository/Repositorio/<Dominio>/<Componente>/

En esta entrega, las correcciones conservan sus subcarpetas ConsultaPrevia/Query, Detalle, Autocomplete, Estructura y Acciones existentes. La resolución compartida se ubica en una capacidad de Radicación reutilizable, sin acoplarla al controller. El endpoint nuevo usa componentes propios de Radicación/Radicados/Autocomplete según el LayerRoot real; Repository conserva su dominio Radicador existente. No crear archivos de servicio directamente en la raíz ConsultaPrevia.

Cuando el alcance afecte frontera HTTP, conservar [ApiController], [Authorize] y AppResponses<T>, claims, contexto y atributos existentes. El controller debe delegar a service/use case: no SQL ni acceso directo a repositorios; servicios orquestan reglas y repositorios consultan/persisten. Mantener Swagger/OpenAPI conforme a rutas, request, response y estados efectivamente implementados.

Reutilizar DapperCrudEngine + QueryOptions para lecturas y consultas compatibles con el mecanismo existente. Las operaciones transaccionales o de bloqueo que hoy usan conexión/Dapper conservan esa capacidad cuando el engine no la expresa; justificar el caso y mantener parámetros y transacción. No forzar un cambio de motor que debilite Q04. No introducir Entity Framework. Prohibir SQL sensible concatenado con entradas del cliente.

Si hay cambios DI, usar extensión modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs, reutilizando la composición de Consulta Previa cuando corresponda. Program.cs se limita a la llamada de alto nivel builder.Services.Add<Modulo>(builder.Configuration); no agregar registros individuales de servicios allí ni cambiar la política JSON global.

Revalidar fuentes actuales y trabajo ajeno antes de editar. No mutar datos históricos ni ejecutar pruebas de escritura sobre fixtures sin autorización. Usar el mismo contexto autenticado de Consulta Previa y no introducir políticas de propietario por registro.

## DOCUMENTACIÓN TÉCNICA

Ubicar documentación existente y actualizar documentación existente del componente en sus índices/enlaces y contratos afectados, conservando antecedentes y evidencias históricas. El detalle de esta implementación va en su carpeta propia por SCRUM real; no acumular allí otros tickets ni reescribir resultados anteriores como nuevos PASS.

Entregar 01-Resumen.md, 02-Cambios-Tecnicos.md, inventario de funciones con parámetros, retorno y errores, 05-Pruebas.md, 05-Contratos-Api.md y 06-Documento-Tecnico-Frontend.md, o nombres equivalentes explícitamente mapeados si la estructura existente los impone. Documentar DTOs, validación y autorización reales.

Mantener Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md, más diagramas aplicables, con correspondencia a símbolos existentes y evidencia local según DOC. No inventar firmas para cubrir el inventario.

## ENTREGABLE FINAL

Ejecutar build de los proyectos realmente afectados y pruebas unitarias, focales, de contrato HTTP, DI y repositorio según impacto, con comandos y resultados reales. Realizar inventario local E2E en Tools/e2e-agent y decidir el recorrido integrado aplicable con evidencia o justificación de entorno; no ejecutar arneses live por defecto ni declarar E2E por una suite de mocks.

Presentar criterio por criterio qué comportamiento quedó acreditado y con qué prueba/cuerpo HTTP/resultado, así como compatibilidad, commits revisados, limitaciones y pendientes. Esta evidencia complementa los criterios específicos del prompt; un resultado parcial no constituye aceptación completa.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar [LEG-01 a LEG-08](../../../../../Core/REGLA-LEGIBILIDAD-METODOS.md), fuente Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.
LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.
LEG-ALCANCE: Aplicar a funciones C# de producción nuevas y modificadas, públicas y privadas, interfaces y constructores; conservar Async, sin renombrado general del histórico intacto.
LEG-XML: Documentar con XML útil encima de métodos, firmas de interfaces y constructores, incluidos primarios. Exigir summary del propósito, param reales no vacíos y returns significativo cuando corresponde; describir errores y efectos reales.
LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible; mantener XML obligatorio y verificar consumidores antes de cambiar firmas.
LEG-EVIDENCIA: Inspeccionar el código y registrar revisión semántica por miembro y SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita significado ni cumplimiento del código.

## DOCUMENTACIÓN Y ENTREGA

Aplicar [AGENTS del coordinador](../../../../../../../AGENTS.md), [ERR-01..08](../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Incluir estos enlaces y obligaciones explícitamente en cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository: AGENTS del coordinador no se hereda allí. Leer también sus instrucciones propias y usar las convenciones vigentes.

Cada implementación tendrá carpeta técnica propia identificada por el SCRUM realmente asignado dentro del área correspondiente de Docs, enlazando esta exploración y la documentación previa del componente. El patrón general es Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto; sustituir el marcador por un ticket real, sin inventarlo ni acumular cambios de SCRUM distintos en la carpeta original.

Para documentación-local-policy: v1, contrastar documentación existente con código antes de actualizarla: inventario y firmas reales, cuatro diagramas canónicos y adicionales aplicables, casos de uso, DTOs, autorización y validaciones. Mantener trazabilidad histórica, ejecutar validación documental local según DOC-01..08 y conservar comando, resultado, alcance, exclusiones y evidencia vigente. No añadir tareas a CI ni presentar esa validación como certificación de comportamiento.

Entregar archivos y contratos afectados, decisiones justificadas, pruebas ejecutadas con resultados/omisiones reales, evidencia sanitizada, commits revisados por repositorio y pendientes. No publicar ni modificar Jira como efecto de redactar o ejecutar este prompt; esas acciones requieren su autorización correspondiente. No declarar aprobación por compilación o prompt-review. Un impedimento de entorno se registra y no se transforma en PASS.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva. Alcance: POST /api/radicacion/radicados/autocomplete. Implementar el contrato de éxito/vacío/validación/error del documento v1; registrar apiErrorReview.scope=new_api. La corrección de contratos existentes corresponde a sus prompts.

Antes de implementar, inspeccionar contrato HTTP serializado, consumidores, serializadores, resolución de HTTP status y puntos donde se pierde la causa. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory, diagnóstico y logging existentes cuando sean compatibles; comprobar la fábrica actual que concatena diagnóstico en message y no copiar ese comportamiento al contrato nuevo.

ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con etapa Stage, operación Operation, código técnico TechnicalCode y detalle TechnicalDetail disponibles. Separar errors[].Code estable, errors[].UserMessage funcional y diagnóstico técnico; conservar el significado de message y meta.RequestId. Usar meta.Metadata o identificar un contrato existente equivalente con evidencia; no inventar causas desconocidas.

ERR-03: Preservar causa y cadena interna entre repositorio, servicio y frontera HTTP, incluido un resultado fallido Success=false sin excepción. Distinguir la causa principal de fallos secundarios de rollback, compensación, limpieza o logging; no sustituirla por un mensaje genérico ni silenciar esos fallos.

ERR-04: Exigir sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta. Preferir descripciones controladas cuando no se garantice limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco mediante excepciones crudas.

ERR-06: Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend verificado y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados de APIs existentes. Exigir evidencia y pruebas de compatibilidad; identificar diagnóstico alternativo equivalente si ya existe. Una corrección interna no autoriza migración general de contratos.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Incluir respuesta HTTP serializada, causa conocida/desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización antes de truncado y correlación con logs en Production. Usar dobles controlados para inducir fallos sin afectar servicios compartidos; probar también persistencia real con fixtures autorizados cuando el alcance lo requiera.

Registrar evidencia ejecutada por ERR-01..08 en architecture-review.json.apiErrorReview conforme a la norma: explicación por requisito, referencias y hashes vigentes de código/pruebas/resultado, comando real, resultado y commits revisados. Declarar scope según el delta real, sin marcar passed con pendientes ni atribuir ejecución a ejemplos. Para la API nueva usar new_api; para cambios de contratos/errores existentes, existing_api_errors. Solo justificar not_applicable cuando el delta real no afecte esas fronteras. Trasladar estas obligaciones y rutas de evidencia a cada repo hermano. OPSXJ-MANAGED-END:opsxj-prompt-db2a0c800b82171585d4e0576ff7c107

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-495-prompt-be-05-api-nueva-de-autocomplete-c.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |