# SCRUM-209 Pruebas ListaDocumentosRadicados

## 1. Estrategia
Validar que la actualizacion del `query` preserve compatibilidad y aplique reglas nuevas solo donde corresponde (`flatDocuments`).

## 2. Pruebas unitarias esperadas
### 2.1 Service - view modes
- `ViewMode=hierarchical` mantiene comportamiento vigente sin regresion.
- `ViewMode=flatDocuments` aplica contrato simplificado.

### 2.2 Service - columnas y label
- En `flatDocuments` con `IncludeConfig=true`:
  - no incluir columnas irrelevantes (`PAG`, `ESTADO_FIRMA_DIGITAL`, u otras no requeridas).
- Fallback de etiqueta:
  - con `TIPODOCUMENTO` no vacio -> usa ese valor.
  - con `TIPODOCUMENTO` vacio e `ID` valido -> `DOC {ID}`.

### 2.3 Action metadata
- `ver_documento` conserva payload con `IdDocumento` y `NombreGabinete`.

## 3. Pruebas de contrato
- Envelope `AppResponses<T>` sin cambios:
  - `success`, `message`, `data`, `meta`, `errors`.
- Compatibilidad de estructura `Rows` y `RowActions`.
- Estado HTTP controlado para validaciones de claims.

## 4. Regresion
- Confirmar que `hierarchical` no cambia semantica.
- Confirmar que endpoint `action` no rompe contratos existentes.
- Confirmar que no hay impacto en flujos legacy vinculados a visualizacion documental.

## 5. Validacion OpenSpec
Ejecutar:
```powershell
openspec validate scrum-209-actualiza-api-lista-documentos-radicados --strict
```

## 6. Evidencia
- Adjuntar salida de pruebas unitarias/regresion.
- Registrar evidencia de contrato en PR del repo impactado.
- Referenciar resultados en `SCRUM-209-Metadata.md`.
