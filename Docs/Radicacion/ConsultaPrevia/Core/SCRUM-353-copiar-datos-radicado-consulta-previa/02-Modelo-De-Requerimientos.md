# Modelo De Requerimientos

## Requerimiento adicional SCRUM-391

El preview permite aplicar atómicamente la pareja valor visible/ID técnico sólo cuando el servidor emite una `referencia` validada. La solicitud no contiene ruta, actividad, usuario, alias, tabla, tipo ni ID técnico de destino.

## Objetivo

Preparar datos copiables de un radicado existente hacia una plantilla destino sin guardar automaticamente.

## Actores

- Usuario autenticado de radicacion.
- Frontend React de Consulta Previa.
- API backend de Consulta Previa.

## Precondiciones

- JWT valido.
- Claims `defaulalias` y `usuarioid`.
- Radicado origen existente.
- Plantillas origen y destino validas.

## Postcondiciones

- Frontend recibe payload de copia.
- No se inserta ni actualiza ningun radicado.
- Frontend decide si aplica valores al formulario local.

## Reglas

- Mapear solo campos visibles por nombre canonico.
- Excluir campos operativos.
- Informar campos no mapeados.
- Informar riesgo de sobrescritura.
- No exponer artefactos legacy ni datos sensibles.

## Criterios

- `200 OK` con `campos[]` cuando hay campos compatibles.
- `400` para request/claims invalidos.
- `404` para radicado inexistente.
- `409` cuando no hay campos compatibles.
- E2E real con datos de `rad_gestion`.

## Fuera De Alcance

- Persistir nuevo radicado.
- Actualizar tablas de radicacion.
- Copiar consecutivos como nuevo consecutivo.
- Copiar HTML, scripts o controles WebForms.

| Item | Detalle |
|---|---|
| Actor principal | Usuario autenticado de radicacion. |
| Precondicion | JWT valido con `defaulalias` y `usuarioid`; radicado origen existente; plantillas validas. |
| Flujo principal | Frontend selecciona accion copiar, envia request, backend prepara campos copiables, frontend confirma y aplica. |
| Postcondicion | Payload listo para formulario; no se crea radicado. |
| Regla de negocio | Solo campos visibles y compatibles por canonico son copiables. |
| Validaciones | Radicado requerido, plantillas > 0, tipo `entrante|saliente`, modo `remplaza|agrega`, claims obligatorios. |
| Restricciones | Sin SQL dinamico desde request; sin WebForms legacy; sin inserts/updates/deletes. |
| Criterio principal | `200 OK` con `campos[]`, `camposNoMapeados[]` y `requiereConfirmacionSobrescritura`. |
