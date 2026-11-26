# SCRUM-503 — Integración frontend del menú documental

Continuidad del componente: la [guía de integración original SCRUM-405](../SCRUM-405-lista-documentos-radicado-operacional/06-Documento-Tecnico-Frontend.md) incorpora una actualización que conduce a este contrato. SCRUM-405 conserva su entrega y evidencias originales; los cambios, contratos, pruebas y traspaso de esta ampliación pertenecen a la carpeta propia de SCRUM-503.

Estado: diseño corregido por instrucción del usuario; React no modificado. [Decisión 14](14-Ajuste-Menu-Cinco-Opciones.md), [contrato 05](05-Contratos-Api.md), [ejemplo actual 02](Contratos/02-propuesta-listado-menu-cinco-opciones.json) y [prompt FE existente](../../../../Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-FE-INTEGRAR-LISTADO-DOCUMENTAL-TIPOLOGIA-Y-OPCIONES.md). Sus apartados de reconstrucción de capacidades quedan sustituidos por este ajuste.

Traspaso vigente: [22-Prompt-Integracion-Frontend.md](22-Prompt-Integracion-Frontend.md), acotado a los cinco handlers y contratos observados 025/029. [Resultados reales](24-Resultados-E2E-Reales.md): 55 verificaciones backend correctas, con commits y entorno vinculados. Sustituye las partes incompatibles del prompt histórico; no acredita implementación React o integración de módulos pendientes.

## Consumidor revisado

Raíz real: D:/imagenesda/React/DocuArchiCore.react/src. Fuentes/hashes de inspección: evidencia 018, y 020 para el ajuste. El mapper conserva Meta; PayloadFields lee claves planas. El datasource integra DELETE y deriva las demás acciones al /action genérico; la nueva entrega debe interceptar sus ActionIds específicos.

| Área existente bajo src/modules/documentalWorkbench | Trabajo concreto |
|---|---|
| types/listaDocumentos.types.ts y documentalWorkbench.types.ts | Referencias de contexto y versión opcional; sin tipos nuevos de permisos/capacidades de fila. |
| adapters/listaDocumentosQueryPlan.mapper.ts | Mantener queryIntent/endpoint e IncludeConfig=true; optar al menú nuevo cuando handlers estén preparados. |
| adapters/listaDocumentosTable.mapper.ts | Mantener tabla directa operacional, aliases y Meta; cinco entradas planas del menú, sin agrupar. |
| dataSources/listaDocumentosRadicados.dataSource.ts | Dispatch explícito a cada módulo; conservar DELETE y apertura existentes. |
| services/listaDocumentosRadicados.service.ts | Conservar transporte, errores HTTP/payload/requestId; no crear otro cliente de listado. |

## Presentación y responsabilidades

El menú muestra solo, en este orden: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento, Reemplazar documento. documento_menu referencia las cinco MenuActions directas. Abrir permanece fuera del menú. Restaurar/eliminar versiones se resuelve dentro del módulo de versiones.

El listado no transfiere una matriz de permisos. Cada módulo obtiene/revalida autorización y restricciones en su servidor y comunica errores al frontend. React no compara propietarios ni infiere autoridad desde claims o referencias de la fila. CanDelete/guard histórico se conserva para compatibilidad de eliminar y no oculta las otras opciones.

Eliminar usa el Request vigente con RowIdField=ID_ALMACEN, IdAlmacen, NombreGabinete y SourceModule. Las otras acciones usan RowIdField=ID, IdDocumento y NombreGabinete, con contexto desde Meta. No utilizar rutas anidadas como PayloadFields ni RowId visual como ID almacenado.

Tipología adapta IdTareaWorkflow/IdRutaWorkflow a IdTareaWf/IdRutaWf del PATCH vigente, o Radicado/Tipo de RA. No enviar DocumentActionsVersion, SourceModule, ResolutionSource, WorkflowAccessMode ni permisos al PATCH estricto. La confirmación ocurre después de seleccionar. Respetar cambio/no-op/null/error y refrescar solo contexto originador.

Firma, versiones y reemplazo reciben el contexto en su módulo. Si no existe integración, no enviar a /action ni inventar URL, datos o persistencia. H03 sigue siendo requisito del ejecutor de reemplazo antes de conectarlo. Su preparación detallada no se implementa dentro del listado.

[Aclaración 17](17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md): Producción utiliza su contexto con expediente, validado por ese módulo. El listado proporciona datos/referencias y descriptores para mostrar el menú del video. El frontend conserva el contexto y despacha al módulo correspondiente; no agrega verificaciones de expediente, niveles o permisos reconstruidas a partir del listado.

## Referencias de los orígenes implementados

[18](18-Contrato-Referencias-Y-Traspaso-Resolutores.md) define las entradas ya aplicadas en 025: PRODUCCION usa IdRegistroProduccionDocumental como cadena decimal, DOCUARCHI usa NombreGabinete/IdDocumento y MIGRACION usa IdRegistroMigracion como cadena decimal. Redundancias admitidas allí se contrastan, no conceden autoridad. WF/RA conservan su contrato. No enviar IdDocumentoResuelto o CamposGabineteResueltos: son internos y JsonIgnore. El backend devuelve las referencias persistidas en Meta.DocumentContext; no reconstruirlas desde etiquetas o RowId visual.

Evidencia de forma HTTP: [Producción](Contratos/HTTP-Observado/025-operacional-produccion.json), [DocuArchi](Contratos/HTTP-Observado/025-operacional-docuarchi.json), [Migración](Contratos/HTTP-Observado/025-operacional-migracion.json) y [Consulta](Contratos/HTTP-Observado/025-consulta-docuarchi.json). Son datos sintéticos de TestServer Production/MySQL aislado, no una integración FE ejecutada. Los IDs de origen permanecen string incluso por encima de Number.MAX_SAFE_INTEGER. El nuevo resolutor no amplía el PATCH de tipología WF/RA ni habilita ejecutores de módulos pendientes.

## Tareas frontend separadas

- [ ] FE-01 [S] Tipar referencias y negociar versión del menú. Área/archivos: tipos y queryPlan.mapper. Origen: D-01/D-03, RQ-04/16. Verificación: backend anterior y ampliado conservan listado; no aparece nueva matriz de permisos.
- [ ] FE-02 [M] Renderizar las cinco MenuActions en orden directo. Área/archivos: table.mapper y consumidor Dynamic UI documental. Origen: D-05, RQ-03/17. Verificación: mismos textos/orden que video, sin grupo, apertura ni operaciones de versión adicionales.
- [ ] FE-03 [M] Despachar las acciones a su módulo propio. Área/archivos: dataSource y handlers existentes. Origen: D-04/D-05, RQ-05/10/17. Verificación: cada módulo recibe ID/contexto y valida su autorización; handler ausente no llama /action ni responde éxito.
- [ ] FE-04 [M] Integrar selección y PATCH exacto de tipología. Área/archivos: clientes de tipología/flujo documental. Origen: D-08, RQ-07/08. Verificación: selección/null/no-op/error y clasificación persistida respetan contrato, tarea y confirmación.
- [ ] FE-05 [M] Reconciliar únicamente el contexto originador. Área/archivos: controller/hooks del workbench. Origen: D-03/D-05, RQ-04/08. Verificación: respuesta tardía y cambio de tarea no modifican otra fila ni repiten escrituras inciertas; guards del visor intactos.
- [ ] FE-06 [M] Verificar menú y dispatch en tests del consumidor. Área/archivos: tests de mappers/queryPlan/dataSource. Origen: D-01/D-05, RQ-03/16/17. Verificación: cinco opciones exactas, payloads planos, errores de módulo/requestId y retrocompatibilidad; sin reconstrucción de permisos.
- [ ] FE-07 [M] Ejecutar E2E de navegador reales con supervisión. Área/archivos: arnés FE y evidencia propia. Origen: D-12, RQ-12/17. Verificación: menú observado, módulo invocado, resultado autorizado/denegado y refresco real; integraciones pendientes identificadas, sin PASS por botones visibles.

Antes de conectar, aportar commits/entorno y HTTP reales del backend, contratos propios de cada módulo y evidencia de handlers. El inventario/ejemplo ficticio no acredita integración funcional o E2E.

## Destinos contrastados en el código actual

La tarea 2.2 identifica destinos, incluidos los que faltan. No certifica handlers FE ni ejecución de módulos pendientes. Cada operación conserva autorización de servidor propia.

| ActionId | Destino realmente localizado | Referencias y estado de integración |
|---|---|---|
| eliminar_item | DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}; cliente documental eliminarDocumentoStorageEngine.service.ts existente. | IdAlmacen, NombreGabinete y SourceModule con actor JWT. Conservar confirmación, CanDelete/guard y pipeline existentes. |
| cambiar_tipologia | GET /api/gestor-documental/tipologias-documentales, cliente tipologiasDocumentalesV2.service.ts existente; PATCH SCRUM-500 para WORKFLOW/RADICACION. | Documento/gabinete/contexto, selección canónica y referencias WF/RA según contrato. GET no autoriza PATCH. El handler nuevo de menú debe integrarlos explícitamente. |
| firmar_documento | No se acreditó un ejecutor moderno de firma con certificado. GET /api/gestor-documental/documentos/{idArchivo}/firma-electronica consulta estado; no firma. | Documento/gabinete/contexto al módulo de firma, que debe completar su contrato y validar permisos/certificado. Sin URL de escritura inventada ni POST genérico. |
| ver_versiones | No se encontró una API moderna de historial/restauración/eliminación; el ASMX legado y las versiones del editor no sustituyen ese módulo. | Documento/gabinete/contexto al módulo de versiones. No fabricar historial, habilitar operaciones internas ni conceder lectura por mostrar esta entrada. |
| reemplazar_documento | POST /api/gestor-documental/documentos/reemplazopdf y POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas existen para PDF; no acreditan reemplazo genérico de formatos. | El módulo valida archivo, destino, propiedad/maestros y restricciones. H03 sigue pendiente antes de conectar ejecución real; no usar estos endpoints automáticamente desde el listado. |

Fuentes backend inspeccionadas: [controller de firma](../../../../../../DocuArchi.Api/Controllers/GestorDocumental/Documentos/FirmaElectronicaDocumentoController.cs), [controller PDF](../../../../../../DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs), [contrato tipología](../../../../GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/06-Contrato-HTTP.md). En React, dataSources/listaDocumentosRadicados.dataSource.ts solo integra la eliminación específica y conserva fallback /action para otras; los nuevos handlers siguen siendo trabajo de la entrega FE separada.
