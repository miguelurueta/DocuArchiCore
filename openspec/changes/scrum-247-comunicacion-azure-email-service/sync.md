# SCRUM-247 confirmed coordination

## Impact Matrix

| Repo | Impact | Impact Type | Reason | opsx:new | PR | opsx:archive | Status |
|---|---|---|---|---|---|---|---|
| DocuArchi.Api | yes | implementation_required | Confirmed compatible ACS delta | done | https://github.com/miguelurueta/DocuArchi.Api/pull/266 | pending | ci_pending |
| DocuArchiCore | yes | implementation_required | orquestador openspec central | pending | https://github.com/miguelurueta/DocuArchiCore/pull/787 | pending | waiting_dependencies |
| DocuArchiCore.Abstractions | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| DocuArchiCore.Web | no | no_code_change | solo consulta (sin cambios) | n/a | n/a | n/a | n_a |
| MiApp.DTOs | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Services | yes | implementation_required | Confirmed compatible ACS delta | done | https://github.com/miguelurueta/MiApp.Services/pull/340 | pending | merged |
| MiApp.Repository | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |
| MiApp.Models | yes | traceability_only | trazabilidad centralizada sin diff funcional | pending | n/a | pending | tracked |

## Cross-repository handoff

Services and API changes apply coordinator AGENTS.md, Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) and Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). See design.md for exact routes, compatibility and ERR applicability. No application code was changed during discovery.

## Dependency Resolution

Schema version: 1.0
Source: opsxj:orchestrate:new

| Repo | Purpose | Selection | Remote | SHA | PR | State | Reason |
| --- | --- | --- | --- | --- | --- | --- | --- |
| none | n/a | n/a | n/a | n/a | n/a | n/a | No declared dependencies |
