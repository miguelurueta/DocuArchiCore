# Diseño — SCRUM-500: actualización de tipología en Workflow/Radicación

Estado: implementación en curso por instrucción de continuar el flujo. El diseño, la matriz 08 y la composición nativa cierran las definiciones 3.10..3.12; las verificaciones runtime siguen pendientes en las tareas de aceptación. D-01..D-16 conservan el alcance y las aclaraciones del usuario. Las evidencias 35/36 acreditan el plan, y 37/39/40/41 registran los primeros componentes instalados y probados; no constituyen aprobación de publicación.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-500.
- PR coordinador: https://github.com/miguelurueta/DocuArchiCore/pull/792.
- Contexto regenerado: openspec/context/multi-repo-context.md.
- Restricciones: openspec/context/OPSXJ_BACKEND_RULES.md; prevalece el registro DI modular exigido por el prompt específico.
- Fuente funcional: Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/SCRUM-PENDIENTE-actualizacion-tipologia-documental/EXPLORACION-Actualizacion-Tipologia-Documental.md y PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md en la misma carpeta.
- Antecedentes: SCRUM-303, SCRUM-304, SCRUM-309, SCRUM-393 y SCRUM-408 de Docs/GestorDocumental/TipologiasDocumentales/Core/.
- Evidencia propia: Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/Evidencias/.
- Normas del coordinador: AGENTS.md, Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08), estas últimas en la misma carpeta Core.

## Alcance aprobado y límites

SCRUM-500 implementará la API exclusiva de Workflow/Radicación, tres permisos independientes nuevos (Workflow, Radicación y Producción), la conexión del permiso existente de Migración y los componentes comunes requeridos por SCRUM-501/SCRUM-502. Los endpoints de Producción/Migración y su aceptación funcional pertenecen a esos tickets.

Una selección positiva en WF/RA aplica la clasificación de una regla del trámite/dirección acreditados. Quitar mediante null explícito conserva área, serie, subserie y nombres. Todas las variantes conservan nombre e índices ajenos; bloquean firma electrónica/digital y expediente cerrado, y rechazan incertidumbre relevante. No se modifican los contratos ni los IDs del GET existente. No se incluyen edición de nombre, firma, eliminación, reemplazo binario, terminación de tareas ni una UI nueva.

## Decisiones heredadas y trazabilidad

| Decisión | Aplicación en SCRUM-500 | Requisito |
|---|---|---|
| D-01 y D-02 | Conservar separadas las futuras APIs de Producción/Migración y preparar sus dependencias; no implementarlas aquí | RQ-08 |
| D-03 | Una selección positiva WF/RA aplica clasificación de la regla; comprobar UNICO excluyendo el propio documento | RQ-02, RQ-06 |
| D-04 | Campo IdTipologiaDocumental presente con positivo o null; omisión distinta de null | RQ-01, RQ-03 |
| D-05 y D-06 | Retirada condicionada por política acreditada; conservar clasificación y nombres | RQ-03, RQ-06 |
| D-07 y D-08 | Consultar ambas firmas; incertidumbre o consulta fallida impiden la escritura | RQ-05 |
| D-09 | Comprobar todos los expedientes asociados relevantes | RQ-05, RQ-06 |
| D-10 | Contexto solicitado explícito; permisos y controles de recurso independientes | RQ-01, RQ-04 |
| D-11 | Integrar permisos, resolución y persistencia comunes; separar efectos de cada variante | RQ-04, RQ-06, RQ-08 |
| D-12 | Pruebas, E2E y documentación propias con resultados por API | RQ-07, RQ-08 y normas LEG/DOC |
| D-13 | Admitir tipologías de otras series/subseries configuradas para el trámite en WF/RA; la clasificación actual no excluye por sí sola una selección | RQ-02; aclara D-03 sin cambiar el origen de selección |
| D-14 | Exigir inventario y registro del documento existentes y vinculados al gabinete/documento acreditados; ausencia de cualquiera bloquea toda variante de cambio | RQ-06; aclaración expresa del usuario durante el refinamiento |
| D-15 | No bloquear por ausencia acreditada de expediente; con documento/inventario válidos, continuar sin crear expediente/índice ni escribir XML de expediente | RQ-05, RQ-06; confirmación expresa del usuario, cierra P-05 |
| D-16 | No modificar almacenamiento existente; la actualización y recuperación de tipología usan componentes propios y capacidades reutilizadas sin cambiar sus contratos/comportamiento | RQ-06, RQ-08; límite explícito del usuario tras la revisión de almacenamiento |

## Arquitectura propuesta

El Controller autenticado valida binding y contexto de claims, delega al servicio/caso de uso y traduce el resultado a AppResponses y HTTP. El servicio coordina interfaces de resolución/autorización, restricciones, planificación, persistencia y auditoría. AutoMapper sigue la organización existente. SQL y conexión/transacción pertenecen a Repository; no se trasladan a Controller.

El plan de mutación distingue aplicar clasificación de regla WF/RA, cambiar solo tipología y quitarla conservando clasificación. La variante se determina por la operación del servidor, nunca por una capacidad libre del cliente. En este ticket solo se publica la primera API; la preparación interna de las otras variantes no acredita sus endpoints.

P-01: rutas HTTP y físicas confirmadas por el usuario el 2026-11-20:

| Repositorio | Ruta confirmada |
|---|---|
| DocuArchi.Api | Controllers/GestorDocumental/TipologiasDocumentales/Actualizacion/WorkflowRadicacion/ |
| MiApp.DTOs | DTOs/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| MiApp.Models | Models/GestorDocumental/TipologiasDocumentales/Actualizacion/, solo para modelos necesarios; perfiles en sus rutas actuales |
| MiApp.Services | Service/GestorDocumental/TipologiasDocumentales/Actualizacion/, separando responsabilidades cuando corresponda |
| MiApp.Repository | Repositorio/GestorDocumental/TipologiasDocumentales/Actualizacion/ |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/, Tools/e2e-agent/ y la carpeta documental propia |

DI se amplía en DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs, junto al registro actual AddTipologiasDocumentales. Mantener Program.cs con llamadas de alto nivel. No se fijan nombres definitivos de clases o firmas antes de cerrar fuentes y contrato.

## Contrato y resolución de identidad

P-01 confirmada: PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}.

IdDocumento identifica el documento almacenado, no el inventario ni el registro de producción. El gabinete y contexto deben resolver una identidad inequívoca. El contrato completo está definido técnicamente en 06-Contrato-HTTP.md de la carpeta propia, conforme al encargo del usuario y las normas de tasks.md: Contexto/NombreGabinete/IdTipologiaDocumental presente; WF requiere IdTareaWf y admite hint IdRutaWf y Radicado; RA requiere Radicado y admite Tipo entrante/saliente para desambiguar. Sus tipos, presencia/null, mezcla de contextos y validaciones están fijados allí. Usuario/alias/clasificación se obtienen en servidor.

El discriminador de contexto admite solo WORKFLOW o RADICACION y selecciona su permiso antes de resolver tipologías. La existencia de IDs Workflow no transforma una operación de Radicación. Alias y usuario proceden del servidor. No aceptar nombres/descripciones del cliente como fuente de persistencia o auditoría.

Usar binding que distinga presencia de IdTipologiaDocumental y null, con pruebas de JSON serializado. Rechazar cero, negativos, omisión y tipos incorrectos antes de escribir.

P-02: conservar el ID público tipo_doc_series.Id_Tipo_Doc_Series y resolver la regla por trámite/dirección/ID. La lectura real no encontró multiplicidades en esa combinación ni IDs repetidos en el catálogo; no se requiere agregar un ID de regla al DTO ni cambiar el GET para los datos observados. Revalidar cardinalidad en cada escritura y conservar la PK de la regla internamente. P-04 define 409/TIPDOC-UPD-CONTEXT-AMBIGUOUS para multiplicidad acreditada, sin seleccionar First() ni rechazar una clasificación distinta por sí sola.

D-13 aclara que es válido seleccionar tipologías de otras series/subseries respecto de la clasificación actual del archivo. No filtrar ni rechazar por esa diferencia. Dos opciones con igual descripción pero distintos IDs de catálogo no constituyen la ambigüedad de P-02. El 409 de P-04 corresponde a un conflicto o destino realmente indeterminado, nunca a la diversidad de clasificaciones ofrecidas.

El universo de búsqueda ya está definido por D-03 y las secciones 4.1 y 8 de la exploración: reglas de lista de chequeo del trámite/dirección acreditados. PROMPT-04 exige expresamente esa asociación y rechaza reglas ajenas al trámite/dirección. La regla elegida puede pertenecer a otra serie/subserie respecto del archivo actual; se aplica su clasificación conforme a D-03. No se necesita una decisión nueva sobre habilitar el catálogo completo ni se traslada a WF/RA la conservación de clasificación propia de otras APIs.

La resolución propuesta sigue estos pasos:

1. Obtener trámite y dirección desde el contexto autorizado de escritura.
2. Buscar reglas aplicables al ID público dentro de ese trámite/dirección, conservando ID_TIPO_DOCUMENTAL_CHEQUEO y clasificación. Exigir exactamente una; una lectura acotada debe permitir detectar al menos dos, sin ocultarlas con Limit=1.
3. Resolver el catálogo por ID público y Series_Documentales_Id_Series de la regla, pues su PK es compuesta. Si la regla tiene subserie, acreditar la relación subserie/serie y que tipos_doc_subseries_Id_Tipos_Doc_SubSerie corresponda al ID público seleccionado y validado en tipo_doc_series. El preflight real 142/147/148 y el catálogo productivo existente demuestran que esa referencia no se resuelve leyendo tipos_doc_subseries: 195 reglas con subserie usan el ID público y ninguna tiene la fila histórica que el lector nuevo exigía. No exigir esa fila ajena al catálogo operativo ni crearla para permitir la operación. Conservar rechazo de regla ausente/ambigua, referencias contradictorias y catálogo/serie/subserie/área incoherentes. Detalle del caso real y corrección en 15-Caso-Real-RA-16281.md de la carpeta propia.
4. Tomar área/serie/subserie y nombres desde las fuentes de la regla según D-03. No exigir que sub_serie_id_serie del catálogo coincida con la subserie de la regla: se observaron 63 diferencias y la exploración fija la regla como fuente de la clasificación de destino.
5. Sin regla o referencias válidas: rechazar sin escribir y clasificar la causa en P-04. Con una sola regla válida, continuar las demás restricciones y usar sus flags sin agruparlos con los de otras reglas. Una multiplicidad inesperada no autoriza una selección arbitraria ni una combinación de clasificaciones.

La prueba futura debe distinguir tipologías con IDs distintos y reglas distintas con el mismo ID público; no basta probar un catálogo sin duplicados.

Hallazgo adicional de fuente: Gestion/Class_ra_tipo_doc_series.vb, Retorna_nombre_tipo_documental, consulta tipo_doc_series.Id_Tipo_Doc_Series incluso para la llamada con subserie. Sus parámetros id_serie e id_Sub_serie no filtran esa consulta. Esto demuestra el catálogo consultado por ese helper, pero no que las dos referencias guardadas en cada regla coincidan ni que exista una clave única por trámite/dirección/ID público.

Se ejecutó Sql/02-verificar-reglas-tipologia.sql y dos comprobaciones complementarias de solo lectura con la configuración del coordinador. Evidencias 11/12/13: 277 reglas, ninguna sin ID público/catálogo/serie; 195 con subserie, ninguna sin referencia ni con las dos referencias de tipo distintas; ninguna combinación trámite/dirección/ID repetida y ningún ID de catálogo repetido. Hay 63 diferencias entre subserie de regla y catálogo, sin diferencias de serie. Se conservan como dato observado, sin corregirlas ni declararlas errores automáticamente.

El DDL observado muestra InnoDB en ambas tablas, PK de regla ID_TIPO_DOCUMENTAL_CHEQUEO y PK de catálogo (Id_Tipo_Doc_Series, Series_Documentales_Id_Series). Los índices de la regla por trámite/tipología no son únicos. No se necesita una nueva migración por una ambigüedad no observada; el código debe validar cardinalidad y referencias al resolver y revalidar antes de persistir.

## Reutilización comprobada y límites

| Componente real | Capacidad inspeccionada | Límite que debe conservar el diseño |
|---|---|---|
| IDapperCrudEngine.GetAllBeginTransAsync | Conexión/transacción recibidas; FOR UPDATE en MySQL/MariaDB/PostgreSQL y hint en SQL Server | Verificar proveedor, motores, índices, orden de bloqueo y cancelación; no demuestra aislamiento distribuido |
| IDapperCrudTransactionalEngine.UpdateExactBeginTransV2Async | UpdateValues y filtros parametrizados; retorna TotalRecords mediante SetSuccess | Success=true con cero filas no demuestra una actualización; revisar semántica del proveedor y misma asignación |
| ContextoDocumentalRepository | Radicado/usuario y relación de gabinete; consultas de tarea/ruta | Contexto de lectura no equivale por sí solo a autorización de escritura |
| WorkflowContextResolver | Identidad Workflow, ruta, actividad, estado operativo y asignación directa | Comprobar aplicabilidad a actualización; no habilitar tareas de grupo ni relajar acceso por suposición |
| RadicacionContextResolver | Fuente canónica de radicado y validación del campo de relación | Acreditar documento y capacidad de escritura, además de resolución del contexto |
| SolicitaListaTipologiasDocumentalesRepository | Catálogo, reglas y OBLIGA_LISTA_CHEQUEO | El GET agrupa reglas; Limit=1/ausencia=false no autorizan una retirada |
| FirmaElectronicaDocumentoRepository | Último certificado por documento/gabinete | El resultado actual no conserva identidad de versión; extender lectura interna para distinguir actual/histórica sin cambiar el GET. No se identificó marca de retirada; no inferirla de revocación del certificado |
| ExpedienteIndiceXmlWriter.UpdateAsync | Semáforo por archivo en proceso, temporal, respaldo e inserción de nodo | Hace AppendChild; no sirve como actualizador de tipología existente ni prueba bloqueo entre procesos |

## Política, permisos y relaciones

P-03: el agente preparó Sql/01-agregar-permisos-tipologia-mysql51.sql con tres ALTER directos y el usuario informó su ejecución. Las lecturas autorizadas posteriores verificaron independientemente las tres columnas int(11), NOT NULL, DEFAULT 0. No se repite la migración ni se conceden capacidades a usuarios. Evidencias 14..17/19 incluyen columnas, motores, claves, índices, relaciones y recuentos para el alcance declarado en Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/02-Acceso-Restricciones-Y-Relaciones.md. Las tablas documentales y los 40 gabinetes observados usan InnoDB; esta observación no certifica otros ambientes ni aislamiento distribuido.

La confirmación histórica se conserva en Evidencias/08-aplicacion-permisos-reportada.json y su verificación independiente en 14-esquema-politica-firmas-expediente.json. El agente solo ejecutó lecturas. P-05 queda resuelta mediante D-14/D-15; la parte restante del refinamiento se concentra en contrato HTTP, protocolo de persistencia y composición.

Campos verificados y capacidades a conectar: UTIL_WF_UPDATE_TIPOLOGIA / wf.documentos.cambiar-tipologia, UTIL_RA_UPDATE_TIPOLOGIA / ra.documentos.cambiar-tipologia y UTIL_PR_UPDATE_TIPOLOGIA / gd.produccion.documentos.cambiar-tipologia. Preservar UTIL_MIGRA_UPDATE_TIPOLOGIA / gd.mig.update.tipologia. El SQL de tres sentencias se ejecuta una sola vez por columna; no es un script idempotente y no requiere otra migración.

Conectar modelos de perfiles, lectura existente y asignación de capacidades al iniciar sesión, constructor de claims, catálogo, metadatos y renovación. Conforme a la aclaración del usuario, la configuración persistente de los flags se realiza mediante SQL manual autorizado; los lectores recuperan el perfil por identidad y alias del módulo. No se exige otro CRUD ni administración externa. El documento 33 y la evidencia 285 conservan el criterio anterior de 4.28 y acreditan persistencia/relectura con los componentes reales en MySQL desechable. Corregir la tabla declarada en RadicacionPermissionMetadata y el campo del metadato gd.mig.update.tipologia con pruebas. AdministracionClaimsProvider filtra ADM_; registrar solo en adm_permiso no basta para emitir estas capacidades. Revocar un flag se refleja en un JWT reemitido; no modifica los claims de un token ya emitido.

Las reglas de acceso al recurso, firmas, estado y obligatoriedad se ejecutan también ante null y misma asignación. La matriz detallada y sus fuentes están en 02-Acceso-Restricciones-Y-Relaciones.md de la carpeta propia; evidencia 18 conserva sus hashes. Controles concretos:

- Workflow: identidad canónica, ruta/actividad y estado activo, propietario efectivo sin contradicciones y relación acreditada del documento. Distinguir tareas seleccionadas/no seleccionadas: el lector de bandeja exige FECHA_SELECCION IS NULL y no puede usarse como autorización universal. Radicación: actor IdUsuarioRadicador y relación del radicado/documento, sin sustituirlo por usuario de gestión. Revalidar antes de escribir y no conceder acceso por pertenencia a grupo.
- Política: OBLIGA_LISTA_CHEQUEO por trámite/dirección (18 configuraciones con 0, 31 con 1). Solo una configuración válida con 0 permite null tras las demás restricciones; ausencia, multiplicidad, valor desconocido o consulta fallida no equivalen a false.
- Firmas: comprobar fuentes digitales y certificado de documento/versión actual. De 54 certificados ligados a versión, 42 son históricos y 12 activos; no bloquear por una firma exclusivamente histórica sin acreditar la actual. Digital 0 no anula firma electrónica. Información ausente, inconsistente o fallida impide escribir conforme a D-08. No interpretar certificado revocado como firma retirada.
- Expediente: combinar vínculos directos de inventario y de índice; comprobar todos los asociados. Solo estado 1 acredita disponibilidad. Otro valor, null, consulta fallida o ID positivo sin fila impiden escribir. No se observaron multiplicidades en los datos, pero las claves no garantizan su ausencia futura.

D-14 confirmada por el usuario: deben existir tanto el registro del documento en su gabinete como un inventario único y válido en registro_producion_documental, vinculados a la identidad documental acreditada. Si falta cualquiera, bloquear sin modificar ninguna representación, crear registros faltantes ni auditar un cambio exitoso. Aplicar también ante null y misma asignación. Revalidar existencia y vínculo dentro del protocolo de persistencia; una desaparición concurrente no se convierte en éxito por cero filas.

P-05 resuelta por D-15: no bloquear el cambio por ausencia acreditada de expediente directo y por índice. Con ambos registros requeridos presentes y válidos, continuar todas las demás validaciones y actualizar gabinete/inventario con la auditoría del cambio, sin crear expediente/índice ni escribir XML de expediente. Esta regla también aplica a null y misma asignación; su auditoría concreta conserva el cierre pendiente de P-04. Si aparece una asociación antes de persistir, revalidar sus restricciones y representaciones conforme al protocolo de concurrencia; no continuar usando una ausencia ya desactualizada. Una consulta fallida o una referencia rota no equivalen a ausencia legítima. Los 3.209 inventarios observados no acreditan por sí solos cada registro del gabinete.

## Persistencia, concurrencia y recuperación

Precisión del usuario: esta API no agrega ningún documento al XML. Localiza el DocumentoIndizado ya existente por su Id de inventario y actualiza exclusivamente Tipologia_Documental; conserva los demás nodos/campos. Si el documento no está en un XML aplicable, rechazar sin agregarlo. La pregunta previa sobre incorporación simultánea se retira como decisión solicitada al usuario: fallos/conflictos son una obligación técnica del recorrido puntual, no una ampliación a almacenamiento o incorporación de documentos.

D-16 limita el alcance: no modificar DocumentStorageOrchestrator, StorageTransactionCoordinator, StoragePhysicalPhaseExecutor, ExpedienteIndiceXmlWriter ni los compensadores de almacenamiento, sus contratos/DI/configuración o esquema. Tampoco cambiar indirectamente su comportamiento mediante utilidades compartidas, decoradores o sustituciones de servicios. Los hallazgos de la revisión se conservan como referencia; no son correcciones de SCRUM-500 ni una condición para terminarlo. La nueva actualización tendrá su propio recorrido de modificación/recuperación; las capacidades existentes podrán invocarse sin alterarlas cuando su semántica corresponda.

P-06 debe acreditar compatibilidad con escritores existentes sin exigir que almacenamiento adopte un nuevo bloqueo/protocolo. La exclusión entre solicitudes de la API nueva no demuestra exclusión con escritores que no participan. Resolver y probar esa interacción dentro del alcance autorizado; no prometer coordinación global ni restaurar respaldos completos sobre cambios posteriores por suposición. Si el diseño candidato requiere cambiar almacenamiento, descartarlo o replantearlo y conservar explícita la limitación técnica.

La definición concreta vigente de recuperación está en 07-Recuperacion-Propia-Tipologia.md y su aceptación en la matriz 08. Reutiliza ra_log_inventario (PK verificada) como auditoría transaccional del cambio y manifiestos/respaldos propios para XML; no requiere otra tabla. El control propio no acredita exclusión de escritores ajenos al protocolo. La definición está cerrada; las operaciones, ventanas de fallo y pruebas de apagado deben acreditarse en 4.51..4.53 y 6.13, sin pedir una nueva decisión funcional ni modificar almacenamiento.

P-06 conserva esta secuencia general, detallada en ese documento:

1. Resolver identidad y fuentes autorizadas. Determinar todas las filas/archivos afectados y su orden de bloqueo.
2. Adquirir bloqueo por expediente/documento con el alcance requerido por la topología; un SemaphoreSlim local no cubre varios procesos.
3. Abrir conexión/transacción y releer bajo bloqueo clasificación, reglas, política, firmas y relaciones; comprobar UNICO sin contar el propio documento.
4. Construir una mutación explícita con valores anteriores reales. Si hay XML, localizar exactamente el DocumentoIndizado existente y preparar contenido y respaldo sin insertar un nodo duplicado.
5. Aplicar escrituras SQL parametrizadas y auditoría en la transacción; comprobar filas esperadas y no convertir cero en éxito por defecto.
6. Preparar un manifiesto durable propio antes del primer reemplazo, incluyendo identidad/PK de auditoría y hashes; reemplazar XML conservando respaldo y confirmar SQL después de los reemplazos. Resolver commit incierto por auditoría exacta tras acreditar que terminó la transacción anterior. La durabilidad del filesystem debe probarse, sin prometer atomicidad distribuida.
7. Confirmar resultados persistidos antes de devolver éxito. Conservar respaldo/evidencia mientras haya incertidumbre; distinguir causa principal, rollback fallido y compensación fallida.

El diseño fija reemplazos XML antes del commit y recuperación por auditoría/hashes desde un proceso nuevo; probar las ventanas de fallo es obligatorio. La aceptación distingue participantes propios y conflictos externos observables, con los límites explícitos de la matriz 08. No se promete exclusión global ni basta guardar XML antes del commit.

Inspección adicional de persistencia: ExpedienteIndiceXmlWriter usa nombres fijos .tmp/.bak, elimina el respaldo antes de retornar y su bloqueo es SemaphoreSlim del proceso. No permite conservar un respaldo identificado por operación hasta confirmar el SQL, ni prueba exclusión frente al legado u otros procesos. StorageDbCompensationRepository y StorageDeleteCompensationRepository escriben ra_log_sotorage_compensacion; registran compensaciones de alta/eliminación, no un protocolo de actualización recuperable de tipología. DocumentStorageOrchestrator ejecuta compensación tras el fallo físico post-commit mediante planes propios de almacenamiento. No aplicar esos planes a un documento existente: no equivalen a restaurar su clasificación anterior. Las fuentes están registradas en Evidencias/20-fuentes-persistencia-refinamiento.json de la carpeta propia.

| Ventana de fallo a resolver en R.7 | Resultado exigido y límite actual |
|---|---|
| Antes de modificar SQL/XML | Abortar sin efectos; limpiar únicamente temporales de la operación |
| SQL modificado sin commit, XML aún original | Rollback verificable y XML original conservado; una caída no debe perder evidencia de preparación |
| Uno o varios XML reemplazados antes de confirmar SQL | Restaurar exactamente los anteriores si se acredita que no hubo commit, o completar el destino si se acredita el commit; conservar respaldos y evidencia durable ante resultado incierto |
| SQL confirmado con XML pendiente o reemplazo parcial | No devolver éxito; completar o recuperar según el protocolo aprobado, impidiendo nuevas operaciones incompatibles mientras se resuelve |
| Commit de resultado incierto o recuperación fallida | Releer estado durable bajo exclusión; no reintentar ni compensar a ciegas, no borrar respaldos y separar causa principal/secundaria en diagnóstico |

Esta matriz concreta los oráculos pendientes; no declara implementados manifiesto, recuperador ni bloqueo. 07-Recuperacion-Propia-Tipologia.md define el uso de capacidades existentes y los componentes propios candidatos; R.7 sigue abierta por la condición de escritores del ambiente y la verificación requerida. La recuperación en memoria mediante catch no cubre una caída del proceso.

Revisión solicitada del recorrido completo de almacenamiento: 03-Revision-Almacenamiento-Expediente.md de la carpeta propia documenta H-01..H-06 y evidencia 24/25. Se confirma que el índice XML solo se intenta con estado_expediente_electronico=2; esto es distinto de ESTADO_EXPEDIENTE=1 para disponibilidad. Antes de escribir XML en la nueva API, acreditar su aplicabilidad real y conservar el control de estado del expediente aunque no aplique archivo. El nodo existente se identifica por ID de inventario; no recalcular folios, orden, fechas o huellas al cambiar tipología. El fallo XML del almacenamiento se captura como POST_COMMIT_INCONSISTENCY, deja Completed y no llega al resultado público; ese comportamiento tolerante, documentado por SCRUM-185, no satisface la exigencia de coherencia de PROMPT-04. Su compensador físico puede eliminar el XML compartido y sus planes DB anulan/eliminan registros; no utilizarlos como restauración de una tipología existente. Las 10 pruebas focales existentes pasaron, incluida la que exige Completed ante ese fallo; no prueban recuperación durable. P-06 permanece abierta, sin decidir otra tabla ni modificar almacenamiento en este refinamiento.

P-04 definida técnicamente según las normas de las tareas: comprobar todas las restricciones y responder 200 con valores persistidos y CambioAplicado=false si coinciden todos los efectos/representaciones, sin generar una mutación/auditoría de cambio ficticia. Igualdad del ID de tipología no basta: en selección positiva WF/RA la clasificación completa resultante de la regla debe coincidir y las representaciones afectadas deben ser coherentes. Si la tipología ya coincide pero la clasificación difiere, se planifica la actualización autorizada por D-03. Cero filas afectadas tampoco acredita por sí solo igualdad; releer según el protocolo y distinguir recurso ausente o conflicto.

HTTP definido en 06-Contrato-HTTP.md: 200 con/sin cambio, 400 binding, 401 autenticación, 403 autorización, 404 inexistencia después de controles de exposición, 406/415 negociación/contenido, 409 restricciones/conflicto acreditados y 500 fallo técnico o recuperación pendiente. Catálogo TIPDOC-UPD-* propio de la operación nueva, AppResponses y diagnóstico ERR-01..08 también en Production. Conservar GET V1/V2 y configuración global; no atribuir un 500 a ausencia ni permitir reintentos automáticos por RequestId.

El contrato HTTP vigente está en 06-Contrato-HTTP.md; 04-Contrato-Http-Y-Recuperacion-Propuesta.md conserva la secuencia candidata de recuperación. La lectura 27 confirma auditoría InnoDB y una discrepancia entre el esquema de ra_log_sotorage_compensacion y los escritores actuales, fuera del alcance de modificación D-16. LogDocuarchiRepository aporta inserción bajo conexión/transacción recibidas, pero no demuestra journal ni identidad única de operación. P-04 queda definida como diseño técnico; P-06 sigue abierta para exclusión compatible con escritores intactos, registro durable, prueba de commit y recuperación verificable. No se decide otra tabla por esta inspección.

## Diagnóstico, pruebas y documentación

Reutilizar catálogo/descriptor/factoría actuales con una extensión compatible y diagnóstico controlado. Preservar causa entre QueryResult fallido, repositorio, servicio y HTTP; no reenviar ErrorMessage/ex.Message sin garantía de limpieza. Separar Code/UserMessage de diagnóstico, mantener message del GET y RequestId; sanitizar antes de truncar. Correlacionar logs con requestId y campos seguros. El diagnóstico público debe funcionar en Production.

Registrar arquitectura con apiErrorReview.scope=new_api y evidencia ejecutada de ERR-01..08; revisión semántica LEG por miembro/hash; validación local DOC contra fuentes reales. No se emite passed ni se inventan símbolos antes de implementar.

Pruebas: JSON positivo/null/omisión/tipo incorrecto; permisos cruzados y acceso por recurso; reglas ausentes/ambiguas y subseries; obligatoriedad; firmas conocidas/desconocidas; expediente cerrado/inconsistente; unicidad y concurrencia; filas cero y misma asignación; auditoría; XML sin nodo/con nodo/duplicado; fallos de SQL, reemplazo, commit y rollback; causa conocida/desconocida y Production; regresión V1/V2 del GET. Integración y E2E requieren esquema y ambiente/cuentas autorizados. El inventario local ya identifica runners para reutilización; no equivale a ejecutarlos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: https://github.com/miguelurueta/DocuArchiCore/pull/792

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contrato nuevo aditivo y regresión de DTO/JSON vigente |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | DTOs mergeados; perfiles/modelos nuevos compatibles y sin cambios de almacenamiento |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | Dependencias mergeadas; SQL parametrizado y pruebas focales/integración aislada |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Dependencias mergeadas; reglas, causa/diagnóstico y recuperación propia verificadas |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | Dependencias mergeadas; HTTP/DI/Production y regresión GET; almacenamiento intacto |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | PRs satélite mergeados; reconstrucción/API y pruebas propias; revisión ERR/LEG/DOC vigente |

Plan de composición definido desde los ProjectReference reales: Models referencia DTOs; Repository referencia DTOs/Models; Services referencia DTOs/Models/Repository; API referencia las cuatro capas. La secuencia usa cambios aditivos y conserva firmas/contratos existentes, sin cambios de almacenamiento. No requiere PR en Abstractions/Web ni frontend. La reconstrucción completa se concentra en la integración final; cada satélite conserva su build/pruebas pertinentes y revisión LEG/ERR del alcance. Usar los workflows existentes; no agregar tareas a CI.

El merge de una dependencia se comprueba antes del consumidor; actualizar/validar el checkout de compilación del consumidor con esos commits. La tabla es el plan requerido de SCRUM-500, no afirma PRs satélite creados, merges o validaciones ejecutadas. Los SHA y estados publicados deberán corresponder a las revisiones reales.

Pendiente operativo explícito: sync/estado inicial declararon traceability_only para los cinco satélites porque no se configuró OPSXJ_IMPLEMENTATION_REPOS. El alcance funcional aprobado ya requiere esas capas, pero el código actual omite satélites declarados de trazabilidad y no los promueve por diff. La tabla no altera por sí sola esa declaración. Reconciliar impacto y dependencias por una vía soportada antes de implementación/publicación satélite; no editar solo sync, forzar un publish/resume, cambiar identidades/SHA ni crear PR vacíos. No se modificó orchestration-state.json durante esta definición.

## Criterio de salida del refinamiento

Cerrar P-01..P-06 y V-01..V-10 aplicables, confirmar contrato y fuentes, completar la composición de PR y producir tareas atómicas trazadas a D/RQ con verificación. Solo entonces pasar a implementación. openspec validate comprueba estructura; no aprueba decisiones, esquema ni comportamiento.
