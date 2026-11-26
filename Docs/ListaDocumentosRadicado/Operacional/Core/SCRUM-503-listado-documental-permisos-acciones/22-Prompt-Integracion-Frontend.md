# SCRUM-503 — Traspaso frontend del menú documental

Prompt frontend de ejecución reconciliado con esta entrega: [P-FE actualizado](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md). [Registro de revisión y alcance](26-Actualizacion-Prompt-Frontend.md). Sus referencias a backend describen código existente y no autorizan modificarlo desde React.

Implementar en el repositorio React separado a partir de sus AGENTS/instrucciones propias. Este documento prepara la entrega; no autoriza afirmar frontend implementado o E2E de navegador aprobada. Backend actual: [05](05-Contratos-Api.md), [18](18-Contrato-Referencias-Y-Traspaso-Resolutores.md), [proyección HTTP real](Contratos/HTTP-Observado/029-operacional-produccion-real-proyeccion.json) y [55 verificaciones reales](24-Resultados-E2E-Reales.md). [029](Evidencias/029-e2e-real-consolidada.json) vincula los commits y entorno probados; 025 conserva las pruebas aisladas/Production. No reutilizar PASS de otra entrega.

## Objetivo y límites

Mostrar las cinco opciones operacionales del video en este orden: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento. Consumir MenuActions y BehaviorConfig.menuItems del backend, sin inventar una matriz de permisos o más opciones. El botón documento_menu abre esas entradas directamente, sin acciones_avanzadas. La apertura del documento mantiene su interacción existente fuera de ese menú; restaurar/eliminar versiones pertenece al módulo de versiones. Consulta conserva lectura y en v2 tiene ver_versiones.

Producción parte del contexto con expediente de su módulo. Cada módulo valida su contexto, permisos y restricciones al abrir/ejecutar. El listado entrega datos/referencias/descriptores y conserva sus controles existentes. La presencia de una opción o SourceModule no concede autoridad. No reconstruir propietarios, maestros, permisos o estados desde el listado; conservar CanDelete/DELETE existentes sin condicionar otras opciones.

## Archivos y contrato de consulta

Inspeccionar primero src/modules/documentalWorkbench/types/listaDocumentos.types.ts, types/documentalWorkbench.types.ts, adapters/listaDocumentosQueryPlan.mapper.ts, adapters/listaDocumentosTable.mapper.ts, dataSources/listaDocumentosRadicados.dataSource.ts y sus tests. El consumidor actual ya conserva metadata y PayloadFields planos. Su fallback genérico a /action no implementa las nuevas operaciones y debe interceptarse mediante handlers explícitos.

Mantener POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query y POST /api/GestorDocumental/Documentos/ListaDocumentosRadicadosOperacional/query; no intercambiar sus contratos/catálogos. IncludeConfig=true recibe tabla directa en data, sin data.Config; false recibe filas/paginación y exige configuración del mismo contexto disponible. Conservar Id/RowId y Values/Cells, IDs reales de documento y gabinete. DocumentActionsVersion ausente/1 mantiene consumidores anteriores; solicitar 2 únicamente cuando los handlers estén preparados. meta.ResponseVersion y meta.Metadata.DocumentActionsVersion identifican la ampliación, sin significado de permisos.

Tipar las referencias de 18: WF/RA mantienen sus campos; PRODUCCION usa IdRegistroProduccionDocumental string, DOCUARCHI NombreGabinete/IdDocumento y MIGRACION IdRegistroMigracion string. Mantener precisión unsigned de los registros; no convertirlos a Number. No enviar IdDocumentoResuelto/CamposGabineteResueltos. Conservar Meta.DocumentContext recibido, sin construir un radicado ficticio o usar RowId visual como ID almacenado. El actor procede del JWT: no añadir usuario/owner/claims al body como prueba de autoridad.

## Despacho de las cinco entradas

| ActionId | Contrato observado y responsabilidad del handler |
|---|---|
| eliminar_item | Conservar Request vigente con ID_ALMACEN/IdAlmacen, NombreGabinete y SourceModule; cliente existente services/eliminarDocumentoStorageEngine.service.ts y DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}. Mantener confirmación y errores del ejecutor. No ampliar catálogo de eliminación a orígenes sin soporte. |
| cambiar_tipologia | client_event gestor_documental.cambiar_tipologia; Request plano IdDocumento desde ID y NombreGabinete desde NOMBRE_GABINETE. Abrir flujo de selección del módulo usando Meta.DocumentContext. El catálogo GET /api/gestor-documental/tipologias-documentales no autoriza por sí solo la escritura. |
| firmar_documento | client_event gestor_documental.firmar_documento y mismas referencias planas. El módulo de firma debe aportar su ejecutor/contrato. GET /api/gestor-documental/documentos/{idArchivo}/firma-electronica solo consulta estado; no usarlo como ejecución de firma con certificado. |
| ver_versiones | client_event gestor_documental.ver_versiones y mismas referencias. El módulo de versiones debe aportar su contrato; no se acreditó una API moderna de historial/restauración/eliminación en la exploración. No inventar respuestas, rutas o permisos. |
| reemplazar_documento | client_event gestor_documental.reemplazar_documento y mismas referencias. El ejecutor PDF existente no representa reemplazo genérico de formatos. Su integración exige resolver/evidenciar H03 en su propio módulo; no se modifica almacenamiento en este trabajo. |

Los handlers ausentes no llaman al /action genérico ni simulan éxito. Registrar el destino pendiente en la entrega y mantener el opt-in del menú nuevo coordinado con la integración real. Los descriptores no justifican construir módulos nuevos como efecto lateral del listado.

## Tipología: contrato estricto existente

Para WF/RA, integrar el PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento} según el contrato SCRUM-500 enlazado en 05. Body: Contexto, NombreGabinete, IdTipologiaDocumental presente con valor canónico positivo o null explícito; WF adapta IdTareaWorkflow/IdRutaWorkflow a IdTareaWf/IdRutaWf; RA utiliza Radicado y Tipo permitido cuando aplica. No reenviar todo Meta.DocumentContext, DocumentActionsVersion, SourceModule, ResolutionSource, WorkflowAccessMode, usuario o claims. PR/DA/MIG/GR no obtienen escritura por tener resolutor del listado.

Respetar CambioAplicado=false como no-op y distinguir null intencional de campo ausente. Tras éxito refrescar solo el contexto originador. Una respuesta tardía de otra tarea/documento no debe sobrescribir la selección activa ni repetir una escritura incierta. Mantener guards del visor y almacenamiento intactos.

## Verificación y traspaso

Ejecutar los tests existentes de mappers/queryPlan/dataSource y añadir únicamente casos del nuevo comportamiento: cinco textos/IDs/orden, request plano, conservación de metadata/aliases, versiones/IncludeConfig y precisión de IDs; despacho explícito sin fallback; PATCH exacto/null/no-op/errores; refresco con cambio de tarea; compatibilidad con backend anterior. Mostrar errores seguros del módulo y conservar requestId/Code/UserMessage; no sustituirlos por un genérico que pierda la causa ni exponer SQL, tokens o trazas. Consultar las obligaciones de consumidor de [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md); no prometer console automático por recibir metadata.

Las E2E de navegador serán reales, con supervisión del usuario, entorno/commits/datos/mutaciones acordados y resultados esperado/obtenido. Separar menú visible, módulo conectado, autorización ejecutada y persistencia comprobada. La batería backend 025 usa TestServer/MySQL sintéticos y no acredita navegador o módulos pendientes. FE-01..FE-07 de 06 siguen pendientes hasta implementarse y verificarse en React.
