# SCRUMCORE-EMAIL-02 - Operacion Y Observabilidad

## ActivitySource

`RepositorioCorreo` define `ActivitySource` con nombre `MiApp.Email.Repository`.

## Tags Permitidos

- `stage=repository`
- `table`
- `defaultDbAlias`
- `message_id`
- `correlation_id`
- `codigo_proceso`
- `entidad_negocio`
- `id_entidad_negocio`
- `numero_radicado`
- `referencia_funcional`

## Logs

Los logs registran eventos de fallo con:

- metodo
- `errorCode`
- `metaStatus`
- `requestId`

No se registran cuerpos completos, HTML, texto, payload completo, connection strings, SQL sensible, tokens, access keys ni passwords.

## Diagnostico

1. Confirmar `requestId` en `AppMeta.RequestId`.
2. Confirmar `Status` en `AppMeta.Status`.
3. Consultar por `message_id` o `correlation_id`.
4. Para trazabilidad documental, consultar `numero_radicado` o `referencia_funcional`.
5. Para trazabilidad por negocio, consultar `codigo_proceso`, `entidad_negocio` e `id_entidad_negocio`.

## Health Check

`RepositorioCorreoHealthCheck.CheckAsync(defaultDbAlias, ct)` valida disponibilidad consultando el proveedor base `AZURE_ACS` por repository. Retorna `AppResponses<bool>`.

## Registro completo y requisitos del ambiente

Los consumidores internos deben inyectar `IServicioCorreo` y llamar `RegistrarEnvioAsync`. Este servicio utiliza `RegistrarEnvioAtomicoAsync`; no encadena las dos inserciones individuales. La revision de consumidores del 2026-09-07 encontro llamadas a los metodos individuales solamente en pruebas, ademas de sus declaraciones. No se encontro un consumidor de produccion del nuevo servicio dentro de los repositorios hermanos revisados; su integracion con un flujo de envio queda fuera del cierre documental.

El health check de proveedor no certifica el esquema transaccional. Antes de insertar, `InsertRelatedAtomicAsync` verifica en la conexion seleccionada ambas tablas InnoDB y un indice UNIQUE completo de una columna sobre `ra_email_idempotencia.idempotency_key`. Devuelve `EMAIL_SCHEMA_INVALID` si no cumple.

La base desplegada y su alias no se han identificado para este cierre. Su verificacion queda como requisito operativo previo al despliegue: revisar motor e indice con acceso de solo lectura y registrar ambiente, alias y resultado, sin exponer credenciales. No usar la suite de integracion sobre una base de aplicacion: sus fixtures crean y alteran tablas de prueba. Las pruebas de este cierre usan exclusivamente una instancia temporal desechable.
