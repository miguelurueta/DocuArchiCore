# Exploracion arquitectonica - Alineacion CI local y GitHub Actions

## Estado y alcance

Esta es una exploracion documental. No implementa ni autoriza cambios en workflows, scripts, protecciones de rama, visibilidad de repositorios ni mecanismos de merge.

El analisis parte de la observacion de que una validacion positiva local rara vez se corresponde de forma verificable con un check positivo de GitHub Actions. El objetivo es definir una correccion que conserve el uso acotado de CI, la reconstruccion multi-repo y la inmutabilidad funcional planteada en `PROMPT-10`, sin permitir falsos verdes.

## Evidencia observada

La solucion usa siete proyectos backend distribuidos entre el coordinador y repositorios hermanos. `global.json` fija .NET SDK `10.0.302`; la reconstruccion pesada de GitHub usa Windows y compila en `Release`. En ese nivel, la topologia y el SDK son compatibles.

Las discrepancias verificadas son de contrato de ejecucion y evidencia, no de plataforma:

| Aspecto | Ejecucion local actual | GitHub Actions actual | Consecuencia |
|---|---|---|---|
| Configuracion de build | El reconstructor usa la configuracion predeterminada si no se especifica otra. | El job pesado usa `Release`. | Un build local no equivale necesariamente al remoto. |
| Pruebas .NET | Se deben invocar expresamente. | En PR/push solo se ejecutan por `workflow_dispatch` con `run_tests=true`. | Un build remoto verde puede no haber corrido pruebas. |
| Pruebas de `Tools/e2e-agent` | `npm --prefix Tools/e2e-agent test` ejecuta `node --test`. | Ningun workflow las invoca. | El runner E2E no tiene cobertura remota. |
| Manifiesto multi-repo | Puede usarse explicitamente. | Se encuentra solo cuando `build-manifest.json` esta en el rango entrante. | Un commit posterior de evidencia puede perder el manifiesto efectivo. |
| Clasificacion | El operador conoce que archivos valido. | El detector examina el rango del evento. | Un check posterior de `docs_only` puede verse como verde aunque no valide el ultimo snapshot funcional. |

SCRUM-373 mostro el problema completo: el commit funcional incorporo el runner y sus pruebas E2E, las ejecuciones remotas de ese estado no llegaron a validar por limite de recursos de GitHub Actions y el ultimo commit, solo de evidencia, fue clasificado como `docs_only`. El PR termino con un check verde que no compilo .NET ni ejecuto `Tools/e2e-agent`.

SCRUM-372 confirma que el mecanismo de reconstruccion completa puede funcionar cuando existe un manifiesto utilizable: materializa los repositorios, restaura y compila la solucion en `Release`. Por tanto, no se propone sustituir la reconstruccion multi-repo, sino hacer verificable cuando fue aplicada y a que snapshot.

## Conflicto con PROMPT-10 y correccion de enfoque

`PROMPT-10` busca, correctamente, una compilacion completa por manifest funcional y una CI liviana para evidencia/archive. Usar siempre el diff completo `base...head` para programar jobs resolveria el falso verde, pero provocaria una reconstruccion repetida cada vez que se agregue evidencia. Esa seria una regresion de costo y contradice el objetivo de dicho prompt.

La correccion no es "recompilar todo ante cada commit". Es separar dos preguntas:

| Pregunta | Fuente correcta | Resultado |
|---|---|---|
| Que cambio entra en esta ejecucion? | Rango entrante del evento. | Decide si hay un snapshot funcional nuevo que deba validarse. |
| El `head` actual del PR conserva una validacion funcional suficiente? | Diff completo del PR y checks/artefactos del SHA funcional. | Decide si el PR puede quedar verde o debe bloquearse. |

El detector debe examinar el diff completo del PR para descubrir el snapshot funcional y su manifiesto, pero solo debe lanzar build/pruebas costosas si no existe una atestacion exitosa para ese snapshot exacto. Un commit documental posterior reutiliza la atestacion; no la reemplaza ni fuerza una nueva compilacion.

## Unidad inmutable de validacion

La unidad que se valida no debe ser simplemente el SHA actual del PR. Debe ser el siguiente conjunto:

```text
functionalSha coordinador
        + manifestDigest
        + SHA exacto de los siete repositorios backend
        + perfil de validacion (Release, pruebas .NET, E2E Node, tooling)
        = validationUnitId
```

El manifiesto conserva el contrato de `functional_commit` introducido en PROMPT-10. Una actualizacion de evidencia puede mover el `head` del PR sin cambiar esa unidad, siempre que el diff `functionalSha..head` contenga solo archivos permitidos de evidencia, revision o documentacion.

Si aparece codigo, configuracion de build, workflow, manifiesto, solucion, dependencias o `Tools/e2e-agent` despues de `functionalSha`, la unidad deja de ser valida. Se exige un manifiesto actualizado y una nueva atestacion; no se permite reutilizar la anterior.

## Flujo propuesto

```text
PR event (cualquier commit)
          |
          v
+---------------------------+
| detector / planificador   |
| - rango entrante          |
| - base...head del PR      |
| - manifiesto efectivo     |
+-------------+-------------+
              |
              v
     validationUnitId y perfil requerido
              |
       +------+--------------------------+
       |                                 |
       v                                 v
Atestacion remota existente?       Unidad nueva o invalida?
       |                                 |
    si, exitosa                    si, ejecutar solo los jobs
       |                            del perfil requerido
       v                                 |
  sin recompilar                         v
       |                         publicar atestacion inmutable
       +---------------+-----------------+
                       v
             validation-gate en HEAD del PR
                       |
          valida unidad, alcance y conclusiones
                       |
                 pasa o bloquea merge
```

No se requiere un coordinador remoto de sesiones. La fuente de verdad de la atestacion son los checks y artefactos de GitHub Actions asociados al `functionalSha` y al `validationUnitId`. El gate actual, ejecutado sobre el `head`, los consulta y emite el resultado requerido por la proteccion de rama.

## Plan de validacion propuesto

El planificador debe sustituir el resultado escalar actual por un contrato versionado, por ejemplo:

```json
{
  "schemaVersion": 1,
  "prBaseSha": "<40-hex>",
  "prHeadSha": "<40-hex>",
  "functionalSha": "<40-hex>",
  "manifestPath": "openspec/changes/<change>/build-manifest.json",
  "manifestDigest": "sha256:<hex>",
  "validationUnitId": "sha256:<hex>",
  "requiredChecks": {
    "multirepoBuild": true,
    "dotnetTests": true,
    "opsxjToolingTests": false,
    "e2eAgentTests": true
  },
  "allowedPostFunctionalPaths": [
    "Docs/**",
    "openspec/changes/<change>/architecture-review.json",
    "openspec/changes/<change>/evidence/**"
  ],
  "reason": ["backend_source_changed", "e2e_agent_changed"]
}
```

El contenido exacto se debe normalizar antes de calcular `manifestDigest` y `validationUnitId`; la atestacion no puede depender de orden de propiedades, rutas locales, tokens, contrasenas ni fechas volatiles.

## Matriz de ejecucion

| Cambio en la unidad funcional | Jobs requeridos | Reutilizacion permitida |
|---|---|---|
| Solo documentacion/evidencia y existe atestacion compatible | Detector y gate. | Si; no se recompila. |
| Solo documentacion/evidencia y no existe atestacion compatible | Detector y gate fallido. | No; el PR no puede quedar verde. |
| `Tools/e2e-agent/**` | Node 22 y `npm --prefix Tools/e2e-agent test`. | Solo para el mismo `validationUnitId`. |
| `Tools/jira-open/**` | Suite OPSXJ definida por el plan. | Solo para el mismo `validationUnitId`. |
| `.cs`, `.csproj`, `.sln`, NuGet, `Directory.Build.*`, lock, manifiesto o workflow de build | Reconstruccion multi-repo, build `Release` y pruebas .NET. | Solo para el mismo `validationUnitId`. |
| Mezcla de cambios | Union de los jobs requeridos. | Nunca se omite un job de la union. |

Las pruebas E2E Node de CI deben ser deterministas y no usar credenciales, API ni base de datos real. Las ejecuciones contra API y base de datos son una categoria distinta: manual controlada o programada, con secretos y datos de prueba autorizados. Una no sustituye a la otra.

## Ajustes documentados por archivo

| Archivo | Ajuste propuesto |
|---|---|
| `Tools/jira-open/ci-pr-validation.ps1` | Incorporar `Get-ValidationPlan`, resolver la unidad funcional, producir JSON estable y distinguir programacion del evento de la suficiencia de validacion del PR. |
| `Tools/jira-open/opsxj.ps1` o helper focal | Exponer un comando local nuevo `opsxj:ci:validate` que consuma el mismo plan, sin publicar ni mutar ramas. |
| `Tools/jira-open/workspace-reconstruct.ps1` | Aceptar el manifiesto efectivo y materializar los SHAs exactos; no cambiar el modo de sincronizacion por defecto del usuario. |
| `.github/workflows/multirepo-backend-build.yml` | Ejecutar detector para todo PR, publicar outputs del plan, lanzar jobs selectivos y crear `validation-gate` siempre. |
| `.github/workflows/reusable-multirepo-backend-build.yml` | Recibir flags explicitos de build y pruebas; compilar y probar en `Release` cuando el plan lo exija. |
| `.github/workflows/opsxj-tooling-tests.yml` | Mantenerlo como cobertura focal de tooling o integrarlo al plan; no usar sus filtros de paths como check obligatorio del PR. |
| `Tools/e2e-agent/**` | No requiere llamadas reales: activar su suite `node --test` mediante un job dedicado del workflow principal. |
| Documentacion CI | Registrar el contrato local/remoto, los perfiles y el formato de atestacion. |

## Contrato local equivalente

Se propone un comando nuevo, sujeto a futura propuesta OpenSpec:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:ci:validate -- `
  -BaseSha <sha> `
  -HeadSha HEAD `
  -ManifestPath openspec/changes/<change>/build-manifest.json
```

Debe:

1. Calcular el mismo plan que GitHub, con la misma version del clasificador.
2. Reconstruir los repositorios desde los SHAs del manifiesto cuando el perfil lo exija.
3. Ejecutar `restore`, `build --configuration Release`, `test --configuration Release --no-build` y/o pruebas Node segun el plan.
4. Emitir una atestacion JSON local apta para comparacion, pero no confundirla con una atestacion remota ni usarla para habilitar merge.
5. No emitir secretos, JWT, cadenas de conexion ni credenciales.

La equivalencia significa mismo plan y mismos comandos funcionales; no exige que el equipo local publique checks en GitHub ni que una prueba real contra infraestructura externa se ejecute en cada PR.

## Validation gate requerido

`validation-gate` debe ejecutarse siempre para el `head` actual y ser el check requerido de proteccion de rama. Sus reglas son:

1. Recalcular o leer el plan estable para el PR actual.
2. Verificar que cada check requerido tenga conclusion `success` para el mismo `validationUnitId`.
3. Aceptar `skipped` unicamente cuando el propio plan declare el check no aplicable.
4. Rechazar checks inexistentes, pendientes, cancelados, fallidos, de otro SHA funcional o con manifiesto distinto.
5. Rechazar una atestacion si hubo archivos funcionales despues de `functionalSha`.
6. Cuando el proveedor de CI no tenga capacidad, fallar claramente con causa operativa; nunca degradar a `docs_only` ni simular exito.

Este gate elimina el falso verde de SCRUM-373: el commit documental final podria ser liviano, pero habria quedado bloqueado porque no existia una atestacion E2E exitosa para su snapshot funcional.

## Concurrencia y limites de CI

La concurrencia se mantiene por workflow y PR/ref con `cancel-in-progress: true`. Es segura porque la siguiente ejecucion no pierde la unidad funcional: la redescubre desde el PR y consulta su atestacion.

| Situacion | Resultado esperado |
|---|---|
| Nuevo commit documental mientras corre una unidad funcional | Se cancela la ejecucion obsoleta; la nueva vuelve a exigir o completar la misma unidad. |
| Atentacion exitosa ya existente y solo evidencia posterior | El gate pasa sin repetir build. |
| Nueva modificacion funcional | Cambia `validationUnitId`; se invalidan reutilizaciones previas y corre el perfil necesario. |
| Limite de facturacion o capacidad de Actions | La unidad queda sin atestar y el gate bloquea merge. Requiere restablecer capacidad o usar infraestructura aprobada. |

No se deben usar cambios temporales de visibilidad de repositorios como mecanismo de recuperacion de CI. Esa estrategia agrega estado compartido, riesgos de acceso y carreras entre PRs, y no soluciona la ausencia de una validacion del snapshot funcional.

## Pruebas de aceptacion para una futura implementacion

1. Un commit funcional E2E seguido de uno documental ejecuta las pruebas E2E una sola vez y el gate del `head` exige su atestacion.
2. Si esa prueba E2E falla o no inicia por falta de capacidad, un commit documental posterior no puede dejar verde el PR.
3. Una nueva modificacion E2E cambia `validationUnitId` y exige una nueva prueba Node.
4. Un cambio backend reconstruye los siete repositorios desde el manifiesto, compila en `Release` y ejecuta pruebas .NET.
5. Un manifiesto ausente, ambiguo, con SHA inexistente o desalineado del `functionalSha` bloquea antes de compilar.
6. Un cambio de codigo posterior al `functionalSha` invalida la atestacion anterior y exige manifiesto nuevo.
7. Una actualizacion de evidencia permitida no causa nueva reconstruccion cuando existe atestacion compatible.
8. El comando local y el detector remoto, con el mismo fixture Git y manifiesto, generan el mismo plan normalizado.
9. Al cancelar una ejecucion por concurrencia, la nueva ejecucion conserva la exigencia del mismo `validationUnitId`.
10. Un `push` de archive o documentacion a `main` no ejecuta build, mientras que un push funcional si crea la unidad correspondiente.

## Auditoria historica ampliada

Se reviso una muestra de PRs cerrados, sus diffs completos, las matrices `sync.md`, los checks registrados por GitHub y los logs de Actions. Esta muestra no reescribe el historial ni presupone que los workflows actuales existieran en la fecha de todos los PRs; identifica si el verde remoto demostraba la cobertura que los cambios requerian.

| SCRUM | Cambio funcional observado | Evidencia remota | Hallazgo |
|---|---|---|---|
| [SCRUM-360 / PR 472](https://github.com/miguelurueta/DocuArchiCore/pull/472) | Dos pruebas E2E live y dos pruebas .NET nuevas para reglas de terceros. | El PR tuvo detector y `multirepo-build` exitosos en el [run 30759154316](https://github.com/miguelurueta/DocuArchiCore/actions/runs/30759154316). | No hubo job Node y el input `run_tests` era falso para `pull_request`; el verde certifico build, no las pruebas nuevas. |
| [SCRUM-361 / PR 475](https://github.com/miguelurueta/DocuArchiCore/pull/475) | Migracion SQL de permisos RBAC y pruebas .NET nuevas. | El PR fusionado no conserva checks en `statusCheckRollup`. | Brecha historica critica de auditabilidad: no existe evidencia remota de build o pruebas asociada al SHA final. La causa operacional exacta no puede inferirse solo con la evidencia conservada. |
| [SCRUM-365 / PR 477](https://github.com/miguelurueta/DocuArchiCore/pull/477) | E2E live, cinco archivos de pruebas .NET y cambios en API, DTOs, Services, Repository y Models. | Los seis PRs involucrados tuvieron build exitoso, incluido el coordinador en el [run 31156434724](https://github.com/miguelurueta/DocuArchiCore/actions/runs/31156434724). | Los builds aislados de satelite no fijaron una combinacion inmutable de SHAs en el coordinador; no existia manifiesto. Tampoco se ejecutaron las pruebas .NET ni Node del coordinador. |
| [SCRUM-368 / PR 490](https://github.com/miguelurueta/DocuArchiCore/pull/490) | Cambio de contrato repartido entre API, DTOs y Services, con pruebas de regresion .NET. | Los PRs satelite y el coordinador tuvieron build exitoso; el central uso el [run 31427229410](https://github.com/miguelurueta/DocuArchiCore/actions/runs/31427229410). | No habia manifiesto que uniera los SHAs publicados y no se ejecutaron pruebas .NET. La evidencia del propio cambio declara la E2E como no ejecutada; el verde no debe interpretarse como validacion E2E. |
| [SCRUM-369 / PR 494](https://github.com/miguelurueta/DocuArchiCore/pull/494) | Cambio de `opsxj.ps1` y prueba nueva `test-opsxj-orchestration-state.ps1`. | `opsxj-tests` y build fueron verdes. | En ese commit el workflow de tooling corria solo `test-pr`, `test-archive`, `test-stability` y `test-ci-pr-validation`; la prueba nueva de estado no se invoco. |
| [SCRUM-370 / PR 496](https://github.com/miguelurueta/DocuArchiCore/pull/496) | Cambios de publish reanudable y tres pruebas nuevas de flujo/worktree. | `opsxj-tests` y build fueron verdes. | El workflow tenia la misma lista fija de cuatro suites; las tres pruebas nuevas no formaban parte del check verde. |
| [SCRUM-372 / PR 499](https://github.com/miguelurueta/DocuArchiCore/pull/499) | Introduccion del manifiesto multi-repo y reconstruccion reproducible. | La reconstruccion completa paso en el [run 31560401630](https://github.com/miguelurueta/DocuArchiCore/actions/runs/31560401630). | Control positivo: confirma que la materializacion por SHAs funciona. Aun falta ligar esa atestacion al `head` posterior de evidencia y activar pruebas por perfil. |
| [SCRUM-373 / PR 506](https://github.com/miguelurueta/DocuArchiCore/pull/506) | Runner E2E configurable y pruebas Node. | Las ejecuciones funcionales no completaron por limite de capacidad; el [run final 31659402050](https://github.com/miguelurueta/DocuArchiCore/actions/runs/31659402050) fue `docs_only`. | Falso verde confirmado: no existia build, prueba Node ni atestacion funcional exitosa para el snapshot E2E. |

### Patrones confirmados por la muestra

1. **Build no equivale a pruebas.** SCRUM-360, 365 y 368 incorporaron pruebas .NET, pero la llamada reutilizable recibe `run_tests: false` en todo `pull_request` y `push`; solo una ejecucion manual puede activarlas.
2. **Las E2E Node no forman parte del CI.** Ningun workflow bajo `.github/workflows` referencia `Tools/e2e-agent`. Por ello las E2E de SCRUM-360, 365 y 373 no tuvieron cobertura remota determinista.
3. **El job OPSXJ no es una suite completa.** El workflow actual ejecuta cinco suites fijas; el paquete expone muchas mas, entre ellas `opsxj:test-orchestration-state`, `opsxj:test-orchestrate-publish` y `opsxj:test-orchestrate-worktree`. Un test nuevo puede existir, ejecutarse localmente y quedar fuera del check verde.
4. **Antes de SCRUM-372 no existia snapshot multi-repo reproducible.** Los builds satelite y el build coordinador exitosos son evidencia util, pero no prueban que se compilo la combinacion exacta de commits que termino fusionada.
5. **La falta de checks debe bloquear, no degradar.** SCRUM-361 muestra que la ausencia de evidencia remota necesita un estado explicito de bloqueo o una excepcion administrativa trazable; nunca una inferencia de exito.

La muestra confirma que los hallazgos no son un caso particular de E2E ni un efecto exclusivo del limite de facturacion. Son brechas estructurales entre el conjunto de pruebas que el cambio introduce, los jobs que CI programa y el SHA que GitHub termina marcando como verde.

## Riesgos y decisiones pendientes

| Riesgo o decision | Tratamiento recomendado |
|---|---|
| Proteccion de rama actual no exige `validation-gate`. | Cambio administrativo posterior, revisado por quien administre GitHub. No simularlo en codigo. |
| La API de GitHub puede no exponer metadatos suficientes en checks historicos. | Publicar un artefacto de atestacion firmado por el workflow y validar su `head_sha`, `run_id`, `manifestDigest` y `validationUnitId`. |
| Dos cambios OpenSpec conviven en un PR. | Rechazar ambiguedad o exigir una asociacion explicita entre PR y manifiesto; no elegir el primero encontrado. |
| El costo de pruebas .NET completas es alto. | Perfil selectivo por unidad funcional; no rebajar una prueba requerida por limite de recursos. |
| Se necesita E2E real contra API/BD. | Definir un entorno efimero o una ejecucion manual con datos autorizados. Mantener separado del test Node determinista. |

## Relacion con documentos existentes

- `PROMPT-10-CI-MULTIREPO-MANIFEST-Y-FLUJO-INMUTABLE.md`: esta exploracion preserva su principio de una CI por manifest funcional. Precisa que un commit posterior de evidencia debe verificar una atestacion previa, no relanzar ni ocultar la CI.
- `04-Exploracion-OPSXJ-Orquestacion-Idempotente-SCRUM-368.md`: la atestacion propuesta complementa el estado operacional durable; no sustituye `sync.md`, OpenSpec ni la reconciliacion remota.
- `PROMPT-11-VENTANA-VISIBILIDAD-CI-CONCURRENTE-CONFIGURABLE.md`: no se debe implementar como respuesta a este problema. La correccion propuesta no depende de cambiar la visibilidad de repositorios.

## Cierre

La incompatibilidad relevante no es Windows frente a Windows ni SDK local frente a remoto. Es que local, CI pesado, pruebas E2E y check final no comparten una unidad inmutable de validacion. La solucion es hacerla explicita, ejecutar solo el perfil que corresponde una vez por snapshot funcional y obligar al `head` del PR a demostrar que conserva una atestacion remota compatible.
