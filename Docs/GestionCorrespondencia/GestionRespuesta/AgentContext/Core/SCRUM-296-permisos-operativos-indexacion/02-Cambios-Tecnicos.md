# Cambios Tecnicos

## Tabla General

| Repo | Ubicacion | Pieza | Responsabilidad | Entrada | Salida | Alcance |
|---|---|---|---|---|---|---|
| `MiApp.Models` | `Models/GestorDocumental/usuario/RemitDestInternoPerfilProduccion.cs` | Modelo de perfil | Exponer columnas nuevas del perfil de produccion. | Registro `remit_dest_interno_perfil_produccion`. | Propiedades `int` disponibles para builder. | Modelo. |
| `MiApp.Services` | `Service/Seguridad/Autorizacion/Permisos/DocuArchiPermissionsGD.cs` | Catalogo de permisos | Declarar constantes canonicas. | N/A | Strings `gcor.ctxhist.index.*`. | Seguridad. |
| `MiApp.Services` | `Service/Seguridad/Autorizacion/Constructoras/GestionDocumentalClaimsBuilder.cs` | Builder de claims | Emitir claims `perm` cuando las banderas valen `1`. | `RemitDestInternoPerfilProduccion`. | `List<Claim>`. | Seguridad/login. |
| `DocuArchi.Api` | `Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextIndexacionController.cs` | Controller operativo | Validar `defaulalias`, `usuarioid` y permisos por endpoint. | JWT + request DTO. | `AppResponses<T>`. | API. |
| `DocuArchiCore` | `Docs/.../Sql/permisos-indexacion-contexto-historico.sql` | SQL | Agregar columnas de forma idempotente. | Base MySQL/MariaDB. | Columnas `INT(10) NOT NULL DEFAULT 0`. | Persistencia. |
| `DocuArchiCore` | `tests/TramiteDiasVencimiento.Tests/RespuestaHistoricalIndexacionPermissionTests.cs` | Pruebas focales | Validar autorizacion y emision de claims. | Controller con claims simulados. | 14 tests PASS. | Calidad. |

## Modelo

Se agregan propiedades `[Required] int` al modelo existente para respetar el estilo y nulabilidad de la tabla:

- `UTIL_GCOR_CTX_HIST_INDEX_ESTADO`
- `UTIL_GCOR_CTX_HIST_INDEX_REINDEXAR`
- `UTIL_GCOR_CTX_HIST_INDEX_OPERAR`

## Builder De Claims

El flujo queda integrado asi:

```text
remit_dest_interno_perfil_produccion
  -> RemitDestInternoPerfilProduccion
  -> GestionDocumentalClaimsBuilder
  -> Claim(DocuArchiClaimTypes.permisos, "gcor.ctxhist.index.*")
  -> JWT claim type "perm"
```

## Controller

El controller define tres grupos privados:

- `StatusPermissions`: `estado` u `operar`.
- `ReindexPermissions`: `reindexar` u `operar`.
- `OperationPermissions`: solo `operar`.

`ValidateContext<T>` recibe el conjunto requerido y registra solo datos operativos sanitizados en caso de rechazo: `requestId`, `usuarioId`, `alias` y grupo requerido.

## SQL

El SQL usa un procedimiento temporal con `INFORMATION_SCHEMA.COLUMNS` para no fallar si una columna ya existe. Incluye consulta posterior de verificacion y rollback manual comentado.
