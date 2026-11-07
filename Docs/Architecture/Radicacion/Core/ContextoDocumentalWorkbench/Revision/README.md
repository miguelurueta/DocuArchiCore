# Revisión local de los prompts

Fecha: 2026-11-05. Esta revisión evalúa instrucciones textuales; no certifica implementación, compatibilidad, ausencia de regresiones ni pruebas E2E ejecutadas.

Los prompts y esta revisión se trasladaron desde Docs/Radicacion/Tramite/Exploracion/ContextoDocumentalWorkbench a Docs/Architecture/Radicacion/Core/ContextoDocumentalWorkbench por solicitud del usuario. Los reportes JSON conservan promptPath con la ubicación original de la revisión como evidencia histórica; no se reescriben sus resultados. Los archivos actuales están un nivel arriba de esta carpeta.

Comando utilizado desde el coordinador:

    npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- <ruta relativa del prompt>

| Prompt | Resultado automático | Interpretación |
|---|---|---|
| BE-01 | PASS: cero bloqueantes y cero mayores | Pendiente implementación y evidencia real exigida en el prompt. |
| FE-01 | FAIL: 15 bloqueantes y 12 mayores | No se declara aprobado por el control. El revisor exige Controllers, AppResponses servidor, DapperCrudEngine, QueryOptions, observabilidad backend y diagramas del servidor a un alcance React. También conserva observaciones de documentación, E2E y nomenclatura que requieren revisión según las convenciones frontend. |

Se conservan los reportes originales por prompt en esta carpeta. La revisión semántica mantiene las responsabilidades: BE-01 implementa y prueba el contrato servidor; FE-01 consume ese contrato y prueba normalización, catálogo, guardado y aislamiento entre radicados. FE-01 exige build, pruebas unitarias focales, Playwright real y documentación local; no incorpora obligaciones de modificar C# para obtener un PASS textual.

No se alteró el revisor ni se descartaron sus hallazgos. Antes de promover FE-01 a una fase que exija aprobación automática, resolver la clasificación del control o efectuar la revisión frontend por el mecanismo admitido en ese flujo. No usar este documento como excepción automática al control.

## Prompt adicional de continuidad Workflow

Por solicitud del usuario se incorpora aquí [FE-02 — Alta con continuidad Workflow, rótulo y limpieza](03-FE-alta-continuidad-workflow-rotulo-y-limpieza.md). Es una implementación frontend independiente, todavía sin ticket: informar éxito, imprimir, limpiar y permanecer en Radicación cuando el backend confirme el traspaso; no abrir Workflow ni el workbench.

FE-02 no forma parte de los reportes de revisión textual anteriores. Su creación no acredita ejecución de pruebas ni implementación. La documentación futura debe tener su propia carpeta con el SCRUM real y enlazar estos antecedentes.
