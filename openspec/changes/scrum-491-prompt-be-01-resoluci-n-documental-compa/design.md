## Context

- Jira issue key: SCRUM-491
- Jira summary: Prompt BE-01 — Resolución documental compartida
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-491

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-169f72b88a3229dde586c022d2bb80b3 Fuente: Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-01-resolucion-documental-compartida.md <!-- opsxj: {"dependsOn":["SCRUM-496"]} -->

# Prompt BE-01 — Resolución documental compartida

Fecha: 2026-11-06. Estado: prompt de implementación preparado, pendiente de ejecución y con dependencias/verificaciones indicadas. Su redacción no acredita implementación ni pruebas de aceptación. Leer el [índice y reglas de coordinación](../README.md) y las fuentes obligatorias de este archivo.

## ROL ESPERADO

Actúa como arquitecto y desarrollador senior .NET. Trabaja en los repositorios backend realmente afectados: D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api, MiApp.Repository, MiApp.Services, MiApp.DTOs y MiApp.Models bajo el mismo directorio padre. El coordinador y sus pruebas/documentación están en D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore. Inspeccionar instrucciones y estado de cada checkout antes de editar; usar los repositorios solo para la responsabilidad de este prompt.

## OBJETIVO

Implementar una capacidad interna reutilizable que resuelva la tabla de una plantilla por ID explícito y contraste la identidad de un documento existente en su contexto autenticado, conservando las garantías de lectura y transacción de sus consumidores. La selección operativa reutiliza el selector compartido entregado por BE-06 (SCRUM-496).

## ALCANCE

Crear o modificar funciones C# internas de resolución en MiApp.Repository/MiApp.Services y los contratos internos/DI necesarios. No crear endpoint público ni implementar en este prompt las consultas, acciones o autocomplete que corresponden a BE-02..05.

BE-06 (SCRUM-496) entrega el selector único de plantilla predeterminada por dirección y la adaptación de sus diez servicios consumidores. BE-01 (SCRUM-491) consume su contrato interno cuando requiere selección operativa y concentra su implementación en tabla, pertenencia e identidad documental explícita e histórica.

## FUENTES Y DEPENDENCIAS

Leer la [exploración, secciones 6 y 7](../../Exploracion/01-Exploracion-Consolidada.md) y el [contrato de autocomplete](../../Exploracion/02-Contrato-Autocomplete-Radicados.md). Este prompt habilita [BE-02](BE-02-consultas-consulta-previa.md), [BE-03](BE-03-anexar-y-relacionar.md), [BE-04](BE-04-identidades-copiar-datos.md) y [BE-05](BE-05-autocomplete-radicados.md). Compartir la capacidad y sus garantías; no exigir acoplamiento a la clase concreta del alta.

Orden de ejecución acordado con el usuario el 2026-11-11. Primero [BE-06](BE-06-correccion-plantilla-predeterminada.md), SCRUM-496; después BE-01, SCRUM-491. Adoptar el contrato interno, DI, diagnóstico y garantías transaccionales del selector entregado antes de cerrar la integración de BE-01.

Inspeccionar repos hermanos desde el coordinador: MiApp.Repository/Repositorio/Radicador/Tramite/ConsultaRadicadosRelacionados.cs, PlantillaRadicado/SystemPlantillaRadicadoR.cs y ConsultaPrevia; MiApp.Services/Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs; DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs. Contrastar el registro general y la configuración real; las rutas son puntos iniciales, no sustituyen buscar consumidores actuales.

## DECISIONES Y GARANTÍAS

- El ID seleccionado procede de plantilla.IdPlantillaRadicado en React. Backend lo valida en el contexto autenticado y resuelve la tabla desde configuración backend. Mantener separado nombre físico de tabla y nombre visible.
- La configuración validada determina la tabla de la plantilla. Si una referencia del registro general discrepa, rechazar la inconsistencia; cualquier excepción histórica legítima debe acreditarse y documentarse expresamente. No elegir silenciosamente una fuente por conveniencia.
- Separar resolución de plantilla/tabla y resolución de documento existente. El autocomplete buscará en una sola tabla/plantilla; no imponer una consulta al registro general por cada sugerencia.
- Validar pertenencia de tabla a plantilla y contexto además de su sintaxis SQL. Identificadores SQL salen de metadata validada; valores se parametrizan. No aceptar nombres SQL/alias desde el cliente ni usar rad_gestion por defecto.
- Contrastar consecutivo completo, ID documental e ID de plantilla. Distinguir ausencia, ambigüedad, referencia huérfana, IDs cruzados, tabla/esquema incompatibles y fallo técnico. No reparar IDs contradictorios ni devolver el primer duplicado.
- Cuando un consumidor opere dentro de transacción, respetar su conexión y transacción y los bloqueos aplicables. No abrir una conexión independiente que invalide la revalidación Q04 del alta. Las lecturas del autocomplete no necesitan bloqueos de escritura.
- Aplicar la política aprobada de la exploración 7.1: system_plantilla_radicado.Tipo_Plantilla distingue RADICACION ENTRANTE y RADICACION SALIENTE; Estado_Plantilla=1 identifica activas y util_default_radicado=1 la predeterminada. Contrastar los valores del entorno con el modelo y TipologiasDocumentalesDireccion.TryParse. No usar Tipo_radicado_plantilla, interna/externa o el nombre de una tabla como sustitutos.
- Separar selección operativa y resolución histórica. BE-06 implementa la selección de única activa por dirección, coherente con la marca default, y sus rechazos por cero activas, duplicidad, dirección, estado y marca. BE-01 reutiliza ese selector mediante su contrato interno, conserva la conexión/transacción del llamador y comprueba la propagación de sus resultados. La pertenencia e identidad del ID explícito se contrastan con la plantilla persistida; documentos históricos de plantillas inactivas conservan su resolución según reglas existentes. Mantener el idPlantilla seleccionado y la identidad documental durante ese contraste.
- Preservar los contratos HTTP de las APIs existentes; adoptar esta política mediante cambios exclusivamente backend. Prohibido agregar tipoPlantilla, tipo u otro parámetro público, tanto requerido como no requerido, o modificar DTOs públicos para propagarlo. La dirección puede ser parámetro interno de servicio/repositorio cuando backend la obtenga de identidad, trámite, plantilla persistida o contexto funcional comprobado. Documentar la fuente real por consumidor; no asumir entrante, deducirla de modalidad/módulo ni usar el nombre de una ruta genérica como evidencia. Si falta información inequívoca, registrar ese consumidor pendiente y su impedimento concreto; no declarar corrección completa ni tratar una entrante y una saliente válidas como duplicidad del mismo tipo. El tipo ya diseñado para la API nueva de autocomplete conserva su alcance propio.
- Entregar esta garantía compartida a sus consumidores; la migración de alta, pendientes y mantenimiento administrativo de configuración requiere alcance propio y no se agrega incidentalmente a este prompt. No reparar datos reales desde las lecturas. Documentar que el mantenimiento de activación debe preservar exclusividad de forma atómica y resistente a concurrencia.
- Mantener la misma habilitación documental de Consulta Previa, los claims/contextos existentes y la revalidación final del alta.

Aclaración funcional del usuario: el destino es entrante y saliente, pero el flujo saliente aún carece de implementación. Para adoptar la política en el flujo entrante actual, su servicio puede aportar Entrante como contexto interno explícito de operación, conservando los requests existentes; registrar ese ámbito por consumidor y comprobar compatibilidad. Mantener el resolver compartido parametrizado internamente para ambas direcciones, sin fijar Entrante globalmente ni tratar una activa por cada tipo como duplicidad. Donde exista identidad de documento/trámite, contrastar la plantilla persistida y las reglas históricas antes de aplicar una selección operativa. La integración futura saliente requiere acreditar su fuente de dirección antes de reutilizar rutas genéricas; no crear código saliente ni parámetros HTTP nuevos como parte de este alcance. La aclaración funcional no sustituye inspeccionar consumidores.

## TAREAS

1. Inventariar configuración, resolución de identidad, consumidores y operaciones transaccionales existentes; identificar qué se reutiliza y qué requiere una abstracción interna.
2. Documentar entradas, salidas, motivos de rechazo y propiedad de conexión/transacción antes de implementar.
3. Implementar el resolver de tabla e identidad con mínima infraestructura adicional, cancelación y propagación de causa. Reutilizar el contrato del selector de BE-06 para selección operativa; la lógica de cardinalidad/default pertenece a ese selector único.
4. Registrar DI y contratos internos con consumidores de prueba representativos; entregar instrucciones de adopción a BE-02..05.
5. Comprobar que el alta mantiene prevalidación y revalidación transaccional existentes. Si se requiere cambiarlo, justificar el delta y ejecutar su regresión; no migrarlo de forma incidental.

## PRUEBAS OBLIGATORIAS Y CRITERIOS DE ACEPTACIÓN

Verificar dos plantillas con tablas distintas y dos que compartan tabla; restricciones por plantilla/contexto; nombres SQL malformados o pertenecientes a otra plantilla; registro general/configuración discrepantes; ausencia y referencia huérfana; duplicidad/ambigüedad; IDs cruzados; cancelación; fallo de proveedor y de limpieza. Usar esquemas y fixtures autorizados, sin mutar referencias históricas.

Observar que conexión/transacción del llamador se conservan y que los bloqueos/revalidación Q04 no se debilitan. Las pruebas deben contrastar destino real de consultas y parámetros, no esperar siempre rad_gestion. Relacionar con Pruebas BE-02, BE-10, BE-14 y BE-17 de la matriz de exploración; esos IDs son pruebas, no prompts.

Entregar contrato interno, evidencia de la fuente de tabla/dirección y resultados por garantía. El resolver aislado no certifica los endpoints: coordinar pruebas HTTP al integrarse en sus consumidores.

Verificar mediante integración con el selector entregado por BE-06 una activa por cada dirección; cero y dos activas del mismo tipo; dos activas con una sola marca default; default inactiva; activa sin marca y selección incompatible. BE-01 acredita la reutilización y propagación del contrato, y la resolución histórica de plantilla inactiva. Mantener fixtures de tablas distintas/compartidas compatibles con la política y usar las configuraciones inválidas como casos de rechazo. La exclusividad concurrente al mantener configuración se verifica en su implementación propia, sin declarar cubierta esa administración por pruebas del resolver.

Al integrar consumidores existentes, verificar contratos HTTP sin parámetros nuevos, muestras fieles de sus requests actuales, respuestas serializadas y comportamiento del consumidor. Identificar qué APIs tienen una fuente interna de dirección acreditada y cuáles siguen pendientes. Conservar diagnóstico y compatibilidad según ERR-01..08; las pruebas del resolver aislado no acreditan integración React ni autorizan cambios de contrato.

Con una activa entrante y una activa saliente configuradas, probar la integración con el selector de BE-06 y que el consumidor entrante obtiene la entrante mediante contexto interno, sin recibir tipo desde HTTP. Verificar separadamente el consumo interno saliente con fixtures; esa prueba no acredita un flujo saliente implementado. Conservar las pruebas de identidad documental/trámite y de históricos sin sustituir sus IDs por la default actual.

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

Tipo: API existente. Alcance: resolución interna utilizada por APIs existentes, con propagación de resultados y causas hasta sus fronteras. No crear API nueva. Acreditar el efecto real en consumidores y la aplicabilidad de apiErrorReview; no usar el carácter interno del resolver para omitir pruebas de propagación cuando se integren errores nuevos.

Antes de implementar, inspeccionar contrato HTTP serializado, consumidores, serializadores, resolución de HTTP status y puntos donde se pierde la causa. Reutilizar ErrorCatalog/ErrorDescriptor/ErrorResponseFactory, diagnóstico y logging existentes cuando sean compatibles; comprobar la fábrica actual que concatena diagnóstico en message y no copiar ese comportamiento al contrato nuevo.

ERR-01/02: Publicar en respuesta HTTP diagnóstico sanitizado con etapa Stage, operación Operation, código técnico TechnicalCode y detalle TechnicalDetail disponibles. Separar errors[].Code estable, errors[].UserMessage funcional y diagnóstico técnico; conservar el significado de message y meta.RequestId. Usar meta.Metadata o identificar un contrato existente equivalente con evidencia; no inventar causas desconocidas.

ERR-03: Preservar causa y cadena interna entre repositorio, servicio y frontera HTTP, incluido un resultado fallido Success=false sin excepción. Distinguir la causa principal de fallos secundarios de rollback, compensación, limpieza o logging; no sustituirla por un mensaje genérico ni silenciar esos fallos.

ERR-04: Exigir sanitización antes de truncar. Prohibir ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces y datos personales/documentales en respuesta. Preferir descripciones controladas cuando no se garantice limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por requestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible, tampoco mediante excepciones crudas.

ERR-06: Mantener diagnóstico público seguro disponible en Production y visible en Network sin depender de stdout, Development o páginas de excepción. Console requiere comportamiento frontend verificado y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados de APIs existentes. Exigir evidencia y pruebas de compatibilidad; identificar diagnóstico alternativo equivalente si ya existe. Una corrección interna no autoriza migración general de contratos.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación, compatibilidad y correlación observable. Incluir respuesta HTTP serializada, causa conocida/desconocida, resultado fallido sin excepción, fallos secundarios cuando apliquen, sanitización antes de truncado y correlación con logs en Production. Usar dobles controlados para inducir fallos sin afectar servicios compartidos; probar también persistencia real con fixtures autorizados cuando el alcance lo requiera.

Registrar evidencia ejecutada por ERR-01..08 en architecture-review.json.apiErrorReview conforme a la norma: explicación por requisito, referencias y hashes vigentes de código/pruebas/resultado, comando real, resultado y commits revisados. Declarar scope según el delta real, sin marcar passed con pendientes ni atribuir ejecución a ejemplos. Para la API nueva usar new_api; para cambios de contratos/errores existentes, existing_api_errors. Solo justificar not_applicable cuando el delta real no afecte esas fronteras. Trasladar estas obligaciones y rutas de evidencia a cada repo hermano. OPSXJ-MANAGED-END:opsxj-prompt-169f72b88a3229dde586c022d2bb80b3

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-491-prompt-be-01-resoluci-n-documental-compa.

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