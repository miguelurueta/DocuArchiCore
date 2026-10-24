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

- Overhead opcional de Git local y escritura: informar tiempo observado y de finalización disponible; no afirmar coste cero.
- Fuentes incompletas: cola CI/espera humana/facturación null, no inferidas de duración de comando. Las fases pueden solaparse y no se suman.
- Fallo de disco/path: diagnóstico constante y captura parcial/no disponible, sin bloquear publish ni cambiar su error.
- JSON normal ya puede incluir salida nativa adicional: el observador conserva la salida original, no redefine el contrato para corregirla.

## Migration Plan

Opción opt-in, sin migraciones ni flags previos retirados. Dejar de usarla desactiva captura; no elimina evidencia. Documentación propia por change mientras no exista SCRUM asignado, y enlace a la exploración/manual anterior.
