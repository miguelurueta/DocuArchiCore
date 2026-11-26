# SCRUM-503 — Propuesta de contrato sobre el consumidor frontend existente

**PROPUESTA SUPERADA:** el usuario corrige el menú y asigna validación de permisos a cada módulo. El contrato vigente de trabajo es [14-Ajuste-Menu-Cinco-Opciones.md](14-Ajuste-Menu-Cinco-Opciones.md) y su ejemplo 02. El contenido restante conserva la propuesta anterior como antecedente; DocumentActions, sus estados, acciones de versión en el menú y ActionsConfigKey ya no se implementan desde esta propuesta. Copia exacta anterior con hashes en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json.

Estado: propuesta para revisión del usuario, sin cambios de código/backend/frontend, sin despliegue, llamadas HTTP o pruebas runtime. Se revisó el frontend real en `D:/imagenesda/React/DocuArchiCore.react/src`, no una copia anterior bajo GestorDocumental. Fuentes/hashes: [018](Evidencias/018-fuentes-propuesta-contrato-frontend.json).

La entrega actualiza la API de listado existente y sus acciones. Conserva sus endpoints y la eliminación/visualización ya implementadas; no introduce esquemas de borrado ni módulos completos nuevos. Antecedentes: [contrato candidato 05](05-Contratos-Api.md), [pruebas 07](07-Pruebas.md), [resolutores/contextos 11](11-Exploracion-Resolutores-Produccion-DocuArchi-Migracion.md), [tipología SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md).

## Qué consume hoy el frontend y qué significa para la propuesta

| Fuente revisada en `src/` | Comportamiento actual | Consecuencia |
|---|---|---|
| `modules/documentalWorkbench/services/listaDocumentosRadicados.service.ts` | Consulta rutas legacy/operacional existentes y exige `success`, `message`, `data`. Conserva errores HTTP, código de estado, payload y requestId. | Mantener envoltorio, rutas, verbos y semántica de errores. No crear otra API de listado. |
| `modules/documentalWorkbench/adapters/listaDocumentosTable.mapper.ts` | Usa tabla directa en operacional; en legacy tolera `Config`. Conserva `Meta` por spread y Values/Cells. Convierte acciones a `client_event`. | Ampliar la metadata de fila y reutilizar Dynamic UI. No cambiar operacional a `data.Config` ni prometer que `api_call` ejecutará una acción nueva. |
| `modules/documentalWorkbench/adapters/listaDocumentosQueryPlan.mapper.ts` | Selecciona endpoint desde queryIntent, tiene WF/RA/CONSULTA y envía `IncludeConfig=true`. | Mantener el plan existente como base; tipos/intents adicionales se coordinan en el prompt FE. No asumir soporte frontend PR/DA/MIG porque exista un permiso. |
| `modules/documentalWorkbench/dataSources/listaDocumentosRadicados.dataSource.ts` | Eliminar usa el servicio DELETE real; las demás acciones llegan al adaptador genérico `/action`. | Conservar abrir/eliminar y añadir despacho explícito de los nuevos ActionIds. No enviar tipología/firma/versiones por defecto a `/action`. |
| `app/Components/UI/AppTable/utils/dynamicUiActionPayloadBuilder.ts` | `PayloadFields` lee claves directas de row.data; no interpreta rutas anidadas. | Usar `ID` y `NOMBRE_GABINETE` en el Request del descriptor. El handler obtiene contexto/capacidades de la fila; no mapear `Meta.DocumentContext...` como un nombre de columna. |
| `app/Components/UI/AppTable/utils/dynamicUiActionGuard.ts` | Entiende claims y reglas booleanas estáticas; tiene tratamiento específico de CanDelete. No entiende DocumentActions. | Se requiere adaptación FE de capacidades para las acciones nuevas. No afirmar que basta enviar más booleanos o claims. |
| DTO backend `UiActionDto.Rules` frente al guard frontend | Backend declara lista RowRuleDto; el guard revisado espera un objeto de reglas estáticas. | No diseñar la nueva autorización usando expresiones Rules o un objeto incompatible. Mantener Rules vacío/null para nuevos descriptores y usar capacidades de fila mediante adaptación explícita. |

Los adaptadores conservan parte del nuevo payload, pero hoy no lo ejecutan. La compatibilidad de forma no equivale a soporte funcional de acciones nuevas. Por eso se propone negociación explícita de la ampliación y traspaso FE verificable.

## Solicitud: mismo contrato base, una ampliación opcional

Rutas que se conservan:

- `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`.
- `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query`.

Propuesta nueva: `DocumentActionsVersion`, entero opcional en el request del listado. Omitido o 1 conserva el contrato de acciones anterior para consumidores actuales. Valor 2 solicita la estructura nueva. No es un permiso y no relaja acceso, ámbito o restricciones. Versiones no soportadas se rechazan como validación del listado, preservando catálogo/status existentes y señalando el campo.

El frontend actual no envía esa propiedad: seguirá en el recorrido anterior hasta que su adaptación y handlers estén preparados. Las correcciones independientes de seguridad, identidad/SourceModule y retirada de la falsa opción Agregar no se condicionan a que el cliente solicite v2. No conservar un alta simulada como requisito de compatibilidad.

WF/RA mantienen Radicado, ResolutionSource, SourceModule, Tipo o referencias de Workflow y WorkflowAccessMode según el caso. La nueva versión no agrega campos al PATCH SCRUM-500. Los contextos futuros aprobados en Q-01 requieren su mapeo explícito y no obligan a construir nuevas APIs de módulo.

## Respuesta: conservar la forma, ampliar puntos compatibles

| Ubicación | Propuesta |
|---|---|
| Envoltorio | `success/message/data/meta/errors`, con su casing actual. Mantener significado de message, status HTTP y Code. |
| `data` con IncludeConfig=true | Tabla directa: TableId, Title, Columns, Rows, colecciones de acciones, UserClaims, Pagination y Sorting. No añadir un wrapper Config. |
| `data` con IncludeConfig=false | TableId, Rows y Pagination, como hoy. Las filas conservan exactamente el mismo contexto/capacidades que con true. |
| `Rows[]` | Id/RowId y Values/Cells permanecen; ID, DBT, PAG, TIPODOCUMENTO, ESTADO_FIRMA_DIGITAL, ENLASE, NOMBRE_GABINETE e ID_ALMACEN conservan nombres/tipos. |
| `Rows[].Meta` existente | Conservar NodeType, ParentId, HasChildren, CanAddChild, CanDelete, DocumentId, IdAlmacen y NombreGabinete. SourceModule se conserva aunque CanDelete=false. |
| `Rows[].Meta.DocumentContext` nuevo | Referencias canónicas de resolución/acción, sin propietarios, conexiones o rutas físicas. WF/RA: ResolutionSource, SourceModule, Radicado, Tipo o IdRutaWorkflow/IdTareaWorkflow y WorkflowAccessMode aplicable. Valores ajenos no se rellenan con 0 o identidades ficticias. |
| `Rows[].Meta.DocumentActions` nuevo | Diccionario por los seis nuevos ActionIds con concesión, elegibilidad e integración separadas. No reemplaza CanDelete ni crea un permiso para abrir. |
| `meta.ResponseVersion` | `2.0` cuando se atiende la ampliación solicitada; conservar `1.0` del contrato actual en su recorrido. Es propiedad ya existente en AppMeta. |
| `meta.Metadata` | `DocumentActionsVersion: 2` y `ActionsConfigKey` opaco para la configuración. Reutiliza el diccionario existente; no exige agregar propiedades documentales a los DTO genéricos de tablas. |

DocumentContext se conserva también en filas no eliminables. El contexto de resolución no concede permisos de otro módulo; por ejemplo, Gestión de Respuesta puede resolver acceso mediante WF sin obtener automáticamente permiso WF de firma o escritura de tipología.

ActionsConfigKey identifica la configuración realmente enviada, el contexto y las concesiones aplicables sin exponer identidad/alias. No es un token ni autoriza operaciones. Debe cambiar si cambian descriptores, contexto o concesiones. Las restricciones cambiantes de cada documento se vuelven a evaluar en DocumentActions.

Con IncludeConfig=false, un consumidor que no tenga la configuración correspondiente a esa clave debe solicitar IncludeConfig=true antes de ofrecer acciones nuevas. El frontend actual ya pide true: mantener ese comportamiento en la primera adaptación. No asumir que su mapper conserva automáticamente columnas/menús cuando solo recibe filas; la optimización false necesita manejo explícito de caché y pruebas. Cero filas conserva la versión y clave en meta; no exige una fila ficticia para comunicar contrato.

Pagination conserva Page/PageSize/Total o null cuando se deshabilita. No reemplazar el total del servidor por la longitud de una página. El filtrado local ya existente del frontend no acredita el total global ni el aislamiento SQL del backend.

## Capacidades por fila

| Campo de cada entrada DocumentActions | Semántica propuesta |
|---|---|
| `Authorized` | true/false; null únicamente si una evaluación técnica no permite concluir. No convertir un fallo de fuente en concesión o denegación funcional inventada. |
| `Eligibility` | `eligible`, `blocked`, `selection_required`, `unavailable`. Una versión no seleccionada no se presenta como restaurable/eliminable. |
| `IntegrationStatus` | `connected`, `pending`, `not_applicable`. API pendiente no equivale a permiso denegado ni elimina un descriptor autorizado. |
| `CanPrepare` | Permite abrir/preparar el flujo o su selección, no ejecutar una escritura. Si falta información o acceso para preparar, debe ser false aunque haya permiso funcional. |
| `CanExecute` | Solo true cuando están acreditados permiso, elegibilidad concreta e integración ejecutora. No es un token: cada ejecutor vuelve a validar. |
| `ReasonCode` | Código controlado o null, sin SQL, rutas, propietarios o detalles de conexión. |

Reglas FE propuestas: descriptor nuevo visible cuando la acción está autorizada para esa fila; habilitación para iniciar por CanPrepare y handler registrado; confirmación/envío final por CanExecute y la validación del flujo. La UI no reconstruye permisos desde nombres, RequiredClaimsAny o propietarios. Un fallo técnico se muestra como evaluación no disponible, no como permiso concedido.

El descriptor autorizado se conserva si el documento está bloqueado o su ejecutor está pendiente. Sin autorización no se ofrece como acción operable. Abrir conserva la implementación y ausencia de permiso funcional adicional; Eliminar conserva CanDelete y su consumidor específico.

Las colecciones de descriptores pertenecen a la tabla: pueden contener la unión de acciones autorizadas para sus filas. Esa presencia no concede la acción a todas las filas. El adaptador FE decide visibilidad y disponibilidad de cada fila usando su propia entrada DocumentActions, con denegación segura si falta la entrada o no puede evaluarse. Un grupo sin hijos visibles no se muestra.

## Dynamic UI y despacho

Conservar el patrón del modo flat: columna `acciones`, CellActions con `ActionId=documento_menu`, Behavior `client_event` y `BehaviorConfig.menuItems`. Conservar `ver_documento` y el grupo `acciones_avanzadas`. Agregar al grupo las acciones nuevas autorizadas sin depender de CanDelete; si una fila tiene tipología autorizada y CanDelete=false, el menú sigue existiendo.

Cada descriptor nuevo usa UiActionDto existente: ActionId, Label, Placement=row, Presentation=menu_item, Behavior=client_event, Icon/Tone, Request y BehaviorConfig. Campos del Request: `RowIdField=ID`, `PayloadFields={IdDocumento:ID, NombreGabinete:NOMBRE_GABINETE}`. El handler recupera el contexto desde la fila conservada por el mapper.

RequiredClaimsAny/All no se usan como sustituto de la concesión efectiva por fila: evitar que oculten la vía de maestro o una concesión por gabinete. Tampoco se envían propietarios o flags de maestro en Payload como autorización. No añadir nuevos campos no existentes a UiActionDto cuando BehaviorConfig y Meta ya expresan el contrato.

| ActionId | Evento propuesto / operación | Uso del consumidor |
|---|---|---|
| `ver_documento` existente | Conservar descriptor/evento actuales | Mantener resolución/visor existentes. |
| `eliminar_item` existente | Conservar contrato actual | Mantener servicio DELETE y validación CanDelete existentes. |
| `cambiar_tipologia` | `gestor_documental.cambiar_tipologia` / `documentos.tipologia.actualizar` | Handler tipado de catálogo/selector y PATCH SCRUM-500, sin pasar por `/action`. |
| `firmar_documento` | `gestor_documental.firmar_documento` / `documentos.firma` | Flujo y puerto de certificado; no usar anotación de firma o consulta de estado como ejecución. |
| `ver_versiones` | `gestor_documental.ver_versiones` / `documentos.versiones.consultar` | Flujo/puerto de historial y selección. |
| `reemplazar_documento` | `gestor_documental.reemplazar_documento` / `documentos.reemplazo` | Selección de archivo, validación y confirmación. Ejecutor pendiente de H03 no se conecta como operable. |
| `restaurar_version` | `gestor_documental.restaurar_version` / `documentos.versiones.restaurar` | Selección de versión canónica y confirmación posterior; no usar IdDocumento como IdRegistroVersion. |
| `eliminar_version` | `gestor_documental.eliminar_version` / `documentos.versiones.eliminar` | Selección/confirmación y permiso independiente del borrado documental. |

BehaviorConfig transporta `eventName`, `operationKey`, `capabilityKey` y, para flujos de escritura, `requiresExecutionConfirm=true` como candidatos de esta propuesta. Las nuevas acciones abren un flujo; `RequiresConfirm=false` en ese clic inicial evita confirmar antes de seleccionar tipología/archivo/versión. La confirmación definitiva pertenece al handler y debe ocurrir después de la selección y antes de invocar el ejecutor. No declarar ejecutada una acción por abrir su modal.

No publicar URLs/verbos inexistentes para los puertos pendientes. El evento/operationKey no es una ruta HTTP y el handler no debe convertirlo automáticamente en `/action`. Un ActionId nuevo sin handler conocido se mantiene no operable, sin fallback de escritura.

## Integración exacta de tipología ya existente

PATCH verificado: `/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. El catálogo se consulta mediante su servicio existente y se usa su ID público canónico.

El body final contiene exclusivamente Contexto, NombreGabinete, IdTipologiaDocumental presente y los campos admitidos del contexto: WF usa IdTareaWf/IdRutaWf y RA usa Radicado/Tipo. Un null explícito retira clasificación; no sirve para consultar capacidades. No enviar DocumentActionsVersion, SourceModule, ResolutionSource, WorkflowAccessMode, DocumentActions o claims al PATCH.

Preservar respuestas persistidas, no-op CambioAplicado=false y errores. GR u otros orígenes sin escritura acreditada no reciben CanExecute=true por resolver acceso al listado. Tras éxito real, recargar el listado/contexto originador; una respuesta tardía no actualiza otra tarea. Evaluar el menú no ejecuta PATCH ni preparadores SQL/XML.

## Compatibilidad y requisitos del traspaso frontend

El mismo contrato base admite la ampliación, pero las acciones nuevas no funcionarán solo por desplegar el backend. El traspaso FE debe:

1. Añadir solicitud opt-in DocumentActionsVersion=2 solo cuando sus handlers estén registrados; verificar versión atendida y tratar backend antiguo como contrato anterior.
2. Ampliar tipos de Meta para DocumentContext/DocumentActions y conservarlos al mapear filas. Adaptar disponibilidad de acciones desde esas capacidades, sin reimplementar permisos o propiedad en React.
3. Despachar los seis nuevos ActionIds por handlers/puertos tipados antes del fallback actual; conservar abrir/eliminar. No hacer un POST genérico para acciones desconocidas.
4. Mantener documento_menu/menuItems/Children, incluso con CanDelete=false; usar IDs y Request planos. Confirmar en la fase correcta de cada flujo y manejar cancelación, error e integración pendiente.
5. Mantener IncludeConfig=true inicialmente. Si se utiliza false, gestionar explícitamente configuración por ActionsConfigKey y nunca ejecutar con una configuración obsoleta.
6. Conservar error HTTP/payload/requestId y refrescar solo el contexto originador; no atribuir consola automática a diagnóstico visible en Network.

No se modifica el repo frontend en esta propuesta. PR/DA/MIG no aparecen hoy en su unión queryIntent: la integración de esos contextos debe documentarse aparte dentro del traspaso aprobado, sin afirmar que el frontend actual ya los envía.

## Errores y pruebas exigidas

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Mantener status/message/Code de las rutas existentes y la distinción legacy/operacional; no uniformarlas por conveniencia. Ante fallos técnicos, conservar causa interna y diagnóstico público seguro correlacionado en meta.Metadata Stage/Operation/TechnicalCode/TechnicalDetail; datos no disponibles permanecen null, sin inventar una causa. No exponer SQL, conexiones, propietarios, rutas o contenido en respuesta/logs.

Validación pendiente de implementación: JSON serializado de ambos modos/versión atendida, compatibilidad de abrir/eliminar, agrupación de menús y callbacks reales, payload plano, permisos normales/maestros, errores/sanitización/correlación Production y no escrituras al listar. Probar frontend anterior sin opt-in y frontend adaptado con handlers y estados; pruebas de puertos pendientes se identifican como dobles. Las E2E reales se ejecutan después con supervisión del usuario.

## Ejemplos revisables y decisiones de esta propuesta

[Ejemplos JSON](Contratos/01-propuesta-listado-documentos-v2.json): request WF v2, respuesta con configuración, solo filas, vacío y error. Son datos ficticios y estados ilustrativos, no respuestas capturadas ni permisos concedidos a usuarios reales. Las propiedades omitidas de descriptores/columnas usan convenciones actuales; los alias de fila se conservan en los ejemplos. Para mostrar paginación se usa EnablePagination=true, opción ya existente; el mapper root actual normalmente envía false.

Esta propuesta concreta: conservar estructura/rutas y usar versión opcional para habilitar la ampliación; agregar contexto/capacidades de fila, identificar configuración mediante Metadata existente, respetar menú Dynamic UI y despacho tipado. No redefine eliminación, cambia almacenamiento ni implementa un sistema nuevo de permisos. Se somete a revisión, no se registra arquitectura o contrato runtime aprobado por generar estos ejemplos.
