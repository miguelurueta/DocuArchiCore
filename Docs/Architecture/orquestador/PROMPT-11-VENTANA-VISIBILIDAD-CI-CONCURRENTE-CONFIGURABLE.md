# PROMPT-11 - Ventana de visibilidad de CI configurable, concurrente y recuperable

## Rol esperado

Actua como arquitecto e implementador senior de PowerShell, GitHub Actions, GitHub CLI, OpenSpec y OPSXJ. Implementa una capacidad de contingencia para validar y fusionar PRs cuando GitHub Actions no puede ejecutarse en repositorios privados por limite de facturacion o capacidad.

El resultado debe ser configurable, seguro ante concurrencia, reanudable e idempotente. No se trata de convertir repositorios en publicos como comportamiento normal del producto.

## Contexto obligatorio

Lee antes de modificar:

- `Docs/Architecture/orquestador/PROMPT-08-PUBLISH-RESUME-Y-RECONCILIACION-REMOTA.md`
- `Docs/Architecture/orquestador/PROMPT-09-ARCHIVE-IDEMPOTENTE-EVIDENCIA-Y-METRICAS.md`
- `Docs/Architecture/orquestador/PROMPT-10-CI-MULTIREPO-MANIFEST-Y-FLUJO-INMUTABLE.md`
- `Tools/jira-open/opsxj.ps1`
- `Tools/jira-open/repo-visibility.ps1`
- `Tools/jira-open/test-opsxj-orchestrate-publish-flow.ps1`
- `Tools/jira-open/test-opsxj-orchestrate-archive-flow.ps1`
- `Tools/jira-open/test-opsxj-orchestration-state.ps1`
- `Tools/jira-open/test-repo-visibility.ps1`
- `Tools/jira-open/.jira-open.env.template` si existe y `openspec/context/config-catalog.json`
- `.github/workflows/multirepo-backend-build.yml`
- `.github/workflows/reusable-multirepo-backend-build.yml`

Hechos que deben conservarse:

1. `-TemporaryPublicRepos` ya existe, pero abre repositorios durante una llamada local y los cierra en `finally`.
2. Las ejecuciones de GitHub Actions son asincronas. Crear un PR no implica que los checks hayan iniciado, terminado ni validado el SHA vigente.
3. El workflow actual tiene concurrencia por `repositorio + PR/ref`, con `cancel-in-progress: true`. Esa proteccion cancela un run obsoleto de la misma PR, pero no serializa SCRUMs diferentes, procesos OPSXJ en equipos diferentes ni la visibilidad global de un repositorio.
4. `publish -AutoMerge` y la reanudacion de archive siguen rutas distintas de la ventana temporal actual. La implementacion debe cerrar esas discontinuidades sin convertir `-Resume` en una operacion mutante por defecto.
5. Hacer un repositorio privado publico expone codigo, historial y logs; volverlo privado no revoca copias o forks creados durante la ventana. Esta capacidad es de excepcion operativa y requiere aprobacion explicita.

## Problema a resolver

El flujo actual puede ocurrir asi:

```text
OPSXJ abre repositorios -> crea PR/archive PR -> GitHub agenda CI
       -> finally los deja privados -> CI inicia o reintenta despues y queda bloqueada
```

Ademas, dos flujos concurrentes pueden competir:

```text
SCRUM-A: PRIVATE -> PUBLIC -> CI-A pendiente
SCRUM-B:          PUBLIC -> CI-B pendiente
SCRUM-A: finaliza -> PRIVATE
SCRUM-B: CI aun requiere la ventana publica
```

No se permite resolver esto dejando repositorios publicos sin un propietario, plazo, evidencia, recuperacion y criterio de cierre.

## Objetivo

Implementar una **ventana de visibilidad gestionada** que:

1. Este deshabilitada por defecto.
2. Sea habilitable por configuracion y autorizable explicitamente por invocacion.
3. Abra solo los repositorios permitidos y realmente necesarios para la CI de PRs con implementacion.
4. Mantenga la visibilidad durante la validacion, el merge autorizado y, cuando corresponda, el archive PR.
5. Coordine procesos y SCRUMs concurrentes mediante leases por repositorio.
6. Restaure la visibilidad original solamente cuando el ultimo lease la libere.
7. Se recupere de timeout, caida del proceso, reintento, CI cancelada, fallo remoto o cambio manual de visibilidad.

## Configuracion obligatoria

Extender el mecanismo de configuracion existente (`.jira-open.env`, variables de entorno y `config-catalog.json`); no crear otro sistema de secretos ni versionar tokens.

Definir, validar y documentar como minimo:

```text
OPSXJ_CI_VISIBILITY_MODE=disabled|manual|managed
OPSXJ_CI_VISIBILITY_ALLOWED_REPOS=DocuArchiCore,DocuArchi.Api
OPSXJ_CI_VISIBILITY_MAX_CONCURRENT_SESSIONS=1
OPSXJ_CI_VISIBILITY_CI_WAIT_MINUTES=45
OPSXJ_CI_VISIBILITY_LEASE_MINUTES=60
OPSXJ_CI_VISIBILITY_REQUIRE_EXPLICIT_APPROVAL=true
OPSXJ_CI_VISIBILITY_AUTO_MERGE_DEFAULT=false
OPSXJ_CI_VISIBILITY_CONTROL_REPO=owner/opsxj-control-private
OPSXJ_CI_VISIBILITY_CONTROL_REF=main
OPSXJ_CI_VISIBILITY_CONTROL_PROVIDER=github_contents_cas
```

Reglas:

- `disabled` es el valor seguro por defecto: ningun comando puede cambiar visibilidad.
- `manual` solo informa estado, repos candidatos y comandos; no muta GitHub.
- `managed` permite el flujo gestionado, pero requiere la bandera explicita `-TemporaryPublicRepos` y una confirmacion no ambigua apta para `-NonInteractive`.
- La lista permitida es una allowlist. `sync.md` y argumentos CLI solo pueden reducirla; nunca agregar un repositorio fuera de ella.
- `maxConcurrentSessions` debe aceptar inicialmente `1`; si se habilita valor mayor, los leases por repositorio siguen siendo obligatorios.
- Timeouts, valores invalidos, lista vacia o repositorio desconocido bloquean antes de cambiar visibilidad.
- Las configuraciones no secretas deben aparecer en `config-catalog.json`; los tokens administrativos no se imprimen, no viajan a archivos versionados y no se agregan como secretos a un repositorio que pueda hacerse publico.
- `OPSXJ_CI_VISIBILITY_CONTROL_REPO` identifica un control-plane **privado y preaprovisionado**; no puede ser un repositorio de la allowlist que pueda volverse publico. Su ausencia, falta de acceso, visibilidad no privada o proveedor no soportado debe bloquear antes de `gh repo edit` con `OPSXJ_VISIBILITY_CONTROL_PLANE_REQUIRED`.
- Esta implementacion no crea repositorios de control ni intenta convertir un repo funcional en control-plane. Esa provision requiere autorizacion administrativa externa y se reporta como prerrequisito.

### Matriz obligatoria de compatibilidad y migracion

| Invocacion | Politica | Resultado obligatorio |
|---|---|---|
| Sin `-TemporaryPublicRepos` | cualquiera | Se preserva el flujo actual de `publish`, `publish -Resume`, `archive`, `status` y `-AutoMerge`. No se adquiere lease ni cambia visibilidad. |
| `-TemporaryPublicRepos` | `disabled` o configuracion ausente | Falla antes de mutar con `OPSXJ_CI_VISIBILITY_DISABLED` y explica la migracion. |
| `-TemporaryPublicRepos` | `manual` | Solo muestra candidatos, politica, prerequisitos y comandos; no llama `gh repo edit`, no adquiere lease y no cambia GitHub. |
| `-TemporaryPublicRepos -ConfirmVisibilityChange` | `managed` | Inicia o une una sesion gestionada, segun allowlist, control-plane y leases. |
| `managed` sin `-ConfirmVisibilityChange` | `managed` | Falla antes de mutar con `OPSXJ_VISIBILITY_EXPLICIT_APPROVAL_REQUIRED`. |

El anterior comportamiento legado de abrir y restaurar visibilidad dentro de la misma llamada es inseguro y se retira para `-TemporaryPublicRepos`. No conservar un fallback oculto para ese comportamiento ni afirmar compatibilidad para esa combinacion. Actualizar las pruebas que lo validaban como una migracion intencional y documentada.

## Arquitectura obligatoria de concurrencia

No usar un mutex, archivo temporal o variable de entorno local como unica coordinacion: no resuelve procesos distintos ni otro equipo.

Crear un registro remoto/durable de sesiones de visibilidad con actualizacion atomica u optimista verificable. El proveedor inicial es `github_contents_cas` sobre el control-plane configurado; una implementacion de otro proveedor requiere contrato, pruebas equivalentes y una configuracion explicita. No usar un issue, comentario, branch no protegida, archivo local o mutex local como mecanismo de exclusion. No continuar con un proveedor inexistente o con actualizaciones que no detecten conflicto de version.

El registro debe contener, como minimo:

```json
{
  "schemaVersion": 1,
  "sessionId": "<flowRunId>",
  "issueKey": "SCRUM-000",
  "owner": "<operador o identidad no secreta>",
  "state": "acquiring|active|waiting_ci|ready_to_merge|merging|restoring|completed|failed|expired|blocked",
  "createdAtUtc": "<ISO-8601>",
  "heartbeatAtUtc": "<ISO-8601>",
  "expiresAtUtc": "<ISO-8601>",
  "repositories": [
    {
      "name": "owner/repository",
      "originalVisibility": "private",
      "currentVisibility": "public",
      "leaseOwners": ["<flowRunId>"],
      "prs": [{ "url": "...", "headSha": "<40-hex>", "runIds": ["..."] }]
    }
  ]
}
```

Reglas de lease:

1. Capturar la visibilidad original solo al adquirir el primer lease de un repositorio.
2. Una segunda sesion puede compartir la ventana solo si la politica lo permite y se registra como lease independiente.
3. La restauracion ocurre exclusivamente cuando no queda ningun lease activo para ese repositorio.
4. Nunca asumir `private`: restaurar exactamente `originalVisibility` cuando sea soportada y segura.
5. Para adquirir varios repositorios, usar orden canonico y una operacion atomica o rollback verificable para evitar deadlocks.
6. Si GitHub reporta una visibilidad distinta a la esperada durante una sesion, marcar `blocked` y requerir recuperacion explicita; no sobrescribir un cambio humano silenciosamente.
7. Toda transicion debe ser idempotente y verificarse con lectura remota posterior.
8. Un proceso terminado no puede dejar un lease infinito: implementar heartbeat, vencimiento y comando de recuperacion. El mecanismo de recuperacion no puede depender exclusivamente del `finally` del proceso que fallo.
9. Solo se admite como baseline mutable `private`. Si el snapshot inicial es `public`, registrar la sesion como observacion sin intentar restaurar/cerrar esa visibilidad. Si es `internal` o un valor desconocido, bloquear antes de mutar con `OPSXJ_VISIBILITY_UNSUPPORTED_BASELINE`; no delegar ese caso al helper actual `public/private`.

## Flujo operativo requerido

La capacidad debe integrarse en publish y archive sin cambiar el comportamiento existente cuando esta deshabilitada:

```text
preflight de politica y autorizacion
  -> adquirir leases / registrar snapshot original
  -> abrir y verificar repos autorizados
  -> publicar o reconciliar PRs
  -> observar checks requeridos para el HEAD SHA actual
  -> esperar CI o devolver estado reanudable sin perder lease
  -> merge solo con -AutoMerge explicito y checks PASS
  -> procesar dependencias en orden y revalidar despues de cada merge relevante
  -> preparar / validar / fusionar archive cuando aplique
  -> verificar origin/main y Jira
  -> liberar leases y restaurar al ultimo propietario
```

Requisitos detallados:

- Separar consulta de mutacion: `orchestrate:status` y `publish -Resume` conservan estrictamente su contrato de solo lectura; no renuevan heartbeat, no adquieren leases, no cierran sesiones ni cambian visibilidad.
- Agregar comandos o banderas explicitas, documentados y con salida JSON. Incluir `opsxj:ci-visibility:status`, `opsxj:ci-visibility:heartbeat`, `opsxj:ci-visibility:recover`, `-WaitForCi`, `-VisibilitySessionId` y `-ConfirmVisibilityChange`, ajustando sus nombres solo si se conserva esa separacion semantica.
- `-VisibilitySessionId` es obligatorio para toda mutacion gestionada posterior a la creacion: heartbeat, espera de CI, auto-merge, `archive -Resume`, archive `-AutoMerge` y `-Finalize`. La sesion se guarda fuera del cambio OpenSpec activo, porque archive mueve `orchestration-state.json` y no puede perder la identidad de lease.
- Antes de los retornos tempranos de archive que detectan un archive existente o preparado, resolver y validar `-VisibilitySessionId`; solo despues ejecutar `Invoke-PreparedArchiveResume`. De este modo archive reanudable mantiene/adquiere su lease y no vuelve a cerrar antes de su CI.
- `-WaitForCi` debe consultar PR/checks por el SHA actual. Un check `cancelled`, `missing`, `pending`, `failed` o `skipped` no aplicable bloquea merge.
- El cierre no puede iniciar mientras haya una CI valida pendiente, una dependencia que obliga revalidacion o un archive PR requerido por la misma sesion.
- Si CI falla, no hacer merge y liberar solo el lease de esa sesion; el repositorio permanece publico solo si otro lease activo lo requiere.
- Una sesion vencida debe impedir merge. Recuperacion debe verificar PRs/CI/visibilidad antes de cerrar.
- Aplicar limite global configurable para builds pesados o ventanas activas; la concurrencia YAML por PR no reemplaza ese scheduler.
- No abrir repositorios `traceability_only`, `no_code_change`, fuera de allowlist o sin una necesidad de CI demostrable.
- La decision de auto-merge permanece apagada por defecto. Aun con modo `managed`, fusionar exige `-AutoMerge` y checks requeridos PASS.
- Conservar sin cambios el grupo de concurrencia actual de GitHub Actions (`repositorio + PR/ref`, `cancel-in-progress: true`). No reemplazarlo por un grupo global de sesion: el scheduler de leases opera en OPSXJ y no debe cancelar CI de otra PR independiente.

## Limites de seguridad

- No convertir automaticamente repositorios a publicos desde `orchestrate:new`.
- No habilitar visibilidad administrada por deteccion heuristica de errores de billing. La activacion requiere politica y autorizacion explicita.
- No ejecutar el cambio con un token administrativo almacenado como secreto en un repositorio que podria volverse publico. El control-plane debe permanecer privado y con permisos minimos.
- No modificar reglas de proteccion, push rulesets, colaboradores, forks, configuracion de Actions o secretos de GitHub como parte de este cambio.
- No hacer push directo a `main`, force push, reset, clean, restore, stash ni checkout destructivo.
- No registrar tokens, passwords, URLs firmadas, cabeceras Authorization, SQL, stack traces, paths locales sensibles ni contenido de `.jira-open.env`.
- Documentar como riesgo residual que hacer publico un repositorio puede tener efectos irreversibles fuera del control de OPSXJ.

## Pruebas obligatorias

Extender las suites PowerShell existentes y crear pruebas focales nuevas. Usar dobles de GitHub/`gh` y reloj controlable; no alterar visibilidad real durante las pruebas automatizadas.

1. Modo por defecto `disabled` bloquea cualquier mutacion de visibilidad.
2. `manual` no llama `gh repo edit` y entrega candidatos filtrados por allowlist.
3. `managed` sin bandera de autorizacion falla antes de abrir repositorios.
4. Un repo de `sync.md` fuera de allowlist bloquea; uno `traceability_only` no se abre.
5. Una sesion abre, registra snapshot, espera CI del SHA correcto y restaura el estado original tras merge/archive exitoso.
6. CI pendiente conserva lease y devuelve estado reanudable; no ejecuta el cierre temprano actual.
7. CI fallida, cancelada, ausente o de SHA obsoleto no hace merge y aplica cierre correcto.
8. Dos SCRUMs sobre el mismo repo no permiten que el primero cierre mientras el segundo conserve lease.
9. Dos procesos intentan adquirir los mismos repositorios en orden inverso y no generan deadlock ni doble cambio de visibilidad.
10. Interrupcion despues de abrir, antes de merge y durante restauracion: `recover` es idempotente, valida estado remoto y no cierra un lease ajeno.
11. Un cambio manual remoto de visibilidad marca la sesion como `blocked`; no la pisa silenciosamente.
12. Un push nuevo cancela el run anterior: solo checks PASS del nuevo HEAD SHA habilitan `-AutoMerge`.
13. Limite global de sesiones/builds rechaza o deja esperando la sesion adicional con siguiente accion estructurada.
14. Se preserva el comportamiento de `publish`, `publish -Resume`, `archive`, `archive -Resume`, `status` y `-AutoMerge` cuando la capacidad esta deshabilitada.
15. Ejecutar y mantener verdes las suites existentes de publish, archive, estado, CI validation, config catalog, repository visibility y tooling governance.
16. Reemplazar la asercion heredada que esperaba `public` y luego `private` dentro de un mismo `orchestrate:publish -TemporaryPublicRepos`: con politica ausente/`disabled` debe verificar `OPSXJ_CI_VISIBILITY_DISABLED`; con `managed` debe verificar que CI pendiente conserva el lease y que solo el ultimo lease restaura el baseline.
17. `archive -Resume`, archive `-AutoMerge` y `-Finalize` con sesion gestionada deben probar que consultan el lease antes del retorno temprano por archive existente/preparado y que no restauran hasta la verificacion remota/Jira o liberacion por fallo.
18. El control-plane ausente, no privado, no autorizado o con conflicto compare-and-swap debe fallar sin llamar `gh repo edit`; una sesion publica inicial o baseline `internal` debe seguir las reglas de baseline definidas.

## Documentacion tecnica obligatoria

Crear o actualizar `Docs/Architecture/orquestador/Core/SCRUM-[ID]-ventana-visibilidad-ci-configurable/` con:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `04-Funciones.md`
- `05-Pruebas.md`
- `05-Contratos-Api.md` indicando `no_aplica` para API de negocio y documentando CLI/JSON
- `06-Documento-Tecnico-Frontend.md` indicando `no_aplica`
- `07-Observabilidad.md`
- `09-Riesgos-Y-Compatibilidad.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Documentar: modos de configuracion, allowlist, contrato de sesion/lease, estados, ownership, timeout, recuperacion, tratamiento de CI cancelada, semantica de concurrencia, comandos operativos, permisos de GitHub necesarios y riesgos de visibilidad publica.

Actualizar `Tools/jira-open/README.md`, el catalogo de configuracion y las ayudas CLI con ejemplos de modo seguro y modo gestionado. Explicar que el comando es de contingencia y que el mecanismo preferido sigue siendo restaurar capacidad de CI privada o usar runners self-hosted.

La ruta enterprise equivalente es `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`. Para este cambio, `Dominio/Componente` corresponde a `Architecture/orquestador`. Por ser una actualizacion/FIX de tooling, debe **ubicar documentacion existente** y **actualizar documentacion existente** de OPSXJ antes de crear documentos nuevos; si no se encuentra una ruta tecnica aplicable, debe **solicitar ruta al usuario** antes de inventar una ubicacion alternativa.

Documentar para cada funcion o comando publico creado/modificado: proposito, parametros, retorno/salida JSON, efectos mutantes, errores, estados, idempotencia y siguiente accion.

## OBSERVABILIDAD Y SANITIZACION

Todos los eventos estructurados de la ventana y sus transiciones deben incluir, cuando exista: `requestId` o `flowRunId`, `usuarioId` u operador, `durationMs`, `errorCode`, `metaStatus`, `sessionId`, repositorio, visibilidad anterior/actual, PR, SHA, runId y causa de bloqueo. La salida JSON debe permitir distinguir espera, lease compartido, restauracion, expiracion, recuperacion y bloqueo manual.

Nunca registrar tokens, passwords, connection strings, URLs firmadas, cabeceras Authorization, contenido documental, SQL sensible, rutas privadas, stack traces ni `ex.Message` crudo. Los mensajes operativos deben ser sanitizados y no revelar datos de configuracion local.

## CONTEXTO Y LIMITES DE CAPA

Este cambio solo opera `Tools/jira-open`, configuracion OPSXJ, OpenSpec, GitHub Actions, GitHub PR y Jira. No crear ni modificar API publica, controllers, DTOs, modelos, tablas, migraciones ni repositories de negocio.

Si una necesidad futura requiere API/controller, debe abrirse en un cambio independiente y usar la ruta canonica `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`, `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI y el patron `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y `Sanitizacion`. Los errores o metadata funcional deben incluir `requestId` y `UserMessage`; no ex.Message crudo hacia frontend, SQL, secretos, rutas internas ni stack trace. El controller cumple: No SQL, no acceso directo a repositorios y delegar a service/use case.

Si en el futuro se requiere DI para una API, debe estar en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`; `Program.cs` conserva solo la llamada de alto nivel `builder.Services.Add<Modulo>(builder.Configuration)`. Para este cambio de tooling, DI de negocio no aplica.

Si excepcionalmente se modifica un repository, usar exclusivamente `DapperCrudEngine + QueryOptions`, SQL parametrizado y allowlists existentes; no usar Entity Framework ni SQL concatenado. Esta excepcion debe justificarse en el cambio OpenSpec y contar con pruebas focales.

## RESTRICCIONES CRITICAS

- No hacer push directo a `main`, force push, reset, clean, restore, stash ni checkout destructivo.
- No cambiar visibilidad sin politica `managed`, allowlist, autorizacion explicita y registro durable de lease.
- No permitir que la concurrencia local, GitHub Actions o una CI cancelada sea tratada como evidencia de merge.
- No cerrar un repositorio mientras otro lease activo lo requiere; no restaurar una visibilidad distinta a su snapshot confirmado sin recuperacion autorizada.
- No agregar un token de administracion a workflows o secretos de un repositorio que pueda hacerse publico.
- No debilitar branch protections, push rulesets, secretos, permisos, revisiones requeridas ni checks obligatorios.
- No reemplazar la solucion de capacidad privada por visibilidad publica como comportamiento por defecto.

## CRITERIOS DE ACEPTACION

- La capacidad queda `disabled` por defecto, es configurable por entorno y requiere autorizacion explicita por SCRUM.
- Dos ejecuciones concurrentes sobre el mismo repo no pueden cerrar prematuramente la ventana ni perder el estado original.
- Solo checks requeridos `PASS` del HEAD SHA vigente habilitan un merge con `-AutoMerge` explicito.
- La espera, fallo, cancelacion, expiracion, reintento y recuperacion son reanudables, auditables e idempotentes.
- Ningun repo fuera de allowlist, `traceability_only` o sin CI requerida cambia de visibilidad.
- La suite OPSXJ existente y las pruebas nuevas de unidad/focales segun impacto pasan sin alterar visibilidad real.
- No se crean APIs ni repositories de negocio; API, DI, contract y E2E de negocio se marcan `no_aplica` con esta justificacion tecnica.

Ejecutar y reportar `build`, pruebas `unit` y pruebas `focal` segun impacto, ademas de contract/DI/repository/E2E cuando apliquen. Como es tooling end-to-end, antes de ejecutar cualquier E2E se debe correr `npm.cmd --prefix Tools/e2e-agent run e2e:inventory` o registrar una exploracion E2E equivalente. La E2E funcional de negocio en `Tools/e2e-agent/` es `no_aplica` para el cambio de orquestacion, pero la decision y su evidencia deben quedar documentadas.

## ENTREGABLE FINAL

Entregar:

1. El contrato versionado de configuracion y de sesion/lease.
2. Diagrama de estados y secuencia concurrente de dos SCRUMs sobre el mismo repositorio.
3. Archivos modificados y razon de cada uno.
4. Comandos exactos para `disabled`, `manual`, `managed`, seguimiento, reanudacion y recuperacion.
5. Resultados de todas las pruebas focales y de la suite OPSXJ relevante.
6. Evidencia de que no se abren repos fuera de allowlist ni se restaura antes de que el ultimo lease termine.
7. Riesgos residuales y prerrequisitos administrativos de GitHub que no puedan resolverse desde codigo.
