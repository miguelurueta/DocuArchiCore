# Plan de impacto y sincronización multi-repo

## Ticket

- Jira: SCRUM-392
- Resumen: LISTA-CONTEXTO-GLOBAL-RADICADO
- Cambio coordinador: openspec/changes/scrum-392-lista-contexto-global-radicado/

## Matriz de impacto final

| Repo | Impacta | Tipo | Motivo | opsxj:new | PR definitivo | opsxj:archive | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/211 | pending | in_review |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas y documentación | done | https://github.com/miguelurueta/DocuArchiCore/pull/568 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambios | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | sin cambios | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos aditivos | done | n/a | pending | merged |
| MiApp.Services | yes | implementation_required | orquestación, resolvers y listado | done | n/a | pending | merged |
| MiApp.Repository | yes | implementation_required | DapperCrud y compatibilidad legacy | done | n/a | pending | merged |
| MiApp.Models | yes | implementation_required | modelos y catálogo central | done | n/a | pending | merged |

## Resolución de dependencias

Schema version: 1.0  
Fuente: verificación GitHub posterior a merges

| Repo | Purpose | Selection | Remote | SHA merge | PR | State | Reason |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/DocuArchi.Api/pull/211 | pending | in_review |
| MiApp.DTOs | yes | implementation_required | contratos aditivos | done | n/a | pending | merged |
| MiApp.Models | yes | implementation_required | modelos y catálogo central | done | n/a | pending | merged |
| MiApp.Repository | yes | implementation_required | DapperCrud y compatibilidad legacy | done | n/a | pending | merged |
| MiApp.Services | yes | implementation_required | orquestación, resolvers y listado | done | n/a | pending | merged |
| DocuArchiCore | coordination | merged_change | https://github.com/miguelurueta/DocuArchiCore.git | 38d4f6afd03fa8ab8711e4d6a78fe43f8b900f0a | 568 | merged | cierre documental y evidencia |

## Observación operativa

El PR API #210 fue generado como duplicado por un intento de publish posterior al merge definitivo y no pertenece a la entrega aprobada. Debe permanecer cerrado. Las pruebas E2E reales se validan localmente y su evidencia documental no constituye un gate de CI.