# Traspaso de implementación — SCRUM-492

## OBJETIVO

Modificar funciones C# de producción de Consulta Previa para adoptar SCRUM-491 en query/COUNT, detalle y autocomplete de campos, conservando contratos públicos y diagnóstico seguro. Este documento es una instrucción de trabajo; no acredita código ni pruebas.

## ALCANCE

Implementar design.md D-01..13 y specs RQ-01..13 del cambio activo SCRUM-492. Seguir tasks.md atómico y los deltas de jira-scrum-352/406. Preparar checkouts propios; no incorporar configuraciones ni cambios ajenos. No modificar React, identidades especiales al copiar, escrituras de anexar/relacionar ni endpoint BE-05. Interfaz/implementación nueva en el mismo archivo, rutas canónicas; DapperCrudEngine/QueryOptions para lecturas compatibles, sin EF. DI en extensión modular, no registros individuales en Program.cs.

Ampliación D-13/RQ-13: los dos select publicados usan el catálogo existente por alias/plantilla/campo, Value=ID como string y Label=descripción. Se agrupan descripciones equivalentes con menor ID estable y se conservan internamente IDs/textos para filtros parametrizados. Rechazar ambigüedades; no transformar fallos de catálogo en éxito vacío ni habilitar otros comportamientos indiscriminadamente. Models contiene registros/grupos/representaciones internas; Repository agrega CatalogoSeleccionConsultaPreviaRepository en Estructura; Services comparte SeleccionConsultaPreviaService en Fields y lo utiliza desde Estructura/Query; API registra ambos en la extensión modular.

En estos cuatro repos aplicar explícitamente [AGENTS](../../../../../AGENTS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), sin asumir herencia. La causa del catálogo se conserva hasta HTTP; miembros nuevos/modificados necesitan XML útil y revisión semántica vigente. Evidencia previa: 03-Verificacion-Selects-Reales.md; regresión controlada: Evidencias/regresion-selects-controlada.json; ejecución real corregida: Tools/e2e-agent/run-scrum492-selects-real.cjs --live --current-test-db y Evidencias/aceptacion-selects-reales.json cuando exista. La matriz HTTP Production controlada pasó 32 casos; la aceptación frontend está pendiente de un trabajo separado; la corrección experimental fue revertida. Ver Evidencias/http-production-selects-controlado.json y react-selects-intentos.json; no confundir los alcances. Commits locales de selección para preparar aceptación: Models dc8c5b3db42f60d1450e83b13cafa687e521ed8d; Repository 5cf65b1082de32dff4b77e2a9899736c778af116; Services b8434f2bf700089bf608c73d8491cfa699a9bf73; API 5d8eb15923b3345ce9f5203a3b66a74c42071671. Renovar hashes/evidencia si cambia la unidad.

## REPOS Y CONTRATOS CONCRETOS

| Repo | Ruta de implementación | Base integrada SCRUM-491 | Evidencia a producir |
|---|---|---|---|
| MiApp.Models | Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs | 1a80d27c5557cd86835118de50b6664bae217c2f | Contexto interno aditivo, sin DTO/JSON nuevo |
| MiApp.Repository | Repositorio/Radicador/ConsultaPrevia/Query, Autocomplete y propagación Estructura | 911bf0769b699fc77e233fdc1047ac3f704e4068 | Fuente/predicados/identidad/esquema y Cause preservada |
| MiApp.Services | Service/Radicacion/ConsultaPrevia/Query, Detalle, Autocomplete y Errors | 7bbae5d87c6f07a1429c6ae7f8a040ebd29620cc | Adopción real, mapeo compatible y diagnóstico seguro |
| DocuArchi.Api | Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs; Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs | d65dd09c4115fb076ade777ebe71a2e915445843 | HTTP serializado Production, claims/status y DI |

Las bases son antecedentes, no los commits de implementación a aprobar. Registrar SHA finales de cada repo y hashes de código/prueba/resultado ejecutados en architecture-review.json del cambio. Las normas enlazadas más abajo son obligatorias explícitamente para cada uno de estos cuatro repos; leer también sus instrucciones propias, ya que AGENTS del coordinador no se hereda.

Mantener POST /api/radicacion/consulta-previa/query; GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=...; POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete. Conservar AppResponses y Campos como lista PascalCase, autorización/claims/política JSON; no reescribir API para compensar el mapper React. Validar rangos long/int y límite público 60 sin truncado; resolver discrepancias reales antes de aceptar.

Obtener tabla/dirección del ID explícito en el contexto autenticado; no modalidad como dirección, tabla del cliente ni fallback fijo. Detalle usa identidad persistida contrastada sin query previo. Query y COUNT comparten predicados/fuente; autocomplete conserva su configuración y no resuelve índice por sugerencia. Una columna incompatible o fallo de dependencia no se oculta como vacío/campo no autorizado.

## ACEPTACIÓN REAL Y EVIDENCIA

Primero checkpoint development y baseline, después unidad implementada y recibo renovado. API completa Production/JWT real/MySQL local, sin Docker. Reutilizar runners existentes corrigiendo sus supuestos de descubrimiento; oráculo SQL independiente. Ejecutar cada operación con resultados sanitizados visibles, registrar estado documental antes/después y detener el host propio. Sin alteración histórica ni escrituras de acciones por defecto. Un escenario real obligatorio faltante impide declarar cierre. Dobles sólo para fallos controlados, identificados separadamente; no sustituir E2E por TestServer.

Evidencia propia en Docs/Architecture/Radicacion/Core/SCRUM-492-consultas-consulta-previa/Evidencias/. Construir inventario/casos/diagramas reales y ejecutar DOC local al cierre, sin jobs CI nuevos. architecture-review.json.apiErrorReview deberá registrar scope existing_api_errors y los ocho requisitos ERR con evidencias ejecutadas y hashes vigentes; LEG requiere codeReadabilityReview por miembro/hash. No aprobar con prompt-review o build únicamente.

## NORMAS EXPLÍCITAS POR REPO HERMANO

Aplicar [AGENTS](../../../../../AGENTS.md), [LEG](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) en cada traspaso a los cuatro repos de la tabla. Las referencias en el bloque histórico siguiente se resuelven desde su fuente BE-02; estos enlaces relativos son los vigentes desde esta carpeta.

## Instrucciones completas de BE-02 con referencias resueltas

<!-- opsxj: {"dependsOn":["Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md"]} -->

# Prompt BE-02 — Corrección de consultas de Consulta Previa

Fecha: 2026-11-06. Estado: prompt de implementación preparado, pendiente de ejecución y con dependencias/verificaciones indicadas. Su redacción no acredita implementación ni pruebas de aceptación. Leer el [índice y reglas de coordinación](../AutocompleteRadicadosYDetalleDocumental/prompt/README.md) y las fuentes obligatorias de este archivo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador senior .NET. Trabaja en los repositorios backend realmente afectados: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api, MiApp.Repository, MiApp.Services, MiApp.DTOs y MiApp.Models bajo el mismo directorio padre. El coordinador y sus pruebas/documentación están en D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore. Inspeccionar instrucciones y estado de cada checkout antes de editar; usar los repositorios solo para la responsabilidad de este prompt.

## OBJETIVO

Corregir listado, conteo, detalle y autocomplete de campos para usar la tabla documental de la plantilla y la dirección acreditada, conservando contratos y consumidores existentes.

## ALCANCE

Modificar funciones C# de consulta y composición de Consulta Previa. Adoptar la resolución de BE-01. Este prompt no crea el autocomplete de radicados ni corrige escrituras de anexar/relacionar o identidades especiales de copia.

## FUENTES Y DEPENDENCIAS

Depende de [BE-01](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md). Leer la [exploración, secciones 5, 6 y 8](../AutocompleteRadicadosYDetalleDocumental/Exploracion/01-Exploracion-Consolidada.md). Entrega el detalle corregido que consumen [FE-03](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-03-detalle-radicado.md) y el origen documental de [BE-04](../AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-04-identidades-copiar-datos.md).

Inspeccionar ConsultaPreviaRadicadoController.cs en DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia; repositorios Query/ConsultaPreviaRadicadoRepository.cs, Autocomplete/ConsultaPreviaRadicadoAutocompleteRepository.cs y Estructura dentro de MiApp.Repository/Repositorio/Radicador/ConsultaPrevia; servicios Query, Detalle, Estructura y Autocomplete dentro de MiApp.Services/Service/Radicacion/ConsultaPrevia; DTOs y pruebas ConsultaPreviaRadicadoServiceTests.cs del coordinador.

## OPERACIONES Y CONTRATOS QUE SE CONSERVAN

- POST /api/radicacion/consulta-previa/query: resultados y COUNT deben usar idéntica resolución, filtros y alcance.
- GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=...: mantener ruta, parámetros y forma pública.
- POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete: mantener semántica de valores distintos/configuración de campos; no convertirlo en el endpoint nuevo de BE-05.

El detalle serializa Campos en PascalCase como lista, con NombreCampo, NombreCanonico, Etiqueta, Valor, TipoDato, Orden, Destacado y Visible. Conservar esos nombres y sus tipos, y PropertyNamingPolicy=null global. El asunto ya integra los campos fijos visibles; no declarar un defecto de ocultación no demostrado ni exponer campos ocultos para satisfacer al frontend.

## TAREAS

1. Capturar baseline HTTP sanitizado de contratos y errores con entorno/fixtures autorizados, e inventariar consumidores React y uso interno desde CopiarDatosAsync.
2. Adoptar el resolver de plantilla y documento, retirando la tabla fija de resultados, COUNT, detalle y valores distintos.
3. Sustituir el filtro erróneo que equipara entrante/saliente con Tipo_radicado_plantilla por la fuente real acreditada en BE-01. No usar TipoRadicado interna/externa como alternativa.
4. Conservar whitelist de campos, filtros/sort parametrizados y visibilidad; contrastar proyecciones con el esquema real, sin omitir errores de columna como valores vacíos.
5. Mantener coherencia de totales/paginación, identificación del documento y campos del detalle; no alterar nombres o formato de respuestas para compensar errores de los mappers React.
6. Propagar errores de resolver/proveedor sin perder causa, conservar clasificación y diagnóstico equivalente seguro en las fronteras existentes.
7. Entregar cuerpos HTTP reales y compatibilidad a FE-03 y BE-04.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Probar tablas distintas y compartidas, filtro por plantilla, búsqueda/filtros/sort/paginación, coherencia resultados/COUNT y detalle por consecutivo e IDs. Incluir documentos Nuevo, Anexo y Relacionado de la misma dirección: la modalidad no debe excluirlos por un filtro equivocado.

Verificar que copiar datos puede recuperar detalle desde otra tabla sin exigir un query previo, y que el autocomplete de campos sigue dependiendo de su configuración propia. Mantener Pruebas BE-09..12 y BE-17 según su operación; la independencia del autocomplete nuevo se demuestra además en BE-05.

Actualizar las pruebas que esperan siempre rad_gestion, conservando sus garantías de parámetros y whitelist y contrastando resoluciones diferentes. Acreditar contrato HTTP serializado y errores compatibles con baseline; no crear una segunda API de detalle. Si aparecen longitudes incompatibles entre identidades del alcance y límite actual del detalle, registrar y resolver explícitamente la discrepancia antes de aceptar la integración.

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

LEG-NORMA: Aplicar [LEG-01 a LEG-08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), fuente Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md.
LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.
LEG-ALCANCE: Aplicar a funciones C# de producción nuevas y modificadas, públicas y privadas, interfaces y constructores; conservar Async, sin renombrado general del histórico intacto.
LEG-XML: Documentar con XML útil encima de métodos, firmas de interfaces y constructores, incluidos primarios. Exigir summary del propósito, param reales no vacíos y returns significativo cuando corresponde; describir errores y efectos reales.
LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible; mantener XML obligatorio y verificar consumidores antes de cambiar firmas.
LEG-EVIDENCIA: Inspeccionar el código y registrar revisión semántica por miembro y SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita significado ni cumplimiento del código.

## DOCUMENTACIÓN Y ENTREGA

Aplicar [AGENTS del coordinador](../../../../../AGENTS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Incluir estos enlaces y obligaciones explícitamente en cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Services y MiApp.Repository: AGENTS del coordinador no se hereda allí. Leer también sus instrucciones propias y usar las convenciones vigentes.

Cada implementación tendrá carpeta técnica propia identificada por el SCRUM realmente asignado dentro del área correspondiente de Docs, enlazando esta exploración y la documentación previa del componente. El patrón general es Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto; sustituir el marcador por un ticket real, sin inventarlo ni acumular cambios de SCRUM distintos en la carpeta original.

Para documentación-local-policy: v1, contrastar documentación existente con código antes de actualizarla: inventario y firmas reales, cuatro diagramas canónicos y adicionales aplicables, casos de uso, DTOs, autorización y validaciones. Mantener trazabilidad histórica, ejecutar validación documental local según DOC-01..08 y conservar comando, resultado, alcance, exclusiones y evidencia vigente. No añadir tareas a CI ni presentar esa validación como certificación de comportamiento.

Entregar archivos y contratos afectados, decisiones justificadas, pruebas ejecutadas con resultados/omisiones reales, evidencia sanitizada, commits revisados por repositorio y pendientes. No publicar ni modificar Jira como efecto de redactar o ejecutar este prompt; esas acciones requieren su autorización correspondiente. No declarar aprobación por compilación o prompt-review. Un impedimento de entorno se registra y no se transforma en PASS.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API existente. Alcance: query, detalle y autocomplete de campos de Consulta Previa y su propagación de errores de resolución/lectura. Mantener contratos, message, códigos y estados existentes salvo cambio expresamente diseñado y probado.

Antes de implementar, inspeccionar contrato HTTP serializado, consumidores, serializadores, resolución de HTTP status y puntos donde se pierde la causa. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory, diagnóstico y logging existentes cuando sean compatibles; comprobar la fábrica actual que concatena diagnóstico en message y no copiar ese comportamiento al contrato nuevo.

ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con etapa Stage, operación Operation, código técnico TechnicalCode y detalle TechnicalDetail disponibles. Separar errors[].Code estable, errors[].UserMessage funcional y diagnóstico técnico; conservar el significado de message y meta.RequestId. Usar meta.Metadata o identificar un contrato existente equivalente con evidencia; no inventar causas desconocidas.

ERR-03: Preservar causa y cadena interna entre repositorio, servicio y frontera HTTP, incluido un resultado fallido Success=false sin excepción. Distinguir la causa principal de fallos secundarios de rollback, compensación, limpieza o logging; no sustituirla por un mensaje genérico ni silenciar esos fallos.

ERR-04: Exigir sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta. Preferir descripciones controladas cuando no se garantice limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco mediante excepciones crudas.

ERR-06: Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend verificado y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados de APIs existentes. Exigir evidencia y pruebas de compatibilidad; identificar diagnóstico alternativo equivalente si ya existe. Una corrección interna no autoriza migración general de contratos.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Incluir respuesta HTTP serializada, causa conocida/desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización antes de truncado y correlación con logs en Production. Usar dobles controlados para inducir fallos sin afectar servicios compartidos; probar también persistencia real con fixtures autorizados cuando el alcance lo requiera.

Registrar evidencia ejecutada por ERR-01..08 en architecture-review.json.apiErrorReview conforme a la norma: explicación por requisito, referencias y hashes vigentes de código/pruebas/resultado, comando real, resultado y commits revisados. Declarar scope según el delta real, sin marcar passed con pendientes ni atribuir ejecución a ejemplos. Para la API nueva usar new_api; para cambios de contratos/errores existentes, existing_api_errors. Solo justificar not_applicable cuando el delta real no afecte esas fronteras. Trasladar estas obligaciones y rutas de evidencia a cada repo hermano.

Revisión posterior: API 693f5e26a7e75d20b0047475415b573363ff8bbf corrige únicamente el XML del detalle directo; el snapshot de aceptación real previo permanece histórico. Evidencia LEG por 67 miembros: Evidencias/revision-legibilidad.json. Regresión focal actual: 161/161, con 32 casos HTTP Production controlados. Antes de volver a iniciar un host real, renovar el recibo development para la unidad actual.

React: no ejecutar cambios desde este traspaso backend. [FE-06 preparado](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md), pendiente de un trabajo frontend propio; la reversión se acredita en Evidencias/reversion-react.json.
