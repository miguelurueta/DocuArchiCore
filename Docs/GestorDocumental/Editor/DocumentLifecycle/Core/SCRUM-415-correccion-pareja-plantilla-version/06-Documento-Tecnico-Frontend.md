# Documento técnico frontend

## Objetivo

Consumir la pareja oficial sin valores mágicos ni inferencias por código.

## Tabla de flujo

| Paso | Request | Response / acción |
|---|---|---|
| 1 | GET resolve con contexto, entidad y tarea | conservar DTO vigente |
| 2 | POST full-save con `templateId` y `templateVersion` | conservar `documentId` positivo |
| 3 | GET resolve `prefer=existing` | comprobar documento y pareja persistidos |

El frontend no calcula la identidad de plantilla:

1. Ejecuta `resolve` con el contexto de negocio.
2. Conserva juntos `templateDefinitionId` y `templateVersion`.
3. Envía esos mismos valores a `full-save` como `templateId` y `templateVersion`.
4. Después de guardar, exige un `documentId` positivo y puede recargar con `prefer=existing`.

Reglas:

- no usar `templateCode` para inferir el ID;
- no convertir `null` en cero;
- no asumir `templateId=1`;
- no enviar alias ni actor; proceden del JWT;
- tratar 409 como conflicto funcional y conservar `requestId` para soporte.

## Response

El frontend usa `data.documentId`, `data.templateDefinitionId`, `data.templateVersion`, `data.html` y `meta.RequestId`/casing real de la envoltura según la configuración actual.

## Estados UI

`loading`, `ready-initial`, `ready-existing`, `saving`, `validation-error`, `conflict` y `unexpected-error`.

## Manejo de errores

400 solicita corrección local; 401 requiere reautenticación; 409 exige recargar resolve; 500 muestra mensaje seguro y requestId. No mostrar detalles técnicos.

## Valores que frontend debe conservar

`contextCode`, `entityId`, `documentId`, `templateDefinitionId` y `templateVersion`; la pareja se conserva de forma atómica.

## Seguridad

No enviar alias, actor, SQL, ruta física ni tokens de autenticación en body o query; no persistir HTML sensible en logs.

## Checklist

- [ ] Usar `templateDefinitionId` como `templateId`.
- [ ] Mantener la versión asociada.
- [ ] Verificar `documentId > 0` tras crear.
- [ ] Bloquear doble guardado.
- [ ] Recargar ante 409.
