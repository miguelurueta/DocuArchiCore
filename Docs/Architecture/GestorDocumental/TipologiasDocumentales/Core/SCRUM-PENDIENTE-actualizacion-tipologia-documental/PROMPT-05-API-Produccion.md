# Prompt 05 — API de actualización de tipología en Producción

Estado: prompt redactado para revisión; no acredita implementación ni ejecución.
Dependencia: 04 implementado y validado, o sus componentes comunes presentes con evidencia equivalente. Leer [Prompt 04](PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md).
Decisiones fuente: D-01, D-04 a D-10 y D-12, sin revocar D-03 para otras APIs.

## OBJETIVO

Crear la API nueva de actualización de tipología documental en Producción, reutilizando los componentes comunes del 04. Implementar funciones C# de producción nuevas y modificar solo las funciones necesarias del recorrido afectado.

Cambiar exclusivamente la tipología dentro del contexto del expediente, conservando nombre, área, serie, subserie y sus nombres. Entregar en este prompt su implementación, pruebas, E2E, validación y documentación técnica propia.

## ALCANCE PARTICULAR Y RUTAS PROPUESTAS

| Elemento | Ubicación propuesta |
|---|---|
| Controller | DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/Produccion/ |
| DTOs | MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/Produccion/ y base acordada en 04 |
| Modelos internos, si hacen falta | MiApp.Models/Models/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| Servicio | MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/Actualizacion/Produccion/ |
| Consultas/repositorios | MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/Produccion/ o componentes comunes comprobados |
| Documentación | Docs/GestorDocumental/TipologiasDocumentales/Produccion/Core/SCRUM-[ID]-actualizacion-tipologia-produccion/ |
| E2E y escenarios | Tools/e2e-agent/ |

Ruta HTTP candidata para revisión: PATCH /api/gestor-documental/tipologias-documentales/actualizacion/produccion/{idDocumento}. Confirmarla según las reglas locales y el contrato cerrado en 04. No es una ruta encontrada ni aprobada previamente.

## PRECONDICIONES Y FUENTES ESPECÍFICAS

Inspeccionar la implementación y evidencia del 04: contratos, permisos, resolución de documento, políticas, firmas, estado, escrituras parciales, auditoría y coordinación SQL/XML. No confiar solo en su resumen. Si faltan componentes indispensables, completar la dependencia dentro de su alcance técnico y ejecutar regresión; no simular que existen.

Leer en el legado:
- Gestion/WebFormProducionDocumental.aspx.vb: preparación/confirmación de edición.
- Gestion/ClassGaProducionDocumental.vb: Asigna_datos_interface_edicion_archivo, Activa_editar_documento_carpeta_expediente y Actualiza_indice_documento_producion.
- Gestion/Class_ra_pro_permisos_niveles.vb y la resolución de propietario del nivel.
- Gestion/Class_ra_pro_config_producion_documental.vb: ACTIVA_OBLIGA_TRD.
- Gestion/ClassGaExpediente.vb: estado, estructura e índice/XML.

El legado recibe ID_REGISTRO_PRODUCION_DOCUMENTAL y desde allí obtiene gabinete/documento/expediente. La API nueva puede usar la identidad base acordada en 04 solo si resuelve esa relación de forma inequívoca y autorizada. No intercambiar ambos IDs ni aceptar referencias contradictorias.

## REGLAS FUNCIONALES Y AUTORIZACIÓN DE PRODUCCIÓN

1. Comprobar el permiso independiente de Producción construido por 04. No aceptar los permisos de Workflow, Radicación o Migración como sustitutos.
2. Acreditar acceso al expediente/nivel durante la escritura. El legado permite abrir su edición si el usuario es propietario del nivel o, en otro caso, tiene ra_pro_permisos_niveles.cambiar_nombre_archivo=1 para ese nivel y usuario. Reproducir el control de recurso aplicable sin suprimirlo por el nombre del permiso ni reemplazarlo automáticamente por el permiso global. Si la separación de tipología requiere un cambio de política de acceso, presentarlo al usuario antes de implementarlo; no crear otro campo por suposición.
3. Resolver documento, inventario, expediente y su clasificación actual en servidor. Para el recorrido aprobado de Producción, acreditar el expediente del que deriva la selección; no inventar una alternativa sin expediente ni utilizar un expediente indicado por cliente para ampliar el catálogo.
4. Mantener la validación comprobada de gabinete aplicable al recorrido: INVENTARIO_DOCUMENTAL, APLICA_TRD y ASIGNA_UNIDAD. Verificar su representación real, sin portar errores de nombres/flags.
5. Bloquear expediente cerrado y firma electrónica/digital; error o incertidumbre al comprobar firma rechaza la operación.
6. Resolver el catálogo compatible de serie/subserie del expediente reutilizando las consultas verificadas. Comprobar semántica de tipologías transversales y estado activo contra el código/esquema antes de cerrar el filtro; no inventar una excepción por el nombre del campo.
7. Comprobar obligatoriedad en RA_PRO_CONFIG_PRODUCION_DOCUMENTAL.ACTIVA_OBLIGA_TRD. No autorizar null por el requiereTipologia=false auxiliar del GET: esa respuesta no consulta esta configuración. Configuración ausente o fallida no prueba permiso para quitar.
8. Selección positiva: actualizar ID y descripción de tipología, conservando nombre y todos los campos de clasificación anteriores.
9. Null permitido: limpiar únicamente ID/descripción de tipología y conservar nombre, área, serie, subserie y nombres. No conservar por accidente el ID anterior cuando la descripción quede vacía.
10. Comparar identidad de tipología, no solo texto. Dos IDs con igual descripción deben tratarse según sus identidades verificadas.
11. No exigir ni aceptar edición del nombre del documento para cumplir esta operación. La obligatoriedad del nombre de la ventana vieja no se traslada como campo editable al contrato nuevo.
12. No imponer UNICO u OBLIGATORIO de una regla de trámite a Producción sin una fuente/política aplicable comprobada.

## ESCRITURAS AUTORIZADAS Y REUTILIZACIÓN

El plan de mutación de Producción cambia solo:
- Tabla del gabinete: ID_TIPODOCUMENTO y TIPODOCUMENTO.
- Registro de inventario relacionado: ID_TIPO_DOCUMENTO y DESCRIPCION_TIPO_DOCUMENTO.
- ra_cert_indice_expediente.Tipologia_documental y Tipologia_Documental del nodo XML relacionado, cuando apliquen.
- Auditorías y metadatos técnicos de control definidos durante 04 y necesarios para consistencia.

Conservar NOMBRE, SEGUNDO_NOMBRE_DOCUMENTO, área/serie/subserie y sus nombres, asignación de expediente, páginas, formato y datos físicos. No ejecutar la actualización completa de clasificación de WF/RA. La respuesta debe permitir comprobar qué tipología quedó persistida.

Si un índice o enlace es inconsistente, resolver el fallo antes de escribir o rechazar con causa funcional; no actualizar solo el gabinete y ocultar el resto. Aplicar la coordinación SQL/XML del 04 con las particularidades de este plan.

## CASOS PARTICULARES DE PRUEBA Y E2E

- E2E positivo: asignar una tipología del catálogo acreditado del expediente y verificar ID/descripción en todas las representaciones; comprobar que nombre/clasificación permanecen exactamente iguales.
- Null permitido y null obligatorio, contrastando ACTIVA_OBLIGA_TRD; omisión y entradas inválidas.
- ID con igual descripción que otro; selección ajena al contexto; tipología transversal según la semántica comprobada.
- Propietario del nivel, usuario ajeno autorizado por nivel, usuario ajeno sin autorización y permiso de otro módulo. Revalidar acceso al escribir y no solo al cargar datos.
- Expediente cerrado, firmas electrónica/digital y fallo de consulta de firma; rechazos sin mutaciones.
- Relaciones de inventario/expediente inconsistentes y falta de configuración de obligatoriedad.
- XML único, varios y ausente; inyección de fallos, recuperación, auditoría y concurrencia.
- Production con respuesta HTTP serializada y correlación sanitizada; E2E del consumidor de Producción mediante API, no solo pruebas de un helper.
- Regresión focal de Workflow/Radicación si se modifica cualquier componente común; conservar evidencia propia de esta API.

## CRITERIOS DE ACEPTACIÓN PARTICULARES

Producción tiene su endpoint y documentación independientes; no altera el endpoint WF/RA ni incorpora el de Migración. Cambiar/quitar tipología preserva nombre y clasificación en SQL/XML según corresponda. La autorización por perfil y recurso se comprueba desde HTTP y los E2E de Producción forman parte del cierre de este prompt.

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

