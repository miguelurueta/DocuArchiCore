# Exploración del flujo legacy de Gestión Respuesta

Fecha: 2026-10-23.

Estado: exploración estática de código, complementada con consultas de solo lectura del radicado 2600466700078 en las bases configuradas para E2E. Pendiente de validación funcional en ejecución y de correspondencia con el despliegue objetivo.

## Alcance y límites

Este documento conserva el diagrama de la exploración realizada sobre `D:\imagenesda\DocuachiNet\DocuArchiNet\Gestion_correspondencia\` y sus dependencias. Describe preparación de respuesta, radicado saliente, documentos, anexos, aprobación, formalización, correo, confirmación simple, archivo, traslado, reasignación, reversión y terminación Workflow.

El legado tiene tres entradas: postbacks de WebForms, servicios ASMX y un handler ASHX de archivos. No tiene una separación real Controller → Service → Repository: las clases VB mezclan reglas, SQL, archivos, sesión y correo. La equivalencia de capas del diagrama es conceptual.

Dos precisiones corrigen el diagnóstico preliminar:

- La opción «firma digital» no demuestra una firma criptográfica en la función ejecutada: las ramas inspeccionadas guardan el documento sin una operación criptográfica identificada.
- Seleccionar «ventanilla» no ejecuta por sí mismo la asignación al centro de envío: la llamada localizada pertenece a otra pantalla.

El diagrama original se obtuvo por inspección de código, sin ejecutar el legado. Posteriormente se consultaron las bases configuradas para E2E usando el radicado proporcionado por el usuario; los resultados están en la sección siguiente. Esta comprobación identifica empresa, tablas y tarea del caso, pero no certifica el ambiente desplegado, la exhaustividad de su comportamiento ni equivalencia completa con el sistema nuevo. Los límites del diagrama deben leerse junto con esta comprobación posterior.

Las líneas citadas corresponden al código inspeccionado; pueden desplazarse con modificaciones posteriores. Los nombres legacy conservan su ortografía original.

## Comprobación de datos del radicado 2600466700078

Consulta realizada el 2026-10-23. Solo se ejecutaron consultas SELECT de datos y metadatos. No se ejecutaron suites E2E, acciones de negocio, escrituras SQL ni el endpoint GET con sincronización descrito abajo. No se guardan credenciales en este documento.

Fuentes de configuración y acceso:

- `Tools/e2e-agent/config.local.json`: empresa 2, módulo 12, URL local de API `http://localhost:5001`. Esta URL configurada no acredita que la API estuviera ejecutándose.
- `Tools/e2e-agent/fixtures/gestion-respuesta-anexo-correspo-2600466700021.inputs.json`: referencia de configuración de Gestión Respuesta; corresponde a otro radicado y no se ejecutó.
- `Tools/e2e-agent/src/workflowLiveFixtures.js`: mecanismo existente para obtener conexiones del repositorio hermano y consultar MySQL.
- `Tools/e2e-agent/src/mysqlQuery.ps1`: lector utilizado con conexiones de `DocuArchi.Api/appsettings.Development.json`, sin imprimir sus credenciales.
- `docuarchi.gestor_modulos`: módulo 12, empresa 2, alias DA; módulo 8, empresa 2, `WF_DEFAULT_GESTOR=12`, alias WF. Esta relación confirma que el Workflow del caso es WF, no WFR.

| Elemento | Resultado observado |
|---|---|
| Radicado | `2600466700078`, registro `971` en `docuarchi.rad_gestion` |
| Plantilla y empresa | Plantilla `67`, `RAD_GESTION`, empresa `2` |
| Indicadores de radicación | `Estado_Radicado=1`, `Flag_Flow=7`; valores observados, sin atribuirles aquí una etiqueta funcional no verificada |
| Documento y expediente de entrada | `Id_Imagen=0`, gabinete sin valor, `id_Expediente=0` |
| Respuesta | `734` en `docuarchi.ra_respuesta_radicado`, responsable interno `136`, área `46` |
| Formalización | Sin fecha de respuesta, radicado saliente, imagen temporal ni imagen definitiva; `ESTADO_RESPUESTA=0` |
| Aprobación y anexos | Sin solicitud de aprobación vinculada; cero filas en `ra_anexos_respuesta` para la respuesta `734` |
| Vínculo de respuesta a Workflow | `ID_TAREA_WF` e `ID_RUTA_WF` sin valor |
| Tarea existente por separado | `1069`, localizada por el radicado en `workflowtconta.dat_adic_tarcontabilidadccv` |
| Ruta | `9`, `CONTABILIDADCCV` |
| Estado anterior | `2739`, actividad `91`, usuario Workflow `137`, fecha fin `2026-10-21 15:32:26` |
| Estado sin finalizar | `2741`, actividad `116`, usuario Workflow `139`, fecha fin sin valor, `Estado_Tarea=0` |
| Flujo registrado en los dos estados | `ID_FLUJO_TRABAJO=0`, `ID_ACTIVIDAD_FLUJO_TRABAJO=0`; no sustituir estos valores por un flujo supuesto |
| Triggers visibles | Cero triggers visibles en `information_schema.triggers` para `rad_gestion` y `ra_respuesta_radicado`; no demuestra ausencia de reglas en otras tablas o en código |

Conclusión del caso: existe una tarea Workflow aunque la respuesta no tenga persistido su vínculo. Es un caso útil para revisar la resolución inicial y la asociación respuesta/tarea; no acredita aprobación, firma, formalización o entrega, porque no contiene esos resultados. No se ha determinado la causa de la ausencia del vínculo.

### Hallazgo adicional en el código moderno

`DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs:32` expone un GET `solicita-estructura-respuesta-id-tarea`. Su servicio `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs:80` puede llamar a `ActualizaIdTareaWfPorRadicadoAsync` si la consulta primaria no encuentra respuesta y consigue resolver el radicado por Workflow.

El repositorio `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs:181` selecciona respuestas del radicado con tarea nula/cero y actualiza `ID_TAREA_WF`. En ese método no se actualiza `ID_RUTA_WF`. Además, el servicio pasa `alias` en ambos argumentos de `SolicitaPorIdTareaWorkflowAsync`; falta comprobar su resolución efectiva antes de afirmar que el mecanismo funciona para este caso.

Esto demuestra que ese GET puede tener efectos de escritura en el código inspeccionado. No se invocó ni se afirma que haya sincronizado la respuesta 734. La migración debe definir explícitamente quién crea el vínculo y cómo se verifica su consistencia, evitando depender de una lectura que repare datos implícitamente.

### Precisión adicional del legado

`DocuachiNet/DocuArchiNet/Global.asax.vb:592` inicializa `SessionE"GA_TIPO_MODULO_RESPUESTA")=1`. Esto confirma el valor inicial en el código revisado; no reemplaza una comprobación de la sesión y versión desplegada.

### Pendientes después de esta comprobación

Se identificaron empresa, módulos, bases configuradas, plantilla, respuesta, tarea y estados del caso. Siguen pendientes la correspondencia con el ambiente desplegado, reglas concretas de la actividad 116, permisos e identidad efectiva, política de respuesta obligatoria, configuración documental y scripts, reproducción controlada de recuperación del vínculo y casos que sí tengan aprobación, respuesta definitiva o envío. No se deben modificar los datos de este radicado para completar la exploración sin definir antes el alcance de una prueba de negocio.

## Diagrama técnico detallado

```text
MAPA DE LECTURA

Raíz del código antiguo:
D:\imagenesda\DocuachiNet\DocuArchiNet\

[A] Gestion_correspondencia\
    WebForm_interface_gestion_tramite.aspx
    WebForm_interface_gestion_tramite.aspx.vb
    Class_inicializa_gestion_correspondencia.vb
    Class_Lista_tramites_por_responder.vb
    Class_gestion_correspondencia.vb

[B] js\gestion_correspondencia\
    WebForm_interface_gestion_tramite.js

[C] webservice\
    WebService_gestion_correspondencia.asmx.vb
    WebServiceWorkflow.asmx.vb

[D] generic_control\
    FileUploadHandler_.ashx.vb

[E] Gestion\
    Classgestionrespuesta.vb
    ClassGaGembox.vb
    Class_ra_log_respuesta_radicado.vb

[F] radicador\
    ClassRadicador.vb
    Class_ra_respuesta_radicado.vb
    Class_ra_anexos_respuesta.vb
    ClassRaSolicitudesAprobacion.vb
    ClassCorreo.vb
    ClassRaEnvioCorrespondencia.vb

[G] workflow\
    ClassAlmacenamiento.vb
    Class_DAT_ADIC_TAR.vb
    ClassWorkflow.vb

[H] Defaul\conect.vb


====================================================================
1. ARQUITECTURA REAL Y EQUIVALENCIA CON LA MIGRACIÓN
====================================================================

+------------------------------------------------------------+
| CLIENTE                                                    |
| ASPX + JavaScript + controles ASP.NET + campos Hidden        |
| GridView + UpdatePanel + modales + controles de archivos     |
+----------------------------+-------------------------------+
                             |
               +-------------+-------------+
               |             |             |
               v             v             v
       +---------------+ +-----------+ +--------------------+
       | POSTBACK      | | AJAX JSON | | CARGA DE ARCHIVO   |
       | .aspx.vb      | | .asmx     | | .ashx              |
       +-------+-------+ +-----+-----+ +---------+----------+
               |               |                 |
               +---------------+-----------------+
                               |
                               v
+------------------------------------------------------------+
| CLASES VB DE NEGOCIO                                        |
| Classgestionrespuesta / ClassRadicador                      |
| ClassRaSolicitudesAprobacion / ClassAlmacenamiento           |
| ClassCorreo / ClassWorkflow                                |
| También conocen Session, controles, rutas físicas y SQL.    |
+----------------------------+-------------------------------+
                             |
              +--------------+---------------+
              |              |               |
              v              v               v
     +----------------+ +------------+ +---------------------+
     | MySQL          | | Archivos   | | SMTP / generación   |
     | conexiones RA, | | temporales | | Word/PDF / scripts   |
     | Workflow y DA  | | y gabinete | | dinámicos Workflow  |
     +----------------+ +------------+ +---------------------+
              |              |               |
              +--------------+---------------+
                             |
                             v
+------------------------------------------------------------+
| RESPUESTA LEGACY                                           |
| String "YES" / texto de error / parámetros ByRef            |
| Listas serializadas por ASMX                               |
| Actualización de Session / controles / semáforos            |
+------------------------------------------------------------+

Equivalencia conceptual:
Cliente     = ASPX y JavaScript.
Controller  = ASMX, ASHX y eventos del code-behind.
Service     = clases VB de negocio.
Repository  = SQL dentro de esas clases y helpers de conect.vb.
Respuesta   = contratos heterogéneos; no existe AppResponses común.

No describe capas separadas que ya existan en el antiguo.


====================================================================
2. APERTURA DE LA BANDEJA Y CONSTRUCCIÓN DEL CONTEXTO
====================================================================

[Cliente abre WebForm_interface_gestion_tramite.aspx]
                             |
                             v
[Page_Load — A, línea 10]
                             |
                             v
¿Primera carga y no es postback del uploader?
       +-- NO --> Recupera matriz de imágenes desde Session.
       +-- SÍ
            |
            v
[Class_inicializa_gestion_correspondencia
 .Inicializa_gestion_correspondencia]
            +--> Resuelve nombre de ruta Workflow.
            +--> Resuelve campos configurados del listado.
            +--> Resuelve actividad del usuario/grupo.
            +--> Inicializa recursos de firma del usuario.
            |
            v
[Inicializa selección y configuración documental en Session]
            |
            v
[Class_configuracion_listado_ruta]
            +--> SolicitaNombreCampoRadicadoRuta
            +--> SolicitaNombreCampoBenificiarioRuta
            +--> SolicitaNombreCampoTramiteRuta
            |
            v
[Class_Lista_tramites_por_responder.Lista_tramites]
            |
            v
[GridView de solicitudes + ordenamiento + selección]

Contexto transversal utilizado posteriormente:
- Id_Usuario_Workflow / Id_Ruta_Workflow / Id_Grupo_Workflow.
- WF_RUTAWORKFLOW / ID_TAREA_SELECCIONDA.
- GA_IDUSUARIOGESTION / GA_LOGINUSUARIOGESTION / GA_IDEMPRESA.
- RA_ID_USUARIO.
- RESPUESTA_TRAMITE / REASIGNA_RESPUESTA_TRAMITE.
- GA_TIPO_MODULO_RESPUESTA.
- Configuración de conexión RA / Workflow / DA.
- Rutas temporales, firma y certificación.

RIESGO:
La tarea activa se guarda en sesión. No es un contexto explícito e
inmutable por operación. Dos pestañas pueden compartir selección.


====================================================================
3. ABRIR LA GESTIÓN DE UNA SOLICITUD
====================================================================

[Postback: Button_activa_respuesta_radicado_Click]
                             |
                             +---------------------------+
                                                         |
[JavaScript: Service_start_inicio_gestio_correspondencia]  |
                             |                           |
                             v                           |
[ASMX: Service_start_inicio_gestio_correspondencia]        |
                             |                           |
                             v                           |
[Classgestionrespuesta.inicio_gestion_correspondencia] <--+
 E, línea 11622. El postback contiene lógica equivalente;
 no debe suponerse que ambas implementaciones sean idénticas.
                             |
                             v
[Guarda id_tarea en Session.ID_TAREA_SELECCIONDA]
                             |
                             v
¿RESPUESTA_TRAMITE permite responder?
       +-- NO --> Error.
       +-- SÍ
            |
            v
¿Hay tarea válida y usuario de gestión relacionado?
       +-- NO --> Error.
       +-- SÍ
            |
            v
[Class_DAT_ADIC_TAR.Solicita_radicado_id_tarea_seleccionada]
            |
            v
¿La tarea tiene radicado?
       +-- NO --> Error.
       +-- SÍ
            |
            v
[Class_ra_respuesta_radicado
 .Retorna_id_respuesta_radicadoEradicado, usuario)]
            |
            v
[Actualiza_ruta_workflow_respuesta_radicado]
            |
            v
¿Existe respuesta para ese usuario?
       +-- NO
       |    v
       | [Retorna_id_respuesta_radicado_usuario_no_propietario]
       |    +--> No existe: error "sin respuesta relacionada".
       |    +--> Existe: error "usuario sin asignación".
       +-- SÍ
            v
[Solicita_datos_estructura_envio_por_id_respuesta]
            |
            v
¿ID_REMIT_DEST_INT está vacío o difiere del usuario?
       +-- SÍ --> Reasigna_respuesta_sistema_usuario.
       +-- NO --> Continúa.
            |
            v
[Resuelve plantilla y tipo de trámite]
            +--> Solicita_id_nombre_tipo_tramite_plantilla_radicado
            +--> Solicita_estado_obligatoria_respuesta_tramite
            +--> Retorna_estado_envio_respuesta
            |
            v
[Crea carpeta temporal de anexos si falta]
            |
            v
[Obtiene correo del remitente, anexos y semáforos]
            |
            v
[ASMX devuelve Gestion_respuesta]
            |
            v
[JavaScript llena identidad, título, correo, anexos y estado]

HALLAZGO:
Abrir la gestión puede escribir ruta y reasignación. No es lectura pura.
Migrarlo a un GET manteniendo escrituras trasladaría deuda.


====================================================================
4. PREPARAR DOCUMENTO: FORMATO DEL SISTEMA O DOCUMENTO LIBRE
====================================================================

[Usuario prepara respuesta]
            |
            v
¿Descarga formato del sistema?
       +-- SÍ
       |    v
       | [Button_activa_descarga_formato_Click]
       |    +--> Consulta estructura de respuesta.
       |    +--> Consulta firmas permitidas.
       |    +--> Considera último firmante del formato.
       |    v
       | [Button_descarga_plantilla_Click o
       |  Button_descarga_plantilla_radicado_resp_Click]
       |    v
       | [Descarga_plantilla_radicada_respuesta — E, línea 27]
       |    +--> Revisa estados de respuesta y aprobación.
       |    v
       | ¿Ya existe RADICADO_RESPUESTA?
       |    +-- NO --> Registra_Radicado_plantilla_respuesta.
       |    +-- SÍ --> Reutiliza el radicado.
       |    v
       | [Descarga_documento_plantilla_respuesta_radicado]
       |    v
       | [SaveFile del DOCX temporal]
       |    +--> Actualización de estado Workflow según rama.
       |    +--> Descarga para edición.
       +-- NO --> Usuario prepara documento libre.

HALLAZGO:
La descarga de un formato puede generar el radicado saliente.
El número no se reserva únicamente al pulsar "Enviar".


====================================================================
5. GENERACIÓN DEL RADICADO SALIENTE
====================================================================

[ClassRadicador.Registra_Radicado_plantilla_respuesta]
 F, línea 3576
            |
            v
[Valida trámite y destinatario]
            |
            v
[Resuelve plantilla predeterminada de respuesta]
            +--> Opciones y campos adicionales.
            +--> Configuración de validaciones.
            +--> Datos de remitente/destinatario, área y sede.
            +--> Referencia al radicado recibido.
            |
            v
¿Consecutivo general o por plantilla?
       +-- General --> system_plantilla_consecutivo_radicado
       +-- Plantilla --> system_plantilla_radicado
            |
            v
[Conexión RA + BeginTransaction]
            |
            v
[SELECT de consecutivos FOR UPDATE]
            |
            v
[Construye número y código de barras]
            |
            v
[Actualiza consecutivos]
            |
            v
[INSERT en tabla dinámica de plantilla saliente]
            |
            v
[UPDATE ra_respuesta_radicado]
            +--> RADICADO_RESPUESTA
            +--> ID_RUTA_WF / ID_TAREA_WF
            +--> Otros valores de la operación.
            |
            v
¿Falló alguna escritura?
       +-- SÍ --> Ruta de error / rollback según rama.
       +-- NO --> Commit y devuelve consecutivo.

LÍMITE:
La transacción termina antes del almacenamiento posterior.
Puede existir radicado saliente aunque falle la carga del documento.

PENDIENTE DB:
Verificar motores, índices, unicidad, tablas dinámicas y configuración.
FOR UPDATE no permite certificar por sí solo toda la garantía.


====================================================================
6. CARGA DEL DOCUMENTO: ASHX Y POSTBACK
====================================================================

[Cliente: start_file_save_UploadFile — B, línea 941]
            |
            v
¿Tipo de carga?
       +-- SUBE_RESPUESTA
       |      tipo_adjunta = 1: formato del sistema
       |      tipo_adjunta = 2: documento libre
       +-- SUBE_ANEXO
       +-- GESTION_RESPUESTA: documentos relacionados/del visor
            |
            v
[star_copy_interval_file_Upload]
            |
            v
[FileUploadHandler_.ashx.ProcessRequest — D, línea 55]
            +--> Implementa IRequiresSessionState.
            +--> Recibe archivo y parámetros.
            +--> Trabaja con ruta temporal.
            |
            v
¿SUBE_RESPUESTA?
       +-- Formato del sistema
       |    v
       | [upload_sube_formato_respuesta_radicado]
       |    +--> Verifica_auntentificacion_doc_respuesta_web_radicado.
       |    +--> Busca texto "Código interno <id_respuesta>".
       |    +--> Exige RADICADO_RESPUESTA existente.
       |    +--> Guardar_Documento_RespuestaE..., tipo = 1).
       +-- Documento libre
            v
       [upload_subir_respuesta_radicado]
            +--> Si falta radicado saliente, lo genera.
            +--> Guardar_Documento_RespuestaE..., tipo = 2).

Entrada alternativa:
[AjaxFileUpload_sube_plantilla_respuesta_UploadComplete]
            |
            v
[Button_sube_documento_Click]
            +--> Subir_formato_respuesta_radicado
            +--> Subir_respuesta_radicado

Persistencia compartida:
[Guardar_Documento_Respuesta — E, línea 8236]
            +--> Gabinete temporal IMP03GESTIONTMP.
            +--> Índice IDREGISTRORESP.
            +--> Resuelve tipo por extensión.
            +--> Obtiene valores de campos del gabinete.
            |
            v
[ClassAlmacenamiento.Almacenamiento]
            |
            v
[UPDATE ra_respuesta_radicado]
            +--> ID_IMAGEN / ID_TIPO_DOC_RESPUESTA
            |
            v
[Respuesta ASHX: files[]]
            +--> error_sistema / id_image / radicado
            +--> url_image_semaforo

HALLAZGOS:
- Identificar formato mediante texto no autentica criptográficamente
  ni prueba integridad.
- Hay entradas duplicadas que deben contrastarse.
- Cargar y vincular ID_IMAGEN no forman una transacción global con
  la generación del radicado.


====================================================================
7. ANEXOS Y DOCUMENTOS RELACIONADOS
====================================================================

[Cliente selecciona anexo de respuesta]
            |
            v
[ASHX: evento SUBE_ANEXO — D, línea 497]
            |
            v
[upload_subir_anexo_a_la_respuesta]
            +--> Recupera respuesta y ruta Workflow.
            +--> Resuelve documento/gabinete padre.
            +--> Construye índices y datos archivísticos.
            |
            v
[ClassAlmacenamiento.Almacenamiento]
            |
            v
[Class_ra_anexos_respuesta.Registra_anexo_respuesta]
            |
            v
[INSERT ra_anexos_respuesta]
            +--> ra_respuesta_radicado_ID_RESPUESTA_RADICADO
            +--> id_imagen_gabinete / nombre_gabinete / nombre_archivo
            |
            v
[Devuelve id_anexo y nombre_anexo -> cliente actualiza lista]

[Service_url_anexo_respuesta]
   --> ClassDaGabinete.Solicita_url_descarga_anexo_respuesta
   --> Devuelve URL y nombre.

[Service_elimina_anexo_respuesta]
   --> Eliminar_anexo_documento_respuesta
   --> Impide eliminación si existe FECHA_RESPUETA.
   --> Obtiene datos del anexo.
   --> Elimina documento del gabinete si existe.
   --> Elimina relación de anexo.

[Service_elimina_documento_respuesta]
   --> Elimina_documento_respuesta
   --> Comprueba aprobaciones pendientes/aprobadas.
   --> Comprueba si ya existe respuesta.
   --> Actualiza registro y log.
   --> Elimina documento temporal y actualiza semáforo.

RIESGOS:
- Eliminación física y relación tienen fallos parciales.
- Verificar pertenencia anexo-respuesta en el comando completo:
  recibir dos IDs no demuestra que correspondan entre sí.
- Documento relacionado de Workflow, anexo de respuesta y documento
  principal son relaciones distintas. No mezclarlas en React.


====================================================================
8. SOLICITUD DE APROBACIÓN
====================================================================

[Cliente: Service_activa_soicitud_aprobacion]
            |
            v
[ASMX homónimo — C, línea 637]
            |
            v
[ClassRaSolicitudesAprobacion
 .Verfica_viabilidad_solicitud_aprobacion_respuesta]
            +--> Valida propietario y documento previo.
            +--> Rechaza respuesta formalizada.
            +--> Obtiene fecha límite.
            |
            v
[Cliente selecciona usuarios, prioridad, nota y vencimiento]
            |
            v
[JavaScript Set_Registra_solicitud_aprobacion]
            |
            v
[WebServiceWorkflow.asmx.Set_Registra_solicitud_aprobacion]
 C, línea 3217
            +--> Deserializa item_user y parameter.
            +--> id_usuario_propietario_ transporta aquí el ID de
                 respuesta, pese a su nombre.
            |
            v
[ClassRaSolicitudesAprobacion.Registra_solicitud_aprobacion_new]
 F, línea 2816
            +--> Prioridad, nota y fecha requeridas.
            +--> Documento existente; sin respuesta permanente.
            +--> Sin solicitud pendiente/aprobada incompatible.
            +--> Vencimiento no superior al del trámite.
            |
            v
[Transacción RA]
            +--> INSERT ra_cd_solicitudes_aprobacion
            +--> INSERT ra_cd_usuarios_solicitudes_aprobacion
            +--> UPDATE ra_respuesta_radicado:
                 FECHA_REGISTRO_SOLICITUD,
                 ID_SOLICITUDES_APROBACION_RESP
            +--> INSERT ra_log_respuesta_radicado
            |
            v
[Commit]
            +--> Actualiza cachés/listado.
            +--> Obtiene correos y envía notificación.
            |
            v
[ASMX devuelve "YES|..." o "error|..."]
            |
            v
[Cliente muestra "Solicitud por aprobación"]

ADVERTENCIA:
Este ASMX devuelve String delimitado, no Gestion_respuesta.
El resultado de notificación no tiene el mismo tratamiento que
el resultado principal de registrar la aprobación.


====================================================================
9. DECISIÓN DEL APROBADOR
====================================================================

[WebFormListaSolicitudesPorMiAprobacion.aspx]
            |
            v
[Button_guadar_registro_desicion_Click]
            |
            v
[Actualiza_estado_solicitud_aprobacion_usuario]
 F: ClassRaSolicitudesAprobacion, línea 1868
            +--> Recupera solicitud individual/general y su estado.
            +--> Si decisión distinta de aprobar, exige nota.
            +--> Recibe autorización de firma y calcula tiempos.
            |
            v
[Retorna_estado_solicitud_aprobacion_final]
            +--> Cuenta pendientes, aprobadas, rechazadas, archivadas.
            +--> Una solicitud: indicador -1.
            +--> Varias con más de una pendiente: -2.
            +--> Otras ramas: calcula estado agregado.
            |
            v
[Transacción RA]
            +--> UPDATE decisión individual.
            +--> UPDATE solicitud general cuando corresponde.
            +--> UPDATE aprobación de ra_respuesta_radicado.
            +--> INSERT nota si existe e INSERT log.
            |
            v
[Commit]
            +--> Actualiza estado visible de Workflow.
            +--> Notifica a participantes/solicitante.

Otras operaciones:
- Agrega_usuario_a_la_solicitud_aprobacion.
- Actualiza_estado_archivado_solicitud_aprobacion_usuario.
- Actualiza_estado_anulado_general_aprobacion.
- Registra_documento_correcion_aprobacion.
- Consulta y eliminación de documentos de corrección.

HALLAZGO CRÍTICO:
El agregado se consulta antes de persistir la decisión actual.
La función utiliza conteos y precedencias, no "todos deben aprobar".
Definir regla deseada y probar empate, rechazo, último aprobador y
concurrencia antes de migrar. No copiarla automáticamente.


====================================================================
10. PREPARAR Y CONFIRMAR LA RESPUESTA FORMAL
====================================================================

[Button_radicar_tramite_Click — A, línea 2813]
            +--> Verifica ID de respuesta.
            +--> Compara propietario con usuario de gestión.
            +--> Verifica documento asociado.
            |
            v
¿GA_TIPO_MODULO_RESPUESTA?
       +-- 0 --> Prepara_interface_radica_confirma_respuesta.
       |         Abre interfaz alternativa.
       +-- 1 --> Generar_interface_confirmar_respuesta.
                 +--> Valida propietario/documento.
                 +--> Busca solicitud aprobada.
                 +--> Obtiene firmas de aprobación y permitidas.
                 +--> Considera último firmante del formato.
                 v
            [Modal de confirmación]

[Cliente: event_responder_solicitud — B, línea 4150]
            +--> Lee correo, ventanilla, firma digital y firmante.
            +--> Construye destinatarios desde tokens.
            +--> Valida correos en cliente.
            +--> Puede agregar correo preexistente.
            +--> Exige tipo de respuesta.
            +--> Envía TEXTO de la opción seleccionada.
            |
            v
[POST ASMX Service_Responder_a_la_solicitud]
            |
            v
[Classgestionrespuesta.Responder_a_la_solicitud — E, línea 2513]
            |
            v
¿Correo = 0 y ventanilla = 0?
       +-- SÍ --> Error.
       +-- NO
            v
[Consulta estructura de respuesta]
            |
            v
¿FECHA_RESPUETA ya existe?
       +-- SÍ --> Rechaza repetición.
       +-- NO
            v
¿ID_IMAGEN = 0?
       +-- SÍ --> Exige cargar documento.
       +-- NO
            v
¿Se pidió correo sin dirección?
       +-- SÍ --> Error.
       +-- NO
            v
[Verifica_solicitudes_de_aprobacion_sin_desicion]
            |
            v
¿Hay pendientes?
       +-- SÍ --> Bloquea.
       +-- NO
            v
[Calcula fecha y tiempo de respuesta]
            |
            v
[Almacenar_documento_respuesta]
            |
            v
[Consulta correo adicional del usuario PQR]
            |
            v
[BeginTransaction RA]
            +--> UPDATE ra_respuesta_radicado:
                 fecha, hora, tiempo, ruta, tarea, propietario,
                 tipo y modalidad de respuesta.
            +--> INSERT ra_log_respuesta_radicado.
            +--> INSERT ra_ra_registro_firma_documento.
            |
            v
[Actualiza_estado_tramite_tarea_workflowE"Tramitado")]
            | Usa otra conexión: Dbase_Conction_Mysql.
            | No recibe la transacción RA.
            v
[Commit RA]
            +--> Actualiza cachés de sesión.
            |
            v
¿Se solicitó correo?
       +-- SÍ --> Preparación y envío SMTP.
       +-- NO --> Continúa.
            v
[Consulta semáforos]
            |
            v
[Devuelve resultado principal + resultado de correo]

HALLAZGOS:
- Consultar FECHA_RESPUETA antes de escribir no garantiza idempotencia
  ante dos solicitudes concurrentes.
- Validación de aprobación usa tarea seleccionada en Session.
- Documento definitivo se almacena antes de la transacción RA.
- Escritura Workflow usa conexión distinta.
- estado_envio_respuesta se inicializa en 0 y se usa en el UPDATE de
  esta sobrecarga; no interpretarlo como "enviado".
- No se observa aquí una orden efectiva de asignación a ventanilla.


====================================================================
11. DOCUMENTO DEFINITIVO Y FIRMA
====================================================================

[ClassAlmacenamiento.Almacenar_documento_respuesta]
 G, línea 10872
            +--> Rechaza ID_IMAGEN_RESPUESTA existente.
            +--> Comprueba radicado/fecha según condición legacy.
            +--> Exige ID_IMAGEN temporal.
            +--> Resuelve ruta, campo radicado, padre y gabinete.
            +--> Recupera archivo desde IMP03GESTIONTMP.
            |
            v
¿ID_TIPO_DOC_RESPUESTA = 1?
       +-- SÍ
       |    v
       | [Solicita_formato_respuesta_con_Footers]
       |    +--> Carga DOCX y limpia propiedades.
       |    +--> Retira encabezados/pies iniciales.
       |    +--> Normaliza disposición de imágenes/tablas.
       |    +--> Utiliza plantilla contenedora del repositorio.
       |    v
       | [Firma_documento_formato_respuesta]
       |  E: ClassGaGembox, línea 310
       |    +--> Si opción digital: exige clave y archivo.
       |    +--> Resuelve nombre, cargo, área y usuario Workflow.
       |    +--> Obtiene imagen de firma.
       |    +--> Reemplaza marcador "Frima_ver.1.1".
       |    +--> Sustituye datos del firmante cuando corresponde.
       |    +--> Guarda PDF.
       +-- NO --> Continúa con documento de la otra modalidad.
            v
[Solicita_parametros_almacenamiento_documento_enexo_rad_respuesta]
            |
            v
[Almacenamiento definitivo asociado al documento padre]
            |
            v
[UPDATE ra_respuesta_radicado.ID_IMAGEN_RESPUESTA]
            |
            v
[Devuelve ruta del archivo definitivo]

HALLAZGO CRÍTICO:
Las ramas con/sin opción digital ejecutan document.SaveEfile_salida).
No se observa uso criptográfico del certificado y su clave.
- Imagen de firma: comprobada.
- Conversión/guardado PDF: comprobados.
- Firma criptográfica en esa función: no comprobada.
Recuperar datos e imagen de un firmante no demuestra autorización.


====================================================================
12. ALMACENAMIENTO COMPARTIDO: EFECTOS MÁS ALLÁ DEL ARCHIVO
====================================================================

[ClassAlmacenamiento.Almacenamiento — G, línea 2219]
            +--> Resuelve ruta y campos obligatorios del gabinete.
            +--> Resuelve tipo/páginas.
            +--> Consulta configuración de inventario y TRD.
            +--> Consulta unidad y expediente cuando aplica.
            |
            v
[Reserva identificadores y actualiza system1]
            |
            v
[Commit de esa fase]
            |
            v
[Otra fase transaccional de persistencia]
            +--> Contenido del gabinete dinámico.
            +--> registro_producion_documental, cuando aplica.
            +--> expediente_archivo, cuando aplica.
            +--> unidad_conservacion, cuando aplica.
            +--> ra_cert_indice_expediente, cuando aplica.
            +--> Archivo XML del índice de expediente.
            +--> logdocuarchi / contadores de disco_detalle.
            +--> Operaciones físicas sobre documentos.
            |
            v
[Commit / error y rollback según punto]

RIESGO:
La transacción MySQL no revierte archivos, XML ni commits anteriores.
Reutilizar almacenamiento moderno y definir recuperación/compensación;
copiar todo este método trasladaría acoplamiento y fallos parciales.


====================================================================
13. CORREO: PREPARACIÓN, ENVÍO Y RESULTADO PARCIAL
====================================================================

[Respuesta formal ya registrada]
            +--> Obtiene nombre, cargo, área y correo del gestor.
            +--> Agrega correo PQR cuando existe.
            |
            v
[Genera_zip_documento_anexo — E, línea 5088]
            +--> Consulta ra_anexos_respuesta.
            +--> Resuelve archivos de cada gabinete.
            +--> Crea ZIP temporal por usuario/respuesta.
            |
            v
[ClassCorreo.Envio_Correo_respuesta_documento — F, línea 1497]
            +--> Obtener_Datos_ConfigSmtp.
            +--> Verifica habilitación y configuración.
            +--> Construye asunto, cuerpo y destinatarios.
            +--> Agrega copia al gestor y copia configurada.
            |
            v
¿Tipo de notificación?
       +-- 1 --> Adjunta documentos y anexos.
       +-- 2 --> Construye enlaces según configuración.
            v
[SmtpClient.Send]
            |
            v
¿Falló SMTP?
       +-- SÍ --> Error de notificación; respuesta ya registrada.
       +-- NO
            v
[Registra_log_respuesta_notificacion_radicado]
            +--> UPDATE estado_envio_correo = 1.
            +--> INSERT log con datos de notificación.
            |
            v
[Actualiza_estado_envio_correo_notificacion]
            |
            v
[Retorna resultado]

HALLAZGOS:
- SMTP se ejecuta dentro de la petición web.
- Aceptación SMTP no demuestra entrega al destinatario.
- Puede enviarse correo y fallar el registro posterior.
- Actualiza_estado_envio_correo_notificacion no asigna su retorno a
  Result antes del siguiente If Result; puede evaluarse valor anterior.
- Enlaces y acceso requieren auditoría específica: su existencia no
  demuestra autorización segura del documento.


====================================================================
14. RESPUESTA ASMX Y EFECTO EN EL CLIENTE
====================================================================

[Clase VB retorna "YES" o texto]
            |
            v
[Service_Responder_a_la_solicitud]
            |
            v
[Lista Gestion_respuesta]
            +--> error_gestion / result_envio_correo
            +--> url_image / url_image_electronica
            |
            v
[JSON ASMX: data.d[0]]
            |
            v
¿error_gestion != "YES"?
       +-- SÍ --> Alert del error.
       +-- NO
            +--> Cambia semáforos y fila a "Tramitado".
            v
       ¿result_envio_correo != "YES"?
            +-- SÍ --> Advierte: gestión culminada, correo fallido.
            +-- NO --> Continúa.
            v
       [Cierra modales]

No hay un único éxito: puede registrarse respuesta y fallar correo.
React debe separar estados; "encolado" no equivale a "entregado".


====================================================================
15. ALTERNATIVA: CONFIRMAR RECIBIDO SIN RESPUESTA FORMAL
====================================================================

[Cliente: event_cofirmar_solicitud]
            |
            v
[ASMX: Service_Confirma_recibido_de_la_solicitud]
            |
            v
[Confirma_recibido_de_la_solicitud — E, línea 5445]
            +--> Valida correo si se pide notificar.
            +--> Rechaza FECHA_RESPUETA existente.
            +--> Rechaza RADICADO_RESPUESTA existente.
            +--> Resuelve obligatoriedad del trámite.
            |
            v
¿Exige radicado de respuesta?
       +-- SÍ --> Bloquea confirmación simple.
       +-- NO
            v
[Calcula fecha y tiempos]
            |
            v
[Transacción RA]
            +--> ESTADO_RESPUESTA = 5.
            +--> TIPO_RESPUESTA_ELAB_USUARIO = 2.
            +--> Fecha, nota, tipo de respuesta y log.
            |
            v
[Actualiza Workflow como Tramitado por conexión separada]
            |
            v
[Commit RA]
            +--> Correo opcional y estado de correo.
            +--> Semáforos.
            v
[Resultado principal y resultado de correo]

DEFECTO CONCRETO:
El UPDATE de esta sobrecarga asigna a ID_TAREA_WF
SessionE"Id_Usuario_Workflow"), no ID_TAREA_SELECCIONDA.
No trasladar ese mapeo al backend nuevo.


====================================================================
16. ALTERNATIVA: ARCHIVAR LA SOLICITUD
====================================================================

[Cliente: Service_archiva_tramite_solicitud]
            |
            v
[ASMX: Service_archiva_traite_solicitud]
            |
            v
[Archiva_tramite_de_la_solicitud — E, línea 6306]
            +--> Tarea desde Session; radicado y respuesta del usuario.
            +--> Resuelve actividad final.
            +--> Rechaza respuesta confirmada/radicado saliente iniciado.
            +--> Rechaza respuesta formal obligatoria.
            |
            v
[Transacción RA]
            +--> ESTADO_RESPUESTA = 6.
            +--> Fecha, tiempo, propietario y modalidad.
            +--> Log "ARCHIVA TRAMITE".
            |
            v
[Actualiza estado de trámite en Workflow]
            |
            v
[Commit RA]
            +--> Notifica por correo si corresponde.
            |
            v
[Terminar_Tarea_Workflow_Bacth]
            |
            v
[Devuelve resultado principal / correo / terminar tarea]

HALLAZGO:
Archivo de respuesta y terminación Workflow pueden tener resultados
distintos. No constituyen una transacción global.


====================================================================
17. ALTERNATIVA: TRASLADO A ENTIDAD EXTERNA
====================================================================

[Cliente: Service_redirecciona_solicitud_a_entidades]
            |
            v
[ASMX deserializa parameter]
            |
            v
[Redirecciona_solicitud_entidad_externa — E, línea 6531]
            +--> Resuelve radicado de tarea seleccionada.
            +--> Extrae Nombre_externo, correo_electronico y nota_traslado.
            +--> Resuelve respuesta y actividad final.
            +--> Rechaza respuesta confirmada/radicado saliente iniciado.
            +--> Resuelve gabinete y referencias documentales.
            |
            v
[Transacción RA]
            +--> ESTADO_RESPUESTA = 7.
            +--> Registro de traslado y log.
            |
            v
[Actualiza estado Workflow]
            |
            v
[Commit]
            +--> Correo de traslado.
            +--> Terminar_Tarea_Workflow_Bacth.
            v
[Resultados separados de registro, correo y terminación]

DEFECTO CONCRETO:
También escribe ID_TAREA_WF = SessionE"Id_Usuario_Workflow").
Registro local o intento de correo no demuestran traslado entregado.


====================================================================
18. REASIGNAR Y REVERSAR SON OPERACIONES DISTINTAS
====================================================================

REASIGNAR

[Service_reasignar_tramite en JavaScript]
            |
            v
[ASMX Service_reasigna_tramite]
            +--> Comprueba REASIGNA_RESPUESTA_TRAMITE.
            +--> Rechaza reasignación al mismo usuario.
            |
            v
[Class_gestion_correspondencia
 .Pre_reasigna_tarea_gestion_correspondencia]
            +--> Bloquea aprobaciones pendientes.
            +--> Exige radicado y respuesta relacionada.
            +--> Bloquea respuesta confirmada.
            +--> Resuelve grupo y actividad destino.
            |
            v
[Reasigna_respuesta_envia_tarea_usuario_batch]
            |
            v
[Resultado principal y resultado de correo]

También existen eventos de autorización en code-behind:
Button_autoriza_reasigna_Click y
Button_autoriza_confirma_reasigna_Click.
No confundirlos con la entrada ASMX sin esa interacción.

REVERSAR

Actualización aprobada 2026-10-24: el diagrama siguiente conserva evidencia del legado; la migración debe aplicar [reversión controlada]EExploracion-Reversion-Controlada-Respuesta.md). Conservar radicado, fechas históricas, documentos e incorporaciones. Tarea finalizada o envío ejecutado/incierto bloquean; actualizar «Por tramitar» no acredita reapertura de Workflow. Implementación en BE-14 y FE-15.

[Service_Reversa_gestion_tramite_usuario_autorizado]
            |
            v
[ASMX recibe respuesta, login, password y valid]
            |
            v
[Reversa_gestion_tramite_usuario_autorizado]
            |
            v
¿valida_usuario = 1?
       +-- SÍ --> Valida_usuario_administrador_general.
       +-- NO --> Usa autorización "NA" / ID -1.
            v
[Reversa_respuesta_radicado — E, línea 7099]
            +--> Exige algo que reversar.
            +--> Bloquea estado de envío incompatible.
            +--> Bloquea aprobaciones pendientes.
            +--> Bloquea solicitud aprobada no archivada.
            |
            v
[Transacción RA]
            +--> Reinicia estado; limpia ruta/tarea, fechas y tiempo.
            +--> Limpia estado_envio_correo.
            +--> Limpia ID_IMAGEN e ID_IMAGEN_RESPUESTA.
            +--> Limpia RADICADO_RESPUESTA.
            +--> Log y Estado_radicado de plantilla.
            |
            v
[Commit]
            |
            v
[Actualiza Workflow a Por tramitar]
            |
            v
[Semáforos y respuesta]

RIESGO CRÍTICO:
El cliente transmite el indicador que decide validar al autorizador.
La autorización debe comprobarse en servidor independientemente de él.
Limpiar referencias no prueba compensación de documentos, radicado
saliente ni efectos externos anteriores.


====================================================================
19. TERMINAR LA TAREA
====================================================================

[Cliente: Service_finalizar_tramite]
            |
            v
[ASMX Service_finalizar_tramite]
            |
            v
[Finalizar_tramite — E, línea 6033]
            +--> Solicita actividad final y guarda tarea en Session.
            |
            v
[Verifica_respuesta_radicado_sin_respuesta]
            +--> Usuario de gestión = 0: permite continuar.
            +--> Sin respuesta para propietario: permite continuar.
            +--> Otros casos: evalúa obligatoriedad y documentos.
            |
            v
[Verifica_solicitudes_de_aprobacion_sin_desicion]
            |
            v
¿Existen pendientes?
       +-- SÍ --> Bloquea.
       +-- NO
            v
[ClassWorkflow.Terminar_Tarea_Workflow_Bacth — G, línea 2542]
            +--> Resuelve actividad y tipo.
            +--> Valida documento cuando se solicita.
            +--> Resuelve contexto del radicado.
            +--> Ramas USUARIORESPONSABLE.
            +--> Ramas USUARIORESPONSABLERADICADOR.
            |
            v
¿Se recibió conector?
       +-- SÍ
       |    +--> Consulta conector Ruta o Flujo.
       |    +--> Revisa autorización y autorización de firma.
       |    +--> Revisa copias, expediente/firma según configuración.
       |    +--> Aplica balanceo según rama.
       +-- NO --> No ejecuta esas validaciones del conector.
            v
¿Hay scripts configurados en sesión?
       +-- SÍ --> Compila_Evalua:
       |          PRETERMINARACTIVIAD / TERMINARACTIVIDAD
       +-- NO --> Continúa.
            v
[Calcula fechas, prioridad y duración]
            |
            v
[Cambia_Estado / Cambia_Estado_tramite_workflow]
            +--> UPDATE ESTADOS_TAREA_WORKFLOW.
            +--> INSERT siguiente estado según rama.
            +--> Operaciones sobre pendientes según sobrecarga.
            +--> Transacción propia Workflow.
            |
            v
[Actualizaciones complementarias]
            +--> Estado de Radicación cuando se solicita.
            +--> Cachés, contadores y notificación solicitada.
            |
            v
["YES" o error -> ASMX -> cliente]

OBSERVACIONES:
- Finalizar_tramite llama con conector 0.
- Hay validaciones de envío electrónico comentadas en
  Verifica_respuesta_radicado_sin_respuesta.
- No afirmar que el legado siempre exige entrega del correo para cerrar.
- Scripts dinámicos pueden añadir comportamiento fuera del código fuente.
- Falta revisar scripts y actividades del ambiente objetivo.


====================================================================
20. CENTRO DE ENVÍO FÍSICO: FRONTERA SEPARADA
====================================================================

[Respuesta registrada]
            |
            v
[WebFormCorespondenciaporenviar.aspx.vb]
            |
            v
[ClassRaEnvioCorrespondencia.Asigna_centro_envio_respuesta]
 F, línea 3740
            +--> Resuelve respuesta por radicado saliente.
            +--> Exige respuesta y documento.
            +--> Revisa guía y asignación previa.
            |
            v
[Transacción: estado/asignación + log]
            |
            v
[Subsistema de guías]
            +--> Registra_guia_envio
            +--> Actualiza_guia_envio
            +--> Actualiza_guia_envio_manual
            +--> Operaciones de asignación de guía
            +--> Archiva_respuesta

IMPORTANTE:
La llamada localizada a Asigna_centro_envio_respuesta procede de
WebFormCorespondenciaporenviar, no de Responder_a_la_solicitud.
Se identificó esta frontera y sus funciones; no se certifica el circuito
logístico completo de guías, entrega, devoluciones y archivo físico.
Necesita trazado específico si forma parte del alcance de migración.


====================================================================
21. OPERACIONES AUXILIARES QUE TAMBIÉN DEBEN INVENTARIARSE
====================================================================

GESTIONES / ANOTACIONES

Service_registra_gestion_respuesta
    --> Class_ra_log_respuesta_radicado.Registra_gestion_respuesta
    --> ra_log_respuesta_radicado

Service_solicita_descripcion_gestion_respuesta
    --> Solicita_datos_gestion_solicitud

Service_Actualiza_datos_gestion_solicitud
    --> Actualiza_datos_gestion_solicitud

Service_eliminar_registra_gestion_respuesta
    --> Elimina_registro_gestion_solicitud

No confundir anotaciones editables con auditoría inmutable.

DESCARGA DE RESPUESTA

Service_url_documento_respuesta
    --> Descarga_documento_respuesta
    --> Consulta respuesta y verifica fecha/documento.
    --> Recupera documento temporal.
    --> Puede transformar formato y aplicar imagen de firma.
    --> Devuelve URL y nombre.

Puede regenerar una representación; no suponer que siempre devuelve
exactamente el archivo definitivo almacenado.

NOTIFICACIÓN POSTERIOR

Service_notifica_gestion_correo_electronico
    --> Consulta TIPO_RESPUESTA_ELAB_USUARIO
        +-- 1 --> Confirma_respuesta_al_correo_con_radicado
        +-- otro --> Confirma_respuesta_al_correo_con_sin_radicado

Operación separada del registro inicial de respuesta.

CONSULTA DE ESTADO

Service_solicita_estado_tramite_tarea_workflow
    --> Class_DAT_ADIC_TAR.Solicita_estado_tramite_tarea_workflow

OTRAS DEPENDENCIAS CLIENTE OBSERVADAS

WebServiceWorkflow:
- Consulta de datos/radicado de tarea y notas.
- Selección y datos del listado.
- Registro de solicitud de aprobación y participantes.

WebServiceRadicacion:
- Búsqueda de correos de usuarios de gestión y respuesta.
- Incorporación de correos a caché.

WebServiceDocuarchi:
- Selección del documento y actualización de índices.
- Operaciones documentales del visor.

No convertirlas automáticamente en nuevos endpoints: comprobar primero
qué cubre el núcleo moderno.


====================================================================
22. FRONTERAS TRANSACCIONALES REALES
====================================================================

[Reservar/generar radicado saliente]
               +--> Commit RA
               v
[Almacenar documento temporal]
               +--> Transacciones de almacenamiento + archivos
               v
[Vincular ID_IMAGEN]
               +--> Escritura RA separada
               v
[Almacenar documento definitivo]
               +--> Persistencia documental + archivos
               v
[Vincular ID_IMAGEN_RESPUESTA]
               +--> Escritura RA separada
               v
[Registrar respuesta + log + firmante]
               +--> Transacción RA
               +--> Escritura Workflow por otra conexión
               v
[Enviar SMTP]
               +--> Efecto externo irreversible por rollback SQL
               v
[Registrar notificación]
               +--> Otra escritura/transacción
               v
[Terminar tarea]
               +--> Transacción Workflow independiente

No hay una única transacción que cubra todo el recorrido.
El sistema nuevo debe modelar explícitamente estados intermedios.


====================================================================
23. DEUDA QUE NO SE DEBE COPIAR
====================================================================

[1] SQL concatenado con entradas y nombres dinámicos.
    --> Parámetros y resolución confiable de identificadores.
[2] Contexto mutable en Session.
    --> Identidades explícitas y revalidadas por petición.
[3] Autorización concentrada en abrir modal/pantalla.
    --> Autorización en cada comando.
[4] Cliente decide validar autorización de reversión.
    --> Política exclusivamente del servidor.
[5] ID de usuario escrito en ID_TAREA_WF.
    --> Tipos y mapeos inequívocos con pruebas.
[6] "Firma digital" que solo guarda documento.
    --> Separar imagen, firma electrónica y firma criptográfica.
[7] Texto "Código interno" como autenticidad.
    --> Identidad/versionado verificables.
[8] Radicado, almacenamiento y confirmación con commits separados.
    --> Estados durables, idempotencia y recuperación.
[9] Escrituras Workflow fuera de transacción RA.
    --> Coordinación explícita; no prometer atomicidad inexistente.
[10] SMTP síncrono y fallos después del envío.
     --> Outbox, worker, reintentos y trazabilidad.
[11] "YES" con resultados secundarios fallidos.
     --> Resultado estructurado que conserve éxito parcial.
[12] Excepciones y SQL retornados al cliente.
     --> Códigos estables, mensaje de usuario y diagnóstico sanitizado.
[13] Agregado de aprobaciones anterior a decisión actual.
     --> Regla explícita y cálculo consistente bajo concurrencia.
[14] Estado principal mezclado con aprobación, entrega y documento.
     --> Dimensiones separadas y transiciones autorizadas.
[15] Archivos/XML fuera de rollback SQL.
     --> Compensación y reconciliación comprobables.
[16] Duplicación ASMX, postbacks, ASHX y sobrecargas.
     --> Un caso de uso por operación.
[17] Semáforos como URL de imagen.
     --> Estado de dominio; React decide representación.
[18] Descargas que regeneran contenido.
     --> Distinguir borrador, representación y definitivo.
[19] Auditoría mezclada con anotaciones modificables.
     --> Separar registro inmutable y gestión editable.
[20] Código comentado considerado regla vigente.
     --> Migrar reglas ejecutables verificadas o decisiones nuevas
         expresamente documentadas.


====================================================================
24. RECORRIDO OBJETIVO PROPUESTO; NO ES CÓDIGO YA IMPLEMENTADO
====================================================================

+------------------------------------------------------------+
| REACT                                                      |
| Consulta contexto / prepara documento / solicita operación  |
+----------------------------+-------------------------------+
                             |
                             v
+------------------------------------------------------------+
| CONTROLLER .NET 10                                         |
| Autenticación, binding, validación HTTP y correlación        |
+----------------------------+-------------------------------+
                             |
                             v
+------------------------------------------------------------+
| SERVICE / CASO DE USO                                       |
| Autoriza actor y recurso                                    |
| Relee respuesta, documento, aprobación y estado              |
| Aplica reglas y concurrencia                                |
| Coordina radicado, almacenamiento y despacho                 |
+----------------------------+-------------------------------+
                             |
                             v
+------------------------------------------------------------+
| REPOSITORIES + SERVICIOS EXISTENTES                         |
| Persistencia parametrizada / almacenamiento compartido      |
| Registro de aprobación / outbox de correo                    |
| Núcleo de terminación Workflow                              |
+----------------------------+-------------------------------+
                             |
                             v
+------------------------------------------------------------+
| RESPUESTA                                                  |
| Identidad de operación y correlación                        |
| Estados: documento / respuesta / aprobación                 |
|          despacho / terminación                             |
| Error o resultado parcial explícito                         |
+----------------------------+-------------------------------+
                             |
                             v
+------------------------------------------------------------+
| REACT                                                      |
| Muestra únicamente el resultado confirmado                  |
| Consulta progreso de operaciones asíncronas                  |
| Recuperación autorizada sin duplicar efectos                |
+------------------------------------------------------------+


====================================================================
25. LO QUE FALTA PARA DECLARAR CERRADA LA AUDITORÍA
====================================================================

No se consultó una base de datos en esta revisión.
Las conexiones legacy se construyen con valores de Session.
Sin empresa/ambiente no se puede afirmar qué bases, tablas dinámicas,
gabinetes, scripts y configuraciones se usan realmente.

Se necesita verificar:
1. Empresa y ambiente objetivo.
2. Radicado/tarea de prueba representativo.
3. Bases efectivas RA, Workflow y almacenamiento.
4. GA_TIPO_MODULO_RESPUESTA activo y recorrido real de su rama.
5. Plantilla de entrada y plantilla saliente.
6. Política y mecanismo de consecutivos.
7. Tipo de trámite y obligatoriedad de respuesta.
8. Gabinete temporal y definitivo.
9. Configuración de inventario, TRD, expediente y XML.
10. Regla real de aprobación usada por la organización.
11. Configuración SMTP y modalidad adjuntos/enlaces.
12. Scripts PRETERMINARACTIVIAD y TERMINARACTIVIDAD.
13. Actividad final y conectores involucrados.
14. Motores, índices, restricciones y triggers.
15. Reproducción controlada de fallos entre commits.
16. Circuito completo del centro de envío físico, si entra en alcance.
17. Correspondencia entre código fuente y versión desplegada.

Hasta resolverlos, este documento es un mapa técnico basado en código,
con hallazgos concretos; no certifica equivalencia completa ni autoriza
copiar el legado.
```

## Uso en la migración

### Inventario funcional pendiente de contraste

La exploración debe determinar qué funciones del proceso completo hay que migrar y cuáles ya tienen equivalente en el sistema nuevo. El radicado revisado aporta evidencia de un caso; no sustituye la revisión de todos los recorridos.

| Bloque funcional del legado | Qué debe determinar la exploración |
|---|---|
| Abrir gestión y resolver responsable | Qué consultas, asignaciones y cambios de propietario ocurren; cuáles conserva el nuevo sistema. |
| Preparar plantilla y generar radicado saliente | Cómo selecciona plantilla, reserva consecutivo y registra la salida. |
| Cargar documento y anexos | Qué cubre el almacenamiento moderno y qué integración con la respuesta falta. |
| Solicitar aprobación y registrar decisiones | Reglas, estados, aprobadores, notificaciones y cálculo del resultado final. |
| Formalizar respuesta | Validaciones, persistencia, auditoría y coordinación con documentos y Workflow. |
| Generar documento definitivo y firmar | Composición del documento, tipo de firma real y almacenamiento definitivo. |
| Notificar y reenviar | Adjuntos/enlaces, resultado del correo, reintentos y trazabilidad. |
| Confirmar recibido, archivar o trasladar | Reglas y efectos específicos de cada alternativa. |
| Reasignar y reversar | Permisos, restricciones y efectos que deben deshacerse o conservarse. |
| Terminar tarea | Condiciones de cierre y reutilización del núcleo Workflow ya implementado. |
| Envío físico | Asignación al centro de envío, guías y entrega; este recorrido todavía está incompleto en la exploración. |
| Consultas y operaciones auxiliares | Descargas, historial, notas, estados y controles de acceso. |

El siguiente entregable pendiente es completar la matriz de migración función por función, con estas columnas:

```text
Función legacy → regla y efectos → equivalente backend → consumidor React
→ cobertura real → prompt existente → trabajo faltante → dependencia/orden
```

Cada fila debe sustentarse en referencias verificables al código y a los prompts encontrados. Este listado delimita la revisión pendiente; no declara que todos los bloques estén ausentes ni que deban implementarse nuevamente.

El diagrama identifica recorridos y hallazgos, pero todavía no constituye un inventario cerrado de migración. Debe completarse el contraste antes de proponer nuevas APIs o prompts, para reutilizar lo implementado y separar las reglas necesarias de los defectos del legado.

### Reglas para derivar implementaciones

Este archivo es una exploración, no un prompt de implementación ni un contrato nuevo de API. Debe contrastarse con los servicios, repositorios, contratos y consumidores modernos antes de definir cambios. La propuesta del bloque 24 no afirma que todas esas capacidades estén implementadas.

Si se derivan prompts de APIs nuevas o cambios explícitos de contrato/manejo de errores, aplicar [ERR-01 a ERR-08]E../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): declarar aplicabilidad, inspeccionar consumidores y pérdida de causa, exigir evidencia de compatibilidad y pruebas HTTP serializadas, propagación, sanitización, correlación y Production. Un PASS de prompt-review no acredita cumplimiento runtime. Los traspasos a repos hermanos deben incluir la norma y las rutas de evidencia.
## Cierre final de Gestión contrastado con el legado — aprobación 2026-10-24

El recorrido de referencia es Service_finalizar_tramite -> Classgestionrespuesta.Finalizar_tramite -> Solicita_actividad_workflow_final -> validación de respuesta y aprobaciones -> Terminar_Tarea_Workflow_Bacth. No es Auto_terminar_flujo_documental Eenvío a Gestión).

| Evidencia en D:/imagenesda/DocuachiNet/DocuArchiNet | Comportamiento observado |
|---|---|
| webservice/WebService_gestion_correspondencia.asmx.vb:424 | Recibe id_tarea y llama a Finalizar_tramite. |
| Gestion/Classgestionrespuesta.vb:6033 | Resuelve destino final, valida respuesta y aprobaciones pendientes, invoca motor Workflow. |
| workflow/Class_Listado_Actividades_workflow.vb:161 | SELECT Id_Actividad FROM listado_actividades_workflow WHERE actividad_final=1; ausencia bloquea, toma primera fila sin filtro de ruta ni control de ambigüedad. |
| Gestion/Classgestionrespuesta.vb:8431 | Omite obligatoriedad si usuario de Gestión es cero o no encuentra respuesta asociada a ese usuario. Es comportamiento legacy, no autorización delegada segura. |
| Gestion/Classgestionrespuesta.vb:8557 | Si respuesta obligatoria: exige RADICADO_RESPUESTA y FECHA_RESPUETA; ramas física/electrónica validan ID_IMAGEN Eplantilla). |
| Gestion/Classgestionrespuesta.vb:8625 | Bloqueo por estado_envio_correo comentado. Comprobación ID_IMAGEN_RESPUESTA=0 AND RADICADO_RESPUESTA vacío no acredita por sí sola existencia del definitivo: el radicado ya se exigió antes. |
| Gestion/Classgestionrespuesta.vb:8638 | Solo confirmación: exige FECHA_RESPUETA. No exige universalmente ESTADO_RESPUESTA=2 ni empresa/guía/fecha de despacho. |
| workflow/ClassWorkflow.vb:3234,3303,3344 | Cierra estado actual con FECHA_FIN y duraciones, inserta destino final; actualiza pendiente en la rama aplicable. |

### Regla vigente para los prompts

Formalizar y persistir respuesta -> solicitar terminación autorizada -> resolver actividad final en backend -> revalidar requisitos -> ejecutar núcleo Workflow existente. Formalizar no cierra automáticamente; seguimiento de correo/entrega continúa separado sin reabrir ni cambiar FECHA_RESPUETA o FECHA_FIN.

Distinguir dos circuitos: **cierre habitual de Gestión**, compatible con el recorrido anterior, sin requisito universal de despacho ni estado 2; y **cierre delegado centro/batch**, donde se conserva la política específica aprobada de despacho físico registrado antes del cierre. El canal físico por sí solo no debe convertir todo cierre habitual en cierre delegado. La política y autorización se resuelven en servidor, nunca mediante un selector libre en React.

Las exigencias aprobadas para la nueva formalización Edocumento definitivo, firma cuando corresponde, expediente e incorporación) siguen vigentes; no eliminar controles por debilidades del legado ni afirmar que ya estaban implementados allí. No copiar la omisión por actor como permiso para cerrar una respuesta incompleta.

Reutilizar la resolución confiable de actividad final del motor moderno en el ámbito real; no copiar SELECT primera fila ni inventar una relación de ruta inexistente. Si falta configuración o hay ambigüedad, devolver impedimento funcional seguro. React no elige ID de actividad ni Normal/Final.

Inspeccionar WorkflowTerminationPreparationResolver, WorkflowDocumentRequirementEvaluator, TransitionRuleValidator y CompleteWorkflowTaskService para integrar la satisfacción del requisito response en Final cuando el conector lo exige. No reutilizar indiscriminadamente WorkflowManagedResponseEvaluator Eenvío a Gestión), cuyo estado 2/despacho y RequiresConfirmation dependiente del actor no representan la regla universal de Final. Revalidar bajo bloqueo, conservar token/version, idempotencia y efectos. No escribir estados Workflow desde el caso de uso de formalización.

Pruebas de implementación: final ausente/ambiguo; respuesta obligatoria incompleta; solo confirmación; aprobación pendiente; cierre habitual con formalización válida sin despacho, sin estado 2 y sin confirmación electrónica; circuito delegado físico sin despacho bloqueado y completo habilitado; actor autorizado/no autorizado; concurrencia manual/batch y reintento sin doble transición. Preservar consumidores de ra_respuesta_radicado con matriz escritor/lector por campo y recorrido. Esta revisión es estática, no acredita ejecución ni configuración productiva.

