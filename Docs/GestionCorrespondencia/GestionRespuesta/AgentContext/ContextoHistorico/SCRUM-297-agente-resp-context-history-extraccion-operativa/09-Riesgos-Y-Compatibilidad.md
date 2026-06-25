# Riesgos Y Compatibilidad

## Compatibilidad

- No cambia el contrato publico de consulta del agente.
- Agrega capacidades administrativas sobre endpoints existentes de indexacion.
- Mantiene `AppResponses<T>`.
- Mantiene autorizacion con JWT Bearer.
- Usa permiso productivo `gcor.ctxhist.index.operar`.
- Mantiene estados terminales existentes y agrega soporte operativo para `skipped_duplicate`.

## Riesgos Residuales

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| Documento fisico no disponible | Estado `failed`; no hay fragmentos. | Registrar error sanitizado y permitir reintento acotado. |
| PDF digitalizado sin texto | Estado `pending_ocr`; agente no recibe fragmentos. | Reporte OCR pendiente; SCRUM posterior para OCR real. |
| Texto corrupto extraido | Contaminaria contexto si se indexa. | Evaluacion de calidad y bloqueo de fragmentos corruptos. |
| Formato no soportado | Estado `unsupported`. | SCRUM posterior para Office/LibreOffice. |
| Duplicado anexo/principal | Fragmentos repetidos. | Deduplicacion por `gabinete + id_documento`. |
| Corridas masivas | Carga API/DB. | Limites sincronicos y seleccion obligatoria. |
| Permiso faltante en JWT | E2E o UI no puede operar. | Activar permiso en DB y hacer login nuevo. |
| EventLog Windows local | Puede romper login en entorno sin permisos. | En pruebas locales silenciar EventLog o usar ambiente Development. |

## Restricciones De Seguridad

- No exponer paths fisicos.
- No exponer texto documental completo.
- No exponer fragmentos completos.
- No exponer bytes.
- No exponer SQL sensible.
- No exponer tokens ni connection strings.
- No permitir ejecucion sin seleccion acotada.

## Rollback Operativo

Si una corrida deja estados incorrectos:

1. Identificar `operationId`.
2. Consultar documentos por `idRespuestaRadicado`.
3. Reejecutar `extraer-documentos` con `force=true` y `reason` explicito para el rango afectado.
4. Validar que documentos no `ready` no conserven fragmentos.
5. Revisar eventos `document_extraction`.

SQL de control:

```sql
SELECT
  di.id,
  di.id_respuesta_radicado,
  di.source_type,
  di.id_documento,
  di.gabinete,
  di.extraction_status,
  di.fragment_count,
  COUNT(df.id) AS fragmentos_persistidos
FROM ra_context_history_document_index di
LEFT JOIN ra_context_history_document_fragment df
  ON df.document_context_id = di.id
WHERE di.id_respuesta_radicado = 615
GROUP BY di.id, di.id_respuesta_radicado, di.source_type, di.id_documento, di.gabinete, di.extraction_status, di.fragment_count;
```

## Matriz De Compatibilidad Por Estado

| Estado | Consume Agente | Puede Reintentar | Requiere Accion |
|---|---|---|---|
| `ready` | Si | Solo con `force=true` | No |
| `pending_ocr` | No | Si, cuando exista OCR | Implementar OCR |
| `unsupported` | No | Si, cuando exista soporte formato | Implementar lector |
| `failed` | No | Si | Revisar causa |
| `skipped` | No | Segun causa | Revisar lote |
| `skipped_duplicate` | No | No normalmente | Ver fuente original |

## Evidencia De Corridas Reales

Caso `615`:

```text
processed=5
ready=3
pendingOcr=1
unsupported=1
failed=0
skipped=1
fragmentosPersistidos=3
```

Caso `573`:

```text
selected=5
processed=4
ready=3
pendingOcr=0
unsupported=1
failed=0
skipped=1
```

La diferencia es valida: `573` no produjo documento `pending_ocr` en la corrida real, por eso el E2E usa `SCRUM293_EXPECT_PENDING_OCR=0`.
