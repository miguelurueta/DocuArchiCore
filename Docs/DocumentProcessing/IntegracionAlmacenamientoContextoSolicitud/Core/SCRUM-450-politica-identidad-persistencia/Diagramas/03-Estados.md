# SCRUM-450 — Estados de intención

## Matriz normativa

Solo se admiten las transiciones enumeradas. Validar estado/revision esperados y ámbito completo en la actualización; cero filas implica conflicto. Todo estado terminal conserva evidencia y no se borra por deshabilitar política.

| Desde | Hacia | Condición |
|---|---|---|
| waiting_physical_confirmation | ready | Confirmación física durable, conjunto estable, manifiesto completo, clave dedupe asignada, política habilitada sin pausa |
| waiting_physical_confirmation | paused | Confirmación y manifiesto completos; política deshabilitada o pausa operativa |
| waiting_physical_confirmation | failed | Fallo definitivo de confirmación/preparación identificado |
| waiting_physical_confirmation | cancelled | Cancelación autorizada de almacenamiento |
| waiting_physical_confirmation | obsolete | Versión sustituida o reconciliación idempotente con intención canónica ya existente |
| ready | paused | Política deshabilitada o pausa operativa |
| ready | dispatched | Futuro despacho de sistema con lease y referencias a jobs; no se ejecuta en SCRUM-450 |
| ready | cancelled | Cancelación autorizada |
| ready | obsolete | Versión sustituida confirmada |
| paused | ready | Revalidar identidad técnica, confirmación, manifiesto y política habilitada; sin backfill |
| paused | cancelled | Cancelación autorizada |
| paused | obsolete | Versión sustituida confirmada |
| dispatched | completed | Todos los archivos requeridos tienen resultado aceptado y vínculos íntegros |
| dispatched | failed | Fallo definitivo o intentos agotados |
| dispatched | obsolete | Versión sustituida; conservar jobs/evidencia en curso sin borrar archivos |
| dispatched | cancelled | Cancelación confirmada por procesador; solicitar cancelación no la demuestra |
| failed | ready | Reintento explícito autorizado de la misma identidad; revalidar condiciones, no exceder límites |
| failed | paused | Reintento explícito cuando política/pausa impide despachar |
| failed | cancelled | Cancelación autorizada |
| failed | obsolete | Nueva versión sustituye la anterior |
| completed | obsolete | Nueva versión canónica sustituye esta extracción; conservarla por retención |

cancelled y obsolete no tienen salidas. completed no vuelve a ready; reextraer crea nueva identidad/versionado. No se acepta waiting -> dispatched ni completed -> dispatched. La tabla define operaciones futuras como contrato y no autoriza implementarlas en fase 1.

## Correspondencia con estados existentes

| Integración | DocumentProcessing/OCR observado | Interpretación |
|---|---|---|
| waiting_physical_confirmation / ready / paused | Sin job obligatorio | Admisión/preparación de integración |
| dispatched | queued / prepared / processing / retry_pending | Trabajo entregado a procesadores existentes; retry_pending no demuestra fallo definitivo |
| completed | ready, tras verificar conjunto y calidad requerida | No basta que un archivo esté listo |
| failed | failed / unsupported o calidad no aceptada según perfil | Registrar código controlado y referencias |
| cancelled | cancelled confirmado | No renombrar estado del procesador |
| obsolete | Puede conservar cualquier estado histórico | Sustitución de versión, no borrado del trabajo |

## Diagrama

```mermaid
stateDiagram-v2
    [*] --> waiting_physical_confirmation
    waiting_physical_confirmation --> ready: confirmación + manifiesto + política
    waiting_physical_confirmation --> paused: confirmado y suspendido
    ready --> paused
    paused --> ready: revalidación
    ready --> dispatched: entrega futura
    dispatched --> completed
    dispatched --> failed
    failed --> ready: reintento explícito
    completed --> obsolete: nueva versión
```

El diagrama muestra el recorrido principal; la matriz enumera las cancelaciones, obsolescencias y fallos permitidos.
