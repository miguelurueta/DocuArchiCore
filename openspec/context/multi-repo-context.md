# Multi-Repo Context

Generado UTC: 2026-12-11T22:28:11.782345+00:00. SCRUM-506. Instantanea local; no certifica runtime ni CI.

| Repositorio | Responsabilidad | Rama | HEAD |
| --- | --- | --- | --- |
| DocuArchiCore | coordinador | scrum-506-rbac-be-04-asignar-y-revocar-permisos-de | 538d96647fade4f8db785bbd06deb84aedcaa7d8 |
| DocuArchi.Api | frontera HTTP | main | 9a01001b7bccd77e5161bb71f2cb5c1a7265c0a2 |
| MiApp.DTOs | contratos | main | 64152dd99483d8a7721444a4d0e096e2646f5817 |
| MiApp.Models | modelos internos | main | 4f388c04bb117c6dd1cd2451fc6440203e90c247 |
| MiApp.Repository | persistencia | main | f7e7a56b75bf7567767c148bb1beaba1b4d1f01e |
| MiApp.Services | casos de uso | main | 1ff5daad5e4b0c993a3c883afcc7a6ed8a2f9803 |
| DocuArchiCore.Abstractions | consulta, sin cambios | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |
| DocuArchiCore.Web | fuera de alcance | main | 355b35769cac8493dcea05990e6caea6487796fd |

Core coordina OpenSpec, pruebas y documentacion propia de SCRUM-506. API, DTOs, Models, Repository y Services incorporan R10/R11 en sus rutas homólogas Administracion/Seguridad/Rbac. Abstractions y Web no requieren cambios; React queda fuera del alcance.
Se conservan configuracion privada API, .csproj.user y packages.lock.json ajenos. Los hashes, sin valores sensibles, figuran en Docs/Architecture/Administracion/Core/SCRUM-506-api-permisos-perfil/evidencias/contexto-repos-inicial.json.
Reutilizar SCRUM-504/505: unidad autorizada, registro de comandos, fabrica de errores, politicas, mapping y DI modular AddAdministracion. Familia perfil_permiso en adm_rbac_gestion_evento; adm_rbac_evento conserva historia anterior.
Normas de traspaso desde Core: AGENTS.md; openspec/context/OPSXJ_BACKEND_RULES.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08); Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08); Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). No se heredan automaticamente en repos hermanos.
