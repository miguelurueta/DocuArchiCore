# Multi-Repo Context

Generado UTC: 2026-12-09T02:29:36.621829+00:00. Catálogo canónico; ampliación backend SCRUM-504.

| Repo | Rama | HEAD |
|---|---|---|
| DocuArchiCore | local-delivery/scrum-504 | 376fefd0b48851e6796651f3079a1cf43d50af9c |
| DocuArchi.Api | local-delivery/scrum-504 | 255e5d6e64a765224b336bf0340447b559bae11d |
| DocuArchiCore.Abstractions | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |
| MiApp.DTOs | local-delivery/scrum-504 | ab402b97f5f9e2be99c20811d6ecf9ec7e904a19 |
| MiApp.Models | local-delivery/scrum-504 | 9f3cb95c979ab7df027876176290f6877630dc38 |
| MiApp.Repository | local-delivery/scrum-504 | 301601d4f64db252d897fa45927640c161c9abd0 |
| MiApp.Services | local-delivery/scrum-504 | 105362a27f446f12b2b6a639b3a652aa9ba08425 |
| DocuArchiCore.Web | main | 355b35769cac8493dcea05990e6caea6487796fd |

API/DTOs/Models/Services/Repository implementan las consultas. Core coordina especificación, pruebas y documentación. React permanece sin cambios; Abstractions/Web son contexto.
Se preservan login/claims/menú, cambios ajenos y evidencia histórica. D-13..D-17 amplían exclusivamente lecturas; sin comandos, DDL/DML productivo, publicación ni CI.
Normas explícitas en traspasos: Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08) y REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08).
Evidencia de HEAD/estado: openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/evidencias/contexto-ampliacion-backend.json.
