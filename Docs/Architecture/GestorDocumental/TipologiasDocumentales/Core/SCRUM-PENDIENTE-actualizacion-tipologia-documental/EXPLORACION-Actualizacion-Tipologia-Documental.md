# Exploración consolidada — Actualización de tipología documental

## 1. Estado, propósito y límites de la evidencia

- Fecha de consolidación: 2026-11-20.
- Estado: exploración consolidada y prompts 04, 05 y 06 redactados/revisados textualmente; implementación no iniciada.
- SCRUM: pendiente de identificación. La carpeta usa el marcador explícito SCRUM-PENDIENTE y debe renombrarse cuando se confirme el ticket; no corresponde a SCRUM-303, 304, 309, 393 ni 408.
- Destino autorizado: Docs/Architecture/GestorDocumental/TipologiasDocumentales/.
- Objetivo: servir de base trazable para los prompts de implementación de tres APIs de cambio de tipología: Workflow/Radicación, Producción y Migración.
- Método: inspección estática de fuentes del legado y repositorios hermanos, contraste con documentación existente y consolidación de las aprobaciones de esta conversación.

Este documento separa hechos comprobados, decisiones aprobadas, recomendaciones técnicas y verificaciones pendientes. Las aprobaciones funcionales no convierten en existentes un endpoint, una columna, un claim o una prueba que todavía no se han implementado.

No se consultó un esquema desplegado ni datos reales; no se ejecutaron operaciones autenticadas, escrituras SQL, compilación, pruebas funcionales o integración. Los hashes del anexo identifican bytes locales; no certifican funcionamiento en un ambiente.

La búsqueda realizada en los controladores y componentes relacionados de las copias locales no encontró una API moderna dedicada a cambiar la tipología de un documento existente. Sí existe la consulta GET /api/gestor-documental/tipologias-documentales. Este hallazgo no afirma ausencia en ramas remotas, despliegues u otros repositorios no inspeccionados.

## 2. Antecedentes que deben conservarse separados

La actualización de documentos existentes es un cambio distinto de la consulta del catálogo, sus contextos y su obligatoriedad. Debe enlazar la documentación anterior y mantener contratos, pruebas y evidencia propios.

- [SCRUM-303: consulta de tipologías para carga](../../../../../GestorDocumental/TipologiasDocumentales/Core/SCRUM-303-tipologias-documentales-carga-archivos/01-Resumen.md).
- [SCRUM-304: resolución de contextos externos](../../../../../GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/01-Resumen.md).
- [SCRUM-309: ruta Workflow opcional](../../../../../GestorDocumental/TipologiasDocumentales/Core/SCRUM-309-idrutawf-opcional-contexto/01-Resumen.md).
- [SCRUM-393: obligatoriedad de tipologías](../../../../../GestorDocumental/TipologiasDocumentales/Core/SCRUM-393-obligatoriedad-tipologias-documentales/01-Resumen.md).
- [SCRUM-408: contextos explícitos y extensibles](../../../../../GestorDocumental/TipologiasDocumentales/Core/SCRUM-408-contextos-explicitos-extensibles/01-Resumen.md).
- [Exploración previa de obligatoriedad](../obligatoriedad-tipologias-documentales/EXPLORACION-Obligatoriedad-Tipologias-Documentales.md).
- [Exploración previa de contextos](../contextos-explicitos-extensibles/EXPLORACION-Contextos-Explicitos-Extensibles.md).

Las implementaciones previas del GET no implementan por sí mismas las validaciones de esta escritura. No se debe atribuir a sus pruebas cobertura de cambio de tipología.

## 3. Decisiones funcionales aprobadas por el usuario

Las decisiones siguientes provienen de aprobaciones explícitas en la conversación. Sus identificadores son locales a esta exploración, no tickets Jira.

| ID | Decisión aprobada | Consecuencia |
|---|---|---|
| D-01 | La operación nueva de Producción cambia solo tipología. | Conserva el nombre del documento; no reproduce la edición conjunta de nombre y tipología del legado. |
| D-02 | Migración cambia solo tipología dentro de la clasificación actual. | Conserva área, serie y subserie; debe validar compatibilidad de la selección con ese contexto. |
| D-03 | En Workflow y Radicación, una selección positiva aplica la clasificación de la regla de lista de chequeo asociada al trámite. | El backend resuelve y aplica área, serie, subserie y tipología desde la regla. |
| D-04 | Quitar una tipología se representa mediante IdTipologiaDocumental: null. | No se utiliza -1 como representación pública propuesta para la API nueva. |
| D-05 | Solo se permite quitar la tipología si la configuración aplicable no la exige. | La comprobación corresponde al backend y debe identificar la fuente de política por módulo. |
| D-06 | Al quitar la tipología se conservan área, serie, subserie y sus nombres. | Se quitan únicamente el ID y la descripción de tipología; se sincronizan sus representaciones asociadas. |
| D-07 | Se bloquea el cambio cuando el documento está firmado, en todos los módulos. | Comprende firma electrónica y firma digital. |
| D-08 | Si no puede comprobarse el estado de firma, se rechaza el cambio. | Un error de consulta no equivale a documento sin firma. |
| D-09 | Se bloquea el cambio cuando el expediente asociado está cerrado. | El servidor verifica el estado; no basta la pantalla o un dato enviado por el cliente. |
| D-10 | Separar la implementación en tres APIs: Workflow/Radicación, Producción y Migración. | Cada API tiene su implementación y pruebas de comportamiento; comparte componentes cuando corresponde, sin mezclar sus reglas ni permisos. |
| D-11 | Integrar los contenidos de los prompts 00, 01, 02 y 03 dentro del prompt 04 de Workflow/Radicación. | Los componentes comunes se implementan en 04; las APIs de Producción y Migración permanecen separadas. |
| D-12 | Cada API incluye sus E2E, validaciones, documentación técnica y evidencia de cierre. | Se retiran 07 y 08 como prompts independientes y se distribuyen sus obligaciones en 04, 05 y 06. |

La conservación de clasificación en D-06 se aplica al envío de null. No revoca D-03 para una selección positiva en Workflow/Radicación.

### 3.1 Matriz consolidada del resultado funcional

| Módulo | Asignar tipología positiva | Quitar con null | Nombre del documento |
|---|---|---|---|
| Workflow | Aplica tipología y clasificación de la regla del trámite. | Quita tipología y conserva clasificación, si la política lo permite. | Fuera de la operación. |
| Radicación | Aplica tipología y clasificación de la regla del trámite. | Quita tipología y conserva clasificación, si la política lo permite. | Fuera de la operación. |
| Producción | Cambia tipología dentro del contexto del expediente. | Quita tipología y conserva clasificación, si la política lo permite. | Se conserva por D-01. |
| Migración | Cambia tipología compatible con la clasificación actual. | Quita tipología y conserva clasificación, si la política lo permite. | Fuera de la operación. |

En todos los casos rigen autorización, bloqueo por firma electrónica/digital y bloqueo por expediente cerrado. La semántica exacta de estados desconocidos o enlaces inconsistentes queda en las verificaciones técnicas; no se presume que estén autorizados.

## 4. Comportamiento comprobado en el legado

Raíz inspeccionada: D:/imagenesda/DocuachiNet/DocuArchiNet/.

### 4.1 Workflow y Radicación comparten una rutina

Los manejadores de Workflow y Radicación llaman a la sobrecarga de siete parámetros de Actualiza_tipo_documento_lista_chequeo, definida en workflow/ClassWorkflowDigitalizacion.vb:1113 (F-01).

Su entrada real es:

| Parámetro | Significado observado |
|---|---|
| id_imagen | ID del documento almacenado en el gabinete. |
| id_tipo_lista_chequeo | ID_TIPO_DOCUMENTAL_CHEQUEO; no es directamente el ID de tipo_doc_series. |
| nombre_gabinete | Tabla del gabinete que contiene el documento. |
| nombre_tipo_old | Texto utilizado como valor anterior en la auditoría. |
| id_tipo_configuracion_tramite | Configuración consultada para OBLIGA_LISTA_CHEQUEO cuando no es cero. |
| radicado | Enlace utilizado en la validación de unicidad. |
| valor_cambio, ByRef | Devuelve la descripción de la tipología aplicada. |

Recorrido observado:

1. Consulta las opciones del gabinete en system1 y exige APLICA_TRD e INVENTARIO_DOCUMENTAL.
2. Si recibe configuración distinta de cero, consulta OBLIGA_LISTA_CHEQUEO; rechaza -1 cuando la selección es obligatoria.
3. Busca inventario por ID_DOCUMENTO_DOCUARCHI_ALMACEN y NOMBRE_GABINETE.
4. Recupera la regla seleccionada de ra_dig_tipos_docum_lista_chequeo.
5. Si UNICO=1, verifica existencia por ENLASE/radicado, tipología, serie y, cuando corresponde, subserie.
6. Resuelve los identificadores y nombres de la clasificación.
7. Prepara los cambios en gabinete, inventario y, si hay índice asociado, ra_cert_indice_expediente y su XML.
8. Inserta auditorías, guarda el XML cuando aplica y confirma la transacción MySQL.
9. Devuelve YES o un texto de error.

El selector viejo consulta ID_TIPO_DOCUMENTAL_CHEQUEO y la descripción de tipo_doc_series, filtrando por trámite entrante/saliente (radicador/ra_dig_tipos_docum_lista_chequeo.vb:298, F-04).

La regla contiene dos referencias que deben verificarse al adaptar IDs: tipo_doc_series_Id_Tipo_Doc_Series y tipos_doc_subseries_Id_Tipos_Doc_SubSerie. La rutina selecciona la segunda cuando la regla tiene subserie. No se comprobó con datos desplegados que ambas referencias sean intercambiables.

Entradas de pantalla comprobadas:

- workflow/Webworkflow.aspx.vb:3654 y :3784: documentos del radicado enlazado y de la tarea.
- radicador/WebFormRadicacionEntrante.aspx.vb:1342.
- radicador/WebFormConsultaRadicacion.aspx.vb:1711.
- webservice/WebService_radicacion_Simplificada.asmx.vb:207: Service_actualiza_tipologia_rad_simplificada.
- También se localizaron llamadas desde Gestión Correspondencia y pantallas de archivo/envío; su incorporación a la API nueva no ha sido solicitada ni aprobada en esta exploración.

En los manejadores revisados de Workflow/Radicación y en la rutina compartida no se encontró un permiso específico de cambio de tipología ni comprobaciones de firma o cierre de expediente. Es una constatación del recorrido inspeccionado, no una prueba de acceso anónimo o de ausencia de otros controles de entrada al módulo.

### 4.2 Producción tiene una edición distinta

Gestion/WebFormProducionDocumental.aspx.vb:1006 abre la edición y :1031 confirma los cambios. El flujo usa tres métodos de Gestion/ClassGaProducionDocumental.vb (F-05):

- Asigna_datos_interface_edicion_archivo, línea 2825: recupera el documento y prepara la pantalla.
- Activa_editar_documento_carpeta_expediente, línea 3149: valida y prepara el guardado.
- Actualiza_indice_documento_producion, línea 3283: ejecuta las actualizaciones.

Identidad de entrada: ID_REGISTRO_PRODUCION_DOCUMENTAL. Desde ese registro recupera gabinete, ID del documento almacenado, expediente, nombre y tipología actuales.

La preparación de la edición comprueba el propietario del nivel. Si el usuario no es propietario, consulta ra_pro_permisos_niveles para ese nivel y usuario y exige cambiar_nombre_archivo=1 (F-05:2856-2885; F-08:45). El permiso permite abrir una edición que incluye nombre y tipología; no es un permiso dedicado de cambio de tipología.

En el recorrido de guardado inspeccionado no se repite ese control de propietario/nivel. Sí se exige:

- Estado de expediente igual a 1.
- Nombre de archivo informado, porque la pantalla antigua edita nombre y tipología juntos.
- INVENTARIO_DOCUMENTAL, APLICA_TRD y ASIGNA_UNIDAD en el gabinete.
- Tipología seleccionada cuando RA_PRO_CONFIG_PRODUCION_DOCUMENTAL.ACTIVA_OBLIGA_TRD=1.

La edición vieja puede cambiar NOMBRE del gabinete y SEGUNDO_NOMBRE_DOCUMENTO del inventario, además del ID/descripción de tipología. Detecta el cambio de tipología comparando descripciones. No reconstruye área, serie y subserie como la rutina de Workflow/Radicación.

D-01 limita la API nueva a tipología; no autoriza reutilizar sin adaptación la edición conjunta ni a exigir que el cliente reenvíe el nombre para cambiar la tipología.

### 4.3 Migración recibe clasificación completa en el legado

webservice/WebServiceGestorDocumental.asmx.vb:23 (F-10) define Service_actualiza_tipologia_migracion y comprueba UTIL_MIGRA_UPDATE_TIPOLOGIA antes de llamar a Actualiza_tipo_documental_migracion (Gestion/Class_ra_tipo_doc_series.vb:17, F-06).

La estructura antigua recibe id_imagen, Gabinete, id_serie, nombre_serie, id_sub_serie, nombre_sub_serie, id_tipo_documental y nombre_tipo_documental. Actualiza la clasificación completa, busca el inventario y sincroniza el índice/XML si existen.

Esta rutina no usa la regla de lista de chequeo de Workflow/Radicación ni consulta sus campos OBLIGATORIO, UNICO u OBLIGA_LISTA_CHEQUEO. No se identificó dentro de ella una política específica de obligatoriedad para quitar tipología en Migración.

D-02 cambia el alcance respecto de ese legado: la API nueva de Migración conserva la clasificación actual y limita la selección a tipologías compatibles. Una reclasificación libre de serie/subserie queda fuera de esta implementación.

### 4.4 Persistencia y auditoría observadas

| Destino | Workflow/Radicación legado | Producción legado | Migración legado |
|---|---|---|---|
| Tabla del gabinete | TIPODOCUMENTO, ID_TIPODOCUMENTO, ID_AREA, ID_SERIE, ID_SUB_SERIE, NOMBRESERIE, NOMBRESUBSERIE. | Tipología; NOMBRE cuando se modifica. | Clasificación completa equivalente a Workflow/Radicación. |
| registro_producion_documental | Clasificación equivalente, si encuentra inventario. | ID_TIPO_DOCUMENTO y DESCRIPCION_TIPO_DOCUMENTO; SEGUNDO_NOMBRE_DOCUMENTO si cambia el nombre. | Clasificación equivalente, si encuentra inventario. |
| ra_cert_indice_expediente | Tipologia_documental cuando hay índice asociado. | Igual. | Igual. |
| XML del expediente | Intenta modificar Tipologia_Documental del DocumentoIndizado correspondiente al registro de producción. | Igual. | Igual. |
| Auditoría | ra_log_inventario y logdocuarchi. | Ambas tablas. | Ambas tablas; el log de inventario identifica MIGRACION. |

La rutina compartida devuelve éxito de la búsqueda de inventario con ID cero cuando no encuentra registro; esto no prueba que todas las escrituras posteriores sean válidas sin inventario. Las relaciones y restricciones reales deben verificarse antes de fijar esa alternativa.

## 5. Permisos: fuentes reales y propuestas diferenciadas

La separación por módulo se acordó como criterio del diseño. Los nombres nuevos siguientes son propuestas de la exploración: no se ha ejecutado DDL ni se han incorporado al modelo/catálogo de permisos.

| Módulo | Tabla de perfil comprobada | Relación con usuario | Campo de autorización |
|---|---|---|---|
| Workflow | permisos_usuario_workflow | Usuario_Workflow_idU_suario | Propuesto: UTIL_WF_UPDATE_TIPOLOGIA. |
| Radicación | perfilar_usuario_radicador | Usuario_Radicador_id_usuario | Propuesto: UTIL_RA_UPDATE_TIPOLOGIA. |
| Producción | remit_dest_interno_perfil_produccion | remit_dest_interno_idremit_dest_interno | Propuesto: UTIL_PR_UPDATE_TIPOLOGIA. |
| Migración | remit_dest_interno_perfil_produccion | remit_dest_interno_idremit_dest_interno | Existente: UTIL_MIGRA_UPDATE_TIPOLOGIA. |

Fuentes modernas de lectura: F-16, F-17 y F-18. Producción/Migración comparten tabla pero sus permisos deben permanecer independientes.

Códigos de claim propuestos durante la conversación:

| Módulo | Código | Estado |
|---|---|---|
| Workflow | wf.documentos.cambiar-tipologia | Propuesto; no implementado. |
| Radicación | ra.documentos.cambiar-tipologia | Propuesto; no implementado. |
| Producción | gd.produccion.documentos.cambiar-tipologia | Propuesto; no implementado. |
| Migración | gd.mig.update.tipologia | Existente; construido desde UTIL_MIGRA_UPDATE_TIPOLOGIA. |

Se propuso 0/1 con valor inicial 0 para los campos nuevos. Tipo SQL definitivo, DDL idempotente y mecanismo de administración/asignación permanecen pendientes de contraste con el esquema.

El control por recurso de Producción no desaparece por crear un permiso global. Debe especificarse su aplicación en la API exclusiva de tipología; no se aprobó eliminarlo, sustituirlo o crear otro campo en ra_pro_permisos_niveles.

### 5.1 Inconsistencias comprobadas en metadatos modernos

1. RadicacionPermissionMetadata declara permisos_usuario_radicacion, pero el modelo y repositorio consultan perfilar_usuario_radicador (F-27 y F-17).
2. GestionDocumentalPermissionMetadata asocia gd.mig.update.tipologia a UTIL_MIGRA_FORMATO_ARCHIVO; GestionDocumentalClaimsBuilder lo construye correctamente desde UTIL_MIGRA_UPDATE_TIPOLOGIA (F-26 y F-24).

Estos metadatos no deben utilizarse como prueba suficiente del esquema real.

AdministracionClaimsProvider filtra los permisos RBAC con prefijo ADM_ (F-25). Registrar los códigos wf.*, ra.* o gd.* solo en adm_permiso no hace que ese proveedor los emita. No se propone migrar el sistema completo de permisos en este alcance.

## 6. Puntos comprobados del backend moderno

### 6.1 Catálogo y diferencia de identidad

Existe GET /api/gestor-documental/tipologias-documentales (F-12). La consulta por trámite devuelve tipo_doc_series.Id_Tipo_Doc_Series como Id (F-19:94), mientras que el selector viejo devuelve ID_TIPO_DOCUMENTAL_CHEQUEO.

La respuesta moderna agrupa por ID de tipología y combina flags Obligatorio/Unico (F-22). No conserva necesariamente una identidad de regla por cada elemento público. La actualización debe resolver la relación con el trámite sin asumir equivalencia entre ambos IDs ni elegir una regla arbitraria si hay varias.

Los DTOs del GET y sus contextos existentes son antecedentes, no un DTO de escritura ya aprobado para esta operación. IdTipologiaDocumental: null expresa la decisión funcional D-04; falta concretar el contrato completo.

### 6.2 Obligatoriedad en Producción y Migración

TipologiasDocumentalesContextStrategies.Legacy crea resultados con RequiereTipologia=false y FuenteConfiguracion=NO_APLICA_AL_CONTEXTO. Producción y Migración utilizan esa ruta (F-21:130, :196 y :235).

Por ello, el false de esas respuestas no demuestra que se haya consultado la política que autoriza quitar tipología. Producción sí tiene una fuente comprobada en el legado: RA_PRO_CONFIG_PRODUCION_DOCUMENTAL.ACTIVA_OBLIGA_TRD (F-09). En Migración debe determinarse y documentarse la política aplicable; no inventar un campo/configuración ni dar por permitido null solamente por el resultado del GET.

### 6.3 XML existente: no reutilizar una inserción como actualización

ExpedienteIndiceXmlWriter de almacenamiento crea un DocumentoIndizado y ejecuta parent.AppendChild(nodoDocumento) (F-23:105). Su nombre UpdateAsync no significa que actualice la tipología de un nodo ya existente.

Para la nueva operación debe localizarse el nodo por la identidad de producción y modificarlo sin duplicarlo. Las rutas y utilidades existentes pueden evaluarse para reutilización, pero la política de actualización y recuperación debe especificarse y probarse.

### 6.4 Firmas y estados

El repositorio de firma electrónica consulta ra_cert_registro_certificado_archivo mediante id_archivo y nombre_gabinete (F-20). El servicio actual identifica firma electrónica a partir del certificado; esa consulta por sí sola no acredita la cobertura de la firma digital del gabinete.

El legado también maneja ESTADO_FIRMA_DIGITAL. D-07/D-08 exige cubrir ambas fuentes y rechazar la operación si la comprobación falla. Sus valores concretos, estado de firma retirada y posibles discrepancias deben contrastarse antes de cerrar el prompt.

En Producción el legado permite editar cuando el expediente tiene estado 1. El significado y tratamiento de otros estados, enlaces ausentes, expedientes inexistentes y múltiples asociaciones deben quedar explícitos; no convertir desconocido en abierto.

## 7. Diferencias y defectos observados que no deben copiarse inadvertidamente

| ID | Hallazgo estático | Tratamiento requerido al diseñar |
|---|---|---|
| H-01 | La unicidad no excluye al documento que se está editando (F-01:2030). | Distinguir otro documento de la propia asignación y probar ambas situaciones. |
| H-02 | El helper XML solo recorre nodos si DocumentoIndizado.Count > 1 y puede devolver YES con un único documento sin modificarlo (F-07:8117). | Cubrir cero, uno, varios y nodo no encontrado. |
| H-03 | El XML se guarda antes del Commit SQL (F-01:1489 y F-06:310). | Definir recuperación y comprobar consistencia ante fallos en ambos medios. |
| H-04 | Manejadores de Workflow/Radicación pasan el texto recién seleccionado al parámetro nombre_tipo_old (F-02/F-03). | Leer el valor anterior persistido para auditoría. |
| H-05 | Producción decide que cambió la tipología por comparación de descripciones (F-05:3324). | Contrastar identidad y descripción; no perder un cambio entre IDs con igual texto. |
| H-06 | Migración comprueba dos veces option_inventario; la segunda condición muestra un mensaje de TRD pero no evalúa option_trd (F-06:51 y :55). | Validar las opciones correctas con pruebas independientes. |
| H-07 | Los errores heredados pueden devolver SQL, rutas o mensajes técnicos crudos. | Aplicar ERR-01..08; no portar directamente esos textos a HTTP. |
| H-08 | La regla con subserie puede utilizar una referencia distinta de la que publica el selector moderno. | Verificar esquema, referencias y cardinalidad; no inventar correspondencias. |

H-01 a H-08 son hallazgos de código, no resultados de una ejecución real ni un informe de vulnerabilidad demostrada en un despliegue.

## 8. Separación aprobada de APIs y contrato aún no implementado

La separación en tres APIs fue aprobada explícitamente por el usuario después de revisar el primer listado de prompts. D-10 sustituye la recomendación inicial de agrupar la escritura en una única operación pública. D-02 mantiene la reclasificación completa de Migración fuera del alcance.

| API aprobada | Comportamiento propio | Autorización |
|---|---|---|
| Workflow/Radicación | Resuelve la regla del trámite y aplica su clasificación al asignar; con null conserva la clasificación existente. | Permiso independiente para Workflow y Radicación, con contexto acreditado en backend; no basta la unión de ambos permisos. |
| Producción | Cambia tipología dentro del contexto del expediente y conserva nombre y clasificación. | Permiso de Producción y control de acceso al recurso que se concrete a partir del legado. |
| Migración | Cambia una tipología compatible con la clasificación actual del documento. | Permiso de Migración existente; no concede reclasificación libre. |

Los verbos/rutas HTTP, nombres de DTOs, clases y métodos, forma de acreditar el contexto y respuesta todavía deben fijarse en el diseño técnico. No se declara aprobada una ruta propuesta anteriormente como ejemplo.

Se propone compartir un contrato base para identidad del documento, selección de tipología incluido null y estructura de respuesta. No se ha confirmado que los DTOs completos sean idénticos: los datos de contexto específicos de cada API deben contrastarse. Compartir DTOs no implica compartir autorizaciones o reglas de negocio.

Son candidatos a reutilización las comprobaciones de firma/estado, la infraestructura de persistencia, la actualización XML y la auditoría. Cada API debe conservar sus validaciones y pruebas particulares. No se exige duplicar componentes ni invocar una API desde otra para reutilizar lógica.

Recorrido de referencia para ese diseño, todavía no implementado:

1. Resolver identidad, permisos y alias desde la autenticación.
2. Acreditar el contexto de la operación y el acceso al documento.
3. Comprobar el permiso del módulo y los controles por recurso aplicables.
4. Leer el documento y los valores anteriores, junto con sus relaciones.
5. Resolver la tipología/regla y la política de obligatoriedad desde fuentes del servidor.
6. Comprobar compatibilidad, unicidad, firmas y estado de expediente.
7. Aplicar D-01 a D-09 en la API correspondiente a D-10, diferenciando selección positiva y null.
8. Coordinar las escrituras SQL, auditoría y actualización del nodo XML con recuperación definida.
9. Responder con los valores efectivamente persistidos y correlación de la operación.

No confiar únicamente en un módulo o unos nombres de clasificación enviados por el cliente. Un resultado de resolución del catálogo no debe cambiar silenciosamente qué permiso autoriza escribir.

Propuestas técnicas a concretar, no aprobaciones funcionales adicionales:

- Exigir presencia explícita del campo de selección: un campo omitido no debe interpretarse accidentalmente como una solicitud de quitar tipología.
- Validar entradas cero/negativas, referencias inexistentes o incompatibles y contexto contradictorio.
- Definir la respuesta a una selección idéntica a la actual y qué auditoría corresponde.
- Definir bloqueo/concurrencia y revalidación antes de escribir.
- Resolver la escritura XML con respaldo/recuperación y distinguir fallo principal de fallo secundario.
- No heredar excepciones de permisos o reglas de otras operaciones, como eliminación, sin revisión de aplicabilidad.

### 8.1 Prompts redactados y objetivos

Este listado incorpora D-10, D-11 y D-12. Los contenidos antes numerados 00 a 03 se incluyen dentro de 04; las validaciones y documentación antes agrupadas en 07 y 08 se incorporan al cierre de cada API. Se conservan los números 04, 05 y 06 para mantener las referencias de la conversación. Los tres prompts ya están redactados. Incluyen etapas previas de comprobación y cierre técnico: su existencia no convierte las propuestas de ruta/DTO ni las verificaciones V-01 a V-10 en hechos resueltos.

| N.º | Prompt | Objetivo y entrega |
|---|---|---|
| 04 | API de Workflow/Radicación y componentes comunes | Integrar contratos, permisos de los cuatro módulos, resolución de contexto/selección/políticas, persistencia, auditoría y recuperación SQL/XML. Implementar la API con reglas y permisos diferenciados. Completar pruebas unitarias/integración/HTTP, E2E de Workflow y Radicación, validaciones arquitectónicas y documentación técnica con evidencia propia. |
| 05 | API de Producción | Implementar acceso al expediente/nivel, política de Producción y cambio exclusivo de tipología, conservando nombre y clasificación. Completar sus pruebas unitarias/integración/HTTP, E2E, validaciones arquitectónicas y documentación técnica con evidencia propia. |
| 06 | API de Migración | Implementar permiso existente, selección compatible con clasificación actual y política que se determine para null, sin reclasificar serie/subserie. Completar sus pruebas unitarias/integración/HTTP, E2E, validaciones arquitectónicas y documentación técnica con evidencia propia. |

El 04 debe organizarse internamente en etapas verificables: cierre de contrato y fuentes; permisos; resolución y consultas; persistencia/auditoría/XML; servicio y frontera HTTP de Workflow/Radicación; pruebas y E2E de ambos módulos; documentación técnica, validaciones locales y evidencia de cierre. La integración no elimina ninguna de las verificaciones V-01 a V-10 ni autoriza implementar alternativas funcionales sin definir.

Los componentes comunes del 04 deben cubrir los comportamientos aprobados para que 05 y 06 puedan reutilizarlos, manteniendo sus reglas propias. El 04 no expone ni declara implementadas las APIs de Producción y Migración: corresponden a 05 y 06, respectivamente.

El orden es 04, después 05 y 06. Cada prompt debe entregar su API implementada, validada y documentada, con resultados reales; no se difiere su cierre a un prompt posterior. Los E2E deben observar respuesta HTTP, efectos persistidos y cambios en índice/XML cuando apliquen, además de rechazos sin efectos. En 04 se cubren explícitamente Workflow y Radicación con sus permisos independientes.

Cada entrega incluye contratos y guía de consumo, inventario de funciones, diagramas aplicables, casos funcionales, resultados de pruebas/E2E y revisiones ERR/LEG/DOC que correspondan. Mantener evidencia separada e identificable por API dentro de la carpeta propia del SCRUM; compartir utilidades no equivale a compartir evidencia de comportamientos distintos.

Si 05 o 06 modifican un componente común del 04, sus propios prompts deben ejecutar la regresión de las APIs ya entregadas que resulten afectadas. Así se conserva la validación integrada sin un prompt 07 independiente. La ejecución E2E en un ambiente autenticado debe usar el ambiente y las cuentas de prueba autorizados; esta decisión de organización no acredita una ejecución ni asigna credenciales.

### 8.2 Archivos y revisión textual de los prompts

| Prompt | Archivo | Resultado textual | Evidencia |
|---|---|---|---|
| 04 | [Workflow/Radicación y componentes comunes](PROMPT-04-API-Workflow-Radicacion-Y-Componentes-Comunes.md) | PASS; 0 bloqueantes, 0 mayores, 0 menores. | [Reporte 04](Evidencias/PromptReview/04.json) |
| 05 | [Producción](PROMPT-05-API-Produccion.md) | PASS; 0 bloqueantes, 0 mayores, 0 menores. | [Reporte 05](Evidencias/PromptReview/05.json) |
| 06 | [Migración](PROMPT-06-API-Migracion.md) | PASS; 0 bloqueantes, 0 mayores, 0 menores. | [Reporte 06](Evidencias/PromptReview/06.json) |

El [índice de revisión](Evidencias/PromptReview/indice.json) conserva comandos realmente ejecutados, fechas del revisor, SHA256 del archivo original y de su copia de revisión y las comprobaciones de coherencia realizadas. Cada reporte contiene además una recomendación informativa de revisión manual; no reporta una implementación aprobada.

Las invocaciones iniciales con rutas largas informaron Issue lock is busy y no produjeron un reporte nuevo; no se atribuyó el reporte previo a estos archivos. Las ejecuciones válidas utilizaron copias de bytes idénticos con ruta corta dentro de .tmp y la autorización necesaria para crear el bloqueo temporal en .git. El índice identifica esas ejecuciones y su correspondencia de hashes. No se modificó el revisor ni se afirmó una causa interna que su mensaje no permite demostrar.

La revisión textual y de coherencia de instrucciones no ejecutó código de las APIs, SQL ni E2E. Ningún PASS de esta sección certifica comportamiento runtime, compatibilidad implementada o resolución de los pendientes técnicos.

## 9. Verificaciones necesarias antes de cerrar los prompts

Las decisiones funcionales principales de la conversación están resueltas. La siguiente lista registra comprobaciones técnicas y detalles que deben resolverse en las etapas previas indicadas por los prompts redactados, antes de implementar cada alternativa; no se transfieren como supuestos.

| ID | Verificación pendiente | Resultado que se necesita |
|---|---|---|
| V-01 | Asignar SCRUM y confirmar rutas de archivos/operación. | Carpeta definitiva, verbo/ruta y alcance por repositorio. |
| V-02 | Obtener estructura real de tablas y restricciones. | DDL de permisos y fixtures compatibles con relaciones/columnas reales. |
| V-03 | Resolver ID público de tipología frente a ID de regla, incluyendo subseries. | Criterio determinista y manejo explícito de ausencia/ambigüedad. |
| V-04 | Determinar la política que aplica a null en cada módulo. | Fuentes comprobadas; especialmente Migración, donde la rutina revisada no identifica obligatoriedad específica. |
| V-05 | Confirmar estados de firma digital/electrónica y de expediente. | Predicados concretos y comportamiento ante desconocido, retirada de firma o consulta fallida. |
| V-06 | Definir acceso por contexto y propietario/nivel en Producción. | Aplicación durante escritura sin suprimir silenciosamente el control heredado. |
| V-07 | Resolver documentos sin inventario/expediente, múltiples enlaces y relaciones inconsistentes. | Alternativas válidas y rechazadas, con sus efectos. |
| V-08 | Concretar atomicidad práctica SQL/XML y concurrencia. | Algoritmo de recuperación, límites y pruebas de fallos. |
| V-09 | Cerrar contrato HTTP completo y consumidores. | Binding de null/omisión, errores, respuesta, compatibilidad y actualización de pantalla. |
| V-10 | Conectar y administrar nuevos permisos. | Modelo, repositorio, constructor de claims, catálogo/metadatos, asignación y pruebas de independencia. |

Las comprobaciones técnicas no autorizan a inventar una política funcional. Si V-03, V-04, V-06 o V-07 revelan una decisión de negocio no definida, se debe presentar una recomendación concreta al usuario, una decisión por vez, antes de implementar esa alternativa.

## 10. Matriz mínima de pruebas que deben exigir los prompts

Esta matriz es un plan; no se ha ejecutado. Los casos se incorporan a 04, 05 y 06 según aplicabilidad y deben tener resultados identificables por API. No constituyen un prompt de validación separado.

| Caso | Observación exigida |
|---|---|
| WF/RA: selección positiva válida | Aplica exactamente la clasificación de la regla asociada al trámite. |
| Producción: selección positiva válida | Conserva nombre y clasificación del expediente. |
| Migración: selección positiva válida | Conserva área/serie/subserie y rechaza una selección incompatible. |
| Null permitido | Quita solo ID/descripción de tipología y conserva clasificación/nombres en todas las representaciones afectadas. |
| Null no permitido | Rechaza sin escrituras ni auditoría de éxito. |
| Campo omitido | Se distingue de null explícito según el contrato que se cierre. |
| Permisos por módulo | Tener un permiso no concede los de los otros módulos. |
| Producción por propietario/nivel | Reproduce la autorización que se especifique y la comprueba al escribir. |
| Firma electrónica / digital | Cualquiera de las dos bloquea en todos los módulos. |
| Consulta de firma fallida | Rechaza sin interpretar el error como ausencia de firma. |
| Expediente cerrado | Bloquea en todos los módulos; no pierde otras asociaciones. |
| Unicidad | Otro documento genera conflicto; el propio documento no es tratado como duplicado de sí mismo. |
| Identidad de regla | Ausencia, duplicidad o subserie discrepante no seleccionan un registro arbitrario. |
| XML | No duplica nodos; cubre un único documento, varios, archivo/nodo ausente. |
| Fallos SQL/XML y concurrencia | No declara éxito completo con efectos inconsistentes; conserva causa y estado de recuperación. |
| Auditoría | Valor anterior real, valor nuevo y módulo/usuario acreditados por servidor. |
| Errores HTTP / Production | Respuesta serializada sanitizada y correlacionada con logs, sin SQL, secretos ni rutas. |
| Compatibilidad | El catálogo/consumidores existentes no cambian accidentalmente de IDs, contratos o significado. |

## 11. Normas y traspasos para la implementación futura

### APLICABILIDAD / CONTRATO DE ERRORES

Tipo del trabajo actual: documentación de exploración. No modifica una API ni su manejo de errores. Tipo de la implementación futura: API nueva.

Los prompts futuros deben aplicar [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), identificar consumidores/serialización y puntos de pérdida de causa, reutilizar infraestructura y exigir evidencia de respuesta HTTP serializada, sanitización antes de truncar, propagación, correlación y configuración Production.

La aprobación futura exige architecture-review.json.apiErrorReview con el alcance y la evidencia por requisito indicada por la norma; no se crea aquí un PASS ni evidencia de pruebas inexistentes.

También deben enlazar explícitamente:

- [LEG-01 a LEG-08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md): métodos C# afectados con nombres descriptivos en español, XML útil y revisión semántica ligada a hashes; no renombrado general histórico.
- [DOC-01 a DOC-08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): cuando el cambio adopte la política documental, conservar validación local de documentación, inventario, diagramas y casos antes de publicar.
- [Reglas backend OPSXJ](../../../../../../openspec/context/OPSXJ_BACKEND_RULES.md), según el flujo utilizado.

Las obligaciones del coordinador no se heredan automáticamente en repos hermanos: deben incluirse expresamente en sus prompts, con rutas de evidencia y commits revisados. La documentación futura conservará separados sus cambios, contratos, pruebas y evidencias de los SCRUM anteriores.

Este archivo de exploración no es un prompt de implementación, un inventario Roslyn, una validación DOC completa ni una certificación de fidelidad funcional. Los prompts redactados se enlazan en 8.2 y mantienen esas distinciones.

## 12. Evidencia local y reproducibilidad

La relectura de 2026-11-20 corroboró los símbolos y hallazgos citados. Los HEAD pueden ser distintos de los mencionados durante turnos anteriores; este anexo corresponde al snapshot de consolidación.

El estado Git se capturó antes de crear este documento. Api tenía cambios locales; sus fuentes se identifican por SHA256 y no se atribuyen íntegramente al HEAD. No se modificó ningún repositorio hermano.

### 12.1 Repositorios

| Alias | Raíz local | HEAD observado | Estado previo a esta escritura |
|---|---|---|---|
| Coordinador | D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore | 1aa4470b6615f5cc6ca27c3ca743d2a3fc63a833 | Sin cambios locales |
| Legacy | D:/imagenesda/DocuachiNet/DocuArchiNet | 09659e8fe866616d10655e4f69328c2c061803f7 | Sin cambios locales |
| Api | D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api | c51c35f1150f73f97d57d55f43302f8b52701392 | Con cambios locales |
| DTOs | D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 | Sin cambios locales |
| Models | D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Models | ede0679275325b07ac94b05639323bfd1fb7166f | Sin cambios locales |
| Repository | D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository | c67b7f15dbaaea4d948a38465c511a97ad83aa4f | Sin cambios locales |
| Services | D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services | a34517ad3b5513878ddd06713b5a597e8de62465 | Sin cambios locales |

### 12.2 Fuentes seleccionadas

Las rutas siguientes son relativas a la raíz del alias anterior. Las líneas citadas en el cuerpo son orientativas del snapshot; los símbolos y hashes identifican la fuente. Los archivos no incluidos en este inventario pero nombrados en el recorrido son referencias de contexto de la exploración previa; no se presenta su revalidación completa.

| ID | Repo | Ruta | SHA256 |
|---|---|---|---|
| F-01 | Legacy | workflow/ClassWorkflowDigitalizacion.vb | e57f4dbb1242096e478dfce916c43807b0f5b329f0370610333790b429df506e |
| F-02 | Legacy | workflow/Webworkflow.aspx.vb | 7ecca8379709e1b47a678985b2966c5a355062f7a11c184386c1613538d46d03 |
| F-03 | Legacy | radicador/WebFormRadicacionEntrante.aspx.vb | 0006788a8cfd6ee2b76db271c32feaab60d3e8e8a814b3e7c26ca15c0b7c804f |
| F-04 | Legacy | radicador/ra_dig_tipos_docum_lista_chequeo.vb | e30cca7cfebb7c13b6188c0e19752b5aa852f6f22a34a6d1ad051d8c7d1c1064 |
| F-05 | Legacy | Gestion/ClassGaProducionDocumental.vb | 6163003da237552767aab4da32f98419be3461e5cd31b923bac6c58dae8cae1c |
| F-06 | Legacy | Gestion/Class_ra_tipo_doc_series.vb | 14366646c0e693e8cf9418edac32c0851d35edab2409c0f14c00a6dc8eeca07c |
| F-07 | Legacy | Gestion/ClassGaExpediente.vb | c8f34ef2c36015b963f27db98ddfa268b62ba80994143cdb257f221cc00c6005 |
| F-08 | Legacy | Gestion/Class_ra_pro_permisos_niveles.vb | 57bbc7498ed57f613adc576707d24905ff6de09cf43176fdc617bcaef32a7564 |
| F-09 | Legacy | Gestion/Class_ra_pro_config_producion_documental.vb | 8cd29415328697c406991ba5309a0c2754bc9e6277d585fc62fb574a7b820fd9 |
| F-10 | Legacy | webservice/WebServiceGestorDocumental.asmx.vb | b481be09977bbd2df99b4395d280d05fdedce3b1fd51ef2b3d19ea943b4bcdb8 |
| F-11 | Legacy | webservice/WebService_radicacion_Simplificada.asmx.vb | f9f61cc622e009e696f92fccbb2b44a0c2fc3dd6e3a1d2cd1f18d141001a06fb |
| F-12 | Api | Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs | c891db5029337c862948ae3df2247b271515fa58db683bdc3fdcef8fad4863fa |
| F-13 | DTOs | DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs | 6b4184746c9fc759a7dd384af0e6ceff924ba24f9395943fbe98c808b399479c |
| F-14 | DTOs | DTOs/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesResponseDto.cs | d3b8c6de3eb4661ca362a1a9c55ffaabb282e3166310fbdc0faa789d05416d93 |
| F-15 | Models | Models/GestorDocumental/usuario/RemitDestInternoPerfilProduccion.cs | bb0e521d5bf7e42c332c3fcbd2a6ae96e64405dce55297731f650725bf8da40c |
| F-16 | Repository | Repositorio/Workflow/usuario/PermisosUsuarioWorkflowR.cs | 5f370b4d38cac0619c51d217f87a53e01e64c21d283fc9f5437ebe6534fd1b83 |
| F-17 | Repository | Repositorio/Radicador/Usuario/PerfilarUsuarioRadicadorR.cs | 61c3984e27fc0ad5d4627f0881df074e73638d806a2f2635fec5ebd9e2c8ce09 |
| F-18 | Repository | Repositorio/GestorDocumental/usuario/RemitDestInternoPerfilProduccionR.cs | e306e21796ea8c695e569d5abcc5a117b6f6111bb192c3c5ef23da88aaebdf96 |
| F-19 | Repository | Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs | 352aa190e6cd00d96be5bd107769bd2b17a4b6da7a1d75aa269ba2d9066acc2b |
| F-20 | Repository | Repositorio/GestorDocumental/Documentos/FirmaElectronica/IFirmaElectronicaDocumentoRepository.cs | 0f057136172402b6b056b2ee8b4879a18b56553f662a2801436c08ed5fed43f9 |
| F-21 | Services | Service/GestorDocumental/TipologiasDocumentales/TipologiasDocumentalesContextStrategies.cs | 9dc195cd31f9d98ccaab6443d9a818b93bcea0c1a01a8584634b4ad020e31712 |
| F-22 | Services | Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs | fc0dde4d30153aa18be03801a27433834ec1ba84c91b05234478b378d8264a41 |
| F-23 | Services | Service/GestorDocumental/AlmacenamientoDocumental/ExpedienteXml/ExpedienteIndiceXmlWriter.cs | e896fafb2fcbf5e0bc47e5fb4b51ee6a864d354f64cef5aa0908d29bf418b68e |
| F-24 | Services | Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs | 5ac85284ea18f0ca464f3fcdc0aacd6e65529a2ea8c50960b8f8e97088a6c1c1 |
| F-25 | Services | Service/Seguridad/Autorizacion/Constructoras/AdministracionClaimsProvider.cs | 982b42cf31592e0301d80b7e202caf6934b9c11d873eade8a493f6b52df5367a |
| F-26 | Services | Service/Seguridad/Autorizacion/Metadata/GD/GestionDocumentalPermissionMetadata.cs | 8e06a1bf990a7536830e886775f68bf7b3db02b36e3ab72a4d4a73a15e55723d |
| F-27 | Services | Service/Seguridad/Autorizacion/Metadata/RA/RadicacionPermissionMetadata.cs | 1b3399ac8a5ff44c483b6c42857690e2ef5d53660bff456178d88ad8fa82fb43 |

### 12.3 Validación de esta entrega documental

Comprobaciones ejecutadas el 2026-11-20 mediante PowerShell: lectura UTF-8 con Get-Content, conteo de decisiones mediante expresiones regulares, resolución de enlaces con Test-Path, comparación de fuentes con Get-FileHash -Algorithm SHA256 y revisión de git status --short.

- Archivo creado y legible en UTF-8.
- Doce entradas D-01 a D-12 presentes, incluidas la separación en tres APIs, la integración de 00 a 03 dentro de 04 y la validación/documentación completa dentro de cada prompt de API.
- Enlaces locales resueltos sin enlaces rotos, incluidos los prompts y su evidencia de revisión textual.
- Veintisiete fuentes con SHA256 coincidente con el anexo.
- El coordinador muestra únicamente esta carpeta nueva como cambio de esta entrega.

El resultado acredita las comprobaciones anteriores de esta consolidación documental, no el funcionamiento de la futura API ni una ejecución del validador DOC/Roslyn.

No se ejecutan pruebas de aplicación por una creación documental. No hay publicación, DDL, cambios de permisos, nuevos endpoints o cambios de CI como parte de esta entrega.

