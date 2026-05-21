# SCRUM-209 Observabilidad ListaDocumentosRadicados

## 1. Objetivo
Trazar de forma operativa la actualizacion de `query` por `ViewMode`, con foco en deteccion de regresiones y calidad de contrato.

## 2. Eventos de log recomendados
### 2.1 Information
- Inicio de `query` con `ViewMode`, `IncludeConfig`, `Page`, `PageSize`.
- Fin de `query` con `rowCount`, `duracionMs` y modo efectivo aplicado.
- Resolucion de label documental con indicador de fallback (`tipodocumento` o `doc_id`).

### 2.2 Warning
- `ViewMode` invalido o no soportado.
- Configuracion de columnas inconsistente para `flatDocuments`.
- Payload de `ver_documento` incompleto en metadata de fila.

### 2.3 Error
- Excepcion en consulta repository.
- Excepcion en mapeo de columnas/filas.
- Excepcion no controlada en controller/service.

## 3. Campos minimos de trazabilidad
- `requestId`
- `usuarioid`
- `alias`
- `ViewMode`
- `includeConfig`
- `rowCount`
- `duracionMs`
- `labelFallbackUsed`

## 4. Metricas sugeridas
- Latencia de `query` (`p50/p95/p99`) por `ViewMode`.
- Tasa de error de `query`.
- Porcentaje de filas con fallback `DOC {ID}`.
- Distribucion de uso `hierarchical` vs `flatDocuments`.

## 5. Troubleshooting rapido
### 5.1 FlatDocuments no se renderiza como esperado
1. Confirmar `ViewMode=flatDocuments`.
2. Confirmar `IncludeConfig=true`.
3. Revisar columnas emitidas por backend en config de tabla.

### 5.2 Label documental vacio en UI
1. Verificar `ID` valido en fila.
2. Revisar log de fallback (`labelFallbackUsed`).
3. Confirmar mapeo de `Values` consumido por frontend.

### 5.3 Errores de contrato
1. Revisar envelope `AppResponses<T>`.
2. Revisar `errors[]` para validacion de claims.
3. Comparar contra contrato de `SCRUM-205`.
