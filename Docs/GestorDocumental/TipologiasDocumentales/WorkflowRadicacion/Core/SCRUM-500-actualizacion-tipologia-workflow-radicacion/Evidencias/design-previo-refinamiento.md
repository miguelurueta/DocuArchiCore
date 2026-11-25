## Context

Estado del refinamiento (2026-11-20): descubrimiento técnico. El texto de Jira conservado abajo es la fuente de requisitos, no un diseño implementado. Consultar `Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/00-Cierre-Tecnico-Previo.md` para rutas propuestas, evidencia local, consumidores y V-01..V-10 pendientes. El contrato completo y la coordinación SQL/XML no están cerrados; no aprobar implementación con este esqueleto.

- Jira issue key: SCRUM-500
- Jira summary: Prompt 04 — API Workflow/Radicación y componentes comunes
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-500

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08)
- Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08): validacion local al cierre, sin tareas nuevas en CI.
- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

OPSXJ-MANAGED-BEGIN:opsxj-prompt-a12f4e15c4db9c9e0623b8792d3ebc3b Fuente: Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/SCRUM-PENDIENTE-actualizacion-tipologia-documental/PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md # Prompt 04 — API Workflow/Radicación y componentes comunes

Estado: prompt redactado para revisión; no acredita implementación ni ejecución.
Dependencia: primero de los tres prompts. Integra los antiguos 00, 01, 02 y 03.
Decisiones fuente: D-01 a D-12 de la exploración.

## OBJETIVO

Crear la API nueva de actualización de tipología documental para Workflow y Radicación, con permiso independiente por módulo, y los componentes comunes que reutilizarán Producción (05) y Migración (06). Implementar funciones C# de producción nuevas y modificar únicamente las funciones necesarias del recorrido afectado.

Entregar en este mismo prompt implementación, pruebas, E2E de Workflow y Radicación, validación arquitectónica y documentación técnica propia. No exponer las APIs de Producción/Migración ni considerarlas implementadas por construir componentes comunes.

## ALCANCE PARTICULAR Y RUTAS PROPUESTAS

| Elemento | Ubicación propuesta |
|---|---|
| Controller de esta API | DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/WorkflowRadicacion/ |
| DTOs base y de esta API | MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| Modelos internos, solo si hacen falta | MiApp.Models/Models/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| Servicio y componentes comunes | MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/ con subcarpetas de responsabilidad |
| Repositorios y consultas | MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| Documentación de la implementación | Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-[ID]-actualizacion-tipologia-workflow-radicacion/ |
| E2E y escenarios | Tools/e2e-agent/; reutilizar el inventario y runners existentes |

Ruta HTTP candidata para revisión: PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}. Confirmarla junto con las rutas físicas antes de crear componentes, conforme a las reglas locales. No es un endpoint encontrado en el código ni una ruta aprobada por la conversación.

## ETAPA 0 — VERIFICACIÓN Y CIERRE TÉCNICO ANTES DE ESCRIBIR CÓDIGO

Resolver V-01 a V-10 de la exploración con evidencia local. Continuar con decisiones ya autorizadas; no volver a pedirlas. Si falta una decisión funcional real, presentar una recomendación concreta, una por vez, y continuar solo con el trabajo independiente.

1. Identificar el SCRUM real, rutas, proyectos, DI, serialización, autenticación y consumidores. Preparar una matriz concreta de los tres endpoints, del DTO base y de sus campos específicos; 05/06 no pueden depender de un contrato imaginado.
2. Contrastar el esquema y las restricciones de perfiles, gabinete, inventario, índice, relaciones de expediente y configuración del trámite. Utilizar DDL verificado o metadatos de un ambiente autorizado, sin divulgar secretos. No asumir que un modelo histórico prueba el esquema desplegado.
3. Trazar el ID público de tipo_doc_series hasta la regla de ra_dig_tipos_docum_lista_chequeo del trámite/dirección. Comprobar referencia de subserie y cardinalidad. Determinar si la selección pública actual permite recuperar una única regla. Si no, diseñar y confirmar una desambiguación explícita antes de fijar el contrato; no seleccionar First() arbitrariamente ni sustituir el ID del catálogo existente.
4. Identificar fuentes y valores exactos de firma electrónica, ESTADO_FIRMA_DIGITAL y ESTADO_EXPEDIENTE. Determinar cómo se tratan firma retirada, metadatos faltantes, múltiples relaciones e inconsistencias, sin defaults permisivos.
5. Identificar políticas para quitar tipología por módulo. WF/RA debe acreditar OBLIGA_LISTA_CHEQUEO desde RA_DIG_CONFIG_DIGITALIZACION del trámite/dirección. Preparar reutilización para Producción y Migración sin inventarles políticas ni implementar sus APIs.
6. Diseñar la autorización del recurso para los dos contextos: una tarea relacionada no acredita por sí sola acceso a ella, y conocer un radicado/gabinete no acredita permiso de escritura. Identificar los mecanismos reales de acceso y relaciones; registrar exactamente cuáles se reutilizan.
7. Concretar contrato HTTP, binding de campo presente-null, categorías de error/status, misma asignación y concurrencia. Documentar los puntos donde wrappers actuales pierden causa.
8. Concretar y comprobar la coordinación SQL/XML con pruebas de fallos, antes de portar la secuencia vieja. El escritor actual de almacenamiento agrega nodos y no debe utilizarse como si cambiara el existente.

Registrar el resultado en la documentación propia: fuente, símbolo/esquema, decisión, prueba prevista y evidencia. Un dato técnico no comprobado no se rellena con un supuesto.

## PERMISOS DE LOS CUATRO MÓDULOS — CONTENIDO INTEGRADO DE 01

Implementar tres capacidades nuevas y reutilizar Migración, manteniendo independencia:

| Módulo | Tabla comprobada por repositorio | Campo propuesto/existente | Claim propuesto/existente |
|---|---|---|---|
| Workflow | permisos_usuario_workflow | Nuevo propuesto UTIL_WF_UPDATE_TIPOLOGIA | Propuesto wf.documentos.cambiar-tipologia |
| Radicación | perfilar_usuario_radicador | Nuevo propuesto UTIL_RA_UPDATE_TIPOLOGIA | Propuesto ra.documentos.cambiar-tipologia |
| Producción | remit_dest_interno_perfil_produccion | Nuevo propuesto UTIL_PR_UPDATE_TIPOLOGIA | Propuesto gd.produccion.documentos.cambiar-tipologia |
| Migración | remit_dest_interno_perfil_produccion | Existente UTIL_MIGRA_UPDATE_TIPOLOGIA | Existente gd.mig.update.tipologia |

Confirmar nombres/tipos nuevos durante el cierre técnico, sin presentar propuestas como columnas ya existentes. Preparar migración idempotente con default 0 para campos nuevos y preservar el valor de Migración. No otorgar permisos por pertenecer a otro módulo ni por no encontrar perfil.

Conectar modelos de perfiles, lectura/escritura de configuración mediante mecanismos administrativos existentes, constructores de claims, catálogo y metadatos. Verificar renovación/reemisión de claims según el mecanismo actual. No basta agregar la propiedad o un literal de permiso.

Corregir en el alcance tocado:
- RadicacionPermissionMetadata declara permisos_usuario_radicacion; el repositorio real lee perfilar_usuario_radicador.
- El metadato gd.mig.update.tipologia referencia UTIL_MIGRA_FORMATO_ARCHIVO; debe concordar con UTIL_MIGRA_UPDATE_TIPOLOGIA usado por el constructor.

Revisar la aplicabilidad de ambas correcciones y probarlas; no migrar el sistema completo de permisos. AdministracionClaimsProvider filtra ADM_: no registrar solo los nuevos códigos en adm_permiso esperando que ese proveedor los emita.

No crear nuevas APIs de administración ajenas a las tres acordadas. Si los mecanismos actuales no pueden asignar las capacidades, concretar una forma operativa autorizada y verificable en el diseño.

## CONTRATO Y CONTEXTO DE WORKFLOW/RADICACIÓN

El contrato base identifica gabinete/documento y contiene la selección presente-null. Definir el discriminador de operación con solo WORKFLOW o RADICACION y acreditarlo en servidor. Prohibir que el resultado de resolución del catálogo cambie qué permiso autoriza la escritura.

Para Workflow, resolver tarea/ruta, trámite y dirección mediante providers reales y validar relación del documento con el contexto autorizado. Para Radicación, resolver identidad canónica del radicado y trámite/dirección a partir de fuentes verificadas. Fijar qué identificadores envía cada consumidor después de inspeccionarlo; los del cliente no sustituyen la resolución.

Si coexisten datos Workflow en una petición de Radicación, no cambiar automáticamente de contexto. Un usuario con permiso Workflow no puede invocar la operación de Radicación sin su permiso, ni al revés. Probar ambas negativas.

El ID público de selección debe representar una tipología del catálogo y resolverse a su regla del trámite. Si el diseño necesita un identificador adicional de regla, declararlo expresamente, verificar consistencia y compatibilidad y obtener la confirmación que corresponda; no dar distinto significado al mismo campo entre APIs.

## REGLAS Y ESCRITURAS DE ESTA API

Para una selección positiva:
1. Exigir una regla asociada al trámite y dirección acreditados.
2. Aplicar tipología y área/serie/subserie de esa regla según D-03; resolver sus nombres en servidor.
3. Aplicar UNICO cuando corresponde, excluyendo el documento actual y controlando cambios concurrentes.
4. Conservar el nombre del documento y otros índices ajenos a la clasificación autorizada.
5. Actualizar las representaciones relacionadas y auditoría con valor anterior real.

Para null:
1. Comprobar que la política vigente del trámite/dirección no exige tipología.
2. Quitar únicamente ID/descripción de tipología en las representaciones aplicables.
3. Conservar exactamente área, serie, subserie y sus nombres.
4. No convertir el -1 del legado en limpieza de clasificación completa.

No confundir OBLIGATORIO de un ítem con OBLIGA_LISTA_CHEQUEO de la configuración ni introducir una validación de terminación de Workflow dentro de esta escritura. No reproducir el fallo de unicidad que cuenta al propio documento.

Si falta inventario o expediente, resolver la alternativa con el esquema y las relaciones reales antes de habilitarla. La antigua búsqueda que devuelve ID cero no prueba que todas las escrituras posteriores sean válidas. No insertar un inventario nuevo como efecto implícito de cambiar tipología.

## COMPONENTES COMUNES — CONTENIDOS INTEGRADOS DE 02 Y 03

Separar resolución de contexto/regla/política, autorización del recurso, consulta de firmas/estado, planificación de mutaciones y persistencia/auditoría/XML. Reutilizar interfaces y utilidades actuales cuando su semántica corresponda.

La planificación debe distinguir al menos tres efectos: aplicar clasificación de regla WF/RA, cambiar solo tipología conservando clasificación y quitar tipología conservando clasificación. La variante no puede ser elegida libremente por un campo del cliente.

Preparar estos componentes para 05/06 con contratos internos comprobados y pruebas unitarias/integración. Esa preparación no implementa ni acredita el comportamiento público de Producción/Migración. Entregar sus dependencias documentadas para que los prompts posteriores no dupliquen SQL ni omitan validaciones.

## CASOS PARTICULARES DE PRUEBA Y E2E

- E2E separado para WORKFLOW y RADICACION: asignación positiva comprobada por HTTP y lectura independiente de gabinete/inventario/índice/XML.
- En ambos: null permitido conserva clasificación; null obligatorio no produce escrituras; omisión no quita tipología.
- Reglas ajenas al trámite/dirección y desambiguación de subseries se rechazan; IDs de catálogo/regla no son intercambiados.
- Unicidad contra otro documento y contra el propio, cambio concurrente y dos documentos de un mismo expediente.
- Permisos separados y contexto manipulado, relaciones no autorizadas, claims ausentes/invalidables y sesión con permiso de otro módulo.
- Firma electrónica, firma digital, ambas, error de consulta y expediente cerrado, con rechazos sin efectos en ambos contextos.
- Auditoría con valor anterior leído; XML con un único documento y sin nodo duplicado; compensación/fallos y Production.
- Pruebas de construcción/lectura de los cuatro permisos y correcciones de metadatos. No declarar E2E de 05/06 ejecutados en este prompt.
- Regresión focal del GET V1/V2, resolución explícita de contextos y serialización existente.

## CRITERIOS DE ACEPTACIÓN PARTICULARES

La entrega 04 incluye su API, permisos/componentes comunes, E2E efectivos de ambos módulos y documentación propia. Las APIs de Producción/Migración no aparecen en OpenAPI por este prompt. La matriz de contrato queda lista para 05/06, con decisiones técnicas sustentadas y pendientes visibles si alguna no pudo cerrarse.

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

No publicar, enviar mensajes externos, ejecutar el código legado ni aplicar cambios en bases de datos de un ambiente no autorizado como consecuencia automática de este prompt. Este prompt exige una implementación verificable, no un reporte de cumplimiento basado en instrucciones. OPSXJ-MANAGED-END:opsxj-prompt-a12f4e15c4db9c9e0623b8792d3ebc3b

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Nombrar metodos C# nuevos/modificados con verbo en espanol y objeto/finalidad; XML util encima de metodos, interfaces y constructores incluidos primarios: summary, param reales no vacios y returns cuando aplica. Conservar Async y justificar nombres impuestos por framework/dependencia/contrato compatible. Sin renombrado general historico.
- Validar codigo afectado y registrar revision semantica por miembro/hash en architecture-review.json.codeReadabilityReview; incluir norma LEG-01..08 y AGENTS.md explicitamente en traspasos a repos hermanos.
- Al construir APIs, implementar y probar ERR-01..08 de Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md; incluir estas obligaciones en traspasos a repos hermanos.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-500-prompt-04-api-workflow-radicaci-n-y-comp.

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
