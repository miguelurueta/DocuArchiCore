# Guía Spec-Driven para el bootstrap del monorepo backend

Fecha: 2026-09-16

## 0. Instrucción para el agente ejecutor

Copiar y entregar el siguiente bloque al agente Codex que realizará la migración:

```text
Actúa como arquitecto senior especializado en .NET, Git, OpenSpec, GitHub Actions
e IIS. Ejecuta la migración descrita en
Docs/Architecture/Opsxj/Core/Exploracion/GUIA-SPEC-DRIVEN-BOOTSTRAP-MONOREPO.md
usando el cambio OpenSpec backend-monorepo-bootstrap como fuente de verdad.

Antes de actuar:
1. Lee completamente esta guía.
2. Lee INVENTARIO-AS-IS-BACKEND-DOTNET.md.
3. Lee TOPOLOGIA-AS-IS-DESPLIEGUE-IIS.md.
4. Lee PLAN-OPERATIVO-GIT-MIGRACION-MONOREPO-Y-NUEVO-CI.md.
5. Inspecciona el estado real de los siete repositorios.
6. No uses opsxj:orchestrate:new para crear el cambio bootstrap.

Flujo obligatorio:
1. Crea o completa los artefactos Spec-Driven del cambio.
2. Presenta proposal, design, specs y tasks para aprobación.
3. No implementes antes de recibir la aprobación.
4. Refina tasks.md en tareas atómicas y trazables.
5. Ejecuta openspec.cmd validate backend-monorepo-bootstrap --strict.
6. Implementa con /opsx:apply, una tarea verificable a la vez.
7. Marca una tarea completa únicamente cuando su verificación pase.
8. Mantén un reporte de avance, evidencia, bloqueos y siguiente gate.

Autonomía autorizada:
- inspección de archivos, Git, proyectos, solución y workflows;
- creación y actualización de artefactos OpenSpec;
- cambios locales dentro de la rama bootstrap aprobada;
- importación local con git subtree según los tags aprobados;
- actualización local de solución, referencias, OPSXJ, pruebas y CI;
- restore, build, test y dotnet publish local;
- validación local con opsxdeploy doctor;
- generación de evidencia local.

Detente y solicita autorización antes de:
- crear o publicar tags;
- hacer push;
- crear, actualizar o mergear PR;
- cambiar branch protection, secrets o visibilidad;
- congelar o archivar repositorios;
- ejecutar acciones sobre IIS;
- reciclar App Pools;
- copiar paquetes a C:\inetpub;
- modificar C:\AppData\DocuArchiApi;
- ejecutar cualquier operación destructiva o difícil de revertir.

Restricciones:
- no modificar lógica funcional;
- no corregir deuda técnica ajena a la migración;
- no importar DocuArchiCore.Front, DocuArchiCore.Web ni DocuarchiOrchest;
- no fusionar proyectos, assemblies, namespaces ni composition roots;
- no usar git reset --hard, force push ni reescritura de main;
- no usar --squash en git subtree;
- no afirmar que una validación pasó si no se ejecutó;
- preservar C:\AppData\DocuArchiApi;
- publicar solamente DocuArchi.Api; DocuArchiCore debe compilar, no incluirse
  en el paquete IIS.

Ante un fallo:
- detén la fase actual;
- conserva el estado recuperable;
- identifica comando, salida, repositorio y tarea OpenSpec;
- distingue fallo preexistente de regresión introducida;
- propone alternativas sin ampliar el alcance;
- no continúes al siguiente gate hasta resolverlo o recibir autorización.

Formato de actualización durante la ejecución:
- Fase y tarea OpenSpec actual.
- Archivos o repositorios afectados.
- Comandos ejecutados.
- Resultado verificable.
- Riesgos o desviaciones.
- Próximo paso.
- Autorización requerida, cuando aplique.

Criterio de finalización:
- todos los artefactos OpenSpec completos y válidos;
- todas las tareas marcadas y verificadas;
- solución completa restaurada, compilada y probada;
- ambos hosts compilados;
- paquete DocuArchi.Api validado;
- CI monorepo verde;
- rollback documentado y ensayado;
- primer PR mergeado con autorización;
- SCRUM piloto confirmado con una rama, un PR, un SHA y un CI;
- cambio OpenSpec listo para archivar.
```

El bloque anterior autoriza trabajo local reversible dentro del alcance aprobado. No constituye autorización anticipada para operaciones remotas, infraestructura o producción.

## 1. Regla de ejecución

El primer cambio no usa `opsxj:orchestrate:new`, porque el orquestador vigente crea ramas y PR multi-repo.

```text
Primer cambio:
  OpenSpec + rama manual + PR manual

Después del cutover:
  OpenSpec + OPSXJ monorepo
```

Nombre del cambio:

```text
backend-monorepo-bootstrap
```

Repositorio de trabajo:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore
```

## 2. Precondiciones

- No mezclar cambios de un SCRUM funcional.
- No ejecutar comandos de migración con worktrees sucios.
- No importar Front, Web ni `DocuarchiOrchest`.
- No cambiar lógica productiva durante el traslado.
- No crear tags, pushes o PR sin autorización explícita.
- Usar `openspec.cmd`; `openspec.ps1` está bloqueado por la política local.
- `PRECHECK-EJECUTABLE-MIGRACION.md` debe estar en `PASS` antes de importar.
- La herramienta de importación debe superar un ensayo descartable. Actualmente `git subtree` está bloqueado por una instalación rota.

Diagnóstico inicial:

```powershell
Set-Location 'D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore'
git status --short --branch
git remote -v
openspec.cmd list --json
```

Gate: resolver cambios locales ajenos antes de crear la rama. No usar `git reset --hard`.

## 3. Crear la rama bootstrap

```powershell
git switch main
git fetch origin main
git pull --ff-only origin main
git switch -c architecture/backend-monorepo-bootstrap
```

Verificar:

```powershell
git branch --show-current
git status --short --branch
```

Resultado esperado:

```text
architecture/backend-monorepo-bootstrap
```

## 4. Crear el cambio OpenSpec

Con Codex:

```text
/opsx:propose backend-monorepo-bootstrap
```

Alternativa CLI:

```powershell
openspec.cmd new change "backend-monorepo-bootstrap"
openspec.cmd status --change backend-monorepo-bootstrap --json
```

OpenSpec debe crear:

```text
openspec/changes/backend-monorepo-bootstrap/
├── .openspec.yaml
├── proposal.md
├── design.md
├── specs/
└── tasks.md
```

## 5. Generar y revisar artefactos

Codex debe consultar las instrucciones reales antes de crear cada archivo:

```powershell
openspec.cmd status --change backend-monorepo-bootstrap --json
openspec.cmd instructions proposal --change backend-monorepo-bootstrap --json
openspec.cmd instructions design --change backend-monorepo-bootstrap --json
openspec.cmd instructions specs --change backend-monorepo-bootstrap --json
openspec.cmd instructions tasks --change backend-monorepo-bootstrap --json
```

El diseño debe contener como mínimo:

- siete proyectos backend;
- dos hosts compilables;
- `DocuArchi.Api` como `deployProject`;
- API y Core dentro de `buildHosts`;
- importación con `git subtree` sin `--squash`;
- un SHA, una rama y un PR;
- CI con checkout único;
- compatibilidad temporal de OPSXJ;
- publicación IIS exclusiva de API;
- preservación de `C:\AppData\DocuArchiApi`;
- cutover y rollback;
- exclusión de Front, Web y `DocuarchiOrchest`.

Gate: el usuario revisa y aprueba `proposal.md`, `design.md` y las especificaciones antes de implementar.

## 6. Refinar tareas atómicas

Solicitar a Codex:

```text
Usa openspec-plan-atomic-tasks para backend-monorepo-bootstrap. No implementes todavía.
```

Las tareas deben quedar ordenadas así:

1. Capturar línea base y PR activos.
2. Preparar tags de corte.
3. Resolver el Git anidado de Abstractions.
4. Importar cada repositorio.
5. Reorganizar Core.
6. Actualizar solución y referencias.
7. Restaurar, compilar y probar.
8. Adaptar catálogo y Workspace Guard.
9. Adaptar comandos OPSXJ.
10. Crear manifest y workflow monorepo.
11. Validar paquete IIS.
12. Ensayar rollback.
13. Crear PR, ejecutar CI y realizar cutover.

Cada tarea debe identificar archivo o área, decisión/requisito de origen y verificación observable.

## 7. Validar antes de implementar

```powershell
openspec.cmd status --change backend-monorepo-bootstrap
openspec.cmd validate backend-monorepo-bootstrap --strict
```

No iniciar implementación si la validación estricta falla o existen decisiones pendientes.

## 8. Implementar con Codex

```text
/opsx:apply backend-monorepo-bootstrap
```

Instrucción recomendada:

```text
Implementa backend-monorepo-bootstrap por fases. Ejecuta una tarea atómica,
verifícala y actualiza tasks.md. Detente antes de tags remotos, pushes,
PR, branch protection, visibilidad o cambios IIS.
```

Codex debe ejecutar las tareas desde los artefactos OpenSpec y marcar una tarea solamente después de su verificación.

## 9. Comandos de importación

Los siguientes comandos son el contrato previsto, no una autorización de ejecución. Actualmente `git subtree` está bloqueado en esta máquina. Solo pueden usarse después de repararlo y probarlo en un clon descartable. Los nombres y tags finales deben provenir de la línea base aprobada.

```powershell
git remote add migration-api https://github.com/miguelurueta/DocuArchi.Api.git
git remote add migration-abstractions https://github.com/miguelurueta/DocuArchiCore.Abstractions.git
git remote add migration-dtos https://github.com/miguelurueta/MiApp.DTOs.git
git remote add migration-models https://github.com/miguelurueta/MiApp.Models.git
git remote add migration-repository https://github.com/miguelurueta/MiApp.Repository.git
git remote add migration-services https://github.com/miguelurueta/MiApp.Services.git
```

Obtener los tags aprobados:

```powershell
git fetch migration-api --tags
git fetch migration-abstractions --tags
git fetch migration-dtos --tags
git fetch migration-models --tags
git fetch migration-repository --tags
git fetch migration-services --tags
```

Importar uno por uno, verificando cada operación:

```powershell
git subtree add --prefix=src/DocuArchi.Api migration-api <tag-corte>
git subtree add --prefix=src/DocuArchiCore.Abstractions migration-abstractions <tag-corte>
git subtree add --prefix=src/MiApp.DTOs migration-dtos <tag-corte>
git subtree add --prefix=src/MiApp.Models migration-models <tag-corte>
git subtree add --prefix=src/MiApp.Repository migration-repository <tag-corte>
git subtree add --prefix=src/MiApp.Services migration-services <tag-corte>
```

No utilizar `--squash`. Después de cada importación:

```powershell
git status --short
git log --oneline --all -- src/<proyecto> | Select-Object -First 20
```

Los remotos temporales se eliminan solamente después de validar todos los historiales:

```powershell
git remote remove migration-api
git remote remove migration-abstractions
git remote remove migration-dtos
git remote remove migration-models
git remote remove migration-repository
git remote remove migration-services
```

## 10. Validación .NET

```powershell
dotnet restore DocuArchiBackend.sln --locked-mode
dotnet build DocuArchiBackend.sln --configuration Release --no-restore
dotnet test DocuArchiBackend.sln --configuration Release --no-build
```

Validar ambos hosts:

```powershell
dotnet build src/DocuArchi.Api/DocuArchi.Api.csproj --configuration Release --no-restore
dotnet build src/DocuArchiCore/DocuArchiCore.csproj --configuration Release --no-restore
```

Validar publicación:

```powershell
dotnet publish src/DocuArchi.Api/DocuArchi.Api.csproj `
  --configuration Release `
  --no-build `
  --output .tmp/publish-api

powershell -NoProfile -ExecutionPolicy Bypass `
  -File src/DocuArchiCore/Tools/iis-deploy/opsxdeploy.ps1 `
  doctor `
  --publishPath .tmp/publish-api
```

El paquete debe contener API, Abstractions, DTOs, Models, Repository y Services; no debe contener `DocuArchiCore.dll` ni secretos.

## 11. Validar OpenSpec al finalizar

```powershell
openspec.cmd status --change backend-monorepo-bootstrap
openspec.cmd validate backend-monorepo-bootstrap --strict
```

Verificar que `tasks.md` no tenga tareas pendientes:

```powershell
rg -n '^- \[ \]' openspec/changes/backend-monorepo-bootstrap/tasks.md
```

Resultado esperado: ninguna coincidencia.

## 12. Crear el primer PR manual

Revisar antes de preparar el commit:

```powershell
git status --short
git diff --check
git diff --stat
```

Después de aprobación:

```powershell
git add <rutas-revisadas>
git commit -m "ARCH: bootstrap backend monorepo"
git push --set-upstream origin architecture/backend-monorepo-bootstrap
```

Crear el PR:

```powershell
gh pr create `
  --base main `
  --head architecture/backend-monorepo-bootstrap `
  --title "ARCH: bootstrap backend monorepo" `
  --body-file <archivo-descripcion-pr>
```

El PR debe incluir línea base, tags, proyectos importados, resultados de pruebas, validación del paquete y rollback.

## 13. CI y merge

Checks mínimos:

```text
Checkout único
Restore bloqueado
Build solución
Tests
Build API
Build Core
Publish/doctor API
Pruebas OPSXJ
Pruebas documentales
Atestación
Immutable validation gate
```

Consultar:

```powershell
gh pr checks <numero-pr> --watch
gh pr view <numero-pr> --json mergeStateStatus,statusCheckRollup
```

No mergear si el CI no terminó correctamente. El merge debe realizarse únicamente después de la aprobación del cutover.

## 14. Cutover y piloto

Después del merge:

1. Activar branch protection del nuevo CI.
2. Declarar `workspace.layout=monorepo`.
3. Deshabilitar creación de PR satélite.
4. Mantener los repositorios anteriores privados y read-only.
5. Ejecutar un SCRUM piloto con el nuevo OPSXJ.
6. Confirmar una rama, un PR, un SHA y un CI.

Comando esperado después del cutover:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

## 15. Archivar OpenSpec

Solo después del merge y del piloto satisfactorio:

```text
/opsx:archive backend-monorepo-bootstrap
```

Antes de archivar:

```powershell
openspec.cmd status --change backend-monorepo-bootstrap
openspec.cmd validate backend-monorepo-bootstrap --strict
```

Resultado esperado:

```text
openspec/changes/archive/YYYY-MM-DD-backend-monorepo-bootstrap/
```

## 16. Puntos de detención obligatoria

Codex debe detenerse y pedir autorización antes de:

- crear o publicar tags;
- hacer push;
- crear o mergear PR;
- cambiar branch protection;
- cambiar visibilidad;
- archivar repositorios;
- copiar paquetes a IIS;
- reciclar App Pools;
- modificar `C:\AppData\DocuArchiApi`.

Un fallo de build, CI, paquete o rollback impide continuar al siguiente gate.
