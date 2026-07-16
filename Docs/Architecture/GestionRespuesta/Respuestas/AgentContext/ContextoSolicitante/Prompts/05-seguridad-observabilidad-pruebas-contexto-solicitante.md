# Prompt 05 - Seguridad, observabilidad, pruebas y E2E del contexto relacionado del solicitante

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en seguridad de datos personales, observabilidad, pruebas automatizadas, E2E y gobierno de APIs para IA.

## CONTEXTO

`SolicitanteRelatedContext` maneja datos personales y potencialmente sensibles. El valor del componente depende de entregar antecedentes utiles sin convertir coincidencias debiles en conclusiones y sin exponer informacion privada.

## OBJETIVO

Implementar y validar:

- seguridad y permisos.
- minimizacion de datos.
- mascaramiento/hashing.
- logs estructurados.
- metricas.
- unit tests.
- pruebas focales.
- E2E.
- documentacion de evidencia.

## RESTRICCIONES CRITICAS

- No usar datos sensibles reales en tests.
- No loguear documento completo, correo completo ni direccion completa.
- No loguear contenido documental.
- No exponer paths, bytes ni URLs temporales.
- No depender de servicios externos no controlados.
- No sleeps largos.
- No E2E fragil.
- No tratar coincidencias debiles como hechos.
- No afirmar duplicidad.

## ESTRUCTURA AFECTADA

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Servicios de seguridad:

- `ISolicitanteSensitiveDataSanitizer.cs`
- `SolicitanteSensitiveDataSanitizer.cs`
- `ISolicitanteContextPermissionService.cs`
- `SolicitanteContextPermissionService.cs`
- `ISolicitanteContextAuditService.cs`
- `SolicitanteContextAuditService.cs`

Tests:

- ubicar siguiendo convenciones existentes en `DocuArchiCore/tests`.
- crear pruebas focales por controller, service, matching, repository y sanitizacion.

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitanteRelatedContextServiceCollectionExtensions.cs`.
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

Controller:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.

## REPOSITORIOS

- Usar `DapperCrudEngine` + `QueryOptions`.
- Consultas parametrizadas.
- No introducir Entity Framework.
- No SQL en controller.
- No acceso directo a repositories desde controller.

## FLUJO OFICIAL

```text
Tests / E2E
  -> preparan dataset sintetico
  -> ejecutan indexacion si aplica
  -> llaman API
  -> validan contrato tool-calling
  -> validan relationshipReason/confidence
  -> validan advertencias
  -> validan seguridad y observabilidad
```

## OBSERVABILIDAD OBLIGATORIA

Campos:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `radicado`.
- `idTareaWf`.
- `idSolicitud`.
- `matchStrategy`.
- `matchConfidence`.
- `relatedCasesFound`.
- `relatedCasesReturned`.
- `weakMatchesCount`.
- `truncated`.
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

Metricas recomendadas:

- total requests.
- requests `ready`.
- requests `partial`.
- requests `empty`.
- fallos tecnicos.
- coincidencias por tipo de `relationshipReason`.
- coincidencias debiles retornadas.
- truncamientos por limite.

No loguear:

- documento de identidad completo.
- correo completo.
- direccion completa.
- datos de salud completos.
- contenido documental.
- SQL sensible.
- tokens.
- passwords.
- connection strings.
- bytes.
- paths fisicos.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Unit tests:

- controller.
- service.
- repository.
- indexing.
- matching.
- sanitizacion.
- permisos.

Casos minimos:

- `ready`.
- `partial`.
- `empty`.
- `failed`.
- documento exacto.
- id tercero exacto.
- id remitente exacto.
- correo exacto.
- nombre similar debil.
- nombre similar con documento distinto.
- request sin identificador suficiente.
- claim faltante.
- truncamiento por limites.
- sin bytes, paths ni URLs temporales.
- sin datos personales completos en logs.
- warnings cuando la coincidencia sea debil.

Pruebas de impacto:

- ejecutar `dotnet build`.
- ejecutar unit tests.
- ejecutar prueba focal por capa.

## E2E

Ruta:

```text
Tools/e2e-agent/
```

Escenarios:

1. Solicitante con antecedentes exactos:
   - retorna `ready`.
   - incluye `relationshipReason=documento_identidad_exact_match` o identificador fuerte equivalente.
   - incluye `confidence=alta`.

2. Solicitante sin antecedentes:
   - retorna `empty`.

3. Nombre similar con documento distinto:
   - retorna `partial` o candidato debil.
   - incluye warning.
   - no afirma duplicidad.

4. Truncamiento:
   - respeta `maxCasos`.
   - `limits.truncated=true`.

5. Seguridad:
   - sin documento completo.
   - sin correo completo.
   - sin direccion completa.
   - sin bytes, paths ni URLs temporales.

Si no existe infraestructura E2E viable, documentar justificacion formal en `05-Pruebas.md`.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `Seguridad-Privacidad-Contexto-Solicitante.md`
- `Observabilidad-Contexto-Solicitante.md`
- `Pruebas-E2E-Contexto-Solicitante.md`
- `Matriz-Riesgos-Contexto-Solicitante.md`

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

- Existe cobertura de seguridad y privacidad.
- Logs no exponen datos personales completos ni datos sensibles.
- E2E cubre coincidencia fuerte, vacio, coincidencia debil, truncamiento y seguridad.
- El contrato tool-calling es estable.
- Pasan build, unit tests, pruebas focales y E2E.

## ENTREGABLE FINAL

- Matriz de pruebas.
- Evidencia de ejecucion.
- Resultado de build.
- Resultado de E2E.
- Documentacion actualizada.
- Riesgos residuales.
