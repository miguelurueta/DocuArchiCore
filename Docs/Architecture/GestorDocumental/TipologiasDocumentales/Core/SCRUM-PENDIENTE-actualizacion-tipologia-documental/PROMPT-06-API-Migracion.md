# Prompt 06 — API de actualización de tipología en Migración

Estado: prompt redactado para revisión; no acredita implementación ni ejecución.
Dependencia: componentes comunes del [Prompt 04](PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md) implementados y validados. Inspeccionar 05 si ya está implementado para no duplicar capacidades ni romperlo.
Decisiones fuente: D-02, D-04 a D-10 y D-12.

## OBJETIVO

Crear la API nueva de actualización de tipología documental en Migración, reutilizando el permiso existente y los componentes comunes del 04. Implementar funciones C# de producción nuevas y modificar solo las funciones necesarias del recorrido afectado.

Cambiar únicamente una tipología compatible con el área, serie y subserie actuales. Entregar implementación, pruebas, E2E, validación arquitectónica y documentación técnica propia dentro de este prompt.

## ALCANCE PARTICULAR Y RUTAS PROPUESTAS

| Elemento | Ubicación propuesta |
|---|---|
| Controller | DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/Migracion/ |
| DTOs | MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/Migracion/ y base acordada en 04 |
| Modelos internos, si hacen falta | MiApp.Models/Models/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| Servicio | MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/Migracion/ |
| Consultas/repositorios | MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/Migracion/ o componentes comunes comprobados |
| Documentación | Docs/GestorDocumental/TipologiasDocumentales/Migracion/Core/SCRUM-[ID]-actualizacion-tipologia-migracion/ |
| E2E y escenarios | Tools/e2e-agent/ |

Ruta HTTP candidata para revisión: PATCH /api/gestor-documental/tipologias-documentales/actualizacion/migracion/{idDocumento}. Confirmarla junto con las rutas físicas y el contrato de 04 antes de crear componentes. No se presenta como endpoint existente o ruta ya aprobada.

## FUENTES Y DIFERENCIA INTENCIONAL RESPECTO DEL LEGADO

Leer webservice/WebServiceGestorDocumental.asmx.vb: Service_actualiza_tipologia_migracion; Gestion/Class_ra_tipo_doc_series.vb: Actualiza_tipo_documental_migracion; js/Gestion_migracion/Web_form_gestion_migracion_documento.js; y la resolución moderna del catálogo MIGRACION.

El servicio viejo exige UTIL_MIGRA_UPDATE_TIPOLOGIA y recibe serie/subserie/tipología y nombres desde la pantalla, actualizando clasificación completa. Ese alcance NO es el aprobado para la API nueva.

D-02 establece solo cambio de tipología compatible con la clasificación actual. No habilitar reclasificación libre, no aceptar área/serie/subserie nuevas del cliente y no reutilizar una mutación completa del legado.

## CIERRE PREVIO DE LA POLÍTICA DE NULL EN MIGRACIÓN

En la rutina antigua inspeccionada no se identificó una política específica de obligatoriedad para quitar tipología. La estrategia moderna MIGRACION devuelve un resultado auxiliar cuyo requiereTipologia=false tampoco prueba que haya consultado una política.

Antes de implementar esta alternativa:
1. Identificar una fuente y semántica reales del sistema que acrediten cuándo Migración permite quitar tipología.
2. Registrar evidencia del código/esquema/datos de prueba y cómo se relaciona con este documento.
3. Si no existe una política definida, no inventar un campo, reutilizar ACTIVA_OBLIGA_TRD por similitud ni asumir que ausencia equivale a opcional. Presentar una recomendación concreta al usuario y cerrar esa decisión.
4. Mantener el rechazo sin escrituras cuando no se puede determinar la política; no declarar completo el caso de null permitido ni su E2E hasta poder verificarlo.

La decisión aprobada sigue siendo null solo cuando la configuración lo admita; este punto exige demostrar cómo se determina esa condición en Migración, no revocarla.

## REGLAS FUNCIONALES Y AUTORIZACIÓN DE MIGRACIÓN

- Exigir el permiso independiente gd.mig.update.tipologia construido desde remit_dest_interno_perfil_produccion.UTIL_MIGRA_UPDATE_TIPOLOGIA, con el mapeo real confirmado en 04. No sustituirlo por UTIL_MIGRA_FORMATO_ARCHIVO ni permisos de otros módulos.
- Acreditar el acceso real del usuario al documento/gabinete en el contexto Migración. No confundir permiso de capacidad con acceso universal a cualquier gabinete.
- Resolver área, serie, subserie y nombres actuales desde el documento y sus relaciones verificadas. Detectar discrepancias entre gabinete/inventario antes de elegir una fuente; no escoger la que permita la selección.
- Resolver la tipología del catálogo compatible con la clasificación acreditada. No permitir que una serie/subserie recibida en la petición amplíe el catálogo o cambie la clasificación.
- Verificar el tratamiento de tipologías transversales, estados y referencias de subserie contra las consultas reales y fixtures. No inventar equivalencias entre IDs.
- Selección positiva: cambiar ID/descripción de tipología y conservar clasificación/nombres actuales. Null permitido: quitar solo tipología y conservar esa clasificación.
- Bloquear firmas electrónica/digital y expediente asociado cerrado; rechazar incertidumbre al verificar firma. Resolver expresamente la alternativa sin expediente/inventario contra datos y restricciones reales, sin usarla como vía para omitir controles.
- No aplicar reglas de lista de chequeo de Workflow/Radicación ni sus flags UNICO/OBLIGATORIO sin una política aplicable comprobada.
- Verificar las opciones reales de gabinete aplicables. El código viejo verifica dos veces option_inventario en lugar de comprobar option_trd; no portar ese error ni usar su mensaje como prueba de validación efectiva.
- Conservar nombre y demás índices ajenos al cambio, vínculos de expediente, formato, páginas y contenido binario.

## ESCRITURAS AUTORIZADAS Y REUTILIZACIÓN

Reutilizar el plan común de cambio exclusivo de tipología, no el de clasificación por regla WF/RA. Comprobar antes/después de:
- ID_TIPODOCUMENTO y TIPODOCUMENTO del gabinete.
- ID_TIPO_DOCUMENTO y DESCRIPCION_TIPO_DOCUMENTO del inventario relacionado.
- Tipologia_documental del índice y Tipologia_Documental del nodo XML, cuando apliquen.
- Auditoría con módulo Migración acreditado por servidor y valores persistidos reales.

Conservar exactamente ID_AREA, ID_SERIE, ID_SUB_SERIE y sus nombres, y los campos equivalentes del inventario. Un null no los limpia. No crear inventario o expediente para conseguir que una actualización funcione sin haber definido esa alternativa.

Aplicar la estrategia comprobada de transacción, recuperación y concurrencia del 04. No declarar coherencia porque el gabinete se actualizó si inventario, índice o XML quedaron pendientes.

## CASOS PARTICULARES DE PRUEBA Y E2E

- E2E positivo de Migración con permiso propio: nueva tipología compatible, lectura independiente de SQL/XML y conservación exacta de clasificación/nombres y nombre del documento.
- Selección incompatible o intento de enviar nueva serie/subserie/área: rechazo sin reclasificación.
- Permiso correcto, usuario sin permiso, permisos exclusivos de los otros módulos y documento fuera de su acceso.
- Null permitido con fuente acreditada, null no permitido y política no resuelta; el tercero no sustituye el E2E del primero.
- Firma electrónica, firma digital, consulta fallida y expediente asociado cerrado; ausencia de efectos en todos los rechazos.
- Relaciones y metadatos ausentes/inconsistentes según alternativas resueltas; catálogo y referencias de subserie.
- Auditoría de Migración sin confiar en nombres del cliente, estado anterior real, XML con un único documento y sin nodo duplicado.
- Concurrencia, fallos SQL/XML, recuperación, commit incierto y fallo secundario.
- Production, sanitización/correlación HTTP y compatibilidad del GET MIGRACION actual.
- Regresión focal de WF/RA y Producción ya implementadas si se modifican componentes comunes. Conservar resultados propios de esta API.

## CRITERIOS DE ACEPTACIÓN PARTICULARES

Migración expone su endpoint independiente, utiliza su permiso existente y preserva clasificación/nombres. No incorpora una operación de reclasificación. La política de null está resuelta y demostrada o el pendiente se informa sin certificar una entrega completa. E2E, documentación, revisiones y evidencia pertenecen a esta API y se entregan dentro de 06.

## ROL ESPERADO

Actúa como arquitecto e implementador backend .NET. Inspecciona primero el código real, ejecuta la implementación autorizada por este prompt y entrega evidencia verificable. No inventes tablas, columnas, firmas, estados o contratos existentes. Si una fuente difiere de la exploración, registra la diferencia antes de decidir.

## CONTEXTO Y LECTURA OBLIGATORIA

Lee [la exploración consolidada](EXPLORACION-Actualizacion-Tipologia-Documental.md), sus decisiones D-01 a D-12, verificaciones V-01 a V-10, matriz de pruebas y fuentes F-01 a F-27. Revalida los HEAD y las fuentes tocadas: sus hashes son un snapshot de exploración, no prueba del estado actual.

Lee los antecedentes SCRUM-303, SCRUM-304, SCRUM-309, SCRUM-393 y SCRUM-408 enlazados en la exploración. El GET existente de tipologías no implementa esta escritura.

Estas instrucciones pertenecen al coordinador. En cada traspaso a DocuArchi.Api, MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services o Abstractions, incluye expresamente las normas, decisiones, rutas de documentación/evidencia, fuentes y commits revisados. Los AGENTS del coordinador no se heredan allí.

## RESTRICCIONES CRÍTICAS

- Mantener las tres APIs separadas: Workflow/Radicación, Producción y Migración. No convertirlas en un endpoint genérico que decida el permiso exclusivamente por un campo enviado por cliente.
- Conservar el nombre del documento. No incorporar edición de nombre, mover de expediente, reclasificación libre, firma, eliminación, reemplazo binario ni terminación de tareas.
- Aplicar la selección positiva y null según la matriz D-01 a D-09. Quitar tipología conserva área, serie, subserie y todos sus nombres.
- Bloquear firma electrónica o digital y rechazar si su consulta falla o no permite acreditar el estado. No interpretar un error como ausencia de firma ni heredar permisos de excepción de eliminación.
- Bloquear expedientes asociados cerrados. Verificar los valores reales y todas las asociaciones relevantes; no convertir un estado desconocido o relación inconsistente en autorización.
- Identidad, alias, usuario y permisos se resuelven en servidor. Comprobar acceso al recurso y contexto. No confiar en descripciones, nombres de clasificación, módulo, expediente o trámite declarados sin acreditarlos contra los datos.
- No cambiar significado, IDs o respuesta del GET existente ni validar la autorización de escritura usando únicamente sus resultados.
- Preservar cambios locales y antecedentes históricos; no modificar el repositorio viejo. No ejecutar DDL ni E2E mutantes en un ambiente o con cuentas no autorizados para esa ejecución.
- No agregar tareas de CI. No confundir build, prompt-review, Swagger, simulaciones o preparación de fixtures con E2E real o aprobación arquitectónica.

## ARQUITECTURA, RUTAS Y CONTRATO COMÚN

Usar ApiController + Service + AutoMapper + Repository, con interfaces. El Controller debe declarar [ApiController] y [Authorize], devolver AppResponses<T>, delegar a service/use case: no SQL ni acceso directo a repositorios en el Controller. Documentar Swagger/OpenAPI con petición, respuesta, autorización y códigos HTTP reales.

Aplicar DapperCrudEngine + QueryOptions con parámetros y transacción explícita para las escrituras. Validar los identificadores dinámicos de gabinete con metadatos/allowlist; no concatenar valores de cliente en SQL. No introducir Entity Framework. Verificar cómo el motor expresa filtros, joins, bloqueos y filas afectadas antes de implementarlos.

Plantillas canónicas de organización: DocuArchi.Api/Controllers/<Dominio>/<Componente>/, MiApp.DTOs/DTOs/<Dominio>/<Componente>/, MiApp.Models/Models/<Dominio>/<Componente>/, MiApp.Services/Service/<Dominio>/<Componente>/ y MiApp.Repository/Repositorio/<Dominio>/<Componente>/. Las rutas concretas propuestas para este cambio se detallan en el bloque particular. No son símbolos ya existentes.

Registrar DI en la extensión modular existente que corresponda a DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs. Mantener Program.cs con una llamada de alto nivel del patrón builder.Services.Add<Modulo>(builder.Configuration), no con registros individuales nuevos. Reutilizar el registro modular actual y revisar orden/lifetimes. Registrar mappings con el patrón real del proyecto.

Contrato de selección para las APIs nuevas:

- Identificar de forma inequívoca gabinete y documento almacenado. Verificar su relación con inventario, expediente, tarea y radicado, según la operación.
- IdTipologiaDocumental debe estar presente. Un entero positivo solicita asignación; null explícito solicita quitarla. Un campo omitido debe rechazarse y no tratarse como null. Rechazar cero, negativos y tipos JSON incorrectos mediante una respuesta funcional controlada.
- Obtener descripciones y clasificación desde el servidor; no aceptar el texto de pantalla como fuente de auditoría o clasificación.
- Comprobar obligatoriedad actual antes de permitir null. Política ausente o consulta fallida no demuestra que quitar esté permitido: resolver la fuente verificable y, si falta una decisión de negocio, presentar una recomendación al usuario antes de construir esa alternativa.
- Especificar diferencias de contexto de cada API y qué elementos del DTO base se comparten. No afirmar que los DTOs completos son idénticos sin comprobar sus consumidores.
- Cerrar comportamiento de misma asignación, filas afectadas cero, duplicados, referencias inexistentes y conflictos de concurrencia. Documentarlo antes de escribirlo, incluyendo el HTTP status y la auditoría correspondientes.
- Responder con valores efectivamente persistidos y requestId. No actualizar la pantalla a partir del texto enviado sin contrastar la respuesta.

Antes de crear Controllers, DTOs, modelos o funciones de servicio/repositorio, concretar y confirmar las rutas/estructura requeridas por las reglas locales, aprovechando toda autorización ya dada en la sesión. Las rutas HTTP y físicas siguientes son propuestas de diseño; no se presentan como aprobadas ni implementadas. La creación de este archivo no ejecuta esa confirmación ni crea código.

## CONSISTENCIA DE PERSISTENCIA Y AUDITORÍA

Leer y conservar valores anteriores reales y sus relaciones. Definir el conjunto de filas/campos autorizado para la variante antes de escribir; no reutilizar una actualización de clasificación completa para un cambio exclusivo de tipología.

Gabinete, registro_producion_documental, ra_cert_indice_expediente y auditoría deben quedar coherentes según las relaciones que existan y se hayan validado. Cuando aplique XML, modificar Tipologia_Documental del DocumentoIndizado existente identificado por registro de producción; no agregar otro nodo.

La transacción SQL no hace transaccional al archivo. Antes de implementar, documentar un algoritmo concreto de coordinación, bloqueo, recuperación y reconciliación frente a interrupciones; distinguir fallo anterior a commit, commit de resultado incierto, fallo de archivo y fallo secundario de compensación. Reutilizar mecanismos existentes después de revisar sus efectos reales. Si hacen falta estructuras nuevas, justificar su esquema antes de crearlas. No prometer atomicidad distribuida por guardar XML antes de Commit.

Probar archivo/nodo ausente, un único nodo, varios nodos, escritura/reemplazo fallidos, rollback fallido, concurrencia sobre un documento y dos documentos del mismo expediente. No perder otras actualizaciones del XML ni borrar evidencia necesaria de recuperación. Conservar respaldo hasta poder confirmar el resultado. No declarar éxito completo si la consistencia queda sin acreditar.

La auditoría utiliza valor anterior leído, valor nuevo persistido, usuario y contexto acreditados. Reutilizar ra_log_inventario/logdocuarchi y los mecanismos comprobados que correspondan, sin inventar una nueva semántica para sus campos. Un rechazo no debe dejar mutaciones ni auditoría de éxito.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: API nueva.
Alcance: crear la API indicada por este prompt y las funciones C# de producción nuevas o modificadas necesarias para su comportamiento. Preservar contratos de las APIs existentes que se reutilicen.

Aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), fuente canónica Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md. Reutilizar o extender ErrorCatalog, ErrorDescriptor y ErrorResponseFactory existentes, sin duplicar patrones por simple cambio de nombre.

ERR-01/02: Se debe publicar en la respuesta HTTP diagnóstico sanitizado con etapa (Stage), operación (Operation), código técnico (TechnicalCode) y detalle (TechnicalDetail) disponibles. Separar errors[].Code estable y errors[].UserMessage funcional, conservar el significado de message y meta.RequestId. No inventar información desconocida ni utilizar un código genérico como supuesta causa técnica.

ERR-03: Preservar la causa y cadena interna entre repositorio, servicio y frontera HTTP, incluso un resultado fallido (Success=false). Conservar la causa principal y distinguir fallos secundarios de compensación o rollback. Inspeccionar dónde los wrappers actuales pierden la causa y adaptar solo el recorrido necesario.

ERR-04: Exigir sanitización antes de truncar. No exponer ex.Message crudo, ex.ToString(), SQL, secretos, rutas absolutas, stack traces ni datos personales/documentales. Preferir descripciones controladas cuando no se pueda garantizar la limpieza del proveedor.

ERR-05: Correlacionar respuesta y logs por RequestId; registrar stage, operation, errorCode, metaStatus, durationMs y usuarioId cuando resuelto y pertinente. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

ERR-06: Mantener diagnóstico seguro disponible en Production, visible en Network sin depender de stdout ni Development. Console requiere comportamiento frontend y no se promete automáticamente.

ERR-07: Inspeccionar consumidores, serializadores y resolución de HTTP status; conservar significado de message, códigos y estados existentes. Exigir evidencia y pruebas de compatibilidad para el GET y helpers/contratos afectados. Si existe diagnóstico equivalente, documentar contrato alternativo y evidencia de equivalencia sin migrarlo de forma general.

ERR-08: Ejecutar pruebas de contrato, sanitización, propagación de causa, compatibilidad y correlación observable. Observar respuesta HTTP serializada para causa conocida/desconocida, Success=false sin excepción, fallo secundario de compensación, datos sensibles y Production. Una aprobación textual no demuestra cumplimiento runtime.

Registrar architecture-review.json.apiErrorReview con scope new_api, reason y exactamente ocho entradas ERR-01..ERR-08. Aportar explicación, rutas, hashes SHA256 de código/prueba/resultado, comando realmente ejecutado y testOutcome según la norma. No rellenar passed sin resultado observado. Solo ERR-07 admite not_applicable en API nueva con justificación; si se modifican contratos existentes aportar su compatibilidad. Incluir estas obligaciones y los commits revisados en cada traspaso a un repo hermano.

## LEGIBILIDAD DE FUNCIONES

LEG-NORMA: Aplicar LEG-01 a LEG-08 de [Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md).

LEG-NOMBRES: Exigir nombres descriptivos en español, con verbo y objeto/finalidad del dominio, coherentes con el comportamiento real.

LEG-ALCANCE: Aplicar a funciones nuevas y modificadas; mantener Async cuando corresponde, sin renombrado general del histórico intacto.

LEG-XML: Documentar con XML útil encima de métodos públicos y privados, interfaces y constructores incluidos primarios. Exigir summary del propósito y comportamiento, param reales no vacíos y returns significativo cuando aplica; describir errores y efectos reales cuando pertinente.

LEG-EXCEPCIONES: Justificar por miembro excepciones de nombre impuestas por framework, dependencia o contrato compatible. Mantener XML obligatorio.

LEG-EVIDENCIA: Exigir inspección del código y registrar revisión semántica por miembro y hash SHA256 vigente en architecture-review.json.codeReadabilityReview. Un PASS textual no acredita el significado del código.

Los identificadores funcionales que aparezcan como ejemplos de este prompt no prueban que exista un símbolo de ese nombre; fijar interfaces/firma reales durante el diseño.

## PRUEBAS OBLIGATORIAS, E2E Y VALIDACIÓN

Cada API debe cerrar con sus propias pruebas; no existen prompts 07/08 independientes que las completen después.

1. Descubrir solución/proyectos y pruebas reales. Ejecutar dotnet build y dotnet test sobre el alcance apropiado; incluir unit tests con interfaces, pruebas focales, contrato/DI y repository con MySQL real mediante Testcontainers/Docker, schema.sql y seed.sql mínimos derivados del esquema comprobado.
2. Ejecutar inventario local antes de crear runners: npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope tipologias-documentales --format json. Conservar resultado y decisión de reutilizar/extender un runner; leer Tools/e2e-agent/README.md. No crear herramientas paralelas sin necesidad demostrada.
3. Implementar y ejecutar E2E de la API sobre un host real y fixtures aislados en el ambiente/cuentas autorizados. Si no hay un ambiente autorizado o falta Docker, reportar la limitación y preparar las pruebas posibles, pero no declarar E2E/integración pasados ni entrega completamente validada.
4. Los E2E deben comprobar HTTP y lectura posterior independiente de gabinete/inventario/índice/XML cuando aplique; verificar efectos y rechazos sin mutaciones. Un mock o una respuesta success=true no constituye ese oráculo.
5. Aislar permisos y usuarios de prueba por módulo, escenarios de null, obligatoriedad, firmas, estado de expediente, unicidad/compatibilidad, auditoría y relaciones. Preparar fixtures con mecanismos del proyecto, conservar estado previo y restaurar solo datos propios; no relajar restricciones para obtener PASS.
6. Ejecutar pruebas de inyección de fallos SQL/XML y concurrencia en el entorno controlado adecuado; distinguir estas pruebas de los E2E de éxito y registrar qué se observó.
7. Cubrir pruebas HTTP serializadas con Production y ERR-01..08, compatibilidad y correlación con logs sanitizados.
8. Si se modifica infraestructura común, ejecutar la regresión focal de las APIs ya implementadas que dependen de ella. No ampliar pruebas sin relación con el cambio.

Guardar comando, ambiente sin secretos, capacidades de la cuenta sin credenciales, resultado, escenario, commit y hashes vigentes. Un skip o un pendiente no es un PASS. No ejecutar carga ni operaciones sobre documentos reales ajenos a los fixtures.

## DOCUMENTACIÓN TÉCNICA Y EVIDENCIA POR API

Aplicar [DOC-01 a DOC-08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), fuente Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md. Adoptar documentation-local-policy: v1 y code-readability-policy: v1 en los artefactos nuevos del flujo que correspondan; no alterar indiscriminadamente los históricos.

Plantilla canónica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Usar la carpeta concreta propia de esta API indicada abajo con el SCRUM real; SCRUM-PENDIENTE no es un ticket. Si todavía no se conoce, preparar el diseño revisable y dejar pendiente su identificación sin asignarle un número inventado.

Ubicar documentación existente, enlazar los antecedentes y actualizar documentación existente afectada conservando su historia; no acumular cambios de distintos SCRUM en la carpeta original ni colocar archivos en la raíz de Docs.

Crear o actualizar en la carpeta propia:
- 01-Resumen.md.
- 02-Cambios-Tecnicos.md.
- 03-Modelo-De-Requerimientos.md.
- 04-Funciones.md: Repo, Tipo, Ruta relativa, Clase/interfaz, nombre exacto, funciones, parámetros/tipos reales, retorno, errores, descripción y dependencias.
- 05-Pruebas.md, con resultados de unit/focal, contrato, integración y E2E.
- 05-Contratos-Api.md, con verbo/ruta, permisos, DTOs, null/omisión, respuestas serializadas, errores y ejemplos verificados.
- 06-Documento-Tecnico-Frontend.md, con consumo por módulo, selección, estados de UI y manejo de errores; no atribuir implementación frontend a esta guía.
- Diagramas/01-Casos-De-Uso.md, Diagramas/02-Secuencia.md, Diagramas/03-Estados.md y Diagramas/04-Clases.md.
- Riesgos, compatibilidad y observabilidad; evidencias sanitizadas por API; architecture-review.json y los contratos de validación documental local.

Contrastar inventario, firmas, secuencias, propiedades/campos y casos contra el código implementado. Separar elementos code, external y concept con las etiquetas/referencias de la norma y documentar exclusiones. No inventar clases o llamadas para completar diagramas.

Preparar documentation-local.json y diagram-contract.json con fuentes/referencias reales y revisión ligada al digest. Ejecutar npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath <ruta-real/documentation-local.json>; sustituir el marcador por un archivo real antes de ejecutar. Conservar reportes vigentes. La validación local estructural no prueba fidelidad funcional completa.

## CRITERIOS DE ACEPTACIÓN COMUNES

- La API corresponde exclusivamente al comportamiento aprobado; autorización, selección positiva y null se prueban desde HTTP hasta persistencia/XML.
- Firmas, estados, políticas y fuentes de datos se acreditan en código y fixtures; no quedan defaults permisivos ante incertidumbre.
- Componentes comunes e interfaces no mezclan identidades, permisos o clasificación entre módulos.
- Errores sanitizados y correlacionados siguen ERR-01..08; no se certifican por compilación.
- Cada API tiene E2E, documentación técnica, revisión de legibilidad, validación documental y evidencia propia actual.
- Las dependencias o pruebas no ejecutables se declaran con su causa y no se ocultan en un resultado global de éxito.

## ENTREGABLE FINAL

Entregar archivos/commits por repo, rutas y contratos implementados, decisiones de preimplementación, DDL preparado y aplicado solo donde autorizado, pruebas con comandos/resultados, E2E, documentación técnica, revisiones ERR/LEG/DOC y limitaciones pendientes. Incluir evidencia vigente por API y una guía breve de consumo.

No publicar, enviar mensajes externos, ejecutar el código legado ni aplicar cambios en bases de datos de un ambiente no autorizado como consecuencia automática de este prompt. Este prompt exige una implementación verificable, no un reporte de cumplimiento basado en instrucciones.

