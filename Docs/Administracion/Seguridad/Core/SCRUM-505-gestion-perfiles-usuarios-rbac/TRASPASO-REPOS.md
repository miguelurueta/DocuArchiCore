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

Evidencia propia: `openspec/changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/architecture-review.json` contiene `apiErrorReview` por ERR y `codeReadabilityReview` por miembro/hash. Los resultados observados están en [pruebas](05-Pruebas.md) y [hashes de fuentes](evidencias/resultados-pruebas.json); los commits revisados se incorporan a `evidencias/commits-implementacion-local.json`. La aprobación integral permanece pendiente hasta sus verificaciones de cierre.

DOC-01..08 se valida localmente con `documentation-local.json`, inventario y `diagram-contract.json`; cuatro diagramas propios por API modificada/nueva. Se enlaza [SCRUM-504](../SCRUM-504-base-segura-consultas-rbac/README.md) sin reescribir su evidencia. No modificar React, añadir trabajos CI por documentación ni implementar aquí R10/R11 de SCRUM-506.

### Traspaso incremental 7.11: precision de clave y motivo

Aplicar en MiApp.Services los dos metodos de validacion/caso de uso existentes y la fabrica de errores; en DocuArchi.Api agregar pruebas HTTP Production reutilizando RbacHttpProductionTests. AGENTS del coordinador no se hereda: son obligaciones explicitas [ERR-01..08](D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Conservar nombres descriptivos y XML de los tres metodos afectados; registrar revision semantica por miembro y hash. Mantener contrato HTTP/codigos/serializacion; transportar causa cerrada, sin registrar ni serializar valores de clave/motivo. Verificar respuesta HTTP, causa, privacidad, correlacion/logs y Production, ademas del fixture y regresion. Actualizar `architecture-review.json.apiErrorReview`, evidencia propia y commits revisados; no aprobar por build o prompt-review. No modificar configuraciones privadas, React ni CI.

### Alcance vigente: desactivar perfiles

El usuario retiro la propuesta de eliminacion fisica. Mantener las seis operaciones actuales y sus consultas, sin endpoints de borrado, capacidad adicional de eliminacion ni cambios de FK/registro historico derivados de esa propuesta. La preparacion se descarto antes de aplicarse a los repos hermanos o a docuarchi.

### Cierre 7.7 y 7.9

Services precisa comparar_metadatos sin valores privados, preservando fallback/commit; API declara estados/schema de errores en las seis acciones. Aplicar las obligaciones ERR/LEG/DOC enlazadas arriba en los dos repos hermanos: revisar consumidores, respuesta HTTP serializada, causa/sanitizacion/correlacion/Production, compatibilidad, XML util y semantica por miembro/hash. Ocho pruebas nuevas y regresion 206/16 APIs; evidencia/commits en architecture-review.json. No implementar borrado fisico ni cambiar React.
