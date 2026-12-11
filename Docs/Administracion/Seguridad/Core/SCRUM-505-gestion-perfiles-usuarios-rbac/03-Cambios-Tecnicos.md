# Cambios técnicos por repositorio SCRUM-505

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchi.Api | Controllers/Administracion/Seguridad/Rbac/RbacGestionPerfilesController.cs | Controller | Exponer seis comandos con policy específica y HTTP original | Ruta, DTO cerrado, Idempotency-Key, principal acreditado | AppResponses del caso de uso | R08/R09/R12/R13/R14/R15 |
| DocuArchi.Api | Controllers/Administracion/Seguridad/Rbac/RbacAdministracionConsultasController.cs | Controller | Transportar filtros de lectura compatibles | PerfilCodigo, OperacionImpacto, UsuarioImpactoId | Detalle/impacto o página con total | R02/R06 |
| DocuArchi.Api | Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs | DI | Registrar servicios de gestión, impacto y repositorio en AddAdministracion | IServiceCollection | Registros del módulo | Sin registros individuales en Program.cs |
| MiApp.DTOs | DTOs/Administracion/Seguridad/Rbac/ | DTO | Solicitudes cerradas, resultado y revisión pública | Motivo, expectativas y huella cuando corresponde | Contratos HTTP tipados | Sin identidad ni registro durable públicos |
| MiApp.Models | Models/Administracion/Seguridad/Rbac/ | Modelos | Representar snapshot, comando y resultado internos | Estado autorizado completo | Datos para guardas, cálculo e idempotencia | Huella nullable omitida cuando null |
| MiApp.Services | Service/Administracion/Seguridad/Rbac/ | Service | Validar intención, calcular efecto y proyectar resultado/causa segura | Principal y comando validados | Resultado histórico o error compatible | Sin SQL; fábrica y mapping existentes |
| MiApp.Repository | Repositorio/Administracion/Seguridad/Rbac/ | Repository | Snapshot completo, expectativas, transición y evento atómicos | Contexto acreditado, comando, callback de impacto | Resultado confirmado/reproducido | Unidad compartida y QueryOptions |
| DocuArchiCore | Docs/Administracion/Seguridad/Core/SCRUM-505-gestion-perfiles-usuarios-rbac/ y openspec/changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/ | Coordinación | Conservar diseño, contratos, pruebas y evidencia del cambio | Fuentes y SHA revisados | Documentación y estado de entrega | Sin implementación React |

El [detalle técnico previo](02-Cambios-Tecnicos.md) conserva las decisiones de concurrencia, huellas y reutilización. Este índice incorpora el nombre canónico requerido por docs-review sin mover archivos ni evidencias históricas. [Firmas exactas](04-Funciones.md), [contratos](05-Contratos-Api.md) y [antecedente SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md).
