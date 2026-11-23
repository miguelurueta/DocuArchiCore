# Alcance SCRUM-248

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

Se implementa una primitiva de Repository para reclamar un Outbox y persistir un lote inicial de evidencias, todo o nada. No esta conectada al Worker ni al proveedor.

El contrato oficial sigue pendiente: transporte, autenticacion, sufijo, roles y normalizacion de destinatarios, identificadores y resultados. Se conserva CERTIMAIL_INTEGRATION_BLOCKED. No se realizaron escrituras en DA ni se enviaron correos.

PDF/XML, hashes y fechas legales permanecen nulos. La recepcion, almacenamiento y consolidacion del acuse quedan fuera de este incremento y deben especificarse con el proveedor. No se promete entrega unica ni evidencia juridica consolidada.

Documentacion previa del componente: [SCRUM-246](../SCRUM-246-worker-procesamiento-asincrono/) y [SCRUM-247](../SCRUM-247-proveedor-azure-acs/). Sus diagramas y evidencias historicas se conservan.
