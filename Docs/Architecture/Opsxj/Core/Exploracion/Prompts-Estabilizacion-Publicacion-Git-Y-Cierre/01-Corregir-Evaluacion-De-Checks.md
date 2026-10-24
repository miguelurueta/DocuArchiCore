# Prompt 01 — Corregir evaluación de checks y jobs omitidos

Actúa como desarrollador senior de PowerShell/OPSXJ. Implementa E-01 del SCRUM seleccionado, una vez formalizado su alcance. Lee el [README común](README.md), el resultado del [prompt 00](00-Alinear-Alcance-Y-Decisiones.md) y los artefactos vigentes. Origen: H-01, E-01; QA-01, QA-02, QA-03 y QA-10.

## Objetivo concreto

Corregir el caso en que publicación o archivo rechazan un workflow válido porque un job opcional fue omitido por su condición `if`, manteniendo el bloqueo de toda validación obligatoria fallida, ausente, cancelada u omitida sin justificación.

## Implementación

1. Inspecciona `Get-OrchestrationCheckSummary` y todos sus consumidores en `Tools/jira-open/opsxj.ps1`, incluidos consulta, auto-merge mutable y archivo. Contrasta la clasificación con el plan y las ramas reales del workflow.
2. Define una evaluación común de checks aplicables/obligatorios y omisiones esperadas. Reutiliza contratos existentes; evoluciona firmas de forma compatible si hace falta. No resuelvas el problema ampliando una expresión regular para aceptar cualquier `skipped`.
3. Vincula los checks al head y la unidad de validación correctos. Si hay varios intentos, selecciona la evidencia vigente y conserva trazabilidad; un intento antiguo fallido no debe sustituir al vigente aprobado, ni uno ajeno aprobar el actual.
4. Trata separadamente ejecución pesada, reutilización de attestation y validación documental. La no aplicabilidad requiere evidencia del plan; un estado global `success` por sí solo no basta.
5. Devuelve una decisión y diagnóstico comprensibles: qué requisito bloquea, estado observado, identidad y siguiente acción. Conserva formatos/códigos existentes salvo cambio aprobado y documentado.
6. Mantén el control de cambios concurrentes al mergear: el head debe seguir siendo el validado. No usar bypass de administrador ni fabricar estados de éxito.

## Pruebas obligatorias

Extiende los fixtures y suites existentes, especialmente `test-opsxj-orchestrate-publish-flow.ps1`, `test-opsxj-orchestrate-archive-flow.ps1` y `test-validation-gate.ps1`:

| Caso | Aserción |
|---|---|
| Build/gate aprobados y documentación no aplicable omitida | Publicación y archivo toman la decisión correcta según el plan. |
| Reutilización válida y build pesado omitido | La evidencia compatible y el gate permiten avanzar; no se exige otro build por el `skipped`. |
| Obligatorio omitido, ausente, pendiente, fallido o cancelado | No permite merge; distingue espera de fallo. |
| Omisión desconocida o plan ausente/incompatible | Bloquea; no inventa no aplicabilidad. |
| Check aprobado de otro SHA/unidad o head que cambia | Bloquea. |
| Intentos anteriores y vigente con resultados distintos | Usa el intento/identidad correcto, con trazabilidad. |
| Mismos inputs en consulta, publicación y archivo | Decisiones coherentes; consulta sigue sin mutación. |

Usa la invocación real que corresponda en `Tools/jira-open/package.json` o las suites PowerShell actuales; registra comando y resultado. No cambies configuración de Actions ni almacenes operativos en esta primera etapa salvo necesidad demostrada y prevista en el diseño.

## Entrega

Incluye matriz antes/después, funciones/call sites cambiados, pruebas ejecutadas, compatibilidad, limitaciones y evidencia en la carpeta técnica propia del SCRUM. El arreglo focal debe poder revisarse sin depender de una migración a monorepo ni de retirar `-TemporaryPublicRepos`.
