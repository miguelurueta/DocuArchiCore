# SCRUM-503 — Contrato del listado y menú documental

Estado: contrato ajustado a la instrucción del usuario y al menú observado en la grabación. Base vigente: [decisión 14](14-Ajuste-Menu-Cinco-Opciones.md) y aclaración 17. Además de 021/023/025, [029 y resultados reales](24-Resultados-E2E-Reales.md) acreditan Kestrel real, OpenAPI y los cinco orígenes. Publicación y fusiones del backend: [entrega 27](27-Entrega-Backend-Y-Reconstruccion.md). Integración FE permanece separada.

Actualización 025: resolutores PR/DA/MIG aplicados y probados junto con WF/RA; 158 pruebas correctas, cero fallos/omitidas. Las referencias de entrada definitivas están en [18](18-Contrato-Referencias-Y-Traspaso-Resolutores.md). [Respuesta operacional Producción observada](Contratos/HTTP-Observado/025-operacional-produccion.json), [Consulta observada](Contratos/HTTP-Observado/025-consulta-produccion.json) y [error MySQL real sanitizado](Contratos/HTTP-Observado/025-operacional-mysql1146.json) proceden de HTTP TestServer Production con MySQL desechable y datos sintéticos. No son respuestas de la API desplegada ni resultados E2E.

## Rutas y respuesta

Conservar POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query y POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query. Conservar AppResponses: success/message/data/meta/errors y PascalCase de Dynamic UI.

IncludeConfig=true devuelve tabla directa con Columns/Rows/MenuActions/CellActions y colecciones existentes. False devuelve TableId/Rows/Pagination. Id/RowId y Values/Cells conservan compatibilidad; gabinete, ID, SOURCE_MODULE y referencias aplicables permanecen aunque CanDelete=false.

## Menú operativo

MenuActions contiene cinco entradas directas, en orden:

| ActionId | Label | Destino lógico |
|---|---|---|
| eliminar_item | Eliminar documento | DELETE existente. |
| cambiar_tipologia | Cambiar tipología | Módulo de tipología. |
| firmar_documento | Firma digital | Módulo de firma. |
| ver_versiones | Versiones del documento | Módulo de versiones. |
| reemplazar_documento | Reemplazar documento | Módulo de reemplazo. |

En la fachada operacional, CellActions mantiene documento_menu y menuItems referencia esos cinco IDs. La fachada CONSULTA conserva lectura y en versión 2 ofrece únicamente ver_versiones. Sin grupo acciones_avanzadas, opción de apertura ni restaurar/eliminar versión en este menú. La apertura conserva su interacción existente.

Cada descriptor reutiliza UiActionDto con presentación/evento/Request. Eliminar conserva ID_ALMACEN/IdAlmacen y SourceModule del contrato actual. Los demás usan ID/IdDocumento y gabinete; el handler obtiene referencias de Meta.DocumentContext, que cada módulo vuelve a acreditar.

No se envía Meta.DocumentActions ni Authorized/Eligibility/IntegrationStatus/CanPrepare/CanExecute/ReasonCode. No se amplía UserClaims ni se entregan propietarios/maestros como autorización. CanDelete histórico y su guard actual se conservan sin convertirlo en condición de otras opciones.

## Compatibilidad e integración

DocumentActionsVersion opcional está implementado como negociación: ausente/1 recorrido anterior; 2 menú ampliado. El FE debe completar sus handlers antes de solicitarlo. ResponseVersion=2.0 y Metadata.DocumentActionsVersion=2 identifican la ampliación, sin significado de permisos. No se añade ActionsConfigKey. Versiones no soportadas usan validación compatible del catálogo de cada fachada; operacional conserva HTTP 400 y GD_OPERATIONAL_DOCUMENT_LIST_INVALID_REQUEST.

Cada módulo valida permisos/contexto/restricciones al abrir su flujo y ejecutar, según su contrato. Listar no llama ejecutores ni usa PATCH como sondeo. El handler desconocido no cae en /action ni produce éxito ficticio. CONSULTA conserva lectura; las referencias nuevas de PR/DA/MIG no amplían escrituras.

Según [aclaración 17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md), Producción siempre parte de su contexto con expediente. El listado entrega datos/referencias y menú, conservando sus controles existentes; no duplica reglas de expediente, niveles o permisos de los módulos. No se exige admitir PR sin expediente ni definir un permiso para ese caso. Esta precisión no agrega campos obligatorios o validadores nuevos al contrato HTTP.

Tipología mantiene el [PATCH exacto SCRUM-500](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md): Contexto, NombreGabinete, IdTipologiaDocumental presente y referencias WF/RA permitidas. No enviar campos del listado o claims; respetar CambioAplicado=false y null explícito. GR/otros orígenes no obtienen escritura por inferencia.

[Ejemplo vigente 02](Contratos/02-propuesta-listado-menu-cinco-opciones.json), [traspaso frontend](06-Documento-Tecnico-Frontend.md) y [plan](13-Plan-Tareas-Y-Aceptacion.md). Ejemplo 01/Documento 12 son antecedentes superados. Evidencias 018/019 conservan su alcance histórico; el ajuste se verifica en 020.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): preservar HTTP/Code/message, causa disponible, sanitización y requestId, con pruebas HTTP/Production reales antes de aprobar. No inventar URLs para módulos pendientes ni modificar almacenamiento/DELETE.
