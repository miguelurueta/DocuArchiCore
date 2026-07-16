# Prompt 02 - Persistencia y SQL del contexto relacionado del solicitante

## ROL ESPERADO

Actua como arquitecto senior .NET/C# especialista en persistencia MySQL/MariaDB, Dapper, privacidad de datos personales, auditoria y read models para IA generativa.

## CONTEXTO

`SolicitanteRelatedContext` puede requerir un read model propio para resolver antecedentes sin consultar fuentes crudas pesadas en cada llamada online.

Documento base:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Diseno-Contexto-Solicitante-Respuestas-IA.md
```

Prefijo propuesto:

```text
ra_context_solicitante_
```

Tablas conceptuales:

```text
ra_context_solicitante_index
ra_context_solicitante_case_link
ra_context_solicitante_event
ra_context_solicitante_checkpoint
```

## OBJETIVO

Crear la persistencia del read model:

- identidad normalizada del solicitante.
- hashes de identificadores personales cuando aplique.
- enlaces a casos/radicados/respuestas.
- razones de relacion.
- niveles de confianza.
- auditoria operativa.
- checkpoints de indexacion.

Crear/actualizar:

```text
Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Sql/estructura-tablas-contexto-solicitante.sql
```

## RESTRICCIONES CRITICAS

- No guardar documento de identidad completo si solo se necesita para matching; preferir hash.
- No guardar correo completo si solo se necesita para matching; preferir hash.
- No guardar direccion completa si solo se necesita para matching; preferir hash.
- No guardar historia clinica, medicamentos ni datos sensibles completos.
- No guardar bytes.
- No guardar paths fisicos.
- No guardar URLs temporales.
- No guardar secretos, tokens, passwords ni connection strings.
- No guardar payloads completos con datos personales si basta resumen sanitizado.
- No introducir Entity Framework.
- No modificar tablas fuente salvo requerimiento explicito.

## ESTRUCTURA AFECTADA

Rutas canonicas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`
- `Docs/Architecture/GestionRespuesta/Respuestas/AgentContext/ContextoSolicitante/Sql/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Models:

- `MiApp.Models/Models/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/`

Repositories:

- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/ISolicitanteContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteContextIndexRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/ISolicitanteCaseLinkRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteCaseLinkRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/ISolicitanteContextEventRepository.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/Solicitantes/AgentContext/ContextoSolicitante/SolicitanteContextEventRepository.cs`

DI:

- `DocuArchi.Api/Infrastructure/DependencyInjection/SolicitanteRelatedContextServiceCollectionExtensions.cs`
- Program.cs debe limitarse a llamada de alto nivel: `builder.Services.Add<Modulo>(builder.Configuration)`.

Controller si se expone API administrativa:

- debe ubicarse bajo `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- debe usar `[ApiController]`.
- debe usar `[Authorize]`.
- debe retornar `AppResponses<T>`.
- debe documentarse con Swagger/OpenAPI.
- no debe contener SQL.
- no debe acceder directo a repositorios.

## REPOSITORIOS

- Usar `DapperCrudEngine` + `QueryOptions`.
- Toda consulta debe ser parametrizada.
- No introducir Entity Framework.
- No SQL en controller.
- Repositorios deben devolver datos minimizados.

## FLUJO OFICIAL

```text
Indexer / Service
  -> normaliza identidad del solicitante
  -> calcula solicitante_key no nullable
  -> calcula hashes de documento/correo/direccion cuando aplique
  -> upsert ra_context_solicitante_index
  -> upsert ra_context_solicitante_case_link
  -> insert ra_context_solicitante_event
  -> update ra_context_solicitante_checkpoint

API online
  -> lee read model
  -> aplica permisos y limites
  -> retorna antecedentes sanitizados
```

## OBSERVABILIDAD OBLIGATORIA

Logs:

- `requestId`.
- `usuarioId`.
- `defaultDbAlias`.
- `solicitanteKeyHash`.
- `caseKey`.
- `relationshipReason`.
- `confidence`.
- tabla afectada.
- filas afectadas.
- `durationMs`.
- `errorCode`.
- `metaStatus`.

No loguear:

- documento de identidad completo.
- correo completo.
- direccion completa.
- contenido documental.
- SQL sensible.
- tokens.
- passwords.
- connection strings.
- bytes.
- paths fisicos.
- URLs temporales.

## PRUEBAS OBLIGATORIAS

Repository/unit tests:

- upsert de solicitante index.
- upsert de case link.
- insercion de evento.
- checkpoint por proceso.
- consulta por hash de documento.
- consulta por id tercero.
- consulta por id remitente.
- consulta por confidence minima.
- no retorna datos personales completos cuando solo existe hash.
- no guarda bytes, paths ni URLs temporales.

Pruebas focales:

- repository index.
- repository case link.
- repository event.
- servicio de normalizacion/hashing.

## E2E

En `Tools/e2e-agent/`:

- dataset con solicitante exacto.
- persistir read model.
- consultar API.
- validar `ready`.
- validar que no se exponen datos sensibles completos.
- documentar justificacion formal si no existe infraestructura viable.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar documentacion tecnica existente por todo codigo documentado que se toque.

Crear/actualizar:

- `Persistencia-Contexto-Solicitante.md`
- `Sql/estructura-tablas-contexto-solicitante.sql`
- `Privacidad-Hashing-Contexto-Solicitante.md`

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

- Existe SQL MySQL/MariaDB para `ra_context_solicitante_*`.
- Se minimizan datos personales.
- Repositorios usan `DapperCrudEngine` + `QueryOptions`.
- No se guardan bytes, paths, URLs temporales ni secretos.
- Pasan build, unit tests, prueba focal y E2E.

## ENTREGABLE FINAL

- SQL creado/actualizado.
- Repositorios/modelos creados o ajustados.
- Resumen de indices.
- Resultado de pruebas.
- Documentacion actualizada.
- Riesgos residuales.
