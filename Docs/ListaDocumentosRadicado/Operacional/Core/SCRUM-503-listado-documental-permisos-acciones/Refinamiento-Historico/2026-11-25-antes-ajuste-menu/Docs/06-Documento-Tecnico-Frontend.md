# SCRUM-503 — Integración frontend del listado documental

Estado: especificación de integración sobre el consumidor real, preparada durante refinamiento. No se modificó React ni se ejecutó navegador/API. El contrato 12 es la base técnica del plan, no un payload servido certificado. Antes de conectar se completa este paquete con commits backend/entorno y evidencia HTTP real mediante la tarea 5.3.

Referencias: [contrato propuesto 12](12-Propuesta-Contrato-Listado-Segun-Frontend.md), [ejemplos ficticios](Contratos/01-propuesta-listado-documentos-v2.json), [fuentes consumidor 018](Evidencias/018-fuentes-propuesta-contrato-frontend.json), [plan/aceptación 13](13-Plan-Tareas-Y-Aceptacion.md), [prompt FE existente](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md), [contrato PATCH SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md). No se crea otro ticket/prompt de implementación.

## Puntos reales de integración

Raíz revisada: `D:/imagenesda/React/DocuArchiCore.react/src`. Los siguientes son archivos existentes, no componentes inventados:

| Área | Ruta bajo src | Adaptación necesaria |
|---|---|---|
| Tipos | modules/documentalWorkbench/types/listaDocumentos.types.ts y documentalWorkbench.types.ts | Tipar versión/contexto/capacidades preservando aliases e IDs. QueryIntent actual solo CONSULTA/RA/WF; PR/DA/MIG esperan la entrada canónica backend de 1.2. |
| Plan de consulta | modules/documentalWorkbench/adapters/listaDocumentosQueryPlan.mapper.ts | Mantener selección de endpoint por queryIntent, solicitar versión 2 cuando los handlers estén preparados; conservar IncludeConfig=true inicialmente. |
| Tabla | modules/documentalWorkbench/adapters/listaDocumentosTable.mapper.ts | Mantener tabla directa operacional y Meta por fila; conservar grupos/Children, capacidades y contexto independiente de CanDelete. |
| Transporte | modules/documentalWorkbench/services/listaDocumentosRadicados.service.ts | Conservar endpoints, errores/payload/requestId. No crear otro cliente general de listado. |
| Despacho | modules/documentalWorkbench/dataSources/listaDocumentosRadicados.dataSource.ts | Añadir handlers específicos antes del fallback genérico; conservar recorrido DELETE real y visualización. |
| Dynamic UI compartido | app/Components/UI/AppTable/utils/dynamicUiActionGuard.ts, dynamicUiActionMapper.ts y dynamicUiActionPayloadBuilder.ts | No intentar expresar capacidades por Rules incompatibles ni mapear nombres de propiedades anidadas mediante PayloadFields; adaptar en el ámbito documental salvo necesidad compartida acreditada. |

## Contrato y comportamiento

- Mantener `success/message/data/meta/errors`; `data` operacional es tabla directa con configuración, y TableId/Rows/Pagination sin configuración. No envolverlo en Config.
- Solicitud nueva propuesta: DocumentActionsVersion=2. Ausente/1 conserva contrato anterior. Si una API anterior responde versión 1 o sin ampliación, mantener recorrido anterior; no fabricar capacidades ni anunciar acciones nuevas.
- Respuesta v2: meta.ResponseVersion="2.0" y meta.Metadata con DocumentActionsVersion=2/ActionsConfigKey; también en vacío. Es versión/configuración, no token de autorización.
- Las capacidades pertenecen a cada fila: `Meta.DocumentActions[ActionId]`. El menú de tabla puede contener la unión de opciones de otras filas. Visible solo con Authorized=true; habilitación inicial exige CanPrepare y handler; ejecución final exige CanExecute y la validación del flujo. Unknown/missing/fallo técnico no concede.
- Conservar `documento_menu`, `acciones_avanzadas` y Children; ocultar grupos sin opciones visibles. CanDelete gobierna su acción existente y no gobierna las nuevas.
- `Request.RowIdField=ID`; `PayloadFields={IdDocumento:ID, NombreGabinete:NOMBRE_GABINETE}`. PayloadFields lee claves planas. El handler obtiene DocumentContext de Meta conservada; no enviar RowId visual ni inventario como documento.
- Authorized/Eligibility/IntegrationStatus distinguen permiso, bloqueo/selección y conexión. CanPrepare permite abrir/preparar; no equivale a poder escribir. Pending no produce filas/historial/certificados ficticios ni éxito simulado.
- Las nuevas opciones abren su flujo; confirmar la escritura después de selección/validación. `requiresExecutionConfirm` es convención propuesta en BehaviorConfig que el handler debe implementar; no funciona por enviarla sola.
- IncludeConfig=true se conserva al inicio. Si después se usa false, reutilizar exclusivamente configuración con ActionsConfigKey coincidente; si falta/cambia, recargar true. Nunca usar menús de otra tarea como autoridad.

## Despacho por acción

| ActionId | Consumidor y estado esperado |
|---|---|
| ver_documento | Conservar resolución/visor existente. Sin permiso funcional extra de apertura; mantener autenticación/token técnico. |
| eliminar_item | Conservar DELETE integrado y CanDelete; no pasar por /action ni rediseñar su política. |
| cambiar_tipologia | Catálogo existente y PATCH tipado de SCRUM-500 para WF/RA acreditados. |
| firmar_documento | Puerto de preparación/firma propio. No equiparar anotación o consulta de firma con certificado ejecutado. |
| ver_versiones | Puerto de historial; carga/vacío/error/pendiente sin datos ficticios. Permiso de lectura independiente. |
| reemplazar_documento | Selector y puerto de reemplazo; maestro backend puede autorizar sin normal. Ejecución real espera H03 acreditado. |
| restaurar_version | Selección de ID canónico de versión y puerto independiente; no usar número visual ni ID del documento como versión. |
| eliminar_version | Selección/confirmación y permiso independiente; no equivale a eliminar_item. |

Para las seis opciones nuevas, evento `gestor_documental.<ActionId>` y capabilityKey=ActionId son candidatos especificados en 12. No convertir operationKey/eventName en URL. Si falta handler, mantener no operable y no caer en POST /action.

## Adaptación exacta de tipología

`PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}` usa únicamente propiedades permitidas: Contexto, NombreGabinete, IdTipologiaDocumental presente, y referencias WF o RA correspondientes.

| Referencia de contexto | Body PATCH |
|---|---|
| Documento almacenado | idDocumento canónico positivo en ruta. |
| Gabinete | NombreGabinete canónico. |
| WF IdTareaWorkflow / IdRutaWorkflow | IdTareaWf de 64 bits positivo / IdRutaWf opcional de 32 bits positivo. |
| RA | Radicado obligatorio y Tipo opcional entrante/saliente; omitir referencias WF. |
| Selección de catálogo | IdTipologiaDocumental positivo canónico; null explícito únicamente para retirada permitida. Omitir no equivale a retirar. |

No enviar DocumentActionsVersion, WorkflowAccessMode, SourceModule, ResolutionSource, Meta, claims o propietarios al PATCH estricto. GR/PR/DA/MIG no obtienen escritura por resolver listado. El GET de catálogo conserva su variante existente; su selección no sustituye la autorización PATCH.

HTTP 200 con CambioAplicado=false es válido; clasificaciones null se conservan. Usar resultado persistido y refrescar únicamente contexto originador, manteniendo tarea/selección/filtros cuando sean válidos. Respuesta tardía de otra tarea no se aplica a la actual. Escritura incierta no se reintenta automáticamente; reconciliar con lectura compatible.

## Tareas de la entrega frontend separada

Estas casillas son planificación FE; no son tareas productivas ejecutadas dentro del backend SCRUM-503. Se completan cuando su flujo propio adopte el paquete observado.

- [ ] FE-01 [S] Tipar y negociar ampliación sin romper consumidores anteriores. Área/archivos: tipos documentales y queryPlan.mapper. Origen: D-01/D-03, RQ-04/16. Verificación: backend anterior, v2 y vacío mantienen listado correcto y no conceden capacidades ausentes.
- [ ] FE-02 [M] Adaptar menú a capacidades de la fila conservada. Área/archivos: table.mapper y adaptación documental de acciones. Origen: D-04/D-05, RQ-02/03/17. Verificación: CanDelete=false no oculta tipología autorizada; otra fila denegada no hereda esa acción; Rules no sustituye autorización.
- [ ] FE-03 [M] Registrar despacho explícito por ActionId. Área/archivos: dataSource y adaptadores/puertos documentales existentes. Origen: D-05, RQ-10/17. Verificación: cada nueva opción invoca su handler o queda no operable, nunca /action; abrir/eliminar conservan recorrido.
- [ ] FE-04 [M] Integrar selector y PATCH exacto de tipología. Área/archivos: clientes de tipología y flujo documental existente. Origen: D-08, RQ-07/08. Verificación: selección/null/no-op/error respetan contrato, persistencia y tarea; no se envían propiedades ajenas ni se fuerza RA para GR.
- [ ] FE-05 [M] Preparar flujos hasta los puertos backend definidos. Área/archivos: puertos/adaptadores de firma/historial/reemplazo/versiones. Origen: D-09, RQ-10/14/15. Verificación: selección/confirmación/cancelación/error/pending completos, IDs exactos y sin éxitos/datos ficticios; conexión depende de contratos 4.20.1–4.20.4.
- [ ] FE-06 [M] Reconciliar resultados únicamente en el contexto originador. Área/archivos: controlador/hooks del workbench y datasource. Origen: D-03/D-05, RQ-04/08/17. Verificación: cambio de tarea/respuesta tardía/cancelación preservan selección y no repiten una escritura incierta; guards de cambios pendientes siguen vigentes.
- [ ] FE-07 [M] Verificar contratos y callbacks del consumidor adaptado. Área/archivos: tests de mappers/queryPlan/dataSource/acciones existentes. Origen: D-01/D-05/D-12, RQ-04/16/17. Verificación: versiones, Request plano, grupos, capacidades distintas, handlers desconocidos, errores/requestId y caché si se usa false. No basta probar que el JSON es parseable.
- [ ] FE-08 [M] Ejecutar E2E de navegador supervisadas sobre backend real. Área/archivos: arnés FE existente y evidencias propias de su entrega. Origen: D-12, RQ-12/17. Verificación: usuario observa menú/selector/PATCH/refresco, esperado/obtenido y efectos reales; puertos con dobles quedan identificados y no se acreditan como E2E real.

## Paquete antes de conectar

Backend debe aportar: commits realmente desplegados, contrato/versiones, ejemplos HTTP observados, ActionIds/estados, puertos internos completos, errores/RequestId, referencias para refresco y dependencias pendientes. No incluir credenciales/tokens. Hasta entonces este documento permite planificar sin afirmar compatibilidad runtime ni implementación frontend completada.
