# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia contratos DTO.
- No cambia rutas HTTP.
- No cambia forma de `AppResponses<T>`.
- No crea repositorios nuevos.
- No cambia operaciones de indexacion ya implementadas.

## Cambio De Comportamiento Esperado

Usuarios que antes dependian de claims legacy o roles genericos ya no quedan autorizados para la API operativa. Deben recibir el claim final `perm` desde `remit_dest_interno_perfil_produccion`.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| El SQL no se aplica en ambiente. | Ejecutar `permisos-indexacion-contexto-historico.sql` y validar con `INFORMATION_SCHEMA.COLUMNS`. |
| El usuario conserva un JWT viejo. | Exigir logout/login despues de activar columnas. |
| El usuario E2E no tiene perfil correcto. | Identificar `id_perfil_produccion` y activar `UTIL_GCOR_CTX_HIST_INDEX_OPERAR=1`. |
| Operadores pierden acceso si solo tenian roles legacy. | Mapear perfiles reales a las tres columnas nuevas segun responsabilidad. |
| E2E viva falla por ambiente sin permisos. | Documentar bloqueo y no confundirlo con fallo funcional del controller. |

## Rollback

Rollback manual documentado en:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoHistorico/Sql/permisos-indexacion-contexto-historico.sql
```

Solo debe ejecutarse si se confirma que ningun login ni perfil depende de las columnas nuevas.
