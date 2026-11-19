# SCRUM-247 confirmed coordination

## Impact Matrix

| Repo | Impact | Impact Type | Reason | opsx:new | PR | opsx:archive | Status |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Confirmed compatible ACS delta | done | n/a | pending | planned |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | done | https://github.com/miguelurueta/DocuArchiCore/pull/787 | pending | todo |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | done | n/a | pending | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | done | n/a | pending | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | done | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | implementacion publicada desde diff real | done | https://github.com/miguelurueta/MiApp.Services/pull/340 | pending | in_review |
| MiApp.Repository | yes | traceability_only | trazabilidad centralizada sin diff funcional | done | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | done | n/a | pending | tracked |

## Cross-repository handoff

Services and API changes apply coordinator AGENTS.md, Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) and Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). See design.md for exact routes, compatibility and ERR applicability. No application code was changed during discovery.