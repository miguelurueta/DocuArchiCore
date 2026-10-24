# Medición de línea base OPSXJ

Paquete documental implementado el 2026-10-24. Cambio: [opsxj-medicion-linea-base-no-invasiva](../../../../../../openspec/changes/opsxj-medicion-linea-base-no-invasiva/proposal.md). Base: [exploración de estabilización](../EXPLORACION-ESTABILIZACION-PUBLICACION-GIT-Y-CIERRE-OPSXJ.md).

El [prompt de captura](PROMPT-CAPTURA-LINEA-BASE-OPSXJ.md) acompaña el próximo SCRUM autorizado y observa el flujo actual. No instala instrumentación ni cambia OPSXJ. El paquete está listo; todavía no existe una medición real producida por él. No tiene un nuevo SCRUM Jira asignado.

Actualización posterior: existe una [opción nativa `-MeasurePublish`](../../Observabilidad-Publish-Opcional/README.md) para generar reportes desde publish. Su implementación pertenece a un cambio separado; esta carpeta conserva el protocolo manual para observar otras etapas y su evidencia histórica documental.

## Uso

Antes de iniciar el próximo flujo, entrega al agente el prompt e indica: «Acompaña el flujo de SCRUM-XXX con esta medición de línea base; conserva el comportamiento actual». Sustituye el ticket por el real. Si el flujo ya comenzó, se puede observar desde ese punto, indicando cobertura parcial; no repetir etapas para completar la captura.

| Archivo | Uso |
|---|---|
| [PROMPT-CAPTURA-LINEA-BASE-OPSXJ.md](PROMPT-CAPTURA-LINEA-BASE-OPSXJ.md) | Instrucción ejecutable por el agente observador |
| [METRICAS-Y-EVIDENCIA.md](METRICAS-Y-EVIDENCIA.md) | Definiciones, procedencia, cobertura y cálculo |
| [session.template.json](session.template.json) | Identidad, alcance y presupuesto de la sesión |
| [event.template.json](event.template.json) | Registro individual permitido |
| [summary.template.json](summary.template.json) | Resumen sin resultados inventados |
| [CHECKLIST-CAPTURA.md](CHECKLIST-CAPTURA.md) | Integridad del capture y límites de aceptación |

Salida de una ejecución futura: `.tmp/opsxj-baseline/<ISSUE>/<SESSION>/`, verificada como ignorada/no rastreada y propia antes de escribir. Los JSON del paquete son plantillas, no capturas ni ejemplos de rendimiento observado.

La medición utiliza el trabajo ya autorizado. No autoriza un nuevo flujo, cambios de visibilidad, reejecuciones, merges o transiciones Jira por su cuenta. Fallos del observador se informan aparte; no alteran el resultado del comando original ni obligan a detener el trabajo autorizado.

## Alcance de validación

Se verifica la estructura documental, el protocolo, los enlaces, las plantillas y la ausencia de cambios ejecutables. Eso reduce el riesgo de regresión del tooling; no garantiza que un agente jamás cometa errores ni demuestra overhead cero. La captura real y la medición de su coste quedan para el próximo flujo.
