# Cambios tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/GestorDocumental/Expedientes | GestionExpedientesCreateModelController | Expone edit-model y update | idExpediente, request | AppResponses | API |
| DocuArchi.Api | Infrastructure/DependencyInjection | AddGestionExpedientes | Registra services/policies/repository | IServiceCollection | DI | Composicion |
| MiApp.DTOs | DTOs/GestorDocumental/Expedientes | ExpedienteEditModelDto | Contrato de formulario | expediente | JSON | Contrato |
| MiApp.DTOs | DTOs/GestorDocumental/Expedientes | EditarExpedienteRequestDto | Contrato PUT | campos editables | JSON | Contrato |
| MiApp.Services | Service/GestorDocumental/Expedientes | ExpedienteEditModelService | Carga detalle, catalogos y capabilities | idExpediente | AppResponses | Query |
| MiApp.Services | Service/GestorDocumental/Expedientes | EditarExpedienteUseCase | Valida y orquesta update | idExpediente, request | AppResponses | Command |
| MiApp.Services | Service/GestorDocumental/Expedientes | Policies/Validator/Retencion | Permiso, estado, propiedad, auto-registro y retencion | expediente, request | decisiones | Dominio |
| MiApp.Repository | Repositorio/GestorDocumental/Expedientes | ExpedienteWriteRepository | Lee y actualiza expediente con transaccion | command | result | Persistencia |

Persistencia:
- Tabla principal: `expediente_archivo`.
- Tabla de log: `ra_log_expediente`.
- Acceso mediante `DapperCrudEngine`, `IDapperCrudTransactionalEngine` y `QueryOptions`.
- Update parametrizado mediante `UpdateValues`, sin concatenar SQL.

Observabilidad:
- `EditarExpedienteUseCase` registra `requestId`, `usuarioId`, `stage`, `durationMs`, `errorCode` y `metaStatus`.
# Correccion de integridad de edicion

- `MiApp.DTOs`: `rowVersion` obligatorio con nombre JSON compatible.
- `MiApp.Repository`: lectura de `ESTADO_EXPEDIENTE`, resolucion area-organigrama y `UPDATE` condicionado por la version original.
- `MiApp.Services`: codec opaco, politica estricta de estado, preservacion del responsable y conflicto funcional.
- `DocuArchi.Api`: HTTP 400 para token ausente/invalido, 409 para concurrencia y 422 para contexto organizacional invalido.
- No se agrega SQL concatenado, esquema nuevo ni endpoint paralelo.

## Delta SCRUM-423

- `MiApp.DTOs`: `ExpedienteEditDetalleDto` conserva el JSON previo de `expediente` y agrega únicamente `identificacionResponsable`; `ExpedienteDetalleDto` permanece intacto.
- `MiApp.Repository`: `ResolveResponsibleAsync` exige una coincidencia activa, única, con nombre e identificación; `UpdateAsync` devuelve `CodigoUnico` conocido antes del commit y no relee después.
- `MiApp.Services`: agrega `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` (422), preserva valores históricos para `null` y registra resultados estructurados sin excepción cruda.
- `DocuArchi.Api`: declara 422 para `edit-model`; el PUT conserva 400 para token inválido, 409 para versión vencida y 422 para responsable inválido.
- Pruebas C# permanecen en los repositorios propietarios; `DocuArchiCore` sólo contiene coordinación, E2E y documentación.

