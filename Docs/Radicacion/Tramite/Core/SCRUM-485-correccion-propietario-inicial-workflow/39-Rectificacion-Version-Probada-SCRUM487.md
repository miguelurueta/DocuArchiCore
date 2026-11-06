# Rectificación — SCRUM-487 existe en otro worktree y no fue el runtime del POST0128

Fecha: 2026-11-05. Alcance: revisión de solo lectura solicitada por el usuario después del rechazo503 de tarea1114. No se repitió el POST, no se integraron cambios ni se modificó la implementación del worktree487.

## Conclusión corregida

La corrección del Prompt18/SCRUM-487 sí existe como cambios locales en `.tmp/scrum487-workspaces/`. Tiene una E2E real Ruta Normal con marcador1 y resultado exitoso. La conclusión anterior de «corrección no implementada» era demasiado amplia: describe la carpeta principal usada por la última prueba, no todo el workspace.

La E2E del radicado2600496700128 se lanzó mediante el helper principal de SCRUM-485, que ejecuta `../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll`. Esos binarios no incorporan la implementación aislada de SCRUM-487. El503 observado es real, pero no demuestra un fallo de la corrección487: no se ejecutó esa versión.

## Evidencia histórica de SCRUM-487

Se inspeccionaron `Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/10-E2E-Real-Ruta-Normal-1.md`, `Evidencias/e2e-ruta-normal-1.json`, `Evidencias/local-readiness.json` y las tareas del OpenSpec, dentro de `.tmp/scrum487-workspaces/DocuArchiCore/`.

| Caso real anterior | Resultado guardado |
|---|---|
| Fecha UTC | 2026-11-04T15:08:32.433Z |
| Modalidad de la prueba | Ruta Normal, marcador inicial1 |
| Radicado / tarea | 2600466700126 /1112 |
| Conector / versión de origen | 1 /2792 |
| Política / preview / terminación / replay | HTTP200 y success=true en los cuatro |
| Estado Radicación298 | 0→2 |
| Estado Workflow origen2792 | Cerrado, marcador1→0 |
| Nuevo estado2793 | Misma tarea1112, actividad92, selección nula, marcador0 |
| Auditoría / idempotencia | Una terminación y una intención COMPLETED, sin duplicación por replay |
| Aceptación del usuario | Pending en la evidencia consultada |

Se encontraron tareas de implementación completadas y pendientes4.3/4.5: faltan siete variantes iniciales E2E y revisión integral. `local-readiness.json` registra508unitarias y31MySQL aprobadas, published=false y merged=false. Se inspeccionaron esos resultados históricos; no se volvieron a ejecutar en esta revisión. Git confirma modificaciones locales sin commit en Services/Repository/Models/API, no incorporadas a la carpeta principal de la prueba0128.

## Contraste de código y binarios

La versión principal conserva las guardas `RadicacionActivityState != 0` y planes manuales sin transición DA. La versión del worktree487 contiene `PrepararEnvioInicialRadicacionAsync`, lectura/validación de contexto inicial, aceptación acotada de marcadores0/1 y preparación de `TrustedRadicacionStateTransition(..., 0, 2)` para las ramas manuales Normal/Final.

Se compararon API, Services, Repository y Models:

- Las cuatro DLL actuales del worktree487 coinciden exactamente por SHA256 con las cuatro DLL registradas en su E2E exitosa.
- Las cuatro DLL registradas en el POST0128 coinciden con las salidas actuales de la API principal.
- Las cuatro difieren entre ambas versiones.
- El SHA256 del resolvedor corregido actual coincide con el de las fuentes guardadas para la E2E histórica487. No se basa solo en el nombre de la rama.

La identificación por hashes prueba qué conjuntos de archivos se compararon y cuáles ejecutó cada arnés según su evidencia; no reemplaza una compilación nueva ni una certificación de todo el repositorio.

## Próximo límite de aceptación

La E2E anterior cubre Ruta Normal en0126. El caso actual0128 usa Flujo22/conector258: no fue probado con la versión487 en esta revisión. No trasladar automáticamente aquella aceptación al flujo actual ni presentar el503 de la versión anterior como regresión de487.

Antes de otra mutación, seleccionar explícitamente el runtime487 y sus dependencias, comprobar hashes/configuración y reconsultar estado/versión/conector actuales. La intención del POST anterior se conserva; no borrarla para ocultar el intento ni repetir una mutación automáticamente. Esta revisión no autoriza publicación, integración, merge ni certifica el servidor al que apunte un navegador no observado.

Evidencia comparativa sanitizada: [versiones y resultados](Evidencias/comparacion-runtime487-vs-post0128.json). El resultado original [38 — POST0128](38-E2E-Terminacion-Front-0128-Rechazo-Preparacion.md) se conserva como prueba de la versión principal y queda aclarado por este documento.
