# Relaciones Email con catalogos (2026-09-08)

El DDL canonico en StorageEngine-Tables.md incorpora nueve claves foraneas: cinco de proveedor y cuatro de tipo de envio. Todas usan ON UPDATE CASCADE y ON DELETE RESTRICT. Los campos opcionales conservan su nulabilidad.

## Bases existentes

Esta es una propuesta de actualizacion; no se ejecuto sobre una base desplegada. Ejecutar primero las consultas de diagnostico en el ambiente seleccionado. Cada consulta debe devolver cero filas antes de aplicar las relaciones. Revisar SHOW CREATE TABLE para evitar agregar constraints ya existentes y comprobar tipos, charset/collation compatibles e InnoDB. No desactivar FOREIGN_KEY_CHECKS para ocultar inconsistencias.

```sql
SELECT DISTINCT c.proveedor_envio_defecto AS codigo_invalido
FROM ra_email_proceso c
LEFT JOIN ra_email_proveedor p ON p.codigo = c.proveedor_envio_defecto
WHERE c.proveedor_envio_defecto IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.proveedor_envio AS codigo_invalido
FROM ra_email_outbox c
LEFT JOIN ra_email_proveedor p ON p.codigo = c.proveedor_envio
WHERE c.proveedor_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.proveedor_envio AS codigo_invalido
FROM ra_email_estado c
LEFT JOIN ra_email_proveedor p ON p.codigo = c.proveedor_envio
WHERE c.proveedor_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.proveedor_envio AS codigo_invalido
FROM ra_email_dlq c
LEFT JOIN ra_email_proveedor p ON p.codigo = c.proveedor_envio
WHERE c.proveedor_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.proveedor_envio AS codigo_invalido
FROM ra_email_webhook_evento c
LEFT JOIN ra_email_proveedor p ON p.codigo = c.proveedor_envio
WHERE c.proveedor_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.tipo_envio_defecto AS codigo_invalido
FROM ra_email_proceso c
LEFT JOIN ra_email_tipo_envio p ON p.codigo = c.tipo_envio_defecto
WHERE c.tipo_envio_defecto IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.tipo_envio AS codigo_invalido
FROM ra_email_outbox c
LEFT JOIN ra_email_tipo_envio p ON p.codigo = c.tipo_envio
WHERE c.tipo_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.tipo_envio AS codigo_invalido
FROM ra_email_estado c
LEFT JOIN ra_email_tipo_envio p ON p.codigo = c.tipo_envio
WHERE c.tipo_envio IS NOT NULL AND p.codigo IS NULL;

SELECT DISTINCT c.tipo_envio AS codigo_invalido
FROM ra_email_dlq c
LEFT JOIN ra_email_tipo_envio p ON p.codigo = c.tipo_envio
WHERE c.tipo_envio IS NOT NULL AND p.codigo IS NULL;

```

Si aparecen codigos invalidos, resolverlos segun el catalogo y las reglas del negocio antes de ejecutar los ALTER. No borrar datos ni crear valores de catalogo automaticamente.

## Aplicacion para relaciones aun no existentes

Los ALTER son para bases existentes. No ejecutarlos despues del CREATE actualizado, que ya incluye estas mismas relaciones.

```sql
ALTER TABLE ra_email_proceso
  ADD CONSTRAINT fk_email_proceso_proveedor_codigo
  FOREIGN KEY (proveedor_envio_defecto) REFERENCES ra_email_proveedor(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_outbox
  ADD CONSTRAINT fk_email_outbox_proveedor
  FOREIGN KEY (proveedor_envio) REFERENCES ra_email_proveedor(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_estado
  ADD CONSTRAINT fk_email_estado_proveedor
  FOREIGN KEY (proveedor_envio) REFERENCES ra_email_proveedor(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_dlq
  ADD CONSTRAINT fk_email_dlq_proveedor
  FOREIGN KEY (proveedor_envio) REFERENCES ra_email_proveedor(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_webhook_evento
  ADD CONSTRAINT fk_email_webhook_proveedor
  FOREIGN KEY (proveedor_envio) REFERENCES ra_email_proveedor(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_proceso
  ADD CONSTRAINT fk_email_proceso_tipo_envio
  FOREIGN KEY (tipo_envio_defecto) REFERENCES ra_email_tipo_envio(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_outbox
  ADD CONSTRAINT fk_email_outbox_tipo_envio
  FOREIGN KEY (tipo_envio) REFERENCES ra_email_tipo_envio(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_estado
  ADD CONSTRAINT fk_email_estado_tipo_envio
  FOREIGN KEY (tipo_envio) REFERENCES ra_email_tipo_envio(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE ra_email_dlq
  ADD CONSTRAINT fk_email_dlq_tipo_envio
  FOREIGN KEY (tipo_envio) REFERENCES ra_email_tipo_envio(codigo)
  ON UPDATE CASCADE ON DELETE RESTRICT;

```

## Reversion opcional recibida

La sentencia final del requerimiento elimina la relacion de tipo del proceso. Se conserva como reversion comentada, fuera de la aplicacion normal; ejecutarla anularia esa proteccion.

```sql
-- ALTER TABLE ra_email_proceso DROP FOREIGN KEY fk_email_proceso_tipo_envio;
```

## Comportamiento esperado

- Un codigo no registrado en el catalogo se rechaza al insertar o actualizar una fila relacionada.
- Cambiar un codigo del catalogo actualiza sus referencias mediante CASCADE.
- Eliminar un proveedor o tipo referenciado se rechaza mediante RESTRICT.
- Una fila relacionada puede seguir apuntando a un catalogo inactivo: estas FK validan existencia, no estado = 1.
- ObtenerProveedorAsync y ObtenerTipoEnvioAsync siguen siendo consultas; la cascada la ejecuta la base de datos al cambiar el codigo del catalogo.

La ampliacion documental fue solicitada despues del cierre local de SCRUM-241. No acredita una migracion aplicada ni una nueva ejecucion de pruebas MySQL. Las pruebas previas de registro atomico corresponden al esquema anterior.

Validacion posterior 2026-09-08: la suite ampliada paso 29/29 en MySQL 8.0.45 temporal con el DDL actualizado; comprobo las nueve FK y sus reglas CASCADE/RESTRICT. No se ejecuto en una base desplegada.
