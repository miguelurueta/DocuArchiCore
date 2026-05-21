# SCRUM-209 Seguridad ListaDocumentosRadicados

## 1. Objetivo
Mantener controles de seguridad vigentes durante la actualizacion de `query` y evitar regresiones de validacion o acceso.

## 2. Claims obligatorios
- `defaulalias`:
  - requerido y no vacio.
  - origen desde claim autenticado.
- `usuarioid`:
  - requerido.
  - numerico y mayor a cero.

Comportamiento:
- Claims invalidos deben responder con error controlado (`BadRequest` o `AppResponses` con `success=false`).

## 3. Validaciones de entrada
- `ViewMode` permitido: `hierarchical`, `flatDocuments`.
- `Page` y `PageSize` con saneamiento.
- `SortDir` limitado a `ASC`/`DESC`.
- Valores de request no deben permitir degradar validaciones previas.

## 4. Acceso a datos
- Mantener uso de `DapperCrudEngine + QueryOptions`.
- SQL parametrizado obligatorio.
- Prohibido concatenar SQL para resolver filtros/ordenamientos.

## 5. Manejo de errores
- `try/catch` en capas criticas.
- No exponer stacktrace ni datos sensibles.
- Mantener envelope estandarizado `AppResponses<T>`.

## 6. Superficie de ataque cubierta
- SQL Injection:
  - mitigado por parametrizacion y motor estandar.
- Tampering de parametros:
  - mitigado por whitelist de `ViewMode` y validaciones de request.
- Abuso de claims:
  - mitigado por validacion temprana de `defaulalias`/`usuarioid`.

## 7. Checklist de revision
1. Validacion de claims conservada.
2. Validacion de `ViewMode` implementada y probada.
3. Confirmacion de consultas parametrizadas.
4. Confirmacion de errores controlados sin fuga de informacion.
