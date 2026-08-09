## Context

- Jira issue key: SCRUM-367
- Jira summary: ACTUALIZACION-ARCHIVADO-OPSX
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-367

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-05 - Corregir cierre de opsxj:orchestrate:archive con consistencia remota y preservacion local Metadata Campo Valor Tipo Correccion de tooling y gobernanza enterprise Dominio Arquitectura / Orquestador Componente Tools/jira-open/opsxj.ps1 Flujos impactados Git local, GitHub PR/CI, OpenSpec y Jira Comandos impactados orchestrate:archive y orchestrate:status Evidencia base Corrida SCRUM-365 (idRutaWorkflow) Prioridad Alta Objetivo Declarar el cierre solo si el archive esta integrado en origin/main, sin alterar el checkout del usuario Prompt ## ROL ESPERADO

Actua como arquitecto senior de plataforma interna para DocuArchiCore, experto en PowerShell, Git CLI, GitHub CLI, OpenSpec, Jira, CI/CD, worktrees y gobernanza multi-repo.

Implementa una correccion quirurgica al cierre de opsxj:orchestrate:archive. No reescribas el orquestador ni modifiques funcionalidades de negocio. El cambio debe concentrarse en Tools/jira-open/opsxj.ps1, sus pruebas focales, las especificaciones OpenSpec que correspondan y la documentacion tecnica del orquestador.

---

# Diagnostico confirmado

En SCRUM-365 ocurrieron estos estados incompatibles:

~~~~text
PR funcional/coordinador integrado en main
PR documental de cierre integrado posteriormente en main
archive creado y publicado en el branch funcional del SCRUM
Jira transicionado a Finalizado
orchestrate:status reportando archived desde el checkout local
origin/main sin el commit de archive La causa se encuentra en el orden y la fuente de verdad del flujo actual: Ensure-ArchiveWorkingBranch hace checkout del branch local del change cuando el checkout actual no coincide con el nombre del change. Ese branch puede estar atrasado respecto de origin/main; tasks.md, sync.md y las evidencias se leen desde una version obsoleta. Push-OrchestratorArchive commitea y hace push sobre el branch actual, que puede ser un branch funcional con su PR ya cerrado. Finalize-OrchestratorArchiveToMain solo se ejecuta si OPSXJ_ENABLE_ARCHIVE_CLOSEOUT_PR esta activo; por defecto se omite. Invoke-Archive transiciona Jira a Finalizado antes de demostrar que el archive fue integrado en origin/main. orchestrate:status considera archived si encuentra un directorio de archive en el checkout consultado, sin exigir que el archive exista en la rama base remota. El resultado hace que Jira, OpenSpec, el branch local y main puedan afirmar cosas distintas. Objetivo principal Convertir el cierre de archive en un flujo remoto, verificable y recuperable: origin/main validado
  -> worktree aislado + branch tecnico de archive
  -> validar y preparar archive
  -> commit/push
  -> PR de archive + CI
  -> merge confirmado en origin/main
  -> verificar OpenSpec remoto
  -> Jira Finalizado
  -> cleanup origin/main debe ser la unica fuente de verdad para declarar el cambio como archivado y finalizado. Restricciones criticas 1. No reducir gobernanza existente Conservar todas las compuertas que correspondan: OpenSpec validate --strict
docs-review
architecture-review.json
validacion de tareas completas
validacion de sync.md
validacion de PRs multi-repo merged
workspace guard estricto
evidencia de build, Swagger/API y E2E cuando aplique
GitHub CI/checks
trazabilidad Jira
modo -NonInteractive -NonInteractive significa que no solicita input ni abre UI; nunca significa omitir validaciones. Mantener prohibidos -NoValidate y -SkipJira en el archive orquestado. 2. Preservar por completo el checkout original El archive debe ejecutarse en un worktree aislado. El checkout desde el cual el usuario invoca el comando no puede cambiar de branch ni modificar su estado. Prohibido dentro de este cambio: git reset
git reset --hard
git clean
git checkout -- <path>
git restore <path>
git stash
git push --force
git push origin main
merge o rebase implicito en el checkout del usuario Antes de iniciar, capturar y conservar como evidencia: branch original
HEAD original
git status --porcelain=v1 original Al finalizar, comparar el mismo estado. Si cambio, devolver error critico y conservar el worktree de archive para diagnostico. Los archivos sin commit, no rastreados, commits locales y ramas locales del usuario deben quedar intactos. 3. No usar el branch funcional como branch de archive No reutilizar <changeName> ni otro branch de implementacion para el commit de archive. El nombre canonico debe ser: archive/<changeName> El branch debe nacer del SHA exacto de origin/main previamente validado. Si ya existe un branch o PR de archive: reutilizarlo solo si pertenece al mismo change y su base es compatible;
no sobrescribirlo;
no hacer force push;
mostrar URL y estado;
fallar si contiene cambios ajenos o una base incompatible. 4. Ningun push directo a main Todo cambio de archive debe pasar por un PR dedicado: archive/<changeName> -> main El PR se crea o reutiliza de manera deterministica y respeta la proteccion de main. El merge automatico solo puede suceder con una opcion publica y explicita, por ejemplo -AutoMerge, que valide los checks aprobados. Por defecto debe crear/reutilizar el PR y devolver la siguiente accion; no debe hacer merge silencioso. No ocultar este comportamiento detras de OPSXJ_ENABLE_ARCHIVE_CLOSEOUT_PR. Si se conserva temporalmente, documentarla como deprecada y evitar que produzca un falso estado archived. 5. Ventana temporal public/private para limites de GitHub Actions El repositorio ya provee el comando canonico de visibilidad: npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility public
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility public -ConfirmVisibilityChange
npm.cmd --prefix Tools/jira-open run opsxj:repo-visibility -- -Visibility private -ConfirmVisibilityChange Tambien existen el helper Invoke-TemporaryRepositoryVisibility y el opt-in -TemporaryPublicRepos en orchestrate:publish. Reutilizar esos componentes; no implementar un segundo mecanismo de GitHub CLI ni comandos gh repo edit paralelos. Agregar -TemporaryPublicRepos de forma compatible a orchestrate:archive. Debe activar una unica ventana transaccional solo cuando exista evidencia de que GitHub Actions esta bloqueado por limites de minutos, facturacion o visibilidad de repositorios privados. Un timeout generico de CI no es evidencia suficiente: conservar el diagnostico de GitHub y devolver un bloqueo accionable si la causa no puede clasificarse. La ventana debe usar exclusivamente los repos impactados que resuelve sync.md y seguir este orden: 1. capturar y registrar la visibilidad inicial individual de cada repo;
2. pasar a public solamente los repos impactados que eran private;
3. crear/reutilizar PR de archive;
4. esperar y validar checks de GitHub Actions dentro de un timeout configurado y reportado;
5. mergear el PR solo cuando los checks requeridos sean PASS;
6. ejecutar las validaciones CLI post-merge contra origin/main;
7. restaurar la visibilidad original de cada repo y verificarla;
8. transicionar Jira a Finalizado solamente despues de restaurar y verificar la privacidad. No asumir que todos los repos deben terminar private: restaurar exactamente la visibilidad capturada al inicio. Si la restauracion falla, marcar el estado critico archive_merged_visibility_restore_pending, mostrar el comando de reparacion exacto, mantener Jira sin finalizar y no eliminar evidencia ni worktree. La salida y los logs estructurados deben incluir: repos incluidos y razon de impacto;
visibilidad inicial, destino y visibilidad verificada por repositorio;
causa clasificada del bloqueo de Actions;
timeout aplicado y duracion de espera de checks;
URL y estado del PR;
resultado de merge;
resultado de restauracion;
publicPrivateOpenMs, githubChecksMs, mergeMs, cliWorkflowValidationMs y publicPrivateCloseMs. 6. Jira se cierra al final Jira solo puede pasar a Finalizado cuando se demuestre que: el PR de archive esta MERGED;
el commit de archive es ancestro de origin/main;
openspec/changes/<changeName> no existe en origin/main;
openspec/changes/archive/<fecha>-<changeName> existe en origin/main;
la spec consolidada en openspec/specs existe y valida. Si el PR fue merged pero Jira falla, reportar: archive_merged_jira_pending En el reintento no recrear el archive ni duplicar el PR; verificar el estado remoto y reintentar solamente Jira. Diseno de implementacion obligatorio A. Fuente de verdad remota Antes de cualquier operacion que modifique archivos: git fetch origin main Resolver baseSha desde origin/main y usarlo durante toda la corrida. No tomar el branch local actual como entrada funcional del archive. Leer desde baseSha o desde el worktree creado a partir de el: tasks.md
sync.md
architecture-review.json
PR Composition Strategy
evidencia de validacion Si el change no esta activo en origin/main, buscarlo en el archive de origin/main: si ya existe archive integrado: no recrearlo; resolver Jira pendiente o devolver completed;
si no existe activo ni archive: FAIL accionable. B. Worktree aislado Crear una funcion dedicada, por ejemplo New-OrchestratedArchiveWorktree. Responsabilidades minimas: 1. crear una ruta temporal propia y validada, nunca sobre una ruta del usuario;
2. crear/reutilizar archive/<changeName> desde origin/main;
3. ejecutar git worktree add en esa ruta;
4. devolver ruta, branch y baseSha;
5. nunca hacer checkout ni pull sobre el checkout original;
6. limpiar solo el worktree creado por esta corrida y solo cuando sea seguro. La metadata debe marcar propietario, issue, change, branch y SHA base para impedir que cleanup elimine un worktree ajeno. C. Preflight inmutable Reemplazar la dependencia de Ensure-ArchiveWorkingBranch en archive por un preflight que verifique, sobre origin/main: change activo o archive remoto existente;
tareas completas;
review OpenSpec aprobada;
estrategia de PR valida;
todos los repos impactados merged;
workspace guard estricto;
documentacion y evidencia requeridas;
checkout original preservado. No modificar sync.md, no mover OpenSpec y no transicionar Jira hasta que todo el preflight sea PASS. D. Preparacion atomica del archive Dentro del worktree aislado: 1. actualizar filas de sync.md a archived;
2. ejecutar el archive OpenSpec;
3. asegurar que no quedan simultaneamente active y archive;
4. validar la spec consolidada;
5. ejecutar OpenSpec strict, docs-review y git diff --check;
6. stagear exclusivamente rutas conocidas de archive y specs. La lista de git add debe ser explicita. Prohibido usar git add punto, git add todo o incluir archivos ajenos. E. PR y merge de archive Separar los estados: archive_prepared
archive_pushed
archive_pr_pending
archive_pr_checks_pending
archive_pr_ready
archive_merged_jira_pending
archive_merged_visibility_restore_pending
completed El comando: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE> -NonInteractive debe preparar el archive, commitear, publicar, crear o reutilizar el PR y emitir URL, branch, SHA, checks requeridos y siguiente accion. Solo debe devolver codigo no cero ante un bloqueo o error real. El cierre puede hacerse con un comando explicito, por ejemplo: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-365 -Finalize -NonInteractive o mediante -AutoMerge si el usuario lo autorizo. En ambos casos debe verificar GitHub CI y el merge remoto antes de Jira. F. Estado remoto correcto Modificar orchestrate:status para que consulte/fetchee el remoto y no clasifique el lifecycle segun una ruta que exista solamente en el checkout actual. Condicion remota Estado informado Siguiente accion Change activo en origin/main, tareas pendientes active completar tareas Change activo en origin/main, todo validado ready_for_archive ejecutar archive Archive solo en branch/PR, no merged archive_pr_pending revisar checks y mergear PR Archive merged en origin/main, Jira no finalizado archive_merged_jira_pending reintentar Jira Archive merged y Jira finalizado completed ninguna Archive existe solo localmente archive_local_only push/PR; nunca archived No usar WARN no bloqueante para afirmar completitud cuando el archive no sea ancestro de origin/main. Compatibilidad y limites Mantener compatibles estos comandos: npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY> -NonInteractive No crear controllers, endpoints, DTOs, modelos, SQL, repositories ni services de negocio. No loguear tokens, contrasenas, connection strings, cuerpos de Jira, contenido documental sensible ni datos de GitHub no necesarios. No modificar visibilidad public/private salvo mediante el mecanismo transaccional ya aprobado. No poner repositorios publicos por precaucion ni por lentitud indeterminada. La visibilidad temporal requiere -TemporaryPublicRepos y evidencia del limite de Actions. Debe abarcar PR, checks, merge y validacion post-merge cuando se active; la restauracion se ejecuta en finally aun si falla cualquier paso. Pruebas obligatorias Crear o actualizar pruebas PowerShell focales. Simular Git y GitHub sin credenciales reales cuando corresponda. Minimo cubrir: 1. Archive invocado desde un branch distinto no cambia branch ni status del checkout original.
2. Cambios tracked, untracked y sin commit del checkout original permanecen identicos tras exito y fallo.
3. El branch archive nace exactamente de origin/main y no del branch funcional.
4. Un tasks.md viejo del branch funcional no bloquea si origin/main tiene tareas completas.
5. Archive no inicia si origin/main tiene tareas o review pendientes.
6. El commit de archive se publica solo en archive/<changeName>.
7. Ningun push directo actualiza main.
8. Se crea o reutiliza un unico PR de archive para el mismo change.
9. Jira no transiciona antes del merge remoto confirmado.
10. Si Jira falla tras el merge, status devuelve archive_merged_jira_pending y el rerun no duplica archive ni PR.
11. Status devuelve archive_pr_pending si archive solo existe en branch remoto/PR.
12. Status devuelve completed solo si archive y Jira estan confirmados en origin/main.
13. Cleanup no borra worktrees sin metadata de propiedad.
14. -NonInteractive no solicita input y entrega next action estructurado.
15. Los changes ya archivados son idempotentes.
16. Con -TemporaryPublicRepos solo se abren repos impactados previamente private y se registra su visibilidad inicial.
17. La ventana public/private cubre PR, checks, merge y validacion CLI post-merge en una sola ejecucion.
18. Si un check excede timeout o falla, los repos vuelven a su visibilidad original y Jira no finaliza.
19. Si falla la restauracion, status devuelve archive_merged_visibility_restore_pending y expone comandos de reparacion por repo.
20. Sin -TemporaryPublicRepos, un bloqueo de minutos o visibilidad de Actions es bloqueante y no cambia la visibilidad de ningun repo. Ejecutar como minimo: powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\\Tools\\jira-open\\test-opsxj-orchestrate-archive-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\\Tools\\jira-open\\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\\Tools\\jira-open\\test-opsxj-orchestrate-worktree-flow.ps1
npm.cmd --prefix Tools/jira-open test Si una suite amplia falla por fixture historico ajeno, documentar el diagnostico; no ocultar ni suprimir la falla. Criterios de aceptacion La implementacion se acepta unicamente si: 1. Archive no cambia ni modifica el checkout original.
2. Archive usa worktree aislado y branch dedicado basado en origin/main.
3. Tareas y revisiones se validan contra origin/main.
4. Jira solo se finaliza tras merge y verificacion del archive en origin/main.
5. El commit de archive nunca queda como unico estado en un branch funcional cerrado.
6. No existe push directo a main ni force push.
7. El PR de archive es visible, unico, reutilizable e incluido en trazabilidad.
8. Status no devuelve archived/completed si archive no esta integrado en origin/main.
9. Fallos dejan estados recuperables y una siguiente accion concreta.
10. Se mantienen las validaciones enterprise existentes.
11. Las pruebas focales y la suite razonable pasan.
12. La documentacion explica flujo, estados, rollback, worktree ownership y recuperacion.
13. Cuando se use visibilidad temporal, la restauracion de cada repo a su estado inicial esta verificada antes de finalizar Jira. Entrega esperada Al finalizar, responder con: archivos modificados;
funciones agregadas, modificadas o deprecadas;
contrato de estados y codigos de salida;
comandos ejecutados;
resultado de pruebas focales y suite;
evidencia de preservacion del checkout original;
evidencia de PR/CI/merge de archive en corrida controlada o simulada;
riesgos residuales y rollback;
estado final de Jira, OpenSpec, GitHub y origin/main. No declarar completado si el archive sigue solo en un branch, si Jira se cerro antes del merge remoto, si se modifico el checkout original o si orchestrate:status puede emitir un falso archived.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-367-actualizacion-archivado-opsx.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR #482 (`scrum-367-actualizacion-archivado-opsx` -> `main`).

Full reconstruct policy: final_pr_only. The coordinator PR is the only integration surface; no dependent repository PRs are required for this tooling-only change. Archive branches are temporary delivery branches and must be merged through the normal GitHub checks.

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | required CI, OpenSpec validation, architecture evidence, remote archive verification |
