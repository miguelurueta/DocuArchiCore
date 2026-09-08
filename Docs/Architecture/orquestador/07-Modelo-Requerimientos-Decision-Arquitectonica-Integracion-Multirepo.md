# Modelo de requerimientos para decisión arquitectónica — integración multi-repo reproducible

## Estado del documento

| Campo | Valor |
|---|---|
| Estado | Propuesta para decisión arquitectónica; no autoriza implementación. |
| Ámbito | Desarrollo grupal, integración, reconstrucción local, CI remoto y control de merge del backend multi-repo. |
| Repositorio coordinador | `DocuArchiCore`. |
| Punto de entrada obligatorio | `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive`. |
| Documentos base | `05-Exploracion-Alineacion-CI-Local-GitHub-Actions.md`, `06-Exploracion-CI-Remoto-Garantia-Reconstruccion-Local.md`, `PROMPT-10-CI-MULTIREPO-MANIFEST-Y-FLUJO-INMUTABLE.md`. |
| Decisión solicitada | Adoptar o rechazar el modelo de integración federada con manifiesto, validación local canónica y atestación remota selectiva. |

## 1. Resumen ejecutivo

El backend es una solución distribuida en siete repositorios Git. `DocuArchiCore.sln` referencia proyectos ubicados en repositorios hermanos; por ello, el clon de `DocuArchiCore` por sí solo no es una versión compilable del sistema.

La decisión propuesta es conservar el modelo multi-repo y formalizar una **versión integrada** mediante un manifiesto versionado en `DocuArchiCore`. El manifiesto fija el commit SHA exacto de cada repositorio requerido. A partir de él, un workspace limpio puede descargar las mismas fuentes, compilar la misma solución y ejecutar el mismo perfil de pruebas.

La puerta de entrada de esa integración será el comando existente `opsxj:orchestrate:new`, incluido cuando se ejecute en modo no interactivo. No se creará un flujo paralelo ni se pedirá al operador seleccionar, clonar o sincronizar repositorios manualmente uno a uno. El comando producirá un plan de dependencias versionado; el reconstructor existente consumirá ese plan únicamente cuando el operador indique un workspace limpio dedicado.

GitHub Actions se conserva como validación independiente en un entorno limpio, pero no se ejecuta para cada push. Debe producir una atestación una sola vez por unidad funcional nueva. Los commits posteriores de evidencia, documentación o archive verifican y reutilizan esa atestación mediante un gate liviano; no reinician restore, build ni pruebas completas.

Este modelo no fusiona siete repositorios de forma atómica —Git no lo permite—. Controla la integración mediante compatibilidad por etapas, SHA inmutables, orden de merges, manifiesto y una compuerta que bloquea toda combinación que no haya sido validada.

## 2. Contexto y problema de negocio

Un ticket SCRUM puede requerir cambios en contratos, modelos, persistencia, servicios, API, pruebas y tooling. Es válido que un mismo ticket toque todos los repositorios. El problema actual no es esa distribución; es que la combinación exacta de versiones utilizada por cada desarrollador y por CI no siempre queda identificada.

Sin una versión integrada explícita pueden ocurrir estas situaciones:

1. Dos desarrolladores compilan `DocuArchiCore` con commits diferentes de `MiApp.Services`, aunque ambos estén en una rama denominada `main`.
2. Un desarrollador necesita el cambio de otro participante, todavía en PR, y debe sincronizarlo manualmente repositorio por repositorio.
3. El CI remoto compila una combinación distinta de la que se verificó localmente.
4. Un build verde no demuestra que hayan corrido las pruebas .NET, las pruebas OPSXJ nuevas o las pruebas Node de E2E.
5. Un commit sólo documental puede producir un check verde aunque el código funcional previo no haya sido validado.
6. Un `checkout --detach` para materializar un manifiesto puede alterar el workspace activo de desarrollo si no se aísla correctamente.

La arquitectura debe permitir colaboración simultánea sin convertir el trabajo cotidiano en una reconstrucción de siete repositorios, ni convertir cada commit de evidencia en un consumo completo de CI.

### 2.1 Matriz de errores de reproducibilidad y controles obligatorios

Esta matriz resume los cinco riesgos estructurales que motivan la decisión. Es trazabilidad normativa: cada control debe implementarse y demostrarse; no describe capacidades que ya estén completas en el flujo actual.

| Error observado | Consecuencia si no se controla | Control arquitectónico obligatorio | Evidencia de aceptación | Requisitos relacionados |
|---|---|---|---|---|
| Cada equipo compila repositorios distintos. | Dos resultados “verdes” pueden representar grafos de fuentes diferentes. | `build-manifest.json` obligatorio para cada unidad funcional multi-repo. Debe fijar los SHA exactos, remote autorizado y nombre canónico de los siete repositorios backend requeridos. | El materializador rechaza un manifiesto incompleto, duplicado, con remote no permitido o HEAD distinto; local y CI reportan los mismos siete SHA y el mismo digest. | §5.4, RF-12 a RF-17, RF-19 a RF-21. |
| Existe código funcional posterior al manifiesto. | Una atestación verde puede aprobar una versión anterior del PR. | `validation-gate` debe comparar `validationUnitId`, SHA funcional, digest y perfil. Un cambio funcional posterior exige manifiesto y validación nuevos; sólo evidencia/documentación incluida en la allowlist puede reutilizar la atestación. | Un commit `.cs`, de solución, manifiesto, SHA o perfil bloquea el merge hasta producir una nueva atestación; un commit exclusivamente documental permitido no repite el build. | RF-15, RF-16, RF-29 a RF-32, RNF-08. |
| El reconstructor altera el workspace activo. | Interrupción del desarrollo, pérdida de contexto y posible compilación sobre una fuente equivocada. | La materialización ocurre exclusivamente en una carpeta limpia/dedicada indicada de forma explícita. `orchestrate:new` planifica, pero no hace `fetch`, `checkout`, `detach`, clonación o worktree de satélites. | Una prueba con repositorio activo dirty se bloquea sin modificarlo; la reconstrucción correcta deja los SHA exactos sólo en el workspace dedicado; `-DryRun` no muta. | RF-07 a RF-09, RF-18 a RF-25, RNF-03. |
| Local y CI compilan con comandos u opciones distintas. | El resultado local no anticipa el remoto y se repiten fallos por configuración. | Debe existir una definición canónica y versionada del perfil de ejecución, consumida por local y CI: `dotnet restore`, build `Release`, opciones de compilación y plan de pruebas idénticos. No se aceptan dos scripts semejantes que puedan divergir. | El reporte local y la atestación remota declaran el mismo perfil, SDK, comandos/opciones, digest y resultados requeridos. Una diferencia de perfil invalida la atestación. | RF-21, RF-22, RF-25 a RF-29, RNF-04. |
| NuGet puede resolver versiones distintas aunque el código sea igual. | El mismo SHA puede restaurar dependencias transitivas diferentes y producir un build no reproducible. | Incorporar `packages.lock.json` en los proyectos aplicables y ejecutar restore en modo bloqueado (`RestoreLockedMode=true`) contra fuentes autorizadas. | Un restore con lock desactualizado falla; local y CI restauran el mismo grafo de paquetes y lo incluyen en su reporte de validación. | RNF-04, etapa 8, fase 6 de la hoja de ruta. |

## 3. Alcance, no alcance y principios

### 3.1 Alcance

Este modelo cubre:

- Detección de impacto y dependencias de un SCRUM multi-repo.
- Sincronización local selectiva de dependencias remotas.
- Generación, validación y consumo de manifiestos de integración.
- Reconstrucción limpia local y validación remota selectiva.
- Perfiles de pruebas .NET, OPSXJ y Node/E2E determinista.
- Atestación de validación, gate de merge, concurrencia y evidencia.
- Permisos de lectura/escritura por rol y trazabilidad de SHA.

### 3.2 No alcance

Quedan fuera de esta decisión:

- Migrar los repositorios a un monorepo.
- Hacer públicos repositorios privados, siquiera temporalmente.
- Conceder acceso a código fuente a usuarios que no lo requieren.
- Ejecutar E2E contra bases de datos o APIs reales en cada PR.
- Cambiar reglas de protección de ramas sin aprobación administrativa explícita.
- Resolver incompatibilidades funcionales entre módulos con automatización; esas incompatibilidades requieren diseño de contratos y despliegue compatible.

### 3.3 Principios de diseño

1. **Un SHA identifica una fuente exacta.** Las ramas son referencias móviles y no son una prueba suficiente de reproducibilidad.
2. **El manifiesto define integración, no trabajo diario.** No todo desarrollador debe descargar los siete repositorios para editar un módulo.
3. **La validación es proporcional al cambio.** Un cambio documental no justifica un build multi-repo; un cambio de contrato sí.
4. **La evidencia debe corresponder al código.** Un check verde no puede representar otro SHA, otro manifiesto o un perfil de pruebas menor.
5. **Los workspaces de desarrollo e integración son distintos.** El sistema nunca altera silenciosamente una rama de trabajo para materializar un snapshot.
6. **La seguridad no se degrada para recuperar CI.** Permisos y repositorios privados se mantienen; el manifiesto no concede acceso.
7. **La automatización debe ser reanudable e idempotente.** Reintentar debe observar o avanzar, no crear PR, merge, commit o build duplicados.

## 4. Arquitectura de referencia

### 4.1 Topología de repositorios

```text
GestorDocumental/
├─ DocuArchiCore/                 coordinador y DocuArchiCore.sln
├─ DocuArchi.Api/                 límite HTTP/API
├─ DocuArchiCore.Abstractions/    contratos de abstracción
├─ MiApp.DTOs/                    contratos de datos
├─ MiApp.Models/                  modelos de dominio/datos
├─ MiApp.Repository/              persistencia
└─ MiApp.Services/                lógica de aplicación
```

`DocuArchiCore.Web` permanece fuera del build backend obligatorio porque el catálogo lo declara opcional.

### 4.2 Componentes y responsabilidades

```text
Repositorios de módulo
  código del módulo + rama/PR + pruebas focales
                  |
                  v
DocuArchiCore coordinador
  solución + catálogo + plan del ticket + manifiesto + pruebas de integración
                  |
                  v
Workspace limpio de integración
  clones locales en SHA exactos + restore/build/test Release
                  |
                  v
CI independiente
  misma unidad funcional + atestación remota
                  |
                  v
Validation gate
  comprueba que el HEAD del PR conserva atestación suficiente
```

| Componente | Responsabilidad propuesta | Responsabilidad que no tiene |
|---|---|---|
| Repositorio satélite | Código de su capa, pruebas focales, PR y merge de su módulo. | Guardar el manifiesto completo de integración. |
| `DocuArchiCore` | Solución, catálogo, manifiesto, OpenSpec, pruebas de integración y PR coordinador. | Duplicar código de API, DTOs, modelos, repositorio o servicios. |
| `opsxj:orchestrate:new` | Crear el cambio, resolver el plan de dependencias del SCRUM y persistirlo de forma idempotente. | Materializar SHA, hacer `checkout` de satélites o compilar en un workspace no indicado. |
| Workspace de desarrollo | Editar el módulo propio y consumir dependencias necesarias. | Ser alterado por materialización integrada sin intervención del usuario. |
| Workspace de integración | Reconstruir una combinación inmutable de fuentes. | Ser usado para desarrollo cotidiano o ramas con cambios sin publicar. |
| GitHub | Fuente oficial de commits, PR, merge, permisos y checks. | Resolver ambigüedades de dependencia sin información del ticket. |
| CI | Verificar en limpio la unidad funcional definida. | Sustituir las pruebas focales locales o una E2E real autorizada. |

## 5. Modelo de estados y artefactos

### 5.1 Tipos de dependencia

| Tipo | Uso permitido | Fuente | Puede entrar al manifiesto final |
|---|---|---|---|
| Base integrada | Desarrollo y validación. | SHA de `main` o rama de integración aprobada. | Sí. |
| Dependencia de PR | Desarrollo cooperativo previo al merge. | SHA explícito de un PR del mismo ticket, con estado y autor conocidos. | No como versión final. |
| Snapshot funcional | Integración y CI. | SHAs de commits fusionados o de una rama de integración formal. | Sí. |
| Evidencia/documentación | Trazabilidad. | Commit posterior no funcional. | No cambia el manifiesto ni la unidad validada. |

Un PR aprobado pero no fusionado puede ser útil para que otro desarrollador compile y continúe su tarea. Es una dependencia transitoria, no una publicación definitiva. Su SHA debe declararse de manera explícita y materializarse en un workspace dedicado; no debe mezclarse silenciosamente con `main` ni con el manifiesto final.

### 5.2 Artefactos versionados

| Artefacto | Ubicación | Propósito | Mutabilidad |
|---|---|---|---|
| Catálogo de repositorios | `openspec/context/repo-catalog.json` | Define topología, remotes permitidos y repos requeridos. | Cambia sólo por decisión arquitectónica. |
| Plan de dependencias del ticket | Cambio OpenSpec u `orchestration-state.json`. | Declara repos afectados, dependencia y orden. | Evoluciona durante desarrollo con trazabilidad. |
| Manifiesto de build | `openspec/changes/<cambio>/build-manifest.json`. | Fija la versión integrada. | Inmutable para un snapshot funcional. |
| Plan de validación | Salida JSON normalizada del clasificador. | Declara qué jobs son obligatorios. | Derivado del snapshot. |
| Atestación remota | Check y artefacto de CI asociados a la unidad. | Demuestra qué se reconstruyó y validó. | Inmutable; se consulta, no se reescribe. |
| Evidencia/archive | Ruta archive de OpenSpec. | Resume resultados, PR y métricas. | Posterior a validación; no modifica código funcional. |
| Resolución de dependencias | `orchestration-state.json`, generada por `orchestrate:new`. | Declara el SHA base o candidato de PR que se puede usar durante desarrollo. | Fijada en la creación; un reintento no la reescribe. |

### 5.3 Contrato de integración con `opsxj:orchestrate:new`

La futura implementación extiende el comando existente; no agrega un comando de inicio alternativo. El contrato aplicará tanto a modo interactivo como a `-NonInteractive`; este último sólo elimina preguntas, no validaciones.

| Paso interno | Comportamiento requerido | Efecto permitido | Efecto prohibido |
|---|---|---|---|
| Preflight | Validar repositorio coordinador, árbol limpio, Jira, catálogo, topología y credenciales de lectura requeridas. | Consultas locales y remotas de sólo lectura. | Crear PR, cambiar Jira, clonar o cambiar un satélite antes de resolver ambigüedades. |
| Creación de artefactos | Generar/validar los artefactos OpenSpec del cambio mediante la capacidad existente de `opsxj:new`, en una modalidad interna que difiera la publicación. | Crear archivos del cambio en la rama coordinadora. | Publicar un PR coordinador incompleto si la resolución de dependencias falla. |
| Resolución remota | Para cada dependencia declarada, elegir un SHA de base fusionada o un SHA explícito de PR asociado al mismo SCRUM. | Consultar `main`, SHA, PR, revisión y permisos mediante GitHub. | Inferir por nombre de rama, usar el último `main` sin registrarlo, o escoger entre varios PR candidatos. |
| Persistencia | Escribir atómicamente el plan normalizado en el estado de orquestación y proyectarlo a `sync.md`. | Commit/push/PR coordinador que ya pertenecen al flujo actual, sólo después de plan válido. | Reescribir el plan de un reintento idempotente. |
| Preparación posterior | Mostrar el comando de reconstrucción que consumirá el plan y exigir una ruta limpia dedicada. | Consulta de estado y salida de siguiente acción. | `pull`, `fetch`, `checkout`, `detach`, clonación o creación de worktree satélite implícitos desde `orchestrate:new`. |

La separación anterior corrige una tensión del flujo actual: `Invoke-OrchestrateNew` prepara hoy contextos de ejecución de satélites antes de persistir el estado. En el diseño objetivo esa preparación se traslada a `opsxj:workspace:reconstruct`; `orchestrate:new` conserva su función de orquestación y no muta copias de trabajo de otros desarrolladores.

El estado evolucionará de esquema `1.0` a un esquema compatible y versionado (propuesto `1.1`). El lector debe aceptar y migrar en memoria los estados `1.0`; los cambios nuevos incluirán `dependencyResolution`. Una migración no puede modificar un estado existente sin una acción explícita y trazable.

```json
{
  "dependencyResolution": {
    "schemaVersion": "1.0",
    "resolvedAtUtc": "<UTC>",
    "source": "opsxj:orchestrate:new",
    "entries": [
      {
        "repo": "MiApp.Services",
        "purpose": "development_dependency",
        "selection": "merged_base | declared_pr",
        "remote": "<catalog-authorized-remote>",
        "sha": "<40-hex>",
        "pr": { "number": 0, "url": "", "headSha": "", "state": "merged | open" },
        "reasonCode": "DECLARED_TICKET_DEPENDENCY"
      }
    ]
  }
}
```

No se guardarán token, URL firmada, ruta local de un usuario, contraseña ni respuesta remota cruda. El manifiesto final continúa siendo otro artefacto: sólo puede tomar SHA fusionados o una rama de integración formal, nunca una dependencia transitoria de PR.

### 5.4 Contrato mínimo del manifiesto

El formato existente es una base válida. La futura implementación debe mantener, como mínimo:

```json
{
  "schemaVersion": 1,
  "catalogVersion": "<version>",
  "solution": "DocuArchiCore.sln",
  "coordinator": {
    "repo": "DocuArchiCore",
    "remote": "https://github.com/<owner>/DocuArchiCore.git",
    "sha": "<40-hex>",
    "snapshotKind": "functional_commit"
  },
  "repositories": [
    { "repo": "DocuArchi.Api", "remote": "https://github.com/<owner>/DocuArchi.Api.git", "sha": "<40-hex>" }
  ]
}
```

Reglas obligatorias:

1. Debe contener exactamente los siete repositorios backend requeridos por el catálogo.
2. Cada repositorio debe tener nombre canónico, remote permitido y SHA de 40 caracteres.
3. No puede contener duplicados, repositorios no declarados ni SHA ausentes.
4. Los SHA deben ser obtenibles desde el remote autorizado con las credenciales de la operación.
5. El digest normalizado del manifiesto debe formar parte de la identidad de validación.
6. Si el `head` posterior contiene cambios funcionales fuera de la allowlist de evidencia, el manifiesto deja de ser suficiente.

### 5.5 Unidad de validación

```text
validationUnitId = hash(
  functionalSha del coordinador,
  digest normalizado del manifiesto,
  SHA de los siete repositorios,
  perfil de validación,
  versión del clasificador
)
```

No se deben incluir valores secretos, rutas locales, hora de ejecución ni datos volátiles en ese cálculo.

## 6. Requerimientos funcionales

### 6.1 Preparación local de desarrollo

| ID | Requerimiento |
|---|---|
| RF-01 | El inicio obligatorio de un SCRUM multi-repo será `opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive`; debe identificar repos afectados, dependencias y orden de integración desde el catálogo y el estado del cambio. |
| RF-02 | `orchestrate:new` debe crear un plan `dependencyResolution` normalizado, versionado y persistido en `orchestration-state.json` antes de publicar el PR coordinador. |
| RF-03 | La resolución debe preferir una especificación explícita del ticket sobre inferencias por nombre de rama o texto de PR. |
| RF-04 | Cuando una dependencia esté en PR no fusionado, el plan debe registrar repo, PR, SHA, estado, revisión y razón; no debe asumir que `main` contiene el cambio. |
| RF-05 | Si faltan permisos de lectura, el SHA no existe, hay más de un candidato o el PR no corresponde al SCRUM declarado, `orchestrate:new -NonInteractive` debe terminar con código y siguiente acción explícitos antes de crear PR, transición Jira a revisión o estado de orquestación. |
| RF-06 | En `-NonInteractive`, toda selección debe proceder de catálogo, ticket, configuración versionada o una única coincidencia verificable. Nunca se permite seleccionar silenciosamente el primer resultado remoto. |
| RF-07 | `orchestrate:new` no puede hacer `pull`, `fetch`, `checkout`, `detach`, clonación ni crear worktrees en repositorios satélite; debe emitir el siguiente comando para el reconstructor con el identificador del cambio y el perfil requerido. |
| RF-08 | `opsxj:workspace:reconstruct` debe consumir el plan emitido por `orchestrate:new` y sólo materializar en un workspace dedicado indicado de forma explícita. |
| RF-09 | La sincronización de ese workspace puede ejecutar sólo `fetch` y checkout de repositorios cuya versión requerida difiera de la local, después de validar ruta, limpieza, remote y SHA. |
| RF-10 | El flujo debe informar la diferencia entre dependencia transitoria de desarrollo y SHA final de integración. |
| RF-11 | Reejecutar `orchestrate:new` para el mismo estado válido debe conservar byte a byte el plan resuelto, PR y estado. La detección de que un PR remoto avanzó es deriva y se informa en `orchestrate:status`; no se reescribe una selección sin una operación explícita, autorizada y auditada. |

### 6.2 Integración y manifiesto

| ID | Requerimiento |
|---|---|
| RF-12 | El integrador debe generar el manifiesto desde `DocuArchiCore` cuando los cambios funcionales del ticket estén listos para integración. |
| RF-13 | El manifiesto final debe referenciar SHAs fusionados o commits de una rama de integración formalmente aprobada; no puede depender de una rama personal mutable. |
| RF-14 | Un manifiesto debe registrarse sólo en el PR coordinador y no debe copiarse a satélites. |
| RF-15 | Una modificación funcional posterior al SHA funcional declarado exige generar otro manifiesto y otra unidad de validación. |
| RF-16 | Evidencia, métricas, `sync.md`, revisión arquitectónica y archive sólo pueden conservar la unidad previa si pertenecen a una allowlist explícita y no cambian artefactos funcionales. |
| RF-17 | Si un PR contiene más de un cambio OpenSpec o más de un manifiesto candidato, el flujo debe rechazar la ambigüedad. |

### 6.3 Reconstrucción y validación local

| ID | Requerimiento |
|---|---|
| RF-18 | Se debe reutilizar `opsxj:workspace:reconstruct`; no se creará un segundo reconstructor paralelo. |
| RF-19 | El perfil de integración debe materializar los SHAs del manifiesto en una carpeta limpia y dedicada. |
| RF-20 | La materialización debe validar origin, fetch del SHA, existencia del commit, checkout detached y HEAD resultante de cada repositorio. |
| RF-21 | El perfil canónico debe ejecutar `dotnet restore`, build de `DocuArchiCore.sln` en `Release` y las mismas opciones relevantes de CI. |
| RF-22 | El perfil debe activar `dotnet test` para cambios backend y `npm --prefix Tools/e2e-agent test` para cambios E2E Node, según el plan de validación. |
| RF-23 | Las E2E contra API/BD real deben permanecer separadas de las pruebas Node deterministas. Deben requerir entorno, credenciales y datos de prueba explícitamente autorizados. |
| RF-24 | `-DryRun` debe ser verdaderamente no mutante, incluso si se proporciona un manifiesto: puede validar y planear, pero no clonar, fetch, checkout ni crear directorios. |
| RF-25 | El reporte local debe incluir SHAs materializados, digest del manifiesto, SDK, perfil, comandos ejecutados, duración y estado sanitizado. |

### 6.4 Validación remota y gate

| ID | Requerimiento |
|---|---|
| RF-26 | El workflow debe generar siempre un detector y un gate para cada PR coordinador, aun si no hay build pesado. |
| RF-27 | El detector debe distinguir el cambio entrante, usado para programar costo, del diff completo del PR, usado para verificar la suficiencia de la atestación. |
| RF-28 | Los jobs requeridos se deben derivar de un plan versionado: build multi-repo, pruebas .NET, tooling OPSXJ, pruebas Node E2E o documentación. |
| RF-29 | CI debe publicar una atestación con `validationUnitId`, SHA funcional, digest del manifiesto, perfil, conclusión, run id y lista de heads materializados. |
| RF-30 | `validation-gate` debe bloquear si falta una atestación, si es de otra unidad, si está pendiente, cancelada, fallida o si un check requerido se omitió sin estar declarado como no aplicable. |
| RF-31 | Un commit documental posterior debe poder pasar el gate sólo si conserva una atestación exitosa compatible; no puede convertir una ausencia de validación en verde. |
| RF-32 | La ausencia de capacidad, cuota o secreto de CI debe dejar la unidad en estado bloqueado y visible; nunca debe degradar el resultado a `docs_only` exitoso. |

### 6.5 Estado, trazabilidad y operación

| ID | Requerimiento |
|---|---|
| RF-33 | `orchestrate:status` debe mostrar impacto, dependencias, PRs, SHA esperado/observado, manifiesto, atestación y siguiente acción. |
| RF-34 | `publish -Resume`, estado y archive deben consultar remoto y no crear commits funcionales para guardar snapshots operativos. |
| RF-35 | El archive debe referenciar la unidad de validación ya aprobada y no crear una nueva por cambios exclusivamente documentales. |
| RF-36 | Cada decisión automática debe entregar una razón machine-readable y legible para el operador. |

## 7. Requerimientos no funcionales

| ID | Área | Requerimiento |
|---|---|---|
| RNF-01 | Seguridad | No registrar tokens, contraseñas, JWT, cadenas de conexión, URLs firmadas ni excepciones crudas. |
| RNF-02 | Permisos | Sólo integradores y CI necesitan lectura de los siete repositorios. Los permisos de escritura se asignan por repositorio y responsabilidad. |
| RNF-03 | Seguridad de workspace | Ninguna operación destructiva puede ejecutarse sobre una ruta de trabajo no validada. No usar `reset --hard`, `clean`, force push ni cambios de visibilidad como recuperación automática. |
| RNF-04 | Reproducibilidad | Fijar SDK mediante `global.json`, fuentes Git mediante manifest y dependencias NuGet mediante lock files y restore bloqueado. |
| RNF-05 | Idempotencia | Reintentar resolución, reconstrucción, publicación, estado o archive no debe crear PR, merge, commit o build duplicado. |
| RNF-06 | Rendimiento local | Una sincronización sin diferencias debe consistir sólo en consulta de estado y tener costo de segundos; no debe restaurar ni compilar la solución. |
| RNF-07 | Rendimiento remoto | Una unidad funcional debe ejecutar la validación pesada como máximo una vez, salvo reintento explícito justificado por infraestructura. |
| RNF-08 | Concurrencia | Un commit documental no debe cancelar un build pesado de la misma unidad funcional. Los grupos de concurrencia del build deben basarse en `validationUnitId`; el gate puede concurrir por PR. |
| RNF-09 | Auditabilidad | Los reportes deben ser JSON estable, versionado en esquema y vinculado a SHA/run id, con retención suficiente para auditoría. |
| RNF-10 | Compatibilidad | La adopción debe preservar los comandos existentes y permitir transición gradual de cambios legacy sin manifiesto. |
| RNF-11 | No regresión del orquestador | La interfaz actual de `opsxj:orchestrate:new` se conserva. La separación interna entre crear artefactos y publicar sólo se usará desde el flujo orquestado y estará cubierta por pruebas de creación, reintento, conflicto y estado legado `1.0`. |
| RNF-12 | Determinismo no interactivo | Con los mismos Jira, catálogo, configuración y estado remoto, `orchestrate:new -NonInteractive` debe emitir el mismo plan normalizado. Una ambigüedad debe bloquear, nunca disparar una elección implícita. |

## 8. Perfiles de validación

| Perfil | Disparadores | Ejecución local | Ejecución remota | No incluye |
|---|---|---|---|---|
| `docs` | Sólo documentación, evidencia o archive permitido. | Validación estructural/documental. | Detector + gate liviano. | Restore, build, pruebas de código. |
| `opsxj` | `Tools/jira-open/**`. | Suite OPSXJ pertinente. | Misma suite o conjunto explícitamente equivalente. | Build multi-repo salvo cambio de manifiesto/reconstrucción/workflow. |
| `e2e-node` | `Tools/e2e-agent/**`. | `node --test`. | Node 22 + `node --test`. | API real, BD real, secretos. |
| `backend` | `.cs`, proyectos, solución, dependencias, manifiesto o workflow de build. | Reconstrucción limpia + restore + Release + pruebas .NET. | Mismo perfil en runner limpio. | E2E real no solicitada. |
| `combined` | Más de un tipo de cambio. | Unión de perfiles. | Unión de jobs requeridos. | Ningún check requerido puede ser descartado. |
| `live-e2e` | Ejecución controlada y autorizada. | API/BD de prueba y credenciales temporales. | Manual, programado o ambiente efímero aprobado. | Merge automático basado sólo en este resultado. |

El workflow actual no cumple aún esta matriz: las pruebas .NET suelen quedar desactivadas en PR, E2E Node no tiene job y OPSXJ corre sólo una lista fija de suites. Es un requisito objetivo, no una descripción de comportamiento ya disponible.

## 9. Flujo operativo de un ticket multi-repo

| Etapa | Local | Remoto Git | Resultado exigido |
|---|---|---|---|
| 1. Inicio | Se ejecuta `opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive` desde `DocuArchiCore`, con árbol coordinador limpio. Crea/valida OpenSpec y resuelve el plan. | Consulta `main`, ramas y PR asociados al SCRUM. Sólo después de resolución válida publica el PR coordinador existente. | `orchestration-state.json` con `dependencyResolution` inmutable e instrucción de siguiente acción. |
| 2. Preparación de desarrollo | Se ejecuta el comando de `opsxj:workspace:reconstruct` mostrado por la etapa 1, en una carpeta limpia dedicada. Consume el plan y materializa sólo dependencias fusionadas o PR declarados. | Entrega SHA/estado de cada dependencia. | Workspace apto para compilar el módulo propio, sin alterar repositorios dirty. |
| 3. Desarrollo | Cada participante modifica su repositorio y ejecuta prueba focal. | Sin cambio de `main`. | Cambios locales verificables. |
| 4. Publicación | Push explícito de ramas afectadas. | PR por repositorio cambiado. | Cambios revisables y aislados. |
| 5. Merge modular | Actualiza dependencias necesarias. | Merge en orden compatible: contratos/modelos, repositorio, servicios, API. | Commits estables para integración. |
| 6. Integración | Integrador crea workspace limpio y obtiene SHA final de los siete repos. | Git expone commits inmutables y accesibles. | Snapshot funcional candidato. |
| 7. Manifiesto | Se genera y versiona en la rama coordinadora. | PR de `DocuArchiCore` recibe manifiesto y artefactos de integración. | Unidad funcional identificada. |
| 8. Validación local | Materializa SHA, restore, build Release y pruebas del perfil. | Sin mutación. | Preflight reproducible. |
| 9. CI independiente | Sólo corrige fallas si aparecen. | Reconstruye una vez la misma unidad y publica atestación. | Evidencia independiente. |
| 10. Gate y merge | Sin nuevos cambios funcionales. | Gate verifica atestación y permite merge coordinador. | Integración aprobada. |
| 11. Archive | Consolida evidencia sin cambiar código funcional. | Validación liviana; no repite CI completa. | Cierre trazable y económico. |

### 9.1 Detalle operacional de las once etapas

La tabla anterior responde **qué ocurre**. Esta sección define **cómo se controla** cada etapa. Una etapa no autoriza adelantar la siguiente: sus condiciones de avance son gates operativos y de trazabilidad, no recomendaciones.

#### Etapa 1 — Inicio y resolución inmutable del SCRUM

| Aspecto | Definición |
|---|---|
| Propósito | Convertir el ticket en un plan técnico reproducible antes de crear efectos remotos de integración. |
| Responsable primario | Desarrollador que inicia el ticket; OPSXJ ejecuta la resolución. El integrador responde por las excepciones de integración. |
| Entrada | `opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive`, árbol limpio de `DocuArchiCore`, ticket Jira legible, catálogo de repositorios, configuración de GitHub y topología/PR Plan declarados. |
| Proceso | Valida identidad del ticket y del cambio, detecta impacto, calcula el cierre de dependencias, interpreta la topología y consulta los SHA/PR remotos necesarios. Crea el plan `dependencyResolution` con cada selección y su razón. Sólo tras tener un plan válido genera/actualiza los artefactos OpenSpec, el estado y el PR coordinador que ya pertenecen al flujo. |
| Salida | `orchestration-state.json` versionado con impacto, dependencias, SHA base o PR transitorio, razón de selección y siguiente acción; `sync.md` proyectado desde ese estado. |
| Condición de avance | Cada dependencia declarada tiene una única fuente verificable, remote autorizado, SHA de 40 caracteres y estado admisible. El plan pasa validación de esquema. |
| Bloqueos | Ticket/topología contradictorios, dos PR candidatos, SHA ausente, PR ajeno al ticket, repositorio inaccesible o estado de orquestación corrupto. En modo no interactivo el resultado debe ser `blocked` con código y acción; no se escoge un candidato por orden de respuesta. |
| Invariantes | No se modifica ningún satélite, no se crea worktree, no se hace `fetch`, `pull`, `checkout` o `detach` fuera del coordinador. Un reintento conserva la misma resolución y sólo informa deriva remota mediante `orchestrate:status`. |

#### Etapa 2 — Preparación aislada del workspace de desarrollo

| Aspecto | Definición |
|---|---|
| Propósito | Materializar sólo las fuentes que requiere el desarrollador sin alterar su copia de trabajo ni la de otro participante. |
| Responsable primario | Desarrollador; `opsxj:workspace:reconstruct` consume el plan creado en la etapa 1. |
| Entrada | Identificador de cambio y plan válido, ruta explícita de workspace limpio dedicado, catálogo y credenciales de lectura de los repositorios requeridos. |
| Proceso | El reconstructor valida que la ruta no sea un workspace activo no autorizado, comprueba limpieza/origin, crea o actualiza únicamente la carpeta dedicada, hace `fetch` de los SHA declarados y deja cada dependencia en el commit exacto. Para una dependencia de PR usa el `headSha` resuelto, no el nombre de rama. |
| Salida | Reporte de materialización: repos requeridos, SHA esperado/observado, remote, perfil, operaciones realizadas y diferencias detectadas. |
| Condición de avance | Todos los SHA de desarrollo se obtuvieron del remote autorizado y coinciden con el plan; ninguna copia activa contiene mutaciones de la materialización. |
| Bloqueos | Ruta insegura o dirty, origin distinto, SHA no disponible, permiso de lectura insuficiente o deriva que invalida el plan. La deriva se reporta; no se reemplaza un SHA sin resolución explícita. |
| Invariantes | `-DryRun` no crea directorios, clona, hace fetch ni checkout. El comando existente `workspace:reconstruct` es el único materializador; no se crea un segundo script de sincronización. |

#### Etapa 3 — Desarrollo y prueba focal por módulo

| Aspecto | Definición |
|---|---|
| Propósito | Implementar cada responsabilidad en su repositorio, con feedback rápido y sin esperar la integración completa. |
| Responsable primario | Desarrollador propietario del módulo; revisores técnicos validan contrato y alcance. |
| Entrada | Workspace preparado, rama del SCRUM en el repositorio afectado, contrato/topología vigente y dependencias materializadas. |
| Proceso | Se modifica solamente el módulo asignado y se ejecutan las pruebas focales pertinentes. Los cambios de contrato se diseñan compatibles hacia atrás cuando sea posible; si no lo son, se declara la estrategia excepcional de la sección 9.2. El desarrollador consulta `orchestrate:status` si otra dependencia evoluciona. |
| Salida | Cambios locales, pruebas focales y evidencia mínima para el PR modular. |
| Condición de avance | El cambio es compilable/pruebas focales satisfactorias en el snapshot preparado y no introduce una dependencia implícita no declarada. |
| Bloqueos | Fallo focal, dependencia no materializada, incompatibilidad de contrato, nuevo repositorio afectado no incluido en el plan o conflicto con el trabajo local de otro desarrollador. |
| Invariantes | Trabajar sobre una dependencia de PR es permitido para desarrollo, pero no autoriza incorporarla al manifiesto final ni asumir que está en `main`. |

#### Etapa 4 — Publicación modular y revisión

| Aspecto | Definición |
|---|---|
| Propósito | Convertir cambios locales verificados en propuestas revisables, aisladas y trazables por repositorio. |
| Responsable primario | Desarrollador del módulo; GitHub gestiona el PR; revisores del repositorio validan el cambio. |
| Entrada | Rama con cambio focal validado, metadatos SCRUM, pruebas ejecutadas y reglas del repositorio satélite. |
| Proceso | Se hace push explícito de cada rama afectada y se crea/actualiza un PR por módulo. El flujo registra URL, número, `headSha`, base, estado de revisión y relación con el SCRUM. `orchestrate:status` actualiza la vista de coordinación sólo a partir de estado remoto verificable. |
| Salida | PR modular revisable, ligado a un SHA exacto y al ticket. |
| Condición de avance | El PR tiene origen autorizado, base esperada, trazabilidad al SCRUM y las validaciones focales que el repositorio exija. |
| Bloqueos | Push rechazado, PR duplicado o con base incorrecta, falta de revisión requerida, checks fallidos o `headSha` distinto al evaluado. |
| Invariantes | No hay merge automático por publicar, ni commit marcador artificial para simular que un satélite fue modificado. Un repositorio con `traceability_only` o `no_code_change` no recibe PR funcional. |

#### Etapa 5 — Merge modular en orden de dependencia

| Aspecto | Definición |
|---|---|
| Propósito | Estabilizar los cambios de capa antes de fijar una versión integrada. |
| Responsable primario | Mantenedores con facultad de merge de cada repositorio; integrador coordina el orden y observa el estado. |
| Entrada | PRs modulares aprobados, checks requeridos satisfactorios y topología del ticket. |
| Proceso | Se fusionan PRs en el orden definido por el grafo —normalmente contratos/DTOs/modelos, repositorio, servicios y API—. Después de cada merge, OPSXJ consulta el SHA de merge real y actualiza el estado; no toma el SHA del `head` previo como sustituto. Si la compatibilidad permite otro orden, debe constar en el PR Plan. |
| Salida | Commits fusionados, inmutables y asociados al ticket, con el estado de dependencia actualizado. |
| Condición de avance | Todas las dependencias funcionales requeridas para integración se encuentran fusionadas, o están en una rama de integración excepcional aprobada. |
| Bloqueos | PR pendiente/fallido, merge queue, SHA de merge no recuperable, incompatibilidad entre capas o intento de usar una rama personal mutable como versión final. |
| Invariantes | OPSXJ puede observar y bloquear; no fusiona ni cambia visibilidad de repositorios. No exige tocar los siete repositorios: sólo los afectados y sus dependencias técnicas. |

#### Etapa 6 — Consolidación del snapshot funcional

| Aspecto | Definición |
|---|---|
| Propósito | Determinar la combinación exacta de los siete repositorios que será candidata a validación integrada. |
| Responsable primario | Integrador. |
| Entrada | Estado remoto de los PRs modulares, catálogo, commits fusionados/ramas de integración aprobadas y workspace limpio de integración. |
| Proceso | El integrador resuelve los siete repositorios backend desde sus remotes autorizados. Para cada uno registra nombre canónico, remote, SHA y fuente. El SHA del coordinador es el commit funcional anterior a la adición del manifiesto; la posterior adición del manifiesto está permitida por la allowlist de artefactos de integración y no cambia el código funcional descrito por el snapshot. |
| Salida | Snapshot funcional candidato, aún sin atestación, listo para ser serializado en un manifiesto. |
| Condición de avance | Existen exactamente siete repositorios requeridos, cada SHA es alcanzable e inmutable, los satélites no usan PRs transitorios y la solución corresponde al catálogo. |
| Bloqueos | Repositorio faltante/duplicado, remote no autorizado, SHA no alcanzable, satélite aún en PR, catálogo y solución con topologías distintas o cambios funcionales locales sin publicar. |
| Invariantes | El snapshot no se construye leyendo el estado de un workspace personal; se deriva de commits remotos explícitos. La carpeta de integración es desechable y no es una rama de desarrollo. |

#### Etapa 7 — Manifiesto, plan de validación e identidad de la unidad

| Aspecto | Definición |
|---|---|
| Propósito | Versionar el snapshot candidato y determinar exactamente qué validaciones son obligatorias. |
| Responsable primario | Integrador; OPSXJ genera y valida el artefacto; el PR coordinador lo contiene. |
| Entrada | Snapshot funcional de etapa 6, catálogo, `global.json`, política de paquetes, clasificador de cambios y perfiles de validación. |
| Proceso | Se genera `build-manifest.json` con los siete SHA, se valida contra catálogo/remotes y se calcula el digest normalizado. El clasificador produce el plan versionado de pruebas. Con el SHA funcional del coordinador, digest, SHA de satélites, perfil y versión del clasificador se obtiene `validationUnitId`. Se versionan manifiesto, plan y documentación permitida en el PR coordinador. |
| Salida | Manifiesto inmutable y unidad de validación identificable. |
| Condición de avance | El manifiesto es único para el cambio, válido, completo y usa sólo fuentes admisibles; el plan enumera de forma explícita builds/pruebas aplicables y no aplicables. |
| Bloqueos | Más de un manifiesto candidato, SHA transitorio de PR, perfil incompleto, cambio funcional posterior al SHA funcional o diferencias entre catálogo y manifiesto. |
| Invariantes | Cambiar documentación/evidencia permitida no modifica `validationUnitId`; cambiar código funcional, manifiesto, SHAs o perfil sí exige una nueva unidad. |

#### Etapa 8 — Validación local canónica en limpio

| Aspecto | Definición |
|---|---|
| Propósito | Detectar antes del consumo remoto si el mismo snapshot puede reconstruirse y superar las pruebas exigidas. |
| Responsable primario | Integrador o desarrollador autorizado con acceso a los siete repositorios. |
| Entrada | Manifiesto válido, workspace limpio dedicado y plan de validación de la etapa 7. |
| Proceso | `opsxj:workspace:reconstruct` materializa el manifiesto, ejecuta restore bloqueado cuando exista lock file, build `Release` de `DocuArchiCore.sln` y las pruebas definidas: .NET para backend, suite OPSXJ para tooling y `node --test` para `Tools/e2e-agent`. E2E con API/BD reales se ejecutan en un perfil independiente y autorizado, nunca por inferencia. |
| Salida | Reporte local sanitizado con `validationUnitId`, digest, SHA materializados, SDK, comandos, duración, resultados y causa de fallo si aplica. |
| Condición de avance | Build y todas las pruebas obligatorias terminan satisfactoriamente para el mismo manifiesto y perfil. |
| Bloqueos | Restore/build/prueba fallidos, lock file desactualizado, SDK distinto, SHA no materializable o ambiente live-E2E no autorizado. |
| Invariantes | Una validación local satisfactoria es preflight, no evidencia suficiente para merge. No se altera el workspace de desarrollo ni se ocultan fallos con un perfil reducido. |

#### Etapa 9 — Validación independiente en CI remoto

| Aspecto | Definición |
|---|---|
| Propósito | Confirmar el snapshot en un entorno limpio independiente y producir evidencia verificable por el gate. |
| Responsable primario | GitHub Actions/runner autorizado; integrador atiende fallos funcionales; administración de plataforma atiende capacidad/secretos. |
| Entrada | PR coordinador, manifiesto y plan válidos, `validationUnitId`, credenciales de lectura y runner disponible. |
| Proceso | El detector evalúa tanto el evento entrante como el diff completo del PR. El runner reconstruye desde el manifiesto, aplica el mismo perfil canónico y publica una atestación con SHAs, digest, perfil, checks y `runId`. La concurrencia pesada se agrupa por `validationUnitId`; un commit documental no la cancela. |
| Salida | Atestación remota `success`, `failed`, `cancelled` o `blocked`, asociada inequívocamente a la unidad. |
| Condición de avance | Existe una atestación exitosa de la misma unidad, con todos los jobs obligatorios ejecutados o declarados válidamente no aplicables. |
| Bloqueos | Cuota/capacidad, secreto/permiso de lectura, fallo de reconstrucción, test fallido, cancelación, atestación de otra unidad o clasificación insuficiente. |
| Invariantes | Un PR documental no puede convertir un build funcional pendiente o fallido en `docs_only` verde. La ausencia de capacidad queda visible como bloqueo, no se soluciona haciendo públicos repositorios. |

#### Etapa 10 — Gate de validación y merge coordinador

| Aspecto | Definición |
|---|---|
| Propósito | Autorizar el merge sólo cuando el estado actual del PR corresponde a evidencia remota suficiente. |
| Responsable primario | `validation-gate` como control automático; mantenedor autorizado ejecuta el merge final. |
| Entrada | PR coordinador, atestación remota, manifiesto, estado de orquestación, política de ramas y revisiones requeridas. |
| Proceso | El gate compara `validationUnitId`, SHA funcional, digest, perfil y heads materializados. Revisa que los commits posteriores al snapshot pertenezcan a la allowlist de evidencia/documentación y que todos los requisitos de revisión/merge estén satisfechos. El mantenedor realiza el merge manual conforme a la política del repositorio. |
| Salida | PR coordinador fusionado o estado bloqueado con causa concreta. |
| Condición de avance | Atestación compatible y exitosa, manifiesto vigente, cero cambios funcionales sin validar y aprobaciones exigidas. |
| Bloqueos | Atestación ausente/fallida/cancelada, unidad distinta, checks omitidos, nuevo cambio funcional, revisión faltante o protección de rama incumplida. |
| Invariantes | El gate no recompila, no inventa evidencia y no fusiona por sí mismo. La versión de merge del coordinador se registra como cierre del PR; no reemplaza retroactivamente el SHA funcional validado. |

#### Etapa 11 — Archive y cierre trazable

| Aspecto | Definición |
|---|---|
| Propósito | Cerrar el cambio OpenSpec y el ticket sin volver a modificar la unidad funcional validada. |
| Responsable primario | Integrador o responsable del ticket; OPSXJ verifica el estado. |
| Entrada | PR coordinador y PRs satélite requeridos fusionados, `validation-gate` satisfactorio, atestación remota, tareas OpenSpec completadas y evidencia local/remota disponible. |
| Proceso | `orchestrate:archive` consulta el estado remoto, confirma merges y tareas, consolida referencias de manifest, `validationUnitId`, PR/run y resultados sanitizados. La validación de archive es estructural y documental; no ejecuta nuevamente restore, build ni pruebas pesadas. |
| Salida | Cambio archivado, evidencia consolidada y transición Jira de cierre según la política vigente. |
| Condición de cierre | El archive referencia la misma unidad validada, no hay PR funcional pendiente y la evidencia permite reconstruir qué fuentes/pruebas aprobaron el cambio. |
| Bloqueos | Merge pendiente, tarea OpenSpec sin completar, atestación no verificable, estado remoto inconsistente o intento de archivar con cambio funcional posterior no validado. |
| Invariantes | El archive no crea commits funcionales, no reabre CI pesada y no sustituye la verificación remota por un resumen manual. |

### 9.2 Tratamiento de cambios incompatibles por etapas

El modelo funciona mejor cuando los módulos pueden mantenerse compatibles durante una ventana de merge. Ejemplo: un DTO agrega un campo opcional, servicios aceptan el contrato anterior y nuevo, y API adopta el nuevo campo después.

Cuando no sea posible mantener compatibilidad hacia atrás, el ticket debe declarar una estrategia de integración excepcional:

1. Ramas de integración explícitas y protegidas en los repositorios participantes.
2. Manifiesto que apunte a los SHA de dichas ramas, no a ramas personales.
3. Validación completa antes de promover todos los cambios a sus `main`.
4. Plan de despliegue/rollback que evite dejar producción o `main` en un contrato parcialmente incompatible.

Esta excepción debe ser aprobada en el diseño del ticket; no debe deducirse automáticamente.

## 10. Matriz de permisos

| Perfil | Lectura | Escritura | Puede ejecutar reconstrucción integrada | Puede aprobar/merge |
|---|---|---|---|---|
| Desarrollador de módulo | Su repo y dependencias mínimas autorizadas. | Su repositorio asignado. | Sólo si tiene lectura de todos los repos requeridos o usa un entorno proporcionado. | Según política del repositorio. |
| Integrador | Los siete repos backend y coordinador. | Coordinador y repos autorizados. | Sí, en workspace dedicado. | Según política de integración. |
| CI | Lectura de los siete repos y paquetes internos. | Ninguna sobre código; sólo checks/artefactos autorizados. | Sí, en runner efímero. | No. |
| QA/funcional | No requiere lectura de fuentes backend. | Ninguna. | No; consume ambiente, API o artefacto. | No. |
| Administrador GitHub | Según función administrativa. | Configuración de protecciones, secretos y equipos. | No necesariamente. | Configura política, no sustituye revisión técnica. |

El manifiesto no concede acceso. Si una persona no puede leer un repositorio requerido, no puede reconstruir desde fuente esa integración. Las alternativas son conceder lectura mínima, entregar artefactos o publicar paquetes internos; no exponer temporalmente repositorios privados.

## 11. Criterios de aceptación arquitectónica

1. `opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive` crea una resolución explícita de dependencias sin pedir selección manual ni hacer sincronización repo por repo.
2. Un repositorio dirty nunca es cambiado automáticamente por resolución o manifestación.
3. Un manifiesto válido materializa exactamente los siete SHA requeridos y falla si un remote/SHA no coincide.
4. El mismo manifiesto produce el mismo grafo de fuentes en un workspace local limpio y en CI.
5. El perfil backend usa build `Release` y pruebas .NET tanto local como remotamente.
6. Un cambio en `Tools/e2e-agent` ejecuta pruebas Node deterministas en CI.
7. Una nueva prueba OPSXJ añadida a un cambio relevante es incluida por el perfil declarado, no omitida por una lista fija no revisada.
8. Un commit documental posterior no lanza otra reconstrucción completa y tampoco puede ocultar una atestación ausente o fallida.
9. Un cambio funcional posterior invalida la atestación previa, exige manifiesto nuevo y bloquea merge hasta completar la nueva validación.
10. Un límite de cuota/capacidad de CI deja el PR bloqueado con causa explícita, no verde artificialmente.
11. Una ejecución pesada en curso no es cancelada por un commit documental de la misma unidad funcional.
12. Un ticket que toca todos los repositorios puede completar PRs modulares, construir un manifiesto integrado y validar una única versión final trazable.
13. Si existen dos PR candidatos, un SHA inaccesible o permisos insuficientes, el comando no interactivo se bloquea antes de publicar el PR coordinador y entrega el código/acción correctivos.
14. Un reintento del mismo comando conserva la resolución inicial; `orchestrate:status` muestra cualquier deriva remota sin modificar la selección.
15. Las pruebas automatizadas cubren estado `1.0`, estado nuevo, creación idempotente, conflicto de topología, ambigüedad de PR, falta de permisos y garantía de que `orchestrate:new` no invoca materialización de satélites.

## 12. Alternativas evaluadas

| Alternativa | Beneficio | Riesgo o costo | Decisión recomendada |
|---|---|---|---|
| Conservar la práctica actual | No requiere inversión inmediata. | Combinaciones no fijadas, tests omitidos, falsos verdes y repetición de CI. | Rechazar. |
| Eliminar CI remoto y confiar en equipos locales | Reduce consumo GitHub-hosted. | No existe validación limpia compartida ni gate confiable. | Rechazar para integración multi-repo. |
| Ejecutar CI completo por cada push | Modelo simple de explicar. | Alto desgaste, cancelaciones y compilaciones repetidas sin nueva información. | Rechazar. |
| Multi-repo con manifiesto + validación selectiva + gate | Reproducibilidad, trazabilidad y costo acotado. | Requiere implementar contratos, pruebas y operación administrativa del gate. | Adoptar. |
| Submódulos Git | Versionan referencias de repos. | Añaden experiencia Git compleja y no reemplazan catálogo, permisos, pruebas ni gate. | No adoptar por ahora. |
| Monorepo | Simplifica atomicidad y referencias locales. | Migración de alto costo, permisos y ownership distintos; no soluciona por sí solo pruebas/gates. | Evaluar a largo plazo, fuera de esta decisión. |
| Paquetes NuGet internos para contratos | Reduce clones necesarios en trabajo diario. | Requiere versionado, feed, compatibilidad y proceso de publicación. | Evolución de mediano plazo. |
| Runner autohospedado limpio | Reduce dependencia de cuota GitHub-hosted. | Operación, endurecimiento, mantenimiento y secretos. | Alternativa si la cuota persiste. |

## 13. Riesgos y mitigaciones

| Riesgo | Impacto | Mitigación requerida |
|---|---|---|
| Manifiesto generado desde SHA equivocado | Se valida una combinación que no corresponde al ticket. | Validar remote, SHA, relación con PR y allowlist posterior al SHA funcional. |
| Dependencia de PR no fusionado desaparece o cambia | Desarrollo no reproducible. | Registrar SHA, no rama; restringirla a desarrollo; usar commits fusionados para integración final. |
| `checkout --detach` en workspace activo | Pérdida de contexto o interrupción del desarrollador. | Workspace dedicado obligatorio y guardas de dirty/branch. |
| NuGet resuelve otra dependencia | Igual código, resultado distinto. | Lock files, `RestoreLockedMode=true`, fuente de paquetes autorizada. |
| CI insuficiente por clasificación | Merge con cobertura incompleta. | Plan de validación versionado + gate que valida cada check requerido. |
| Commit documental cancela CI funcional | Se pierde trabajo y aparece verde falso. | Grupos de concurrencia separados: pesado por unidad, gate por PR. |
| Límite de CI remoto | Flujo bloqueado. | Preflight local, una ejecución por unidad, cache y alternativa aprobada de runner. |
| Cambio transversal no compatible | `main` puede quedar temporalmente inconsistente. | Compatibilidad hacia atrás o ramas de integración declaradas. |
| Falta de acceso a repos | Desarrollador no puede compilar desde fuente. | Lectura mínima, paquetes internos o artefactos; nunca hacer público el código. |

## 14. Hoja de ruta de implementación sugerida

La implementación debe ocurrir en un cambio OpenSpec nuevo, no directamente desde este documento.

| Fase | Entregable | Dependencia | Resultado medible |
|---|---|---|---|
| 0. Contrato y pruebas | Fijar fixtures Git multi-repo y pruebas de `orchestrate:new`: creación, reintento, estado 1.0, ambigüedad, permiso y ausencia de mutación satélite. | Ninguna. | Se pueden demostrar los casos de éxito y rechazo antes de mutar el flujo. |
| 1. Integración con el inicio existente | Versionar el estado y añadir el resolver dentro de `orchestrate:new`; separar internamente artefactos de publicación sin cambiar su interfaz pública. | Fase 0. | El comando no interactivo crea un plan determinista o se bloquea antes de publicar. |
| 2. Seguridad del reconstructor | Reutilizar `workspace:reconstruct`; hacer que consuma el plan, aislar perfil integrado, corregir `DryRun` y proteger workspaces dirty. | Fase 1. | Materialización segura en carpeta dedicada. |
| 3. Validación local canónica | Perfil Release + pruebas condicionales + reporte normalizado. | Fases 1 y 2. | Local y CI comparten el mismo plan de validación. |
| 4. Plan y atestación remota | Detector versionado, jobs por perfil y atestación. | Fase 3. | Una validación independiente por unidad funcional. |
| 5. Gate y concurrencia | Gate requerido, grupos separados y protección administrativa. | Fase 4 + aprobación GitHub. | No hay falso verde ni cancelación documental de build funcional. |
| 6. Dependencias NuGet | Lock files y restore bloqueado. | Evaluación de paquetes y feed. | Restore reproducible. |
| 7. Evolución | Paquetes internos para contratos y/o runner alternativo. | Métricas de uso. | Menor necesidad de clones para desarrollo diario. |

### Restricciones de implementación

- No cambiar visibilidad de repositorios para ejecutar CI.
- No hacer push directo a `main`, force push, reset destructivo ni limpieza automática de workspaces.
- No sustituir una prueba de integración por build aislado de un satélite.
- No usar resultados locales como único requisito de merge.
- No activar un gate requerido hasta contar con migración para cambios legacy y evidencia de su estabilidad.

## 15. Decisiones solicitadas al comité arquitectónico

1. Aprobar `DocuArchiCore` como coordinador técnico de integración, sin centralizar el código de satélites.
2. Aprobar manifiesto obligatorio para toda unidad funcional multi-repo.
3. Aprobar la separación de workspace de desarrollo y workspace limpio de integración.
4. Aprobar CI remoto selectivo una vez por unidad funcional, con gate liviano para evidencia/archive.
5. Aprobar el principio de que un PR sin atestación compatible se bloquea aunque un commit documental tenga check verde.
6. Definir quiénes tendrán rol de integrador y acceso de lectura multi-repo.
7. Autorizar posteriormente el cambio administrativo de protección de rama que exija `validation-gate`.
8. Decidir si el equipo financiará GitHub-hosted CI o evaluará un runner alternativo, sin relajar el criterio de validación.
9. Priorizar lock files NuGet y evaluar paquetes internos como evolución de mediano plazo.

## 16. Conclusión

La decisión propuesta no añade burocracia por sí misma: reemplaza sincronización manual, compilaciones ambiguas y CI repetida por una versión integrada identificable. El desarrollo sigue distribuido por repositorio; la integración se centraliza sólo en su definición, no en la propiedad del código.

El criterio de éxito es simple: dado un manifiesto, un integrador local y el CI remoto deben poder materializar los mismos siete commits, ejecutar el mismo perfil de validación y llegar al mismo resultado. Si no existe esa atestación, el sistema debe declarar el ticket bloqueado, no verde.
