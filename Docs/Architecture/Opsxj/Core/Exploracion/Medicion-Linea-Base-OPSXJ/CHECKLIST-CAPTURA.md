# Checklist de captura

Completar con PASS, FAIL o NO DISPONIBLE y fuente/razón al ejecutar el próximo flujo. Esta lista no es evidencia de una sesión ya realizada.

| Requisito | Control verificable |
|---|---|
| RQ-01 | Invocaciones originales conservadas; ninguna acción de escritura Git/GitHub/Jira/visibilidad o ejecución CI añadida por medir. Distinguir las acciones propias del trabajo autorizado. |
| RQ-02 | Destino contenido, propio, ignorado y no rastreado; sin cambios de `.gitignore`; no sobrescritura de otra sesión. |
| RQ-03 | Issue/sesión/repositorios e IDs disponibles; referencias de fuente y huecos de atribución explícitos; historia ajena excluida. |
| RQ-04 | Lecturas adicionales dentro del presupuesto, coste disponible y errores separados; sin nuevo polling ni reintentos de medición. |
| RQ-05 | Null con razón, unidades/procedencia y cobertura; sin sumar solapamientos ni atribuir facturación desde duración. |
| RQ-06 | Solo campos permitidos; sin logs crudos, comandos libres, credenciales, mensajes sensibles o configuración privada. |
| RQ-07 | Exit code/decisión/causa originales preservados; error del observador aparte y sin reejecutar el flujo para capturar. |
| RQ-08 | `capture` distinguido de `template`, JSON/JSONL legibles, eventId únicos, conteos deduplicados y ahorro no calculado sin comparación válida. |

## Entrega del agente

- Rutas locales de sesión/eventos/resumen/reporte, integridad y tramo observado.
- Tabla de métricas con fuente, cobertura y limitaciones; resultado del flujo separado de integridad del capture.
- Lista de intervenciones y datos faltantes; ninguna afirmación de ausencia universal de regresiones ni ahorro no medido.

## Verificación de este paquete antes de usarlo

OpenSpec estricto, plantillas JSON válidas, enlaces locales y correspondencia RQ/checklist/prompt. Verificar que no cambió código ejecutable de OPSXJ ni workflows. El ensayo real sigue pendiente hasta que se ejecute un próximo SCRUM autorizado; no es una tarea simulada que pueda marcarse como PASS aquí.
