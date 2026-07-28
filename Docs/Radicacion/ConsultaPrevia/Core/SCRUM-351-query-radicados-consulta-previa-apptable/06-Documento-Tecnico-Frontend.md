# Documento Tecnico Frontend

## 1. Objetivo Frontend

Renderizar la consulta previa de radicados con AppTable usando directamente `DynamicUiTableDto`.

## 2. Alcance Funcional Para UI

- Enviar filtros por `nombreCanonico`.
- Enviar `search` para busqueda general por radicado, NIT/identificacion, remitente, destinatario, asunto u otros campos dinamicos visibles de texto sin indicar campo.
- Mostrar columnas retornadas por backend.
- Mostrar columna de acciones por fila.
- Usar `pagination.total` para paginacion server-side.
- Mantener acciones de fila como eventos cliente.

## 3. Seguridad Y Permisos

El frontend debe enviar JWT. Los claims `defaulalias` y `usuarioid` se resuelven en backend; no deben viajar como campos editables del request.

## 4. Tabla De Flujo Frontend

| Paso | Entrada | Backend | Salida |
|---|---|---|---|
| Cargar estructura | `idPlantilla`, `tipo` | BE-01 | Campos para filtros |
| Consultar radicados | `search`, filtros canonicos, page, sort | BE-02 | `DynamicUiTableDto` |
| Abrir menu | row values | AppTable | Eventos cliente |
| Ejecutar accion | payload fields | FE/otros endpoints | Detalle/copiar/anexar/relacionar |

## 5. Contratos Por Endpoint

Endpoint principal: `POST /api/radicacion/consulta-previa/query`.

El response usa `data.columns`, `data.rows`, `data.pagination`, `data.sorting`, `data.cellActions`, `data.menuActions`.

Para busqueda general se debe enviar `search` y dejar `filtros=[]` si el usuario no selecciono un campo especifico. El backend decide los campos elegibles usando la metadata BE-01; el frontend no debe enviar nombres fisicos ni intentar construir el OR de busqueda.

## 6. Tabla General De Campos

| Key | Origen | Visible como columna | Requerido para acciones |
|---|---|---:|---:|
| `idRadicado` | operativo | No obligatorio | Si |
| `radicado` | BE-01/operativo | Si BE-01 lo expone | Si |
| `idPlantilla` | operativo | No obligatorio | Si |
| `tipo` | operativo | No obligatorio | Si |
| `codigoBarras` | operativo | No obligatorio | Si |
| `acciones` | backend UI | Si | No |
| campos dinamicos | BE-01 | Si visibles/consultables | No |

## 7. Relacion Entre Pasos

BE-01 define campos disponibles; BE-02 valida contra esa estructura. El frontend no debe construir columnas propias ni enviar nombres fisicos.

## 8. Valores Que Frontend Debe Conservar

`idRadicado`, `radicado`, `idPlantilla`, `tipo` y `codigoBarras` deben permanecer disponibles en `row.values` para acciones posteriores.

## 9. Reglas De Validacion Y Negocio

El frontend puede validar UX, pero la validacion autoritativa queda en backend.

## 10. Estados De UI Recomendados

| Estado | Condicion |
|---|---|
| `loading` | Consulta en curso. |
| `empty` | `success=true` y `rows=[]`. |
| `error-validation` | HTTP 400 con codigo `CONSULTA_PREVIA_QUERY_*`. |
| `error-technical` | HTTP 500 sanitizado. |

## 11. Manejo De Errores

Mostrar `errors[0].userMessage` o `message` sanitizado. No mostrar payload tecnico crudo.

## 12. Ejemplos End To End

1. Obtener estructura BE-01.
2. Enviar `search` para busqueda general o construir filtros con `nombreCanonico` cuando el usuario elija un campo especifico.
3. Enviar `POST /query`.
4. Pintar `columns` y `rows`.
5. Usar `cellActions[0].behaviorConfig.menuItems` para menu.

## 13. Tipos/Helpers Frontend

Reutilizar tipos existentes de AppTable para `DynamicUiTableDto`. No crear DTO frontend paralelo para filas de ConsultaPrevia.

## 14. Checklist De Integracion Y Debug

- Confirmar `tableId=consultaPreviaRadicados`.
- Confirmar `columns[].key` coincide con `rows[].values`.
- Confirmar `pagination.total` existe.
- Confirmar columna `acciones`.
- Confirmar cuatro `menuActions`.
- Confirmar que no hay HTML WebForms ni SQL en payload.
