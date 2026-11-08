# Conciliación autorizada del plan de publicación — SCRUM-490

El usuario autorizó explícitamente corregir dentro de SCRUM-490 la declaración inicial de impacto y continuar DTOs → Repository → Services → API → Core. La respuesta fue «autorizado» a la propuesta preparada en `.tmp/scrum490-conciliacion/LEEME.md`.

El bootstrap declaró los satélites como `traceability_only`, aunque Jira y el delta implementado requieren cambios funcionales en cuatro repositorios. Se conservan [estado original](Evidencias/ConciliacionPlan/orchestration-state.bootstrap.json), [sync original](Evidencias/ConciliacionPlan/sync.bootstrap.md), [propuesta revisada](Evidencias/ConciliacionPlan/revision.json) y [registro de adopción](Evidencias/ConciliacionPlan/adopcion-autorizada.json). La identidad del cambio y su flowRunId permanecen iguales. No se crean tickets duplicados ni se modifica el tooling.

| Orden | Repositorio | Alcance | Dependencias |
|---|---|---|---|
| 1 | MiApp.DTOs | Contrato aditivo | Ninguna |
| 2 | MiApp.Repository | FK concreta, dirección y hechos persistidos | DTOs |
| 3 | MiApp.Services | Mapper y composición de las respuestas | DTOs y Repository |
| 4 | DocuArchi.Api | Diagnóstico del catch del alta | Services |
| 5 | DocuArchiCore | Pruebas y documentación integradas | Los cuatro anteriores |

La adopción no equivale a publicación ni aprobación arquitectónica. El intento previo pasó workspace guard y se detuvo en las tareas 8.9 y 9.1; [resultado real](Evidencias/ConciliacionPlan/resultado-continuacion.json). Los 33 hashes y siete HEAD verificados coinciden con las evidencias previas; no se atribuye una nueva ejecución funcional a esa comprobación. La revisión previa se conserva como antecedente.

Se prepararon cuatro checkouts administrados a partir de los commits revisados, preservando archivos, HEAD y ramas de los checkouts originales. Las bases origin/main se actualizaron y coinciden con las bases revisadas. Se conservaron bytes exactos de fuentes, ajustando únicamente finales de línea introducidos por checkout cuando correspondía. La nueva verificación LEG pasó para 28 miembros sin hallazgos; [resultado real](Evidencias/ConciliacionPlan/legibilidad-checkouts-administrados.json). El primer intento comparó contra referencias locales antiguas e incluyó cambios históricos; se corrigió la base y se repitió sin cambiar métodos. Antes de publicar deben coincidir fuentes, contratos DOC/LEG/ERR, plan y dependencias; los resultados se registran sin flags de excepción ni estados inventados. Los PRs y sus checks se verifican en GitHub antes de afirmar integración.

La [comparación del radicado 2600466700143](Evidencias/ConciliacionPlan/comparacion-api-radicado-143.json) contiene campos seleccionados de las capturas GET anteriores: IIS responde trámite 1 sin dirección; el backend corregido aislado responde trámite 298 y RADICACION ENTRANTE. Ambas consultas del catálogo 298 devuelven 15 tipologías. No son nuevas peticiones ni una captura Network de la UI; no se mutó ese radicado.

Esta entrega complementa [los contratos](05-Contratos-Api.md), [pruebas](05-Pruebas.md), [traspaso FE-01](06-Documento-Tecnico-Frontend.md) y [matriz operativa](08-Matriz-E2E-Operativa.md). Aplican [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md); los controles documentales no certifican por sí solos comportamiento ni aceptación UI.

## Publicación inicial y ajuste de SDK

El flujo oficial pasó workspace, tareas, revisión OpenSpec, arquitectura DOC/LEG/ERR y composición/dependencias; publicó [DTOs #204](https://github.com/miguelurueta/MiApp.DTOs/pull/204) como raíz del grafo. El publicador incluyó inicialmente las DLL locales de validación copiadas al worktree; se retiró únicamente ese commit automático con lease del SHA exacto y se excluyó `/.tmp/scrum490-doc-refs/` localmente en los cuatro repositorios. Los archivos de validación se conservan en disco y el historial funcional revisado permanece. [Registro de corrección](Evidencias/ConciliacionPlan/correccion-artefactos-publicador.json).

El primer CI falló en reconstrucción antes de build/tests: global.json exige SDK 10.0.401 sin roll-forward y el workflow DTOs instalaba 10.0.302. [Diagnóstico del artefacto real](Evidencias/ConciliacionPlan/ci-dtos-reconstruccion-inicial.json). Se adoptó en el workflow existente `global-json-file: DocuArchiCore/global.json`, igual que Repository, Services y API, sin jobs nuevos ni desactivar checks. [Commit y alcance](Evidencias/ConciliacionPlan/ajuste-sdk-ci-dtos.json). El clone aislado se actualizó por fast-forward; las fuentes C# conservan sus hashes y las pruebas previas siguen atribuidas a sus commits originales.

El PR contiene ahora los dos DTOs revisados y una línea de configuración del SDK. La nueva ejecución [CI DTOs #216](https://github.com/miguelurueta/MiApp.DTOs/actions/runs/42435214623) se verifica por separado; su inicio no equivale a PASS. Repository, Services y API esperan el merge validado de sus dependencias. No se declaró despliegue en IIS ni aceptación UI.

## Entrega publicada posterior

Los cuatro PRs funcionales están integrados y el plan bootstrap fue conciliado con autorización explícita. [PRs, commits, CI y límites vigentes de la entrega](10-Entrega-Backend-Y-Publicacion.md). Los commits y estados de las secciones anteriores corresponden a cada ejecución histórica. DTOs añade únicamente un ajuste posterior de SDK en CI; las fuentes C# se conservan. No se acredita despliegue IIS ni aceptación UI.
