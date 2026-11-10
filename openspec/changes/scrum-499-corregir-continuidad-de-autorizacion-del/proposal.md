## Why

SCRUM-499 corrige la continuidad entre Terminar por Gestión y Preparación. El destino de terminación se calcula desde el responsable `ID_REMIT_DEST_INT`, pero Preparación prioriza al propietario registrado del alta. Una entrega válida A -> B puede dejar a B sin acceso.

## What Changes

- Alinear la autorización de Preparación con el responsable operativo y su asignación Workflow vigente.
- Inicializar responsable y propietario de nuevas respuestas con el destinatario validado; conservar al autor del alta en auditoría, permiso, identidad activa/habilitada, empresa, área y pertenencia respuesta/radicado/tarea/ruta.
- Proyectar IdPropietario desde ID_REMIT_DEST_INT y conservarlo en la huella con el contenido del responsable; mantener estructura v1 y consulta sin escrituras, lectores, DI modular y contrato de errores existentes.
- Añadir pruebas focales y HTTP serializado en Production; enlazar las E2E existentes SCRUM-418/421 y SCRUM-472 para E2E-01..05 con tres actores, reutilizando fixtures y arranque Production de SCRUM-485.
- Comprobar y reutilizar primero MySQL/almacenamiento aislados existentes mediante overrides; provisionar solo faltantes. Docker no es requisito de los arneses encontrados.
- Registrar documentación y evidencia propias de SCRUM-499, enlazadas con SCRUM-418 y SCRUM-472.

## Capabilities

### New Capabilities
- jira-scrum-499: Continuidad de autorización entre entrega gestionada y preparación de respuesta.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-499
- Código: MiApp.Services (autorización y referencia operativa); DocuArchi.Api (claims y composición modular).
- DocuArchiCore: OpenSpec, pruebas, arnés E2E y documentación.
- MiApp.Repository: RegistroSolicitudRespuestaBuilder inicializa propietario con el destinatario; PreparacionRespuestaRepository.Contexto obtiene IdResponsable e IdPropietario de ID_REMIT_DEST_INT. MiApp.Models y MiApp.DTOs: contexto sin cambios productivos.
- Sin cambio React, endpoints, contrato JSON público, terminación, conectores, formalización, firma ni envío.
- Decisiones D-01..08: [refinement.md](refinement.md); contrato verificable: [spec](specs/jira-scrum-499/spec.md).
- Contexto: openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md.
- Normas: Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08) y Skills/backend-architecture-review-skill-draft.md.

Implementación y evidencia local en la rama SCRUM-499; el refinamiento no constituye aprobación de publicación. El seguimiento vigente está en tasks.md y architecture-review.json.
