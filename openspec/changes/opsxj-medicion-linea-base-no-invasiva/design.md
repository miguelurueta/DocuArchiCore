## Context

Ver `proposal.md` y la exploración de estabilización. OPSXJ ya emite JSONL por issue con timestamp/step/status/data en `openspec/logs/<ISSUE>.log.jsonl`, y algunos comandos registran `timing_summary`. La cobertura no es universal. Los metadatos nativos de PR/checks/Actions aportan identidad e intervalos remotos, pero implican llamadas de observación y pueden no estar disponibles.

## Goals / Non-Goals

**Goals:** entregar un prompt usable durante el próximo SCRUM, plantillas consistentes y reglas para obtener evidencia atribuible, declarar huecos y evitar que la medición altere el flujo.

**Non-Goals:** implementar collector, hooks, wrappers o comandos CLI; corregir OPSXJ; ejecutar un nuevo SCRUM; demostrar aún ahorro o ausencia universal de regresiones; generar un nuevo ticket. Alcance documental de un repositorio, sin cambios de APIs ni contratos de producto.

## Decisions

### D-01 — Observador por prompt, sin instrumentación del ejecutable

El agente ejecuta únicamente el trabajo autorizado mediante sus comandos normales y registra observaciones externas. No introduce pipes, redirecciones, wrappers, variables de entorno ni modificaciones de comandos para medir. Usa timings existentes o metadatos de la herramienta; intervalos UTC externos son aproximados y se identifican como tales. Alternativa descartada en este alcance: añadir instrumentación a OPSXJ, por riesgo de cambiar stderr, exit codes o decisiones.

### D-02 — Captura local ignorada, propia de sesión

Salida bajo `.tmp/opsxj-baseline/<ISSUE>/<SESSION>/`, con identidad validada y comprobación previa de que la ruta está ignorada, no está rastreada y su destino es propio/nuevo. Si no lo está, no escribir ni editar `.gitignore`: registrar limitación y continuar el flujo autorizado sin captura persistente. El paquete versionado vive en una carpeta documental propia de medición. No convertir sus salidas en archivos del change activo por cada evento.

### D-03 — Fuentes existentes y consultas remotas acotadas

Priorizar salida ya disponible y logs nativos filtrados por issue/sesión; no copiar logs crudos. Máximo un snapshot remoto adicional de solo lectura por comando nativo completado y uno final por repositorio participante; sin nuevo polling ni reintentos de observación. Registrar cada llamada y su duración disponible. Fuente ausente o presupuesto agotado significa dato no disponible, no repetición del flujo.

### D-04 — Identidad y procedencia explícitas

Separar sesión, comando, evento, repositorio, PR, head, unidad, runId, intento y job. No atribuir un job omitido a no aplicabilidad sin evidencia. Cada métrica tiene valor, unidad, procedencia observada/derivada/no disponible, referencia y motivo si falta. Deduplificar mediante IDs; los eventos sin IDs suficientes no permiten afirmar conteos completos.

### D-05 — Duraciones no aditivas y estimaciones honestas

Tiempo total de flujo se deriva de sus límites observados; cola, cómputo, espera humana y recuperación se informan por separado. Los jobs paralelos o fases anidadas no se suman para obtener duración total; las duraciones de jobs tampoco equivalen a facturación. Desconocidos son null, no cero. Comparaciones requieren escenarios/entorno compatibles y muestras; esta primera sesión no prueba reducción del 40–60 %.

### D-06 — Captura auxiliar sin control del flujo

Los errores de captura se registran aparte y no cambian el código de salida ni el resultado del comando observado. El agente sigue las reglas de error del flujo original; no ignora sus fallos ni ejecuta acciones correctivas para mejorar la medición. No induce errores en producción ni publica, reejecuta CI, cambia visibilidad o cierra Jira por medir.

### D-07 — Verificación documental y límites de aceptación

Comprobar OpenSpec estricto, JSON, enlaces, consistencia requisito/prompt/checklist y diff sin cambios ejecutables. El ensayo real se declara pendiente del próximo SCRUM. Una futura medición debe separar validación de integridad del capture y desempeño del flujo; un flujo fallido puede producir evidencia útil sin convertirse en PASS funcional.

## Risks / Trade-offs

- [Métricas faltantes] → null, razón y cobertura explícita; no añadir instrumentación para llenar huecos.
- [Observación consume tiempo/llamadas] → presupuesto fijo, prioridad a logs y coste del observador separado; no prometer overhead cero.
- [Credenciales en mensajes nativos] → allowlist de campos; no conservar comandos libres, raw logs, stderr ni configuración privada.
- [Mutaciones propias del trabajo confundidas con medición] → distinguir acciones del workflow de las del observador y documentar atribución limitada.
- [Una sola muestra no representa todos los SCRUM] → comparación futura por escenario con muestras y dispersión, sin afirmar ahorro todavía.

## Migration Plan

No hay migración de estado ni despliegue de código. Uso optativo del prompt antes del próximo flujo autorizado. Para dejar de medir, omitir el prompt y conservar o retirar únicamente sus salidas propias según política de evidencia; no modificar OPSXJ ni los artefactos del SCRUM observado.
