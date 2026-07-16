# Prompt 01 - Diseno base y contratos del contexto relacionado del solicitante

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especializado en DocuArchiCore, Gestion de Correspondencia, privacidad de datos personales, RAG gobernado, tool-calling y APIs enterprise.

Debes implementar solo la base contractual del componente `SolicitanteRelatedContext`. El componente entrega antecedentes trazables asociados al mismo solicitante, pero no decide duplicidad, no concluye hechos y no redacta respuestas.

## CONTEXTO

Documento de referencia obligatorio:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Diseno-Contexto-Solicitante-Respuestas-IA.md
```

El componente complementa:

```text
SolicitudDocumentalContext
  -> evidencia de la solicitud actual

RespuestaHistoricalContext
  -> memoria historica institucional por tramite/similitud

SolicitanteRelatedContext
  -> antecedentes asociados al mismo solicitante
```

Regla funcional central:

```text
misma persona != mismos hechos
```

## OBJETIVO

Crear la base contractual de `SolicitanteRelatedContext`:

- DTOs request/response.
- controller.
- service.
- contratos de antecedentes relacionados.
- estados del contexto.
- razones de relacion.
- niveles de confianza.
- limites y advertencias.
- DI modular.
- Swagger/OpenAPI.

Endpoint oficial:

```http
POST api/GestionCorrespondencia/solicitantes/contexto-relacionado
```

Tool name:

```text
get_solicitante_related_context
```

## RESTRICCIONES CRITICAS

- No concluir duplicidad automaticamente.
- No afirmar que dos casos tienen los mismos hechos solo por compartir solicitante.
- No redactar respuestas.
- No modificar estado del tramite.
- No ejecutar acciones transaccionales.
- No exponer documento de identidad completo salvo politica explicita.
- No exponer correo, direccion o datos sensibles completos en logs.
- No devolver documentos completos.
- No devolver bytes.
- No devolver paths fisicos.
- No devolver URLs temporales.
- No consultar documentos fisicos en el request online.
- No usar nombre libre como llave fuerte unica.
- No introducir Entity Framework.
- No agregar dependencias nuevas sin justificacion documentada.

## ESTRUCTURA AFECTADA

Rutas canonicas enterprise:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Tools/e2e-agent/`

Para este cambio:

- `<Dominio>`: `GestionCorrespondencia`
- `<Componente>`: `Solicitantes/AgentContext/ContextoSolicitante`
- `<Modulo>`: `SolicitanteRelatedContext`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Controller:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextController.cs`

DTOs:

- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextRequestDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextResponseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteIdentityDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedCaseDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedSourceDto.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextLimitsDto.cs`

Services:

- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/ISolicitanteRelatedContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteRelatedContextService.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/ISolicitanteIdentityNormalizer.cs`
- `MiApp.Services/Service/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteIdentityNormalizer.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitanteRelatedContextServiceCollectionExtensions.cs`
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

## REPOSITORIOS

- No acceder a repositorios desde controller.
- No SQL en controller.
- Si se crea repositorio, usar `DapperCrudEngine` + `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- Repository debe devolver modelos acotados, no datos personales completos innecesarios.

## FLUJO OFICIAL

```text
SolicitanteRelatedContextController
  -> valida [Authorize]
  -> valida claims defaulalias/usuarioid
  -> valida request
  -> SolicitanteRelatedContextService
     -> normaliza identidad del solicitante
     -> valida identificadores fuertes o combinacion suficiente
     -> consulta read model/fuentes autorizadas
     -> calcula relationshipReason y confidence
     -> aplica limites
     -> sanitiza respuesta
     -> retorna contexto para tool-calling
  -> AppResponses<SolicitanteRelatedContextResponseDto>
```

Controller:

- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.
- debe delegar a service/use case.

Contrato response debe incluir:

- `contextStatus`: `ready`, `partial`, `empty`, `failed`.
- `requestId`.
- `solicitante.matchConfidence`.
- `relatedCases[]`.
- `relatedCases[].relationshipReason`.
- `relatedCases[].confidence`.
- `relatedCases[].sources`.
- `warnings`.
- `limits`.

## OBSERVABILIDAD OBLIGATORIA

Logs estructurados:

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
- `contextStatus`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- documento de identidad completo.
- correo completo.
- direccion completa.
- contenido documental.
- datos sensibles de salud.
- tokens.
- passwords.
- connection strings.
- SQL sensible.
- bytes.
- paths fisicos.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Unit tests controller:

- claim `defaulalias` faltante.
- claim `usuarioid` faltante.
- request sin identificador suficiente.
- request valido retorna `ready`.
- sin antecedentes retorna `empty`.
- coincidencias debiles retornan `partial`.
- error service retorna error sanitizado.

Unit tests service:

- documento exacto -> `confidence=alta`.
- id tercero exacto -> `confidence=alta`.
- id remitente exacto -> `confidence=alta`.
- correo exacto -> `confidence=media|alta` segun regla configurada.
- nombre sin identificador fuerte -> candidato debil o validacion.
- nombre similar con documento distinto -> warning.
- siempre retorna arrays vacios, no null.
- no devuelve paths, bytes ni URLs temporales.

Pruebas focales:

- controller.
- service.
- normalizador de identidad.
- calculador de confianza.

## E2E

Crear o extender en:

```text
Tools/e2e-agent/
```

Escenarios:

- solicitante con antecedentes exactos.
- solicitante sin antecedentes.
- solicitante con nombre similar pero documento distinto.
- antecedentes truncados por limite.
- validacion de contrato tool-calling.
- seguridad sin datos sensibles completos, bytes, paths ni URLs temporales.

Si no existe infraestructura viable, documentar justificacion formal.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque. Si no existe documentacion canonica, crearla en:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/
```

Crear/actualizar:

- `API-Contexto-Relacionado-Solicitante.md`
- `Contrato-Contexto-Relacionado-Solicitante.md`
- `Gobierno-Datos-Personales-Contexto-Solicitante.md`
- `Pruebas-E2E-Contexto-Solicitante.md`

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

- Existe contrato API para `POST api/GestionCorrespondencia/solicitantes/contexto-relacionado`.
- Cada antecedente incluye `relationshipReason` y `confidence`.
- El contrato advierte que antecedentes no prueban los hechos actuales.
- No se exponen datos sensibles fuera de limites.
- No se exponen bytes, paths ni URLs temporales.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- Archivos creados/modificados.
- Contrato request/response.
- Reglas de matching implementadas.
- Resultado de build.
- Resultado de pruebas.
- Ruta de documentacion.
- Riesgos residuales.
