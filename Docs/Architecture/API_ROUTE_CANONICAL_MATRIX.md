# API_ROUTE_CANONICAL_MATRIX

Roadmap de normalización. Esta matriz NO implementa cambios; define objetivo futuro.

| Ruta actual | Ruta canónica futura | Prioridad | Impacto frontend | Compatibilidad |
|---|---|---|---|---|
| /api/accout/ValidaUserAplicacion | /api/account/validar-usuario-aplicacion | Alta | Alto | coexistencia de rutas + migración por feature flag |
| /api/Menu/inicioMenu | /api/account/menu/inicio | Media | Medio | alias temporal en backend |
| /api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea | /api/gestion-correspondencia/respuestas/estructura-por-tarea | Alta | Medio | doble ruta por sprint + métricas de uso |
| /api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado | /api/gestion-correspondencia/respuestas/documentos-adjuntos | Alta | Medio | compatibilidad contractual 1:1 |
| /api/GestionCorrespondencia/PlantillaValidacion/solicita-correo-electronico-remitente | /api/gestion-correspondencia/plantilla-validacion/correo-remitente | Media | Medio | coexistencia controlada |
| /api/tramite/tramites/solicitaFechaLimiteRespuesta | /api/radicacion/tramites/{idTipoTramite}/fecha-limite | Alta | Alto | deprecación progresiva |
| /api/tramite/tramites/solicitaListaDiasFeriados | /api/radicacion/tramites/dias-feriados | Media | Medio | endpoint paralelo |
| /api/tramite/tramites/solicitaTotalDiasVencimientoTramite | /api/radicacion/tramites/{idTipoTramite}/dias-vencimiento | Alta | Alto | dual-route + tests de contrato |
| /api/tramite/tramites/solicitaEstructuraRelacionTipoRestriccion | /api/radicacion/tramites/restricciones/estructura | Media | Medio | coexistencia temporal |
| /api/tramite/tramites/empsolicitaListaflujosRelacionadosTramite | /api/radicacion/tramites/flujos-relacionados | Media | Medio | alias legacy |
| /api/PlantillaRadicado/listaPlantilla | /api/radicacion/plantillas/lista | Media | Bajo | adaptación backend sin romper payload |
| /api/PlantillaRadicado/solicitaAutoCompleteCampos | /api/radicacion/plantillas/autocomplete-campos | Media | Bajo | mantener request/response |
| /api/workflowInboxgestion/inboxgestion | /api/workflow/inbox/consulta | Media | Medio | migración gradual por módulo |
| /api/workflowInboxgestion/inboxgestion/autocomplete | /api/workflow/inbox/autocomplete | Media | Medio | coexistencia + monitoreo |
| /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query | /api/gestor-documental/documentos/lista-radicados/query | Alta | Alto | mantener endpoint legacy activo hasta uso=0 |
| /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action | /api/gestor-documental/documentos/lista-radicados/action | Alta | Alto | doble ruta + pruebas de acción |
| /api/configuracionPlantilla/solicitaConfiguracionPlantilla | /api/radicacion/configuracion-plantilla | Baja | Bajo | compatibilidad total |
