# Implementación backend — SCRUM-508

El backend conserva color y patrón del sidebar por propietario canónico de Gestión. Añade GET y PUT /api/account/me/preferencias/sidebar, una tabla InnoDB y control optimista de revisión. La interfaz React queda fuera del alcance.

Código presente en worktrees dedicados de DTOs, Models, Repository, Services y API. Abstractions y Web no requieren cambios productivos. Core contiene SQL, contratos, evidencias y coordinación. La dependencia de proyectos conserva DTOs → Models → Repository → Services → API → Core.

Antecedentes: [exploración](../../../../../Architecture/PreferenciasUsuario/Exploracion/2026-12-12-sidebar/README.md), [prompt publicado](../../../../../Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md), [diseño OpenSpec](../../../../../../openspec/changes/scrum-508-prompt-arquitect-nico-preferencias-perso/design.md). El PR documental #812 es antecedente; la integración funcional corresponde al PR #813.

Pruebas comprobadas: binding y HTTP Production, errores/correlación, compatibilidad OpenAPI/tipologías y persistencia/concurrencia en MySQL 5.7 desechable. MySQL local 5.1.37 también aprobó nueve pruebas de persistencia y cinco HTTP Production en esquemas temporales autorizados. El fallo histórico se resolvió enviando los CREATE del fixture separadamente; se conservó el SQL productivo. No se ha aplicado la migración sobre docuarchi ni se certifica la integración final.

Aplicar [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). La evidencia local distingue ejecución, correspondencia documental y cierre multi-repo.

## Objetivo, repositorios y endpoints

Objetivo: conservar las preferencias propias entre módulos/sesiones. Repos afectados: DTOs, Models, Repository, Services, API y coordinador. Endpoints: GET/PUT /api/account/me/preferencias/sidebar. Abstractions y Web son contexto sin cambio productivo.
