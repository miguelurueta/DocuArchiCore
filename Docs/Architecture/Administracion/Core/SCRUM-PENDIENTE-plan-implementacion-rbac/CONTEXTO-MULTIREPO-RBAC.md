# Contexto multi-repo acotado a la exploración RBAC

Capturado: 2026-12-06T01:27:22.429658+00:00. Referencia local, no estado de despliegue.

Este inventario evita usar las ramas/commits históricos del contexto global como baseline actual. No lo sobrescribe ni crea todavía un cambio OpenSpec multi-repo.

| Repositorio/checkout | Rama | HEAD observado |
|---|---|---|
| DocuArchiCore | main | `c3c001a4642671a8de4419ff5d323d7fb4e51d02` |
| DocuArchi.Api | main | `915b43f2299e2f4da212b93b3bc9fa9c7267782e` |
| MiApp.DTOs | main | `ca5b728ac8c3785930f42c8a654136ba3a1ee1dd` |
| MiApp.Models | main | `431b0fd27d11b764a3268fb27a72c20b98d7d829` |
| MiApp.Services | main | `e5b862439afad83d66e3642eb05b94b6b61f6435` |
| MiApp.Repository | main | `30d5d4cff265534f6939b528fd11e99c8a0b8a77` |
| DocuArchiCore.Abstractions | main | `d3208150e16bdebeeddbbb50b018fedd77f0fd65` |
| React-usado-por-QA-local | main | `2d2e16645ecb05eef10bacbffd668a1ec832948f` |
| React-checkout-anterior | feature/SCRUMCORE-360 | `e151f131659629ec120a4b84004d4299e19f1cb7` |

Las fuentes con hashes efectivos figuran en [exploracion-rbac.json](evidencias/exploracion-rbac.json). Un HEAD no acredita un árbol limpio: el coordinador contiene la planificación documental pendiente; los hashes identifican los bytes realmente inspeccionados.

React primario para esta inspección: `D:/imagenesda/React/DocuArchiCore.react`, utilizado por los runners locales existentes. Se inspeccionó también `D:/imagenesda/GestorDocumental/DocuArchiCore.react`; es otro checkout y no se considera intercambiable. No se modificó ninguno.

El contexto global `openspec/context/multi-repo-context.md` conserva su contenido histórico. Antes de formalizar un cambio multi-repo, regenerarlo con un alcance revisado o transportar este baseline explícito; no ejecutar escaneos generales que reescriban documentación ajena sin necesidad.

Sin fetch/push/merge, configuración Git, consultas DB, credenciales, runtime de la API o cambio de visibilidad. El catálogo de repos se reutiliza como referencia y no extiende permisos de escritura fuera del coordinador.
