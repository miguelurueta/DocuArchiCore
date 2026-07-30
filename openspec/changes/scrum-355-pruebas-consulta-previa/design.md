## Context

- Jira issue key: SCRUM-355
- Jira summary: PRUEBAS-CONSULTA-PREVIA
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-355

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

# PROMPT ARQUITECTONICO - Backend Consulta Previa Radicado
# BE-07 - Pruebas, contrato, seguridad, observabilidad y deuda legacy

## ROL ESPERADO

Actua como arquitecto senior .NET, QA backend y responsable de calidad enterprise de DocuArchiCore. Implementa y verifica pruebas transversales para blindar Consulta Previa Radicado, garantizando que no se arrastre deuda tecnica WebForms ni contratos inseguros.

## CONTEXTO

Este prompt depende de:

```text
PROMPT-BE-01-ESTRUCTURA-CAMPOS-CONSULTA-PREVIA.md
PROMPT-BE-02-QUERY-RADICADOS-CONSULTA-PREVIA-APPTABLE.md
PROMPT-BE-03-DETALLE-RADICADO-CONSULTA-PREVIA.md
PROMPT-BE-04-DOCUMENTOS-RADICADO-CONSULTA-PREVIA.md
PROMPT-BE-05-COPIAR-DATOS-RADICADO-CONSULTA-PREVIA.md
PROMPT-BE-06-ANEXAR-EXPEDIENTE-RELACIONAR-RADICADOS.md
```

## OBJETIVO

Crear pruebas y documentacion de cierre para asegurar:

- contratos `AppResponses<T>`;
- seguridad y claims;
- controller delgado;
- repository parametrizado;
- DI modular;
- errores sanitizados;
- observabilidad minima;
- ausencia de deuda legacy productiva;
- compatibilidad frontend React.

## REGLA ANTI-DEUDA SERVICES

Las pruebas de arquitectura deben bloquear archivos `.cs` directamente en:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/
```

La estructura permitida es:

```text
MiApp.Services/Service/Radicacion/ConsultaPrevia/Core/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Estructura/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Query/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Detalle/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Documentos/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Errors/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Mapping/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Validation/
MiApp.Services/Service/Radicacion/ConsultaPrevia/Options/
```

`Core/` contiene la fachada/orquestador. La raiz solo puede contener subcarpetas.

## CASOS DE PRUEBA OBLIGATORIOS

### Controller

Validar que todo endpoint:

- usa `[ApiController]`;
- usa `[Authorize]`;
- retorna `ActionResult<AppResponses<T>>`;
- no inyecta repositories directos;
- resuelve `requestId`;
- delega a service;
- expone Swagger/OpenAPI.

### Service

Cubrir:

- validaciones funcionales;
- permisos;
- normalizacion de nombres;
- mapeo legacy -> canonico;
- errores funcionales;
- errores inesperados convertidos a respuesta sanitizada.

### Repository

Cubrir:

- usa `DapperCrudEngine + QueryOptions` cuando aplica;
- no concatena valores dinamicos;
- usa whitelist de campos permitidos;
- no acepta tabla/columna desde request;
- filtros y ordenamiento parametrizados;
- transacciones en mutaciones de relacion.

### Contrato

Cubrir `AppResponses<T>` para:

```text
ConsultaPreviaRadicadoEstructuraDto
ConsultaPreviaRadicadoQueryResponseDto
ConsultaPreviaRadicadoDetalleDto
ConsultaPreviaRadicadoDocumentosDto
ConsultaPreviaRadicadoCopiarDatosResponseDto
ConsultaPreviaRadicadoAnexarExpedienteResponseDto
ConsultaPreviaRadicadoRelacionResponseDto
```

### Deuda tecnica legacy

Agregar pruebas changed-only o de arquitectura que verifiquen ausencia en codigo productivo nuevo de:

```text
Panel_Val_Radicacion
GridView_val_radicacion
UpdatePanel
__doPostBack
FindControl
HiddenField
HtmlInputHidden
Button_consulta_val_radicacion
Button_Asignar_nuevo_radicado
Button_Asignar_relacionado_expediente
Button_Asignar_radicado_relacionado
CheckBox_val_remplaza
CheckBox_val_agrega
prevent(event,this)
prevent_scrol(event,this)
retorna_check_radicados_gred
```

Estos terminos pueden existir en documentacion y pruebas de deuda tecnica, pero no en codigo productivo moderno.

## OBSERVABILIDAD

Verificar logs/metadata con:

```text
requestId
usuarioId cuando este disponible
operationName
durationMs
errorCode
metaStatus
rowsCount cuando aplique
radicado hash o valor controlado segun politica del repo
```

Prohibido registrar:

```text
JWT
Authorization
passwords
connection strings
SQL sensible
rutas fisicas
contenido documental
payload completo con datos sensibles
```

## DOCUMENTACION TECNICA OBLIGATORIA

Crear o actualizar:

```text
Docs/Radicacion/ConsultaPrevia/Core/SCRUM-000-consulta-previa-radicado/
```

Archivos:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Documentar:

- funciones legacy fuente;
- deuda legacy evitada;
- endpoints modernos;
- DTOs;
- funciones de service/repository;
- errores funcionales;
- observabilidad;
- pruebas ejecutadas;
- impacto frontend;
- compatibilidad con `Panel_Val_Radicacion` a nivel funcional, no tecnico.

Los diagramas deben ser Mermaid o representacion renderizable.

## PRUEBAS E2E RECOMENDADAS

Si el entorno lo permite, cubrir flujo:

1. Obtener estructura.
2. Consultar con filtro por remitente o radicado.
3. Abrir detalle.
4. Obtener documentos.
5. Preparar copiar datos.
6. Relacionar con modo `agrega`.
7. Relacionar con modo `remplaza`.

Si E2E no aplica, dejar justificacion formal y evidencia de pruebas focales.

## CRITERIOS DE ACEPTACION

- Todos los endpoints tienen pruebas de contrato.
- No hay controller con repository directo.
- No hay SQL concatenado con valores dinamicos.
- No hay deuda WebForms en codigo productivo nuevo.
- Errores publicos incluyen `requestId`, `Code`, `UserMessage`, `metaStatus`.
- Documentacion tecnica esta completa.
- Swagger/OpenAPI documenta request, response y errores.
- Frontend React tiene contrato suficiente para workbench, filtros, tabla, detalle, documentos y acciones.

## RESTRICCIONES CRITICAS

- No cerrar el cambio sin pruebas de deuda legacy.
- No cerrar sin documentacion de contratos API.
- No omitir pruebas de DI modular.
- No relajar `[Authorize]`.
- No mezclar este prompt con nuevas funcionalidades.

## ENTREGABLE FINAL

Entregar:

- pruebas unitarias, controller, service, repository, contrato y DI;
- evidencia de build/test;
- documentacion tecnica;
- diagramas;
- reporte de deuda legacy evitada;
- resumen de riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-355-pruebas-consulta-previa.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | traceability-only satellite repos tracked in sync.md | OpenSpec strict, build, focal tests, E2E evidence review, documentation and architecture review pass |

## Implementation Decision

SCRUM-355 is a quality hardening ticket for Consulta Previa Radicado. It does not add new
runtime API behavior. The implementation scope is limited to the coordinator repository:

- focal architecture/contract tests in `tests/TramiteDiasVencimiento.Tests/`;
- technical closeout documentation in `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-355-pruebas-consulta-previa/`;
- OpenSpec requirements and review evidence.

Satellite repositories remain `traceability_only` because SCRUM-350 through SCRUM-354 already
merged the production API/DTO/model/service/repository code. If a focal test exposes a runtime
defect, the impacted satellite repo must be promoted to `implementation_required` before publish.
