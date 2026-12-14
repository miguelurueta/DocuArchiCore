## SCRUM-248: preparacion local sin transporte, 2026-11-23

| Repositorio | HEAD | Alcance |
|---|---|---|
| DocuArchiCore | c56ee432cb13fdd455fde15e8e7c69eb00c3c2a7 | coordinacion/pruebas |
| MiApp.Repository | c67b7f15dbaaea4d948a38465c511a97ad83aa4f | implementacion repositorio |
| MiApp.Services | a34517ad3b5513878ddd06713b5a597e8de62465 | sin cambios |
| MiApp.Models | ede0679275325b07ac94b05639323bfd1fb7166f | sin cambios |
| MiApp.DTOs | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 | sin cambios |
| DocuArchi.Api | c51c35f1150f73f97d57d55f43302f8b52701392 | sin cambios |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | sin cambios |

## Workspace principal reconciliado SCRUM-248

Ubicacion activa: carpeta principal DocuArchiCore y repositorios hermanos. Las instantaneas inferiores de copias aisladas son historicas.

| Repositorio | HEAD principal |
|---|---|
| DocuArchiCore | 95642552baad21d9d769aad19568a8635cf8e432 |
| MiApp.Services | a34517ad3b5513878ddd06713b5a597e8de62465 |
| MiApp.Repository | c67b7f15dbaaea4d948a38465c511a97ad83aa4f |
| MiApp.Models | ede0679275325b07ac94b05639323bfd1fb7166f |
| MiApp.DTOs | 7db250c3b093b08c340d863a7a2db25ac60ec5f1 |
| DocuArchi.Api | c51c35f1150f73f97d57d55f43302f8b52701392 |
| DocuArchiCore.Abstractions | d3208150e16bdebeeddbbb50b018fedd77f0fd65 |

Detalle: openspec/changes/scrum-248-comunicacion-certicamara-email-service/workspace-reconciliation.md.

## SCRUM-248 implementation discovery snapshot

Generated UTC: 2026-11-20T15:18:30.0234179Z
Local isolated composition; no new remote synchronization claimed.

| Repository | Local HEAD |
|---|---|
| DocuArchiCore | 95642552baad21d9d769aad19568a8635cf8e432 |
| MiApp.Services | 70004eeb1f24926c9d9d3788bbc70f9e5258df5a |
| MiApp.Repository | 363fa02822a0175834afcb2ffc904e9adc51cf26 |
| MiApp.Models | 673f1303713e4e5af1d7863bd018ae65d64b4110 |
| MiApp.DTOs | 832aa42183e3f6f966ce532f516fd372bf1e7ab8 |
| DocuArchi.Api | 4bda047f6f59d810d1ca9d7930f66a948101721a |

Responsibilities, inspected paths and external blockers: openspec/changes/scrum-248-comunicacion-certicamara-email-service/refinement.md.
Existing inventory below is preserved.

# Multi-Repo Context

Generado UTC: 2026-12-13T16:04:21.9656563Z. SCRUM-508. Instantánea local para refinamiento; no certifica runtime ni CI.

| Repositorio | Alcance | Rama | HEAD | Cambios locales |
| --- | --- | --- | --- | --- |
| DocuArchiCore | coordinación, pruebas y documentación | scrum-508-prompt-arquitect-nico-preferencias-perso | 6faa23ff8d472e26a26711258851063dce34da83 | 0 |
| DocuArchi.Api | implementación backend sidebar | main | d91993e76f9ce940cf92753b3bf0744cfeff6248 | 2 |
| DocuArchiCore.Abstractions | sin cambios previstos | main | d3208150e16bdebeeddbbb50b018fedd77f0fd65 | 1 |
| MiApp.DTOs | implementación backend sidebar | main | afb0e0942f75dd24fe21c86056278bfdea377c3a | 0 |
| MiApp.Models | implementación backend sidebar | main | b70aa224a1fde396d353fef5a6f92fc04d1f55f3 | 0 |
| MiApp.Repository | implementación backend sidebar | main | 58fa487a3edc1a12194a9eda84d4885ad931cc1d | 0 |
| MiApp.Services | implementación backend sidebar | main | ba921b0f4ca50227eb589360bb0f4ccaaa731790 | 0 |
| DocuArchiCore.Web | sin cambios previstos | main | 355b35769cac8493dcea05990e6caea6487796fd | 432 |

## Dependencias para SCRUM-508

MiApp.DTOs es la base de contratos; MiApp.Models referencia DTOs y aporta modelos internos. MiApp.Repository referencia ambos y Abstractions; MiApp.Services referencia Repository, DTOs, Models y Abstractions; DocuArchi.Api compone Services y contratos. Core valida la unidad final de siete SHA. Abstractions y Web permanecen fuera del cambio productivo; React consume el contrato sin cambios de UI en esta entrega.

Fuente del alcance: Docs/Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md y exploración 2026-12-12-sidebar. La tabla nueva es ra_usuario_preferencia_sidebar; propietario: remit_dest_interno. El contexto del antiguo SCRUM-506 se conserva en Git y no acredita la validación de SCRUM-508.

Las modificaciones locales ajenas, incluida configuración privada de API, se conservan. Este archivo contiene nombres de rutas/refs y contadores, no valores de secretos. La inspección se limita a los repositorios del catálogo y sus proyectos de raíz; no recorre temporales ni otros proyectos fuera del alcance.

Normas de traspaso: AGENTS.md; openspec/context/OPSXJ_BACKEND_RULES.md; Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08); Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08); Docs/Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08). Incluirlas explícitamente en satélites.