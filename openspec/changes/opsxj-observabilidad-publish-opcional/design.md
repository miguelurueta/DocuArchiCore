## Context

Publish tiene modos normal, Resume de solo lectura y AutoMerge mutable. Sus decisiones remotas y fases ya están disponibles durante la llamada; no hace falta consultar otra vez GitHub. La solución anterior es documental y no instrumenta el comando.

## Goals / Non-Goals

Activar reporte mediante `-MeasurePublish` sin cambiar las políticas del flujo. No corregir el gate de jobs omitidos, evitar commits nativos, cambiar visibilidad ni prometer ahorro. El intervalo mide el cuerpo de publish, excluyendo resolución inicial, lock y preflight del dispatcher. No se crea ni ejecuta un SCRUM remoto para ensayar.

## Decisions

- D-01: wrapper aditivo en la función publish; sin flag delega directamente al cuerpo existente, sin cargar el observador ni crear archivos. CLI pasa el nuevo switch solo a publish.
- D-02: con flag se carga helper local sin dependencias; Stopwatch monotónico mide la llamada. Consume eventos de log/timing y snapshots/decisiones que el flujo ya obtiene. Cero consultas remotas adicionales.
- D-03: destino fijo `.tmp/opsxj-publish-measurements/<ISSUE>/<UTC-GUID>/`. Verificar ignore/no-tracking mediante Git local acotado, contención y rechazo de reparse points. Sin modificar .gitignore. Sesiones únicas, sin puntero latest compartido.
- D-04: report.json y report.md con identidad, eventos acotados, fases, decisiones, checks y runIds disponibles, códigos/descripciones controladas y cobertura. Allowlist de campos; mensajes crudos, URLs libres, excepciones y secretos excluidos. Máximo 1000 eventos, 100 checks por snapshot; truncamiento explícito.
- D-05: cualquier fallo de inicio/captura/finalización se aísla. El wrapper repropaga el error original y conserva success-stream/objetos; Output json no recibe texto adicional. En texto se informa ruta relativa; avisos controlados del observador van por warning stream, sin excepciones crudas.
- D-06: pruebas offline reutilizan AST y fixtures existentes de publish. Verificar flag apagado, normal/Resume/AutoMerge, stdout JSON, resultados/fallos, ausencia de llamadas extra, sanitización, límites y destinos inseguros. Pruebas de regresión de publicación/estado/archivo según impacto.

## Risks / Trade-offs

### Ampliación 2026-10-26: D-07 a D-10

- D-07: consolidación local automática posterior al reporte por invocación. Leer sesiones disponibles del mismo issue en el mismo workspace; escribir `summary-<UTC-ms>-<GUID>/summary.json` y `summary.md`, sin modificar capturas históricas ni usar un puntero compartido. Tiempo global limitado a primera/última sesión disponible; calcular unión de intervalos para evitar doble conteo.
- D-08: `-MeasurePublishCi` implica medición y habilita consultas GET con `gh api`; `-MeasurePublish` sigue sin consultas adicionales. Recolectar commits de PR, runs por SHA, detalle de run, intentos y jobs paginados. Límite global 45 s/100 peticiones, 10 páginas por colección y 20 intentos por run. Fuentes ausentes, errores y límites producen cobertura parcial. Comando independiente `opsxj:publish:report` permite enriquecer capturas existentes sin publicar.
- D-09: conservar IDs, SHA, tiempos, conclusiones y números de steps fallidos; nombres libres se sustituyen por fingerprint de job y categoría controlada del step. No guardar logs, mensajes de anotaciones o secretos. Categoría no prueba causa raíz. Un error de CI se cuenta por run/intento; decisiones repetidas del gate se conservan aparte. Recuperación solo enlaza éxito posterior del mismo run.
- D-10: cola por `job.created_at`/`started_at`, ejecución por `started_at`/`completed_at`; ausencias permanecen null. Intersectar intervalos CI con ventana observada; medir su unión fuera de publish y dejar resto sin clasificar. No atribuir esperas humanas o de dependencias a CI sin evidencia, ni sumar cola y ejecución paralelas. Colector aislado, stdout/error de publish intactos y código de salida nativo preservado.

Estas decisiones amplían D-02/D-04/D-06: consultas adicionales solo con la nueva opción CI y reporte consolidado separado del reporte pasivo original.

- Overhead opcional de Git local y escritura: informar tiempo observado y de finalización disponible; no afirmar coste cero.
- Fuentes incompletas: cola CI/espera humana/facturación null, no inferidas de duración de comando. Las fases pueden solaparse y no se suman.
- Fallo de disco/path: diagnóstico constante y captura parcial/no disponible, sin bloquear publish ni cambiar su error.
- JSON normal ya puede incluir salida nativa adicional: el observador conserva la salida original, no redefine el contrato para corregirla.

## Migration Plan

Opción opt-in, sin migraciones ni flags previos retirados. Dejar de usarla desactiva captura; no elimina evidencia. Documentación propia por change mientras no exista SCRUM asignado, y enlace a la exploración/manual anterior.
