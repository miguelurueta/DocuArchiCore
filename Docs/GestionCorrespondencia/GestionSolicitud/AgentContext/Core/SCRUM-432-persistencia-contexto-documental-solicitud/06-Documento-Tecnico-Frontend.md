# Integracion frontend: alcance de SCRUM-432

No hay cambio de UI ni llamada frontend nueva. La persistencia es interna y no se conecta aun al POST. El frontend conserva el [documento completo de SCRUM-431](../SCRUM-431-base-contratos-contexto-documental/06-Documento-Tecnico-Frontend.md), con sus variantes de contexto, request/response, estados, errores, permisos y manejo de correlacion.

| Tema | Conducta de esta entrega |
|---|---|
| Ruta/verbo | POST /api/GestionCorrespondencia/solicitudes/contexto-documental, sin cambio |
| Body publico | El de SCRUM-431; IdRespuestaRadicado opcional, no aparece id_solicitud interno |
| Respuesta | Sigue el proveedor parcial/vacio existente; las filas ready de una prueba de repositorio no cambian el JSON HTTP |
| Texto/fragmentos | El repositorio guarda referencias; esta fase no expone texto al navegador |
| Autorizacion | Middleware, claims, resolucion RA/WF y ACL existentes; el scope interno no viaja en el request publico |
| Errores | Codigos HTTP/JSON de SCRUM-431; no se mapean automaticamente las excepciones internas de este repositorio |
| Polling/reintentos | No se agrega polling ni endpoint de preparacion. La tool no dispara OCR al leer |
| Cache | Mantener no-store y correlacion del contrato existente |
| Cambios pendientes | Integrar indexador autorizado, lector comun limitado y servicio consumidor; solo entonces versionar o confirmar conducta frontend |

La regresion ejecutada de HTTP, adaptador y composicion de SCRUM-431 registra 77 casos aprobados en Evidencias/Pruebas/regresion-scrum431.trx. Son pruebas automatizadas en proceso; no se presentan como navegador real ni nuevo E2E HTTP desplegado. Los JSON en Evidencias/E2E-Persistencia son comandos internos y deben mantenerse fuera del contrato frontend.
