# Funciones

| Funcion | Ruta | Responsabilidad | Parametros | Retorno | Errores |
|---|---|---|---|---|---|
| `AnexarExpedienteAsync` controller | `DocuArchi.Api/.../ConsultaPreviaRadicadoController.cs` | Validar body/claims y delegar | request, cancellationToken | `ActionResult<AppResponses<ConsultaPreviaRadicadoAnexarExpedienteResponseDto>>` | claim, validation, repository |
| `RelacionarAsync` controller | mismo | Validar body/claims y delegar | request, cancellationToken | `ActionResult<AppResponses<ConsultaPreviaRadicadoRelacionResponseDto>>` | claim, validation, repository |
| `AnexarExpedienteAsync` service | `MiApp.Services/.../Acciones` | Validar permiso, origen, expediente y ejecutar repository | request, alias, usuario, permisos, requestId | `AppResponses<...>` | catalogados |
| `RelacionarAsync` service | mismo | Validar modo/tipo/destino y duplicados | request, alias, usuario, permisos, requestId | `AppResponses<...>` | catalogados |
| `GetRadicadoAsync` repository | `MiApp.Repository/.../Acciones` | Resolver radicado real | radicado, alias, requestId | modelo radicado | repository error |
| `AnexarExpedienteAsync` repository | mismo | Update radicado y upsert relación expediente | command, alias | result interno | rollback |
| `RelacionarRadicadosAsync` repository | mismo | Insert/update relación padre-hijo | command, alias | result interno | rollback |

Tablas/columnas:

| Tabla | Columnas |
|---|---|
| `rad_gestion` | `id_Radicado`, `System_Plantilla_Radicado_id_Plantilla`, `Consecutivo_Rad`, `id_Expediente`, `Expediente` |
| `ra_relacion_radicado_externo_expediente` | `expediente_archivo_ID_EXPEDIENTE`, `RadicadoExterno`, `fechaRegistro` |
| `ra_entr_relacion_radicados` | `ID_*_PADRE`, `ID_*_HIJO` |
| `ra_relacion_radicados_respuestas` | `ID_*_PADRE`, `ID_*_HIJO` |

