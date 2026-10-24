# Prompt 06 — Validar el flujo completo y documentar

Actúa como QA senior y revisor de arquitectura de OPSXJ. Valida la implementación del SCRUM seleccionado contra el alcance aprobado y la [exploración](../EXPLORACION-ESTABILIZACION-PUBLICACION-GIT-Y-CIERRE-OPSXJ.md). Lee el [README común](README.md) y los entregables de las etapas implementadas.

## Preparación

1. Verifica HEADs, diff final, diseño/especificaciones, decisiones, tareas, contratos y cambios ajenos. Identifica etapas excluidas o pendientes; no declares el alcance completo por aprobar únicamente E-01.
2. Construye una matriz D/RQ → H/E → archivo/función → prueba → resultado/evidencia. Reutiliza las suites existentes indicadas en los prompts; no cuentes dos veces una ejecución ni marques como PASS un caso omitido.
3. Confirma el contexto autorizado para ensayo remoto: ticket/repositorios/PRs/branches de prueba, capacidad, permisos, acciones Jira y estrategia de visibilidad si aplica. Si falta, ejecuta las verificaciones locales independientes y registra qué ensayo real queda pendiente, sin sustituirlo por mocks.

## Regresión local

Ejecuta los comandos reales de las suites de publicación, estado, archivo, dependencias, plan/gate, worktrees y capacidad afectadas. Cubre QA-01..QA-11 según aplicabilidad y explica cualquier N/A. Incluye errores de red/auth, checks incompletos, head concurrente, caché ausente y compatibilidad con estados anteriores.

Comprueba que consultar/reintentar sin cambios no muta HEAD ni el estado versionado, crea commits o reejecuta CI. Comprueba que los fallos obligatorios siguen bloqueando. No generalices una excepción por nombre de job ni apagues suites para obtener verde.

## Ensayo integrado real autorizado

Ejecuta secuencialmente con la infraestructura existente y evidencia observable:

1. Publica el caso controlado y verifica PR, branch, head y dependencias.
2. Ejecuta una unidad válida y captura sus perfiles, manifest/digest, runId y attestation.
3. Consulta/reanuda varias veces sin cambios: demuestra que no añade commits ni reconstrucciones innecesarias.
4. Presenta un cambio permitido posterior al snapshot y verifica reutilización más los gates/documentación aplicables.
5. Cambia una entrada funcional/dependencia controlada y demuestra que la evidencia anterior no aprueba ese caso.
6. Provoca un fallo obligatorio: verifica bloqueo y diagnóstico. Corrígelo y verifica que el intento vigente aprobado puede avanzar.
7. Prueba una interrupción/reanudación controlada sin duplicar PRs, merges ni acciones Jira. Si se conserva la ventana temporal, verifica restauración y recuperación remotas, incluidos errores inducidos autorizados.
8. Completa el merge con el head validado, prepara/reanuda archivo y verifica los hechos en main antes de la transición Jira autorizada. Comprueba idempotencia al repetir la consulta final.
9. Verifica limpieza gestionada, visibilidad final de cada repositorio y conservación de archivos del usuario. No elimines registros/recursos sin propiedad comprobada.

Registra por caso comandos, precondiciones, esperado, observado, resultado, IDs/SHAs, timestamps, intento, logs sanitizados y limpieza. Distingue fixtures locales de operaciones remotas reales. No incluyas secretos ni contenido privado innecesario.

## Documentación propia de implementación

En `Docs/Architecture/Opsxj/Core/<SCRUM>-estabilizacion-publicacion-git-y-cierre/` entrega, ajustando nombres a la convención vigente:

- README y resumen del problema/resultado con enlaces a la exploración y al cambio OpenSpec.
- Cambios técnicos y funciones: responsabilidades, parámetros/resultados, compatibilidad y archivos.
- Contratos de plan/estado/evidencia y catálogo de diagnósticos del tooling: código, significado, condición, siguiente acción y ejemplo sanitizado observado o marcado como ilustrativo.
- Secuencia de publicación/reanudación/archivo y estados de capacidad/recuperación según lo implementado.
- Pruebas y evidencia separada, matriz de cobertura, comandos exactos, resultados y omitidos.
- Riesgos residuales, migración compatible si existe, recuperación/rollback y límites del ahorro estimado.

No documentes una API/React como modificada cuando no pertenece al alcance. No declares una migración a monorepo, eliminación de cuota o garantía de ausencia de regresiones.

## Medición y salida final

Registra duración de publicación, validación, colas, merge, archivo y cierre; número de commits operativos, ejecuciones pesadas, reutilizaciones y reintentos. Separa esperas humanas. Compara publicaciones equivalentes antes/después cuando existan; no conviertas el objetivo estimado de 40–60 % en resultado medido sin datos.

Entrega conclusión de aceptación por requisito, fallos pendientes, comandos/resultados y ubicación de evidencia. Avanza publicación/archivo/cierre del SCRUM solo con la autorización efectiva y los gates correspondientes; no declares Jira finalizado ni todo mergeado hasta verificarlo.
