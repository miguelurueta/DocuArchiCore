# Traspaso de SCRUM-505 a repositorios backend

Estas obligaciones acompañan explícitamente a cada uno de los cinco repositorios; las instrucciones del coordinador no se heredan allí. Aplicar [AGENTS.md](../../../../../AGENTS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Las rutas se resuelven desde el coordinador `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore`.

| Repo | Área autorizada | Responsabilidad y verificación |
|---|---|---|
| MiApp.DTOs | DTOs/Administracion/Seguridad/Rbac | Requests cerrados, resultado público y parámetros opcionales de consulta; binding/serialización HTTP Production. No actor, alias, SQL o registro durable públicos. |
| MiApp.Models | Models/Administracion/Seguridad/Rbac | Snapshot interno y comando compartido; null de la huella esperada omitido del JSON para compatibilidad. No inventar columnas ni actores HTTP. |
| MiApp.Repository | Repositorio/Administracion/Seguridad/Rbac | DapperCrud/QueryOptions con parámetros; recursos/evento atómicos, expectativas y huellas dentro de la unidad. Fixture MySQL real prueba concurrencia, rollback, replay y reautorización. |
| MiApp.Services | Service/Administracion/Seguridad/Rbac | Casos específicos, guardas, impacto efectivo y mapping; conservar causa y sanitización en la fábrica existente, sin SQL. |
| DocuArchi.Api | Controllers/Administracion/Seguridad/Rbac e Infrastructure/DependencyInjection/AdministracionServiceCollectionExtensions.cs | Seis acciones con políticas específicas, AppResponses y DI modular. Pruebas en tests/DocuArchi.Api.Tests/Administracion; no registrar individualmente en Program.cs. |

Para métodos nuevos/modificados, interfaces y constructores, exigir nombres descriptivos en español con verbo/objeto y Async, XML útil, parámetros reales y retornos. No ordenar renombrado general histórico. `AddAdministracion` conserva el nombre del contrato público existente con excepción LEG-07 justificada por miembro. Inspeccionar significado y efectos; la validación estructural no sustituye esa revisión.

Para errores, inspeccionar serialización/consumidores y mantener Code/UserMessage/RequestId y diagnóstico público seguro en Production. Preservar causa primaria y fallos secundarios, incluidos resultados fallidos sin excepción y commit incierto. No registrar mensajes crudos, SQL, rutas, tokens, DSN, claves o motivos privados. Exigir evidencia HTTP de sanitización, correlación, causa y compatibilidad, no solo build o prompt-review.

Evidencia propia: `openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/architecture-review.json` contiene `apiErrorReview` por ERR y `codeReadabilityReview` por miembro/hash. Los resultados observados están en [pruebas](05-Pruebas.md) y [hashes de fuentes](evidencias/resultados-pruebas.json); los commits revisados se incorporan a `evidencias/commits-implementacion-local.json`. La aprobación integral permanece pendiente hasta sus verificaciones de cierre.

DOC-01..08 se valida localmente con `documentation-local.json`, inventario y `diagram-contract.json`; cuatro diagramas propios por API modificada/nueva. Se enlaza [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md) sin reescribir su evidencia. No modificar React, añadir trabajos CI por documentación ni implementar aquí R10/R11 de SCRUM-506.
