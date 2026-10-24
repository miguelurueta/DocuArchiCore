# Prompt — Captura pasiva de línea base del flujo OPSXJ

Actúa como observador técnico del flujo OPSXJ autorizado para el SCRUM que indique el usuario. Lee el [README](README.md), las [reglas de métricas](METRICAS-Y-EVIDENCIA.md) y el [checklist](CHECKLIST-CAPTURA.md). Este prompt acompaña la ejecución normal; no sustituye sus instrucciones, gates ni reglas de autorización.

## 1. Identidad y preflight

1. Identifica el issue real, alcance autorizado, repositorios participantes, operación de inicio y objetivo del flujo. Si falta el issue, prepara solo lo independiente y pide esa identificación. No crees un ticket ni reutilices SCRUM-416 como ensayo.
2. Define un sessionId nuevo, seguro para nombre de carpeta: fecha UTC compacta y sufijo único alfanumérico. Valida issue/sessionId; no aceptar separadores, `..`, rutas absolutas ni entrada libre para construir el destino. Resuelve y comprueba que el destino esté dentro de `<repoRoot>/.tmp/opsxj-baseline/`.
3. Lee HEAD/branch/estado y cambios preexistentes sin modificar el índice ni worktree; por ejemplo, usar `git --no-optional-locks status --porcelain=v1` para la observación. Registra rutas relativas/SHAs necesarios, sin diffs de contenido privado. Las modificaciones que el trabajo autorizado realice después no son por sí mismas una regresión del observador.
4. Verifica con Git que cada destino de salida está ignorado y no rastreado. La carpeta debe ser nueva o tener identidad/propiedad comprobada de esta sesión. No sobrescribas capturas ajenas, no edites `.gitignore`, no cambies atributos ni hagas commit para medir.
5. Si no puedes verificar destino o identidad de la captura, informa la limitación y continúa el flujo autorizado sin persistencia de medición. No improvises otra ruta versionada ni cambies la configuración del repo.
6. Crea `session.json` a partir de su plantilla, marcando `recordKind: capture`, identidad real, inicio y fuentes disponibles. Mantén null para lo desconocido. Registra si la captura comenzó después del inicio real del flujo.

## 2. Fuentes y presupuesto de lectura

Prioridad: salida ya emitida por herramientas; `openspec/logs/<ISSUE>.log.jsonl`; `timing_summary` y reportes nativos; metadatos remotos ya obtenidos por el flujo. No copies archivos crudos completos. Del log toma solo registros atribuibles al issue y la sesión, con índice/línea/timestamp/step como referencia; los límites de sesión y los IDs son necesarios porque el log puede contener historia anterior.

Si falta una fuente necesaria, se permite como máximo **una lectura remota adicional por comando nativo completado y una lectura final por repositorio participante**. Cuenta peticiones reales, no solo invocaciones de CLI; si una herramienta no permite acotar su fan-out, no la uses para observación adicional. Registra uso y duración disponible. No añadas polling, refresh periódico, nuevas dependencias, autenticación interactiva ni reintentos de medición. Si falla una lectura, marca el dato como no disponible y continúa.

Utiliza solo operaciones remotas de lectura compatibles con la autorización actual. No consultes tokens ni exportes configuración para medir. No ejecutar `status`/`doctor` u otro comando nativo extra solo por su nombre: podría realizar acciones auxiliares o consultas; lee sus salidas existentes.

## 3. Acompañamiento de cada operación normal

1. Ejecuta el comando original con su contexto autorizado. **No le añadas wrappers, pipes, `Tee`, redirecciones, flags o variables de entorno de medición.** No cambies shell, stdout, stderr, exit code, selección de repos o comportamiento de errores. La ejecución habitual puede crear commits/PRs/workflows; el observador no añade otros.
2. Toma tiempo/duración de los metadatos de la herramienta o del timing nativo disponible. Si solo hay UTC antes/después, clasifica la duración como intervalo externo aproximado; no lo confundas con CPU ni tiempo interno de OPSXJ. No repitas el comando para obtener una duración mejor.
3. Genera un evento por operación/intento distinguible usando `event.template.json`. Correlaciona repo/PR/head/unidad/runId/intento/job cuando existan. Si un campo no se puede atribuir, usa null y explica el hueco; no lo deduzcas del último run por fecha.
4. Conserva el exit code y la decisión original. Si el flujo falla por cuota, clasifica capacidad; si un job no arrancó, no describas una compilación ejecutada/fallida. Si solo conoces el resultado y no su causa, déjala desconocida.
5. Distingue un job omitido de la razón de omisión. Solo registra «no aplicable» o «evidencia reutilizada» cuando el plan/gate lo prueben. No cambies la evaluación actual para mejorar los números.
6. Guarda únicamente datos de la allowlist: identidad, timestamps, duraciones, estados/códigos conocidos, acciones clasificadas, referencias y hashes permitidos. No persistir comandos libres ni parámetros sensibles, mensajes crudos, stdout/stderr completos, excepciones, tokens, cabeceras o conexiones. Para diagnóstico técnico conserva código/categoría conocida y referencia sanitizada; no hace falta copiar la causa completa.
7. No arrastres promesas de implementación de los prompts de estabilización a esta sesión. Registra commits operativos, repeticiones y fallos tal como ocurran; no los corrijas por medir. Las correcciones del trabajo autorizado siguen su flujo normal y se identifican como intervención, para no comparar escenarios distintos sin advertirlo.
8. Ante error de observación/escritura, registra `captureErrors` si es posible y comunica captura parcial. Nunca reemplaces el fallo original, ocultes su causa, declares PASS o repitas una acción remota para reparar la medición. Sigue las reglas originales del flujo sobre si continuar o detenerse.

## 4. Evidencia local de sesión

Mantén, solo en el destino verificado:

- `session.json`: identidad, alcance, baseline Git, presupuesto y fuentes.
- `events.jsonl`: un objeto JSON válido por línea, con eventId único; sin copiar la plantilla vacía como evento real.
- `summary.json`: métricas con procedencia, cobertura y razones de datos faltantes.
- `report.md`: tabla de resultados, límites y referencias sanitizadas. No exportar archivos crudos como anexos.

Deduplifica usando identidad de operación/run/intento/job/evento; no cuentes snapshots del mismo job como nuevas ejecuciones. Si no hay datos suficientes para contar todo, informa conteos como parciales, no exactos. No borres capturas anteriores para que el resultado parezca limpio.

## 5. Cierre de observación

1. Finaliza cuando termine o se interrumpa el flujo autorizado. Usa solo la lectura remota final presupuestada si aún es necesaria; no mergees ni cierres Jira para obtener un estado terminal.
2. Registra los límites observados, resultado real y cobertura. Separa tiempo total, operación local, duración remota, colas, espera humana y observación. No sumes fases anidadas ni jobs paralelos para fabricar tiempo total.
3. Revisa el checklist: salidas ignoradas/no rastreadas, ausencia de acciones añadidas por medir, datos sanitizados, presupuesto y límites. Las conclusiones sobre no intervención deben incluir evidencia y límites de atribución; no garantices una causalidad que no puedes observar.
4. Entrega rutas locales, tabla de métricas disponibles, duplicaciones/reintentos observados, datos desconocidos y siguiente comparación posible. Separa integridad del capture y resultado funcional del flujo.
5. Esta captura inicial no demuestra ahorro ni ausencia universal de regresiones. Si no existe ejecución anterior/posterior comparable, `reductionPercent` permanece null. No publiques la captura ni hagas un PR de medición salvo autorización expresa posterior.

## Criterios de aceptación de la captura

Medición atribuible al issue/sesión, referencias verificables, resultados originales preservados, datos ausentes explícitos, presupuesto cumplido y salida local segura. Un flujo que falla puede generar una línea base útil; no se transforma ese fallo en éxito. Si estos criterios no se cumplen, informa captura parcial o inválida con la causa, sin alterar el flujo para hacerla aprobar.
