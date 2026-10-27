# Publicación y bloqueo remoto

Estado observado el 27 de octubre de 2026: **29 de 30 tareas**, implementación/revisión verificadas y publicación secuencial iniciada. El merge y la publicación de consumidores continúan pendientes.

| Repositorio | Estado |
| --- | --- |
| MiApp.Models | [PR 137](https://github.com/miguelurueta/MiApp.Models/pull/137), abierto; head 4ad97d6fb33268c066fe70c773e78f7fe5f8af0a, tres archivos de contrato interno |
| MiApp.Repository | Commit 2b3a68bee01bea8b3adee04fe69aaf1a60245dae; espera merge de Models para publicar |
| MiApp.Services | Commit 2af14358512a8d60b2642ccc1d29e3e9164bae11; espera Models/Repository |
| DocuArchi.Api | Commit 906450307f101d3be7b3a1b86306679bec914230; espera Services |
| DocuArchiCore | [PR 748](https://github.com/miguelurueta/DocuArchiCore/pull/748), abierto; integración final espera los satélites |

GitHub Actions no inició los jobs por un problema de pagos recientes o límite de gasto de la cuenta. La anotación de fallo se consultó directamente en los check-runs; los jobs de detección finalizaron sin ejecutar pasos. No se atribuye el fallo a compilación, tests o código de almacenamiento.

Runs observados:

- Models: [40603925096](https://github.com/miguelurueta/MiApp.Models/actions/runs/40603925096), job Detect Build-Relevant Changes fallido sin pasos; Multi Repo Backend Build skipped.
- Coordinador: [40603938137](https://github.com/miguelurueta/DocuArchiCore/actions/runs/40603938137), detección y resumen fallidos sin pasos; validaciones de unidad/integración skipped.

Las pruebas locales mantienen sus resultados: focal 210/210, posterior a corrección de perfiles 169/169, HTTP final 5/5 y React 21/21 (solapadas, no sumables). Reconstrucción: build y arranque/Swagger PASS, cero errores y global WARN por hallazgos advisory. La evidencia de estos resultados no se presenta como CI remoto aprobado.

La publicación estándar pasó los gates obligatorios de revisión arquitectónica, tareas y dependencias, y abrió únicamente Models como raíz publicable. El flag opcional `-RequireValidationEvidence` se intentó previamente: el commit adicional de validation-evidence invalidó la referencia del certificado arquitectónico; actualizarlo sin commit chocó con la exigencia de árbol limpio. Se conservaron los resultados ejecutados y se usó el comando estándar del flujo. No se cambió el código de gates ni se usaron ForceIncompleteTasks, gate off/advisory o AutoMerge.

El estado inicial de orquestación seguía en planning y declaraba los satélites como trazabilidad genérica. Antes de publicar se reconcilió con el diseño funcional ya aplicado por el usuario; se conservaron estado inicial y motivo en Evidencias/orchestration-plan-initial.json y orchestration-plan-reconciliation.json. No se promovieron resultados de CI ni merges mediante esa reconciliación.

Para reanudar: resolver el problema de facturación/límite de Actions, reejecutar y verificar CI del PR Models y continuar con las dependencias en orden. No se realizó merge, archivo del cambio ni activación productiva. Los documentos de prueba y el OCR manual de CORRESPO/10050 permanecen disponibles para revisión.
