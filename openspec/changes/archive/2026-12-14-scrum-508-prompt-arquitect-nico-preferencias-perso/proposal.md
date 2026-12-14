## Why

Cada usuario necesita conservar el color y patrón del sidebar entre sesiones, equipos y módulos. El uid de un módulo no siempre es el identificador canónico de Gestión; persistir directamente por ese número podría mezclar propietarios o perder la configuración al cambiar de módulo.

La exploración y el prompt de SCRUM-508 fueron publicados como antecedente en PR #812. Este cambio construye la capacidad funcional pendiente, no tooling para crear tickets.

## What Changes

- Añadir GET y PUT /api/account/me/preferencias/sidebar, autenticados, con AppResponses y Cache-Control: no-store.
- Resolver el propietario en remit_dest_interno mediante el vínculo directo acreditado del módulo.
- Crear únicamente ra_usuario_preferencia_sidebar, con una fila por propietario, fechas UTC y revisión optimista.
- Guardar color y patrón atómicamente, validar sus catálogos y detectar conflictos, incluida la primera creación simultánea.
- Conservar causas y diagnóstico público sanitizado/correlacionado, con pruebas HTTP en Production.
- Entregar migración compatible, pruebas de aislamiento/concurrencia/durabilidad y documentación propia de SCRUM-508.

## Capabilities

### New Capabilities

- account-sidebar-preferences: preferencias personales persistidas por usuario canónico, compartidas entre módulos autorizados.
- jira-scrum-508: trazabilidad de la entrega integrada y de sus precondiciones; conserva RQ-01..RQ-18 sin añadir superficie HTTP.

### Modified Capabilities

- Ninguna API histórica cambia de contrato. La composición de autorización debe preservar las respuestas de las rutas existentes.

## Impact

- DocuArchi.Api: frontera HTTP, autorización, binding, DI y Swagger.
- MiApp.DTOs: contratos explícitos de solicitud/respuesta.
- MiApp.Models: preferencia interna y resultados de persistencia.
- MiApp.Repository: vínculos de usuario y persistencia transaccional.
- MiApp.Services: propietario acreditado, catálogos, caso de uso, mapping y errores.
- DocuArchiCore: OpenSpec, SQL versionado, pruebas y documentación integrada.
- Abstractions y Web no requieren cambios productivos; la UI React queda fuera del alcance.

## Context Reference

Leer [contexto multi-repo regenerado](../../context/multi-repo-context.md), [reglas backend](../../context/OPSXJ_BACKEND_RULES.md), [exploración](../../../Docs/Architecture/PreferenciasUsuario/Exploracion/2026-12-12-sidebar/README.md) y [prompt íntegro](../../../Docs/Architecture/PreferenciasUsuario/Prompts/PROMPT-BE-01-PREFERENCIAS-USUARIO-SIDEBAR.md).

Trazabilidad: [SCRUM-508](https://contasoftcompany.atlassian.net/browse/SCRUM-508), [PR coordinador #813](https://github.com/miguelurueta/DocuArchiCore/pull/813). Aplicar ERR-01..08, LEG-01..08 y DOC-01..08 enlazados en design.md. La documentación de implementación pertenece a Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/.

## Non-Goals

Preferencias ajenas, otras familias de configuración, recursos visuales, sincronización en vivo, cambios generales de autenticación, reparación de usuarios, tablas de catálogo, historial completo, DELETE e Idempotency-Key.
