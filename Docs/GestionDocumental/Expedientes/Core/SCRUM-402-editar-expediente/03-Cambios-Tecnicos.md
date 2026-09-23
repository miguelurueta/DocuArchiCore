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
