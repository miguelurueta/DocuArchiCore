# Entrega local obligatoria de OPSXJ

Clave Jira: [SCRUM-497](https://contasoftcompany.atlassian.net/browse/SCRUM-497), creada en backlog durante la publicación. El marcador documental inicial se sustituyó conservando los reportes originales y el [mapa de identidad](Evidencias/Historial/cambio-de-identidad.json). Esta mejora no reabre SCRUM-490.

Cambio spec-driven: [propuesta](../../../../../openspec/changes/archive/2026-11-09-scrum-497-entrega-local-obligatoria-opsxj/proposal.md), [diseño](../../../../../openspec/changes/archive/2026-11-09-scrum-497-entrega-local-obligatoria-opsxj/design.md), [requisitos](../../../../../openspec/changes/archive/2026-11-09-scrum-497-entrega-local-obligatoria-opsxj/specs/opsxj-local-delivery/spec.md) y [tareas](../../../../../openspec/changes/archive/2026-11-09-scrum-497-entrega-local-obligatoria-opsxj/tasks.md).

Documentación previa: [reconstrucción e integración](../../06-Exploracion-CI-Remoto-Garantia-Reconstruccion-Local.md), [estado persistido](../SCRUM-369-estado-persistido/01-Resumen.md) y [entrega SCRUM-490](../../../../Radicacion/Tramite/Core/SCRUM-490-contexto-documental-workbench/10-Entrega-Backend-Y-Publicacion.md). Esas evidencias describen ejecuciones históricas; no se reemplazan con los resultados de este cambio.

## Alcance inspeccionado

Solo DocuArchiCore: `Tools/jira-open/local-delivery.cjs`, `opsxj.ps1`, `api-run.ps1`, `package.json` y sus pruebas. El catálogo es contexto operativo. No se modifica código C# ni contratos HTTP de repositorios hermanos. LEG-01..08 y ERR-01..08 son no aplicables a este alcance CLI; no se declara una revisión de métodos C# o respuestas HTTP. La validación documental Roslyn DOC-01..08 no se adopta como certificación de estos símbolos PowerShell/Node. La evidencia local contrasta funciones existentes, requisitos, pruebas y enlaces.

## Comportamiento

El comando habitual activa la política automáticamente:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

`New-RequiredLocalDeliveryPolicy` registra `localDelivery.policy=required`, checkpoints pendientes y una vinculación privada con el checkout principal. No crea worktrees ni actualiza satélites durante `new`. Reintentar no reescribe un estado existente. Una copia aislada no hereda la vinculación privada del destino habitual.

Antes de las pruebas con frontend, comprometer el snapshot de desarrollo de cada repositorio de implementación y ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:local-delivery -- SCRUM-XXX -Stage development -NonInteractive
```

El motor consulta las ramas del cambio en los repositorios habituales, incluidos los commits compartidos por worktrees Git gestionados. Una clonación independiente no comparte sus objetos/ramas con el destino: se debe hacer disponible allí el snapshot comprometido antes de entregar; no se infiere un snapshot desde archivos sueltos o main mutable. Los destinos de desarrollo usan ramas `local-delivery/<issue>` para evitar ocupar la rama del worktree fuente. Los repositorios de dependencia utilizan las versiones resueltas o su base local declarada.

Arranque gestionado:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -IssueKey SCRUM-XXX -KeepRunning -NoBrowser
```

`api-run` verifica el recibo antes de crear el proceso. Si solo hay un cambio activo que adopta la política puede resolverlo; con varios exige la clave. Un recibo ausente u obsoleto devuelve error sin arrancar. El arranque gestionado ejecuta `dotnet run --project` sobre el proyecto habitual, que vuelve a compilar. Esta protección no intercepta Visual Studio, `dotnet` manual, IIS ni procesos ya iniciados por otras herramientas.

Después de integrar los PR, el cierre orquestado ejecuta automáticamente la entrega final. También puede anticiparse/reanudarse:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:local-delivery -- SCRUM-XXX -Stage final -NonInteractive
```

Final exige `build-manifest.json`, todos los repositorios `requiredForBackendBuild`, remotos autorizados, pertenencia de los commits a la base remota y compilación real. El coordinador puede incluir el commit de archivo si solo difiere del snapshot funcional en Docs, openspec/changes u openspec/specs. Un cambio funcional posterior requiere conciliar el manifiesto y repetir la validación; no se retrocede una base divergente.

## Conservación y recuperación

`prepare` calcula la combinación de índice y árbol antes de mutar cualquier checkout. Preserva cambios preparados y no preparados por separado, configuraciones y archivos nuevos. Si un contenido coincide con un destino o una versión histórica integrada, acredita su absorción y conserva las correcciones posteriores. Conflictos y colisiones incompatibles impiden iniciar las mutaciones del árbol.

Los respaldos y journals quedan en `git-common-dir/opsxj/local-delivery`, fuera de la evidencia pública. Contienen archivos y patches potencialmente sensibles: no se deben adjuntar a Jira ni publicar. Cada repositorio conserva una rama `opsxj-backup/...` y un stash identificado cuando tenía cambios. No se eliminan automáticamente después del éxito.

Fases por repositorio: `planned`, `backup_pending`, `updating`, `restoring`, `restored`; journal global `verified` después de compilar y comprobar nuevamente el contenido. Un reintento reutiliza las fases y respaldos. Ante una edición concurrente durante una conciliación incompleta, no sobrescribirla ni eliminar el journal: resolver el estado utilizando los respaldos y volver a ejecutar el checkpoint. Si la restauración ya terminó y falló la compilación, se pueden corregir los archivos y reintentar: el motor conserva el journal anterior y prepara respaldos de la nueva entrada. El flujo conserva los avances ya realizados; no promete una transacción Git distribuida.

El bloqueo por workspace impide dos entregas concurrentes. Se recupera un bloqueo cuyo PID se acredita inexistente. Un bloqueo corrupto o con un propietario que no puede identificarse requiere inspección antes de eliminarlo: no se trata como autorización para ignorar concurrencia.

El bloqueo general por issue se almacena en git-common-dir/opsxj/locks y usa exclusión del sistema operativo. Así no interfiere con stash/checkout y un archivo residual sin un handle activo no impide reanudar.

Los recibos quedan ligados al catálogo, herramientas, ramas, commits, archivos efectivos y entradas del índice. Cambiar código, archivos nuevos relevantes, referencias o herramientas invalida la verificación. La compilación fuerza `SatelliteRoot=..`, evalúa las referencias con MSBuild y rechaza proyectos ajenos al catálogo. Los logs de build permanecen privados. Un build fallido conserva el trabajo y permite reintentar.

## Cierre y estados

`Complete-OrchestratedArchiveAfterRemoteVerification` exige: integración remota verificada, entrega final, conciliación de recursos propios y después finalización de Jira. Un pendiente devuelve código no cero y `local_delivery_pending`; nunca `completed`. `jira-done` aplica la comprobación final a cambios orquestados. El comando legacy `archive` redirige los cambios orquestados a `orchestrate:archive` para evitar omitir ese control.

`orchestrate:status` distingue checks remotos y entrega local, sin modificar checkouts. Mantiene la prioridad de tareas/PR pendientes en la acción recomendada. `publish -Resume` conserva su operación de consulta; no materializa repositorios.

## Responsabilidades reales

```mermaid
flowchart TD
    code_new["Invoke-OrchestrateNew [code]"] --> code_policy["New-RequiredLocalDeliveryPolicy [code]"]
    code_checkpoint["Invoke-LocalDeliveryCheckpoint [code]"] --> code_deliver["deliver [code]"]
    code_deliver --> code_prepare["prepare / applyEntry [code]"]
    code_prepare --> external_git["Git de los checkouts habituales [external]"]
    code_deliver --> external_build["MSBuild / dotnet build [external]"]
    code_deliver --> code_verify["verify [code]"]
    code_close["Complete-OrchestratedArchiveAfterRemoteVerification [code]"] --> code_checkpoint
    code_verify --> concept_verified["Entrega verificada [concept]"]
    concept_verified --> external_jira["Jira: cierre después de conciliar [external]"]
    code_api_run["api-run.ps1 [code]"] -->|"CLI / proyecto efectivo"| code_api_check["apiCheck [code]"]
    code_api_check --> concept_api_project["Proyecto API habitual [concept]"]
```

Git, MSBuild y Jira son dependencias externas del tooling; entrega verificada es un estado conceptual respaldado por el recibo. El diagrama describe el flujo de entrega y cierre, no una E2E de APIs de negocio.

| Símbolo | Archivo | Entrada y retorno | Responsabilidad |
|---|---|---|---|
| `New-RequiredLocalDeliveryPolicy` | opsxj.ps1 | RepoRoot → objeto de política | Vincular el destino principal y registrar la obligación. |
| `Invoke-LocalDeliveryCheckpoint` | opsxj.ps1 | repositorio, issue, etapa y operación → resultado o error | Adaptar CLI y aplicar el bloqueo compartido. |
| `context` / `request` | local-delivery.cjs | raíz/issue/etapa → contexto y vector de destinos | Validar catálogo, identidad, rutas, fuentes y remotos. |
| `assertUnchangedGitlinks` | local-delivery.cjs | repositorio y commit destino → éxito sin retorno o error | Admitir solo gitlinks históricos intactos; comprobar cambios anidados incluso si la configuración Git los oculta. |
| `prepare` / `applyEntry` | local-delivery.cjs | contexto/plan → conciliación persistida | Preparar tres vías y ejecutar fases recuperables. |
| `deliver` | local-delivery.cjs | contexto/etapa → Promise de resultado | Conciliar, compilar y emitir recibo. |
| `verify` / `apiCheck` | local-delivery.cjs | contexto/etapa o raíz/issue/proyecto efectivo → resultado | Comprobar vigencia y proyecto de arranque sin mutar repositorios. |
| `Complete-OrchestratedArchiveAfterRemoteVerification` | opsxj.ps1 | contexto de archivo → estado final | Condicionar el cierre Jira a entrega y conciliación. |

Las opciones de inyección de build/interrupción del módulo se usan en pruebas unitarias; el CLI productivo ejecuta MSBuild y dotnet reales y no expone un flag para simular PASS.

## Verificación y límites

Las pruebas del motor usan repositorios Git temporales y remotos bare locales. La prueba de compilación ejecuta .NET realmente sobre proyectos sintéticos. Las pruebas de archivo y Jira utilizan dobles explícitos de servicios remotos; no se realizaron transiciones ni publicaciones reales. Las pruebas de api-run arrancan servidores de prueba en puertos temporales, no la API del usuario en 5022. Resultados y hashes vigentes: [evidencia](Evidencias/resultados.json).

Estas verificaciones acreditan el flujo local, su conservación y el bloqueo del cierre. No certifican comportamiento de negocio ni una E2E documental de la aplicación. La API operativa permanece detenida conforme a la última instrucción del usuario.

## Integración y CI

El job existente `opsxj-tooling-tests` instala el SDK fijado por global.json y ejecuta el motor, los controles de cierre/estado y api-run. Esta ampliación cubre el comportamiento nuevo del tooling; no añade un job de validación documental.

La política vigente clasifica el cambio del workflow como relevante para reconstrucción. La publicación conserva esa política: usa un manifiesto de siete repositorios con el commit funcional del coordinador y los commits ya integrados de los seis hermanos. Se mantiene separado el historial de pruebas locales y la evidencia que produzca CI remoto.

El primer CI detectó que una ruta temporal 8.3 de Windows y su nombre largo podían producir identidades diferentes. El motor y el registro PowerShell del binding ahora resuelven la ruta física con `realpathSync.native`; las comparaciones de identidad respetan Windows. Se conserva la comprobación de pertenencia del destino y se añade una prueba con un alias corto real. El detalle del fallo original se conserva en [evidencia CI](Evidencias/Historial/ci-inicial.json). Los resultados previos permanecen identificados por su revisión; la corrección requiere un nuevo snapshot y una validación remota nueva.

La entrega sobre el workspace real detectó el gitlink histórico `.tmp/DocuArchiCore.Front`. El motor lo conserva como entrada opaca si HEAD, destino e índice coinciden y no tiene trabajo pendiente; su estado forma parte del digest. No modifica su contenido. Gitlinks nuevos o modificados, trabajo anidado y symlinks bloquean la preparación. La [entrega real de desarrollo](Evidencias/entrega-real-desarrollo.json) acredita siete destinos, build real con salida 0 y conservación byte por byte del índice y árbol de los tres archivos locales de la API. Es evidencia de esa ejecución de desarrollo; commits posteriores invalidan su recibo y exigen verificar de nuevo.

La firma de las herramientas normaliza el texto para que `core.autocrlf` no invalide un recibo por convertir LF/CRLF. Las ediciones efectivas siguen invalidándolo. La [comprobación real desde otro proceso](Evidencias/entrega-real-proceso-nuevo.json) verifica el recibo después del checkout y registra la compilación incremental y la conservación del trabajo local. Este control complementa la comprobación realizada dentro de la propia entrega.

El retorno de entrega vuelve a construir el contexto desde los archivos materializados. Si la propia herramienta cambia durante el checkout, no concede éxito usando el contexto anterior: conserva lo restaurado, devuelve pendiente y admite un reintento con las herramientas vigentes. La regresión acredita el fallo anterior, el rechazo con contexto obsoleto y la recuperación sin perder trabajo.

api-run entrega la ruta efectiva del proyecto a `api-check-project`. La ruta física debe coincidir con el proyecto API habitual del catálogo: un recibo válido no habilita arrancar una API de otro worktree. Ante el rechazo, ejecutar api-run desde el checkout principal y completar el checkpoint correspondiente. La selección automática de un único cambio activo y el parámetro IssueKey se conservan.

## Evidencia de integración

La [validación remota de 37 casos](Evidencias/ci-remoto-37.json) corresponde al snapshot funcional `c8c5841cd32e466e6f7931cf9a0382edd07a8ed5` y a su unidad inmutable. La [comprobación real del proyecto de arranque](Evidencias/guard-arranque-real-37.json) acredita la entrega de desarrollo de los siete repositorios, compilación con salida 0, conservación del trabajo local y rechazo de una copia aislada sin iniciar la API. El cierre exige además la entrega final del archivo integrado.
