# SCRUM-414 — Capacidades reales de expedientes

## Objetivo

Corregir el endpoint existente para que frontend reciba capacidades coherentes con los claims y el alcance efectivo del usuario autenticado.

## Resultado

El endpoint `GET /api/gestion-expedientes/capabilities` ahora proyecta capacidades desde el usuario autenticado y el alcance archivístico resuelto por backend. Ya no publica valores favorables fijos ni usa el valor ficticio `ORGANIGRAMA`.

## Repositorios revisados

| Repositorio | Alcance revisado | Cambios |
|---|---|---|
| DocuArchi.Api | Controller, registro de MVC, autorización y composición DI | Controller asíncrono y mapeo HTTP |
| MiApp.Services | Servicio de expedientes, usuario actual, permisos, política de alcance y errores | Proyección real, errores seguros y observabilidad |
| MiApp.DTOs | Contratos de expedientes y envoltura `AppResponses<T>` | Se elimina el valor predeterminado ficticio |
| MiApp.Repository | Repositorio de expedientes y dependencias de la política | Revisado; sin cambios |
| MiApp.Models | Modelos relacionados | Revisado; sin cambios |
| DocuArchiCore.Abstractions | Contratos transversales | Revisado; sin cambios |
| DocuArchiCore | Documentación, pruebas de contrato, integración y E2E | Actualizado |

## Regla implementada

| Campo | Fuente |
|---|---|
| `puedeConsultar` | `true`: el endpoint de consulta exige autenticación, sin permiso adicional |
| `puedeRelacionar` | `true`: el endpoint de relación exige autenticación, sin permiso adicional |
| `puedeCrear` | claim `perm=gd.exp.registrar` |
| `puedeEditar` | claim `perm=gd.exp.editar` o `perm=gd.manager.gestion` |
| `puedeVerInstrumentosGlobales` | claim `perm=gd.manager.gestion` |
| `scopeInstrumentos` | `IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias).ScopeEfectivo` |

## Documentación relacionada

Se corrigieron primero los contratos y funciones existentes de SCRUM-394:

- `SCRUM-394-seleccion-consulta-expediente/04-Funciones.md`
- `SCRUM-394-seleccion-consulta-expediente/05-Contratos-Api.md`

## Fuera de alcance

No se agregaron tablas, modelos, repositorios, parámetros HTTP ni reglas por expediente. No se cambió la emisión de JWT ni la asignación de permisos. Un JWT emitido antes de modificar permisos conserva sus claims hasta renovarse.

