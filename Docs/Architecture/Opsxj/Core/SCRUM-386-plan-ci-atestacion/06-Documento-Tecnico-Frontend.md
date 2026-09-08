# Documento técnico frontend

## Objetivo

Exponer a revisores la conclusión de CI en el resumen de GitHub Actions, sin
cambiar una aplicación frontend.

## Seguridad

La UI de GitHub sólo muestra status, razón y unidad. No recibe ni conserva
tokens, secretos, rutas locales o logs sin sanitizar.

## Tabla De Flujo

| Estado CI | Estados UI | Acción del revisor |
|---|---|---|
| `ready` | Gate aprobado o validación en curso | Esperar conclusión/atestación. |
| `reuse_attestation` | Gate aprobado con evidencia previa | Inspeccionar artifact compatible. |
| `blocked` | Check fallido visible | Corregir SHA, manifest o evidencia. |

## Request

No aplica request frontend/API. GitHub Actions aporta el payload de evento al
workflow y éste lo convierte en un plan interno.

## Response

No aplica response HTTP. El summary y artifact JSON son la respuesta operativa.

## Estados UI

`queued`, `in_progress`, `success`, `failure` y `skipped` se mantienen en
GitHub; `skipped` sólo corresponde a una reutilización con atestación válida.

## Manejo De Errores

Un `blocked` muestra `failureCode` y razón legible. No expone detalles crudos de
Git, GitHub ni configuración privada.

## Valores Que Frontend Debe Conservar

No aplica almacenamiento frontend. El futuro consumidor debe conservar sólo
`validationUnitId`, conclusión y run ID de la atestación verificada.

## Checklist

- Sin endpoint, Controller ni contrato JSON de negocio.
- Sin modificación de componentes, estilos ni accesibilidad de la aplicación.
- Resumen CI visible para cada PR y push.
