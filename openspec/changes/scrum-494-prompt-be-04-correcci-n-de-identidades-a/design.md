## Context

- Jira issue key: SCRUM-494
- Jira summary: Prompt BE-04 — Corrección de identidades al copiar datos
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-494

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-838dbb46e5b35258aa91798a0277327b Fuente: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-04-identidades-copiar-datos.md <!-- opsxj: {"dependsOn":["Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md","Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-02-consultas-consulta-previa.md"]} -->

# Prompt BE-04 — Corrección de identidades al copiar datos

Fecha: 2026-11-06. Estado: prompt de implementación preparado, pendiente de ejecución y con dependencias/verificaciones indicadas. Su redacción no acredita implementación ni pruebas de aceptación. Leer el [índice y reglas de coordinación](../README.md) y las fuentes obligatorias de este archivo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador senior .NET. Trabaja en los repositorios backend realmente afectados: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api, MiApp.Repository, MiApp.Services, MiApp.DTOs y MiApp.Models bajo el mismo directorio padre. El coordinador y sus pruebas/documentación están en D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore. Inspeccionar instrucciones y estado de cada checkout antes de editar; usar los repositorios solo para la responsabilidad de este prompt.

## OBJETIVO

Corregir la preparación de copia para que nombre, rol e ID de remitente y destinatario correspondan al documento origen, evitando IDs cruzados por nombres físicos históricos.

## ALCANCE

Modificar funciones C# del preview existente de copiar datos y su resolución de referencias. Mantenerlo de lectura. Coordinar valores de referencia con FE-04; no cambiar el contrato público del detalle o alta.

## FUENTES Y DEPENDENCIAS

Depende de [BE-01](BE-01-resolucion-documental-compartida.md) y del origen documental corregido de [BE-02](BE-02-consultas-consulta-previa.md). Coordinar contrato de referencias y cuerpos reales con [FE-04](../Frontend/FE-04-referencias-copiar-datos.md).

Leer la [exploración, sección 6.5](../../Exploracion/01-Exploracion-Consolidada.md) y sus evidencias diagnósticas. Revisar antecedentes SCRUM-391 y SCRUM-485 enlazados allí, sin convertir sus pruebas históricas ni el arnés sintético en aceptación de la corrección.

Inspeccionar ActionRepository.GetReferenciasEspecialesOrigenAsync, ActionService.EnrichReferenciasEspecialesAsync y BuildCampoMapping; RegistroPlantillaBuilder, CamposRadicacionRequestMap, RemitDestInternoR y validadores existentes. Inspeccionar también la whitelist y normalización de referencias de React en lectura.

## DEFECTO Y GARANTÍAS

En el alta entrante inspeccionada, Destinatario_Externo_id_Dest_Ext guarda el destinatario interno y Remit_Dest_Interno_id_Remit_Dest_Int el remitente externo. La lectura de copia los interpreta por sus nombres aparentes y asigna roles opuestos. Acreditar esta correspondencia contra configuración, escritor y datos autorizados de cada plantilla/dirección; no generalizar una inversión universal a saliente.

El nombre llega del detalle y la referencia por otra lectura. Que un número exista como interno activo no acredita que sea el destinatario del documento: puede coincidir con el ID de un tercero externo. No inferir IDs desde etiquetas ni usar igualdad textual del nombre como única prueba de identidad.

## TAREAS

1. Construir una matriz de origen semántico por rol, dirección, plantilla y columna real, contrastada con escritor y fixture autorizado; registrar las excepciones históricas reales.
2. Adoptar resolución de tabla/documento de BE-01/02; corregir el origen de IdTerceroExterno e IdRemitenteInterno o sus equivalentes internos sin renombrar columnas históricas.
3. Validar pertenencia/estado de la referencia correcta y distinguir ausencia/inactividad de fallos de proveedor; no convertir un fallo técnico en ausencia compatible.
4. Revisar rol, tipo, Referencia.Id y NombreCampoIdDestino de forma conjunta con FE-04. Las listas permitidas actuales de React rechazan otras combinaciones: no cambiar un valor sin acordar compatibilidad, muestras y pruebas.
5. Conservar estructura, casing, campos y semántica de preview/confirmación existentes; referencia opcional aditiva y su omisión compatible. Si se requiere una variación explícita, diseñarla y demostrar compatibilidad antes de aprobarla.
6. Definir el tratamiento seguro de nombre sin referencia válida, evitando que un ID anterior quede asociado al nuevo texto. Mantener la API de lectura: no escribir documentos ni crear terceros.
7. Entregar muestras HTTP sanitizadas a FE-04 y registrar commits de fuente realmente revisados.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Pruebas BE-12, BE-18 y BE-19: documento en otra tabla, ID interno y externo diferentes, mismo número existente en ambos dominios y activo como otra persona, referencia ausente/inactiva, IDs corruptos y falta de esquema/configuración. Verificar tanto remitente como destinatario y las direcciones realmente soportadas.

Observar almacenamiento → preview HTTP → normalización React → selector → request del alta con FE-04. Construir las expectativas desde la semántica del escritor y la identidad autorizada, no desde la misma lectura defectuosa. Adaptar los tests de servicio/repositorio y el arnés que actualmente repiten esa suposición, conservando evidencias anteriores.

El diagnóstico previo ejecutó módulos React y una proyección leída del código; no ejecutó el servicio C# ni base de datos. La aceptación requiere evidencia nueva de la solución, con respuesta HTTP real y fixtures controlados. No reparar por SQL registros históricos como parte de esta corrección.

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

Tipo: API existente. Alcance: POST /api/radicacion/consulta-previa/copiar-datos, sus referencias opcionales y errores de resolución/validación. Acreditar compatibilidad de forma, valores, omisión de referencia, message, códigos y estados.

Antes de implementar, inspeccionar contrato HTTP serializado, consumidores, serializadores, resolución de HTTP status y puntos donde se pierde la causa. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory, diagnóstico y logging existentes cuando sean compatibles; comprobar la fábrica actual que concatena diagnóstico en message y no copiar ese comportamiento al contrato nuevo.

ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con etapa Stage, operación Operation, código técnico TechnicalCode y detalle TechnicalDetail disponibles. Separar errors[].Code estable, errors[].UserMessage funcional y diagnóstico técnico; conservar el significado de message y meta.RequestId. Usar meta.Metadata o identificar un contrato existente equivalente con evidencia; no inventar causas desconocidas.

ERR-03: Preservar causa y cadena interna entre repositorio, servicio y frontera HTTP, incluido un resultado fallido Success=false sin excepción. Distinguir la causa principal de fallos secundarios de rollback, compensación, limpieza o logging; no sustituirla por un mensaje genérico ni silenciar esos fallos.

ERR-04: Exigir sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta. Preferir descripciones controladas cuando no se garantice limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco mediante excepciones crudas.

ERR-06: Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend verificado y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados de APIs existentes. Exigir evidencia y pruebas de compatibilidad; identificar diagnóstico alternativo equivalente si ya existe. Una corrección interna no autoriza migración general de contratos.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Incluir respuesta HTTP serializada, causa conocida/desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización antes de truncado y correlación con logs en Production. Usar dobles controlados para inducir fallos sin afectar servicios compartidos; probar también persistencia real con fixtures autorizados cuando el alcance lo requiera.

Registrar evidencia ejecutada por ERR-01..08 en architecture-review.json.apiErrorReview conforme a la norma: explicación por requisito, referencias y hashes vigentes de código/pruebas/resultado, comando real, resultado y commits revisados. Declarar scope según el delta real, sin marcar passed con pendientes ni atribuir ejecución a ejemplos. Para la API nueva usar new_api; para cambios de contratos/errores existentes, existing_api_errors. Solo justificar not_applicable cuando el delta real no afecte esas fronteras. Trasladar estas obligaciones y rutas de evidencia a cada repo hermano. OPSXJ-MANAGED-END:opsxj-prompt-838dbb46e5b35258aa91798a0277327b

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-494-prompt-be-04-correcci-n-de-identidades-a.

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