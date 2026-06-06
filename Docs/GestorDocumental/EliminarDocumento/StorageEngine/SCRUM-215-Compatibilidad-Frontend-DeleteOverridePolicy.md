# SCRUM-215 - Compatibilidad Frontend DeleteOverridePolicy

## Contrato preservado

SCRUM-239 no cambia:

- ruta HTTP;
- metodo `DELETE`;
- query params;
- shape de `AppResponses`;
- `errors[].code`;
- mensajes funcionales de las reglas;
- status HTTP definidos por SCRUM-258.

## Impacto visible

El frontend no debe implementar logica nueva para `DeleteOverridePolicy`. Si un usuario tiene permisos master y la politica permite continuar, el endpoint responde como delete exitoso. Si la politica deniega, se conserva el mismo codigo de error que ya mostraba la regla.

## Codigos relevantes

| Codigo | Mensaje funcional preservado |
|---|---|
| `DELETE_RADICADO_INVENTORY_BLOCKED` | Documento relacionado a inventario con radicado. Eliminacion bloqueada. |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | Documento firmado electronicamente. Eliminacion bloqueada. |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | El documento tiene versiones firmadas. Eliminacion bloqueada. |
| `DELETE_WORKFLOW_BLOCKED` | Sin cambio; sigue siendo bloqueo no overrideable. |

