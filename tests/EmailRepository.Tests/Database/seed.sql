INSERT INTO ra_email_idempotencia (idempotency_key, message_id, correlation_id, estado)
VALUES ('inactive-key', 'seed-message', 'seed-correlation', 0);
INSERT INTO ra_email_proveedor (codigo, descripcion_proveedor) VALUES ('AZURE_ACS', 'Prueba');
INSERT INTO ra_email_tipo_envio (codigo, descripcion_tipo_envio) VALUES ('NORMAL', 'Prueba');
INSERT INTO ra_email_proceso (codigo, descripcion_proceso) VALUES ('TEST', 'Prueba');
