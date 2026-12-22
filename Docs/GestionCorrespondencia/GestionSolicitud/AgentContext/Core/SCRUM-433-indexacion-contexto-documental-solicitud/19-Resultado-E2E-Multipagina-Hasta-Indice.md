# E2E multipágina completo hasta el índice — SCRUM433

**Aprobado con datos reales.** Fecha UTC: 2026-12-20T02:59:57.665Z. Contexto Workflow832 de ruta9, radicado2300466700003, actor Gestión136/Workflow139. Se omite idRespuestaRadicado y no se usan las cuatro referencias descartadas de ra_respuesta_radicado. El candidato se obtuvo de tarea activa, asignación directa y actividad vigentes; se confirmó por el POST real antes de admitir trabajo.

## Entrada real

```json
{
  "resolutionSource": "WORKFLOW",
  "radicado": "2300466700003",
  "idRutaWorkflow": 9,
  "idTareaWorkflow": 832
}
```

El inventario completo incluye CORRESPO9701 (una página) y CORRESPO9702 (cuatro páginas), PDFs y XML originales existentes. Se conservaron hashes/tamaños antes y después. El runner existente509 con --scrum433 --multipagina admitió dos demandas exactas de batch1; workers OCR nativos reales ejecutados en el host Production propio. No se modificaron tareas, responsables, permisos ni relaciones para fabricar el caso.

## Salida real del indexador interno

Extracto de [salida-indexador-final.json](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/salida-indexador-final.json), no un ejemplo de contrato HTTP:

```json
{
  "Id": 24,
  "Radicado": "2300466700003",
  "IdTareaWf": 832,
  "IdSolicitud": null,
  "ContextStatus": "ready",
  "InventoryComplete": true,
  "DocumentsFound": 2,
  "DocumentsIndexed": 2,
  "DocumentsReady": 2,
  "DocumentsPending": 0,
  "DocumentsFailed": 0,
  "ContextVersion": 3
}
```

## Páginas verificadas y persistidas del PDF9702

| Página | Fila OCR | Fila fragmento índice | Inicio UTF16 | Fin UTF16 |
|---|---|---|---|---|
| 1 | 158 | 21 | 0 | 2293 |
| 2 | 159 | 22 | 2293 | 4534 |
| 3 | 160 | 23 | 4534 | 7186 |
| 4 | 161 | 24 | 7186 | 10502 |

Las cuatro referencias son idénticas entre lector común y filas persistidas del índice. El job OCR137 y el document_context_id43 fueron reconsultados con un oráculo SELECT independiente después del commit. Además existe un fragmento del documento9701: cinco referencias en el contexto completo. Los hashes/texto/offsets se conservan como datos reales; el contenido documental se mantiene fuera de la evidencia pública.

## Tablas antes y después

| Tabla | Antes | Después | Nuevas filas retenidas |
|---|---|---|---|
| ra_contex_solic_checkpoint | 9 | 10 | 1 |
| ra_contex_solic_context_index | 23 | 24 | 1 |
| ra_contex_solic_document_event | 202 | 211 | 9 |
| ra_contex_solic_document_fragment | 4 | 9 | 5 |
| ra_contex_solic_document_index | 41 | 43 | 2 |

Los snapshots incluyen las demás tablas de trabajos, intenciones, dispatch, artefactos y auditoría. Cada fase repitió su evento y verificó idempotencia. Estados del documento objetivo: pending→ready→ready; el último ready reutilizó la extracción con política deshabilitada. Se verificaron contexto completo, versiones comunes, referencias/páginas y ausencia de trabajo extra. Política restaurada a inherit/sin pausa, host detenido, originales y filas preexistentes preservados; derivados y auditoría retenidos.

## Evidencia y comandos

- [Resultado completo](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/resultado.json) y [verificación consolidada](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/resultado-verificacion-indice.json).
- [Entradas y salidas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/intercambios-http.json), [entrada del indexador](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/entrada-indexador-ready.json), [salida/filas del índice](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/Indexador/ready-policy-disabled/resultado.json).
- [Páginas comparadas](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/paginas-reales.json), [SELECT y filas finales](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/verificacion-sql-final.json), [tablas antes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/tablas-antes.json), [tablas después](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/tablas-despues.json).
- [Fuentes ejecutadas y hashes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/fuentes-ejecutadas.json), [selección Workflow real](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/seleccion-workflow-real.json), [selección de originales](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-058c79746a71492c8aac1023675eb7ec/seleccion-documentos-reales.json).
- Tres frames reales con TRX en Indexador/pending, ready y ready-policy-disabled. Dieciséis intercambios HTTP y dos logins normales. Regresión focal del driver: 73 aprobadas; fuentes productivas idénticas a la suite anterior de 222 aprobadas.

```text
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --multipagina
```

Esta evidencia completa la aceptación de páginas de tarea9.13 hasta el índice. No acredita Office, host automático del indexador, lectura HTTP preparada ni cierre integral de SCRUM433. El gate documental global, CI remota, reconstrucción inmutable y los pendientes funcionales restantes conservan su alcance.
