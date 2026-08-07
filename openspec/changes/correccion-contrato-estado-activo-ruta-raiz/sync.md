# Sync multi-repo: correccion-contrato-estado-activo-ruta-raiz

Reference context: `openspec/context/multi-repo-context.md`

| Repo | Impacta? | Tipo impacto | Motivo | `opsxj:new` | PR | `opsxj:archive` | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | traceability_only | El controller conserva la delegación; requiere compilación y Swagger contra el DTO actualizado. | n/a | n/a | pending | todo |
| DocuArchiCore | yes | implementation_required | OpenSpec, contrato, E2E y documentación técnica. | pending | n/a | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | No se agrega contrato de servicio. | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | No se modifica consumidor web en este alcance. | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | Se agrega propiedad raíz compatible en el DTO de respuesta. | pending | n/a | pending | todo |
| MiApp.Services | yes | implementation_required | Se mapea la ruta efectiva al nivel raíz sin usar la configurada como fallback. | pending | n/a | pending | todo |
| MiApp.Repository | no | no_code_change | La consulta de ruta efectiva y la proyección configurada ya existen. | n/a | n/a | n/a | n_a |
| MiApp.Models | no | no_code_change | El modelo ya proyecta únicamente la ruta configurada. | n/a | n/a | n_a | n_a |
