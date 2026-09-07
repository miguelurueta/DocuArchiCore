# Plan de impacto y sincronización multi-repo

## Ticket

- Jira: SCRUM-392
- Cambio: scrum-392-lista-contexto-global-radicado

## Matriz final

| Repo | Impacta | Tipo | Motivo | opsxj:new | PR definitivo | opsxj:archive | Estado |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | endpoint, Swagger, errores y DI | done | https://github.com/miguelurueta/DocuArchi.Api/pull/209 | pending | merged |
| DocuArchiCore | yes | implementation_required | OpenSpec, pruebas y documentación | done | https://github.com/miguelurueta/DocuArchiCore/pull/568 | pending | merged |
| DocuArchiCore.Abstractions | no | no_code_change | sin cambios | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | sin cambios | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | implementation_required | contratos aditivos | done | https://github.com/miguelurueta/MiApp.DTOs/pull/154 | pending | merged |
| MiApp.Services | yes | implementation_required | orquestación, resolvers y listado | done | https://github.com/miguelurueta/MiApp.Services/pull/271 | pending | merged |
| MiApp.Repository | yes | implementation_required | DapperCrud y MySQL legacy | done | https://github.com/miguelurueta/MiApp.Repository/pull/166 | pending | merged |
| MiApp.Models | yes | implementation_required | modelos y catálogo | done | https://github.com/miguelurueta/MiApp.Models/pull/121 | pending | merged |

## Evidencia de merges

| Repo | Remote | SHA merge | PR | State |
|---|---|---|---|---|
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api.git | ebb0f64e3af0982c766427ece6a65fb2f4ac6159 | 209 | merged |
| MiApp.DTOs | https://github.com/miguelurueta/MiApp.DTOs.git | 0e4e18f8534d42bb5199b3814acb0b64cb23a76a | 154 | merged |
| MiApp.Models | https://github.com/miguelurueta/MiApp.Models.git | 12223789e2370ff94a67289b5756d0b8da45bc0f | 121 | merged |
| MiApp.Repository | https://github.com/miguelurueta/MiApp.Repository.git | 54c3a68a47e2e5fd01b928248e1cbec2cc5e3a14 | 166 | merged |
| MiApp.Services | https://github.com/miguelurueta/MiApp.Services.git | 9c15d0302b72e3a59865a34223256982270acb9e | 271 | merged |
| DocuArchiCore | https://github.com/miguelurueta/DocuArchiCore.git | 38d4f6afd03fa8ab8711e4d6a78fe43f8b900f0a | 568 | merged |

## Observación

Los PR API #210 y #211 fueron duplicados generados durante reintentos de publish y permanecen cerrados. El definitivo es #209. La E2E real se valida localmente y no es gate CI.
