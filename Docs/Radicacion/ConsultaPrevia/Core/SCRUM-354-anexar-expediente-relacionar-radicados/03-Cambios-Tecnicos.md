# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | `Controllers/Radicacion/ConsultaPrevia` | Controller | Expone `anexar-expediente` y `relacionar` | Body DTO, claims | `AppResponses<T>` | API HTTP |
| MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia` | DTOs | Contratos públicos | radicados, modo, tipo | responses tipadas | Contrato frontend |
| MiApp.Models | `Models/Radicacion/ConsultaPrevia` | Models | Commands/resultados internos | DTO normalizado | modelos internos | Dominio interno |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Acciones` | Service | Valida, autoriza y orquesta | DTO, alias, usuario, permisos | `AppResponses<T>` | Caso de uso |
| MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia/Acciones` | Repository | Lecturas y escrituras transaccionales | command, alias | result interno | Persistencia |
| MiApp.Services | `Service/Seguridad/Autorizacion` | Claims | Agrega permisos RA | metadata | claims emitibles | Seguridad |
| DocuArchi.Api | `Infrastructure/DependencyInjection` | DI | Registra repository de acciones | services | scoped registrations | Composición |
| DocuArchiCore | `tests` y `Tools/e2e-agent` | Tests | Unit/focal/E2E real | datos reales | evidencia | Validación |

Persistencia:

- Lecturas con `DapperCrudEngine + QueryOptions`.
- Escrituras con `IDbConnectionFactory`, `BeginTransaction`, Dapper parametrizado, `Commit/Rollback`.
- No se aceptan tabla/columna/SQL desde request.

