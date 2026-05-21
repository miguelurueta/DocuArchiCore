# SCRUM-209 Implementacion Detallada ListaDocumentosRadicados

## 1. Resumen
Este documento describe la actualizacion funcional del endpoint `query` de `ListaDocumentosRadicados`, manteniendo compatibilidad con contratos existentes y sin cambiar rutas publicas.

Ticket Jira: `SCRUM-209`  
OpenSpec coordinador: `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/`

## 2. Alcance de la actualizacion
- No se crea un endpoint nuevo.
- No se cambia la ruta actual del endpoint `query`.
- Se actualiza comportamiento por `ViewMode`:
  - `hierarchical`: sin regresion de comportamiento vigente.
  - `flatDocuments`: contrato simplificado para render de etiqueta documental + acciones.

## 3. Repositorios y ownership del cambio
### 3.1 DocuArchiCore (coordinador)
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/*`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-209-Implementacion-Detallada.md`

### 3.2 MiApp.Services
- Ajuste en service de `ListaDocumentosRadicados` para bifurcar `BuildTable` por `ViewMode`.
- Regla de fallback de label documental (`TIPODOCUMENTO` -> `DOC {ID}`).

### 3.3 DocuArchi.Api
- Sin ruptura de endpoint ni contrato base `AppResponses<T>`.
- Validaciones de claims y errores controlados se mantienen.

## 4. Reglas funcionales implementadas
### 4.1 Dualidad de modo de vista
- `ViewMode=hierarchical`: conserva semantica actual (padre/nivel y comportamiento heredado).
- `ViewMode=flatDocuments`: construye salida simplificada para consumo de frontend.

### 4.2 Columnas en flatDocuments
Cuando `ViewMode=flatDocuments` y `IncludeConfig=true`:
- Debe incluirse columna principal de etiqueta documental.
- Deben mantenerse acciones necesarias de fila.
- No deben exponerse columnas irrelevantes para este modo (ejemplo: `PAG`, `ESTADO_FIRMA_DIGITAL`).

### 4.3 Fallback oficial de etiqueta documental
Regla backend obligatoria:
- Si `TIPODOCUMENTO` tiene valor no vacio: usar `TIPODOCUMENTO`.
- Si `TIPODOCUMENTO` viene vacio: usar `DOC {ID}`.

Ejemplo:
- `TIPODOCUMENTO=""`, `ID=15416` -> etiqueta `DOC 15416`.

### 4.4 Compatibilidad de accion ver_documento
Se mantiene payload requerido por frontend:
- `IdDocumento`
- `NombreGabinete`

## 5. Contratos y compatibilidad
- Se mantiene wrapper `AppResponses<T>`.
- No se cambia la ruta ni el esquema base de claims.
- Se preserva comportamiento del endpoint `action`.
- El cambio queda delimitado por `ViewMode` para evitar regresiones globales.

## 6. Manejo de errores y claims
- Validacion de claim `defaulalias` obligatoria y previa a ejecucion.
- Ante claim faltante/invalido: `BadRequest` controlado.
- Excepciones internas: `success=false` en `AppResponses` con error controlado.
- No exponer stacktrace en respuesta publica.

## 7. Pruebas tecnicas esperadas
- Pruebas unitarias de service para:
  - `hierarchical` (no regresion)
  - `flatDocuments` (contrato simplificado)
- Pruebas de contrato para:
  - columnas de `flatDocuments`
  - fallback `DOC {ID}`
  - payload `ver_documento`
- Evidencia de validacion OpenSpec:
  - `openspec validate scrum-209-actualiza-api-lista-documentos-radicados --strict`

## 8. Riesgos y mitigacion
- Riesgo: consumidores esperaban columnas extra en `flatDocuments`.
  - Mitigacion: cambio acotado por `ViewMode`; `hierarchical` se conserva.
- Riesgo: inconsistencias de naming entre consumidores (`Id` vs `RowId`).
  - Mitigacion: mantener estructura actual de `Rows` y documentar contrato final.
- Riesgo: desalineacion en acciones frontend.
  - Mitigacion: pruebas de contrato sobre `RowActions` y payload `ver_documento`.

## 9. Referencias
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/design.md`
- `openspec/changes/scrum-209-actualiza-api-lista-documentos-radicados/tasks.md`
- `Docs/GestorDocumental/Documentos/ListaDocumentosRadicados/SCRUM-205-Implementacion-Detallada.md`
