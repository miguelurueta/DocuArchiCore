# Diagrama De Estados

```mermaid
stateDiagram-v2
  [*] --> pending: documento descubierto
  pending --> ready: texto extraido y calidad valida
  pending --> pending_ocr: imagen/PDF digitalizado/texto ilegible
  pending --> unsupported: extension no soportada
  pending --> failed: error archivo/lector
  pending --> skipped_duplicate: duplicado fisico lote

  ready --> skipped: force=false
  ready --> ready: force=true y texto valido
  ready --> pending_ocr: force=true y baja calidad
  ready --> failed: force=true y error

  failed --> ready: retry exitoso
  failed --> failed: retry falla
  failed --> pending_ocr: retry detecta OCR requerido

  pending_ocr --> pending_ocr: OCR fuera de alcance SCRUM-297
  unsupported --> unsupported: lector no implementado
  skipped_duplicate --> skipped_duplicate: fuente cubierta por documento original
```

## Estados Terminales De SCRUM-297

| Estado | Terminal En Corrida | Fragmentos Permitidos |
|---|---|---|
| `ready` | Si | Si |
| `pending_ocr` | Si | No |
| `unsupported` | Si | No |
| `failed` | Si | No |
| `skipped` | Si | No |
| `skipped_duplicate` | Si | No |

Regla: despues de `dryRun=false`, ningun documento seleccionado debe permanecer en `pending`.
