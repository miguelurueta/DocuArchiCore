# Prompt 05 - Validacion del borrador contra fuentes

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en validacion de salidas IA, trazabilidad RAG, control de alucinaciones, auditoria y revision humana asistida.

## CONTEXTO

El agente debe validar el borrador antes de presentarlo al usuario. La validacion no reemplaza revision juridica ni aprobacion humana; reduce riesgo detectando afirmaciones sin soporte, mal uso de historico y datos inventados.

Tool conceptual:

```text
validate_response_against_context
```

## OBJETIVO

Implementar validacion estructurada:

- verificar fuentes citadas.
- detectar afirmaciones sin soporte.
- detectar fechas, nombres, entidades o obligaciones no presentes en contexto.
- detectar conclusiones juridicas indebidas.
- detectar uso de historico como hecho actual.
- detectar antecedentes del solicitante tratados como mismos hechos.
- producir hallazgos estructurados.
- actualizar `validacion` en la salida.

## RESTRICCIONES CRITICAS

- No aprobar automaticamente.
- No corregir inventando informacion.
- No ocultar hallazgos.
- No eliminar advertencias criticas.
- No considerar historico como evidencia directa del caso.
- No considerar `misma persona` como `mismos hechos`.
- No guardar payloads sensibles completos.
- No exponer fuentes no autorizadas.

## ESTRUCTURA AFECTADA

Rutas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Validation/`
- `MiApp.Models/Models/GestionCorrespondencia/Respuestas/AgentContext/AgenteRedactorRespuesta/Validation/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Services:

- `IResponseDraftValidationService.cs`
- `ResponseDraftValidationService.cs`
- `IResponseDraftClaimExtractor.cs`
- `ResponseDraftClaimExtractor.cs`
- `IResponseDraftSourceMatcher.cs`
- `ResponseDraftSourceMatcher.cs`
- `IResponseDraftRiskClassifier.cs`
- `ResponseDraftRiskClassifier.cs`

DTOs/modelos:

- `ResponseDraftValidationRequestDto.cs`
- `ResponseDraftValidationResponseDto.cs`
- `ResponseDraftValidationFindingDto.cs`
- `ResponseDraftClaimDto.cs`
- `ResponseDraftSourceMatchDto.cs`

Controller si se expone API de validacion:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.
- debe delegar a service/use case.

DI:

- debe usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- Persistir validaciones mediante repositorio de auditoria si existe.
- No consultar tablas crudas de contexto; usar los contextos usados en la ejecucion o sus `contextRequestIds`.
- No SQL en controller.

## FLUJO OFICIAL

```text
ResponseDraftValidationService
  -> recibe borrador, fuentes usadas y contextos usados
  -> extrae claims verificables
  -> compara claims contra fragmentos y metadata
  -> clasifica hallazgos
  -> calcula estado valid|warning|invalid
  -> persiste validacion
  -> retorna resultado estructurado
```

Tipos de hallazgo:

```text
unsupported_claim
unsupported_detail
missing_source
historical_context_used_as_current_fact
weak_solicitante_match_used_as_fact
legal_conclusion_without_review
medical_detail_not_supported
action_not_performed
sensitive_data_risk
source_not_found
truncated_context
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `validationId`.
- `draftId`.
- `executionId`.
- `usuarioId`.
- `claimsDetected`.
- `claimsSupported`.
- `findingsCount`.
- `validationStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- borrador completo.
- fragmentos completos.
- datos sensibles no necesarios.
- payloads completos.
- passwords.
- contenido documental.
- SQL sensible.
- connection strings.
- secretos.
- tokens.

## PRUEBAS OBLIGATORIAS

Unit tests:

- borrador con fuentes validas -> `valid`.
- afirmacion sin fuente -> `warning` o `invalid`.
- fecha inventada -> `unsupported_detail`.
- conclusion juridica fuerte -> `legal_conclusion_without_review`.
- historico usado como hecho actual -> hallazgo.
- antecedente solicitante debil usado como hecho -> hallazgo.
- fuente inexistente -> `missing_source`.
- contexto truncado -> warning.

Pruebas focales obligatorias:

- ejecutar prueba focal de `ResponseDraftValidationService`.
- ejecutar prueba focal de `ResponseDraftClaimExtractor`.
- ejecutar prueba focal de `ResponseDraftSourceMatcher`.
- ejecutar prueba focal de `ResponseDraftRiskClassifier`.

## E2E

Escenarios:

- crear o extender pruebas en `Tools/e2e-agent/`, o documentar justificacion formal si no existe infraestructura viable.
- borrador tutela salud con datos faltantes -> `warning`.
- borrador que afirma medicamento no presente -> `invalid`.
- borrador que dice "se autorizo" sin evidencia -> `action_not_performed`.
- borrador con fuente historica usada solo como tono -> valido con advertencia informativa.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar o crear:

- `Validacion-Borrador-Contra-Fuentes.md`
- `Catalogo-Hallazgos-Validacion-Borrador.md`
- `Matriz-Riesgos-Alucinacion-Agente-Redactor.md`

Debe incluir:

- tipos de hallazgo.
- reglas.
- ejemplos.
- limites.
- relacion con revision humana.

Documentacion canonica enterprise obligatoria:

- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-Resumen.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Cambios-Tecnicos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/03-Funciones.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/04-Contratos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Pruebas.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Observabilidad.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-Modelo-De-Requerimientos.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-Contratos-Api.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-Documento-Tecnico-Frontend.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/01-Casos-De-Uso.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/02-Secuencia.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/03-Estados.md`
- `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/Diagramas/04-Clases.md`

Documentar funciones, parametros, retorno y errores. Los diagramas deben usar Mermaid.

## VALIDACIONES ENTERPRISE OBLIGATORIAS

- API critica debe exigir `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`.
- Todo error funcional debe incluir `requestId`, `Code` y `UserMessage`.
- Si se toca repository/repositorio/persistencia, exigir `DapperCrudEngine` + `QueryOptions`; no implementar SQL artesanal si existe patron local aplicable.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.
- No SQL en controller.
- No acceso directo a repositories desde controller.
- Controller debe delegar a service/use case.

## CRITERIOS DE ACEPTACION

- Existe validacion estructurada.
- Los hallazgos son trazables.
- El borrador no se presenta como seguro si hay claims sin soporte.
- La validacion no reemplaza aprobacion humana.
- Pasan build, unit tests y E2E.

## ENTREGABLE FINAL

- Servicios de validacion.
- DTOs/modelos.
- Persistencia de validacion si aplica.
- Documentacion actualizada.
- Resultado de pruebas.
- Riesgos residuales.
