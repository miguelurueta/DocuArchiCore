# SCRUM-209 Integracion Frontend ListaDocumentosRadicados

## 1. Objetivo
Definir el consumo frontend de la actualizacion `SCRUM-209` para `ListaDocumentosRadicados`, manteniendo compatibilidad con `SCRUM-205` y sin ruptura de rutas ni de envelope.

## 2. Resumen del cambio (delta vs SCRUM-205)
Cambios que SI aplican:
- `flatDocuments` ahora debe consumirse como vista simplificada (label principal + acciones).
- El label documental queda formalizado en backend con fallback oficial `DOC {ID}`.
- En `flatDocuments` no deben dependerse columnas irrelevantes de legacy (`PAG`, `ESTADO_FIRMA_DIGITAL`, etc.).

Cambios que NO aplican:
- No cambia la ruta del endpoint `query`.
- No cambia la ruta del endpoint `action`.
- No cambia el wrapper `AppResponses<T>`.
- No cambia el flujo de visualizacion documental por `resolve`.

## 3. Seguridad y precondiciones
Headers requeridos:
- `Authorization: Bearer {jwt}`

Claims requeridos por backend:
- `defaulalias`
- `usuarioid`

Comportamiento esperado:
- Claim faltante o invalido: `BadRequest` con error controlado.
- Excepcion interna: `success=false` en `AppResponses`.

## 4. Endpoints involucrados
- `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query`
- `POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/action`
- `POST /api/gestor-documental/documentos/visualizacion/resolve`

## 5. Contrato de request para query
Campos obligatorios recomendados para frontend:
- `ViewMode`: `hierarchical` o `flatDocuments`.
- `Page`: `>= 1`.
- `PageSize`: `1..200`.
- `SortDir`: `ASC` o `DESC`.

Campos opcionales frecuentes:
- `ColumnMode`
- `EstadoTramite`
- `SearchType`
- `Search`
- `SortField`
- `StructuredFilters`
- `IncludeConfig`
- `ParentRowId`
- `ParentNodeType`
- `Level`
- `TableId`
- `NombreGabinete`
- `CampoRadicado`
- `Radicado`
- `AplicaTrd`

Reglas por modo:
- `flatDocuments`: enviar `ParentRowId=null`, `ParentNodeType=null`, `Level=1`.
- `hierarchical`: usar `ParentRowId` y `Level` para expansion de nodos.

## 6. Payload recomendado para flatDocuments
```json
{
  "ColumnMode": 2,
  "EstadoTramite": "",
  "SearchType": 1,
  "Search": "",
  "SortField": "ID",
  "SortDir": "ASC",
  "Page": 1,
  "PageSize": 25,
  "StructuredFilters": [],
  "IncludeConfig": true,
  "ViewMode": "flatDocuments",
  "ParentRowId": null,
  "ParentNodeType": null,
  "Level": 1,
  "TableId": "InboxListaDocumentosRadicado",
  "NombreGabinete": "CORRESPO",
  "CampoRadicado": "",
  "Radicado": "2500466700035",
  "AplicaTrd": 1
}
```

## 7. Contrato esperado en response (query)
Envelope estable:
- `success`
- `message`
- `data`
- `meta`
- `errors`

Campos de fila que frontend debe consumir:
- `Rows[].RowId`
- `Rows[].Values`
- `Rows[].Meta.DocumentId`
- `Rows[].Meta.NombreGabinete`
- `Rows[].Meta.NodeType`
- `Rows[].Meta.HasChildren`
- `Rows[].Meta.CanAddChild`
- `Rows[].Meta.CanDelete`

Regla de compatibilidad:
- En `flatDocuments`, la UI no debe asumir presencia de columnas legacy removidas.
- En `hierarchical`, se mantiene semantica heredada de arbol.

## 8. Regla de label documental (obligatoria)
Fuente del label:
- Si `TIPODOCUMENTO` tiene valor no vacio, usar ese valor.
- Si `TIPODOCUMENTO` esta vacio, usar fallback `DOC {ID}`.

Ejemplos:
- `TIPODOCUMENTO="Factura"` -> label `Factura`.
- `TIPODOCUMENTO=""` y `ID=15416` -> label `DOC 15416`.

Regla de UI:
- No recalcular fallback en frontend.
- Mostrar el valor ya resuelto por backend en la columna principal.

## 9. Acciones de fila y ver_documento
Acciones previstas:
- `ver_documento`
- `agregar_item`
- `eliminar_item`

Para `ver_documento`, el payload debe mantener:
- `IdDocumento`
- `NombreGabinete`

Ejemplo de request `action`:
```json
{
  "TableId": "InboxListaRadicados",
  "ViewMode": "flatDocuments",
  "ActionId": "ver_documento",
  "RowId": "doc-15416",
  "ParentRowId": null,
  "NodeType": "documento",
  "Payload": {
    "IdDocumento": 15416,
    "NombreGabinete": "WF_DOCS"
  }
}
```

Flujo recomendado:
1. Ejecutar `action` para obtener metadata de resolucion.
2. Invocar `POST /api/gestor-documental/documentos/visualizacion/resolve` con `IdDocumento` y `NombreGabinete`.

## 10. Matriz de compatibilidad frontend
| Tema | SCRUM-205 | SCRUM-209 |
|---|---|---|
| Ruta `query` | estable | estable |
| Ruta `action` | estable | estable |
| Envelope `AppResponses` | estable | estable |
| `hierarchical` | completo | sin regresion |
| `flatDocuments` columnas | multi-columna heredada | simplificada |
| Fallback label | implicito/no formal | formal `DOC {ID}` |
| `ver_documento` payload | compatible | compatible |

## 11. Errores esperados y manejo UI
Escenarios de error:
- `400`: claims invalidos o request invalido.
- `200` con `success=false`: validacion funcional/controlada.
- `500` controlado: error tecnico en backend.

Regla UI:
- Mostrar `message`.
- Priorizar `errors[0].errorMessage` cuando exista.
- Mantener fallback visual de error sin romper pantalla.

## 12. Plan de adopcion sin ruptura
1. Consumir `flatDocuments` con `ViewMode` explicito.
2. Eliminar dependencias frontend a columnas legacy no garantizadas.
3. Validar en QA los dos modos (`hierarchical` y `flatDocuments`).
4. Verificar `ver_documento` con documentos que tengan y no tengan `TIPODOCUMENTO`.

## 13. Checklist de validacion frontend
1. `query` responde `success=true` con envelope esperado.
2. `flatDocuments` renderiza columna documental principal y acciones.
3. Caso fallback `DOC {ID}` visible y correcto.
4. `hierarchical` no presenta regresiones funcionales.
5. `ver_documento` resuelve documento con `IdDocumento` y `NombreGabinete`.
6. Errores de claims/request se visualizan correctamente.

## 14. Referencias
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/specs/jira-scrum-209/spec.md`
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/design.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-205-Integracion-Frontend.md`
