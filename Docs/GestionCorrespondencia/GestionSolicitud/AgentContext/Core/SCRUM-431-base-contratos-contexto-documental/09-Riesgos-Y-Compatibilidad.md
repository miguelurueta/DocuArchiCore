# Riesgos, compatibilidad y dependencias

Estado: refinamiento.

1. Identidad incompleta: idSolicitud aparece en ejemplos, pero la inspección no encontró un resolutor que lo vincule con seguridad a radicado/Workflow. Requiere respuesta del responsable antes de congelar el request o escribir tareas dependientes.
2. Lector común y originales: StorageProcessingTextQueryService invoca la verificación de versión; StorageProcessingTextVersionService usa VerifySetAsync, que llega a StorageProcessingPhysicalManifest.VerifyAsync. Además el resultado inspecciona fuentes. Por tanto, llamar directamente al lector actual no demuestra la prohibición de originales del endpoint de solicitud. No cambiar el worker ni crear un extractor en esta entrega; delimitar la dependencia y el comportamiento de base sin preparación.
3. El resolver histórico de SourceRef solo acepta sourceType historico y consulta documentos históricos. No anunciarlo como resolver terminado de solicitud.
4. El envelope común usa agent-context-v1; el JSON solicitud-document-context-v2 del diseño es ilustrativo. Inspeccionar consumidores y documentar un mapeo compatible antes de fijar la versión pública.
5. Counts/ACL: el listado legacy no demuestra por sí solo el filtrado de todos los conteos conforme al lector documental. Autorizar antes de selección, metadatos y cobertura.
6. Los ejemplos de SQL ra_contex_solic_* no demuestran esquema instalado. Esta entrega no autoriza su aplicación ni una nueva tabla.
7. Los repos hermanos no heredan AGENTS del coordinador. Cada traspaso deberá enlazar expresamente DOC, LEG y ERR, rutas y commits revisados.

La entrega interna añade el adaptador de Services, sin DI ni despliegue HTTP. Su reversión consiste en retirar ese componente y sus pruebas mientras no tenga consumidores; no hay rollback de datos. Las configuraciones personales de API se verificaron sin cambios.
