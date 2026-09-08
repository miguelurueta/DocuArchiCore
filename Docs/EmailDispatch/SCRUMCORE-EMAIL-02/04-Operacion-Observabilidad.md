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
