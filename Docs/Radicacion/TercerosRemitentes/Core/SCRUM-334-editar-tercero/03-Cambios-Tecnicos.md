# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Radicacion/PlantillaRadicado | Controller | `Actualizar` expone PUT y valida claims/permisos | `idRegistro`, `TerceroActualizarRequestDto` | `AppResponses<TerceroOperacionResponseDto>` | API |
| MiApp.DTOs | DTOs/Radicacion/PlantillaValidacion | DTO | `TerceroActualizarRequestDto` define request de edicion | `IdScript`, `Campos` | JSON request | Contrato |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Service | `ActualizarAsync` orquesta metadata, existencia, validacion y update | `idRegistro`, request, alias | `AppResponses<TerceroOperacionResponseDto>` | Caso de uso |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Validacion | `ValidateCamposGuardar` centraliza reglas de campos para crear/editar | campos, metadata, primary key | campos normalizados o error | Reuso |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Valores efectivos | `MergeCamposParaDuplicidad` une valores actuales y payload validado | fila actual, campos enviados, metadata | diccionario efectivo | Edicion parcial |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Diff | `DetectarCamposModificados` identifica cambios reales | fila actual, campos enviados | nombres de campos modificados | Edicion parcial |
| MiApp.Services | Service/Radicacion/PlantillaValidacion | Duplicidad | `EvaluarDuplicidadAsync` valida reglas con `camposModificados` y confirmacion de homonimia | valores efectivos, reglas, candidatos | OK, bloqueo o confirmacion | Reglas |
| MiApp.Repository | Repositorio/Radicador/PlantillaValidacion | Repository | `ActualizarRegistroAsync` ejecuta update dinamico seguro | tabla, pk, campos, metadata | `AppResponse<bool>` | Persistencia |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests | Tests | Cobertura controller/service/repository/reglas | mocks y metadata | pruebas focales PASS | Calidad |
| DocuArchiCore | Tools/e2e-agent/test | E2E live | Matriz real de edicion parcial y reglas | API local, datos reales | evidencia JSON | Regresion |

Detalles:
- El controller no accede a SQL ni repository.
- El service conserva diferencias de editar: `idRegistro`, permiso, existencia, primary key bloqueada, exclusion de duplicados y validacion parcial.
- La validacion inicial de campos en editar usa `validateRequiredFields: false` para permitir payloads parciales.
- Despues se construyen valores efectivos y ahi se validan obligatorios. Asi no se omite integridad, pero tampoco se obliga al frontend a reenviar todo.
- `camposModificados` se calcula antes de consultar duplicidad. Las reglas que no intersectan esos campos se omiten.
- `camposParaPersistir` se reduce a los campos realmente modificados. Un payload completo sin cambios no escribe en base.
- El repository valida identificadores dinamicos y delega actualizacion a `UpdateDynamicWithValidationAsync`.
- No se agrego DI nuevo porque el modulo ya registraba `ITercerosPlantillaValidacionService` y `ITercerosPlantillaValidacionRepository`.

Detalle quirurgico del flujo de edicion:
1. Controller valida autenticacion, `defaulalias` y permiso `TerceroEditar`.
2. Service valida `idRegistro`, request, `idScript`, alias y estructura minima.
3. Service resuelve script, tabla dinamica, metadata y campo primary key.
4. Service consulta el registro actual por primary key. Si no existe retorna `TERCEROS_EDITAR_NOT_FOUND`; si hay mas de una fila retorna `TERCEROS_EDITAR_DUPLICATED_PK`.
5. Service valida los campos enviados: whitelist, primary key bloqueada, tipo, longitud, correo y normalizacion.
6. Service mezcla valores actuales con campos enviados para obtener el estado efectivo que tendria el tercero despues de la edicion.
7. Service valida obligatorios sobre el estado efectivo.
8. Service detecta `camposModificados` comparando estado actual vs payload normalizado.
9. Service evalua duplicidad/homonimia con valores efectivos y `camposModificados`.
10. Si una regla detecta homonimia confirmable, se bloquea con `TERCEROS_HOMONIMIA_REQUIERE_REVISION` salvo que llegue confirmacion valida con codigo y candidatos revisados.
11. Service persiste solo `camposParaPersistir`, derivados de los campos modificados.
12. Service recarga el registro si hubo update, reconstruye `rowTom` y responde 200.
