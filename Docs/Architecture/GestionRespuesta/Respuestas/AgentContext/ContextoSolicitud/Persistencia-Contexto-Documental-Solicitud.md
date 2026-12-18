# Persistencia del contexto documental de solicitud

SCRUM-432 implementa la fase interna de persistencia del [diseno compartido](Diseno-API-Contexto-Documental-Solicitud-IA.md). Documentacion tecnica, contratos internos, funciones, pruebas y evidencia se conservan en [la carpeta propia de SCRUM-432](../../../../../GestionCorrespondencia/GestionSolicitud/AgentContext/Core/SCRUM-432-persistencia-contexto-documental-solicitud/README.md).

El lote actualiza las cinco tablas `ra_contex_solic_*` en una transaccion: contexto, asociacion vigente, referencias, auditoria y checkpoint. Reutiliza identidad comun, `DapperCrudEngine` y `QueryOptions`; no guarda otra copia de texto. El usuario aplica el SQL manualmente. Se verifico su estructura posterior sobre MySQL 5.1.37.

El endpoint de SCRUM-431 conserva su contrato y proveedor parcial. Existencia/autorizacion de resultados, indexador, lector comun y exposicion de texto son integraciones dependientes. Las referencias fixture usadas para probar escrituras reales no acreditan esas integraciones. Ver limites y evidencia en la documentacion propia del ticket.
