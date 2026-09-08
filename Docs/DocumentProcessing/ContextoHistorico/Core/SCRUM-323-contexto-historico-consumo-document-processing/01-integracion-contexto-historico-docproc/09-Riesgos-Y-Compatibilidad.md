# Riesgos y Compatibilidad

## Compatibilidad

| Elemento | Estado |
|---|---|
| API publica | Sin cambios. |
| DTOs publicos | Sin cambios. |
| Contrato `IRespuestaHistoricalDocumentExtractionService` | Se mantiene. |
| OCR/Office legados | No se eliminan. |
| Tablas historicas | Sin DDL. |
| `ra_docproc_*` | Reutilizadas. |

## Riesgos residuales

| Riesgo | Severidad | Mitigacion |
|---|---|---|
| Jobs quedan `queued` si workers no procesan inmediatamente | Media | E2E valida creacion real; procesamiento final queda bajo workers DocProc existentes. |
| Modelo historico no tiene `low_quality` | Media | Se mapea a `pending_ocr` y se conserva `original_status`. |
| Adapter opcional puede permitir flujo legado si DI no registra componentes | Baja | DI test valida registros en API. |
| No se reconstruyen fragmentos desde artefactos DocProc en este prompt | Media | Secuencia de prompts define persistencia/fragments como paso posterior. |

## Rollback

Rollback operativo:

1. Retirar registro del adapter en `AddRespuestaHistoricalContext` o desplegar version anterior.
2. El constructor conserva parametros opcionales para compatibilidad.
3. No hay migraciones que revertir.
4. Metadata ya persistida puede conservarse sin afectar consultas existentes.

## Decision sobre `low_quality`

El prompt original sugiere `low_quality -> low_quality`, pero el modelo historico actual no define ese estado. Crear estado nuevo implicaria cambio de contrato. Decision SCRUM-323:

- `low_quality`, `warning`, `pending_dependency`, `queued`, `processing`, `retry_pending` -> `pending_ocr`
- Estado DocProc real preservado en `metadata_json.document_processing.original_status`.

## Deuda tecnica controlada

- La lectura de texto/fragmentos listos desde artefactos DocProc no se implementa en SCRUM-323.
- No se agrega tabla puente porque `metadata_json` existente cubre trazabilidad minima.
- No se crea catalogo de errores nuevo porque no se crea API critica nueva; se reutilizan contratos internos y `AppResponses` existentes.

## Evidencia de cumplimiento SKILL

- Ruta documental: `Docs/DocumentProcessing/ContextoHistorico/Core/SCRUM-323-contexto-historico-consumo-document-processing/01-integracion-contexto-historico-docproc/`.
- Archivos obligatorios presentes: `01` a `09` y `Diagramas`.
- Diagramas Mermaid presentes.
- E2E real ejecutado.
- No API publica nueva documentada como no aplica.
- No repository/SQL nuevo documentado como no aplica.

## Checklist documental SKILL

| Requisito | Archivo |
|---|---|
| SCRUM, modulo, objetivo y alcance | `01-Resumen.md` |
| Modelo de requerimientos, reglas, flujos y criterios | `02-Modelo-De-Requerimientos.md` |
| Cambios por repo, rutas de codigo y DI | `03-Cambios-Tecnicos.md` |
| Funciones con firma, responsabilidad, parametros, errores, dependencias y pruebas | `04-Funciones.md` |
| Contratos API/publicos/internos y payloads | `05-Contratos-Api.md` |
| Impacto frontend o declaracion tecnica de no cambio | `06-Documento-Tecnico-Frontend.md` |
| Pruebas reales, E2E, evidencia SQL y no ejecutadas | `07-Pruebas.md` |
| Logs, metadata, correlacion y sanitizacion | `08-Observabilidad.md` |
| Riesgos, rollback y compatibilidad | `09-Riesgos-Y-Compatibilidad.md` |
| Casos de uso, secuencia, estados y clases Mermaid | `Diagramas/*.md` |
