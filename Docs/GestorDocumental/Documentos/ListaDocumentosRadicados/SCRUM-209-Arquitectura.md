# SCRUM-209 Arquitectura ListaDocumentosRadicados

## 1. Objetivo
Definir la arquitectura de actualizacion del endpoint `query` de `ListaDocumentosRadicados`, conservando compatibilidad con la implementacion base de `SCRUM-205`.

## 2. Alcance
- Endpoint `query`: `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`.
- Ajuste de comportamiento por `ViewMode`:
  - `hierarchical`: sin regresion.
  - `flatDocuments`: contrato simplificado para UI documental.
- Regla backend de fallback de etiqueta: `TIPODOCUMENTO` o `DOC {ID}`.

Fuera de alcance:
- Cambiar rutas publicas.
- Crear endpoint nuevo para este flujo.
- Romper wrapper `AppResponses<T>`.

## 3. Estado objetivo por modo de vista
| Regla | hierarchical | flatDocuments |
|---|---|---|
| Comportamiento heredado | Se conserva | No aplica |
| Configuracion de columnas | Mantiene semantica existente | Simplificada a etiqueta + acciones |
| Columnas irrelevantes (ej. `PAG`, `ESTADO_FIRMA_DIGITAL`) | Puede conservarse segun contrato previo | Se excluyen |
| Etiqueta documental | Segun mapeo vigente | `TIPODOCUMENTO` o `DOC {ID}` |

## 4. Diagrama de capas (sin cambio estructural)
```text
HTTP Request
   |
   v
ListaDocumentosRadicadoController
   |
   v
ListaDocumentosRadicadoService
   |
   v
ListaDocumentosRadicadosRepository
   |
   v
DapperCrudEngine + QueryOptions + MySQL
```

## 5. Decisiones de arquitectura SCRUM-209
- Actualizacion sobre componente existente (no reemplazo total).
- Cambios delimitados por `ViewMode` para evitar impacto transversal.
- Etiqueta documental resuelta en backend para eliminar ambiguedad con frontend.
- Compatibilidad de payload `ver_documento` mantenida (`IdDocumento`, `NombreGabinete`).

## 6. Riesgos y mitigaciones
- Riesgo: consumidores legacy de `flatDocuments` dependian de columnas extras.
  - Mitigacion: validar consumidores y mantener `hierarchical` intacto.
- Riesgo: diferencias de naming en filas (`Id`/`RowId`) entre clientes.
  - Mitigacion: mantener estructura `Rows` actual y contrato documentado.
- Riesgo: regresion en acciones documentales.
  - Mitigacion: pruebas de contrato para `RowActions` y payload `ver_documento`.

## 7. Referencias
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/design.md`
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/specs/jira-scrum-209/spec.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-205-Arquitectura.md`
