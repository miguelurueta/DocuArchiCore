# SCRUM-215 - Observabilidad DeleteOverridePolicy

## Logging agregado

`DeleteOverridePolicy` registra:

- solicitud de override: `requestId`, `sourceModule`, `ruleCode`, `usuarioId`, `idAlmacen`, `nombreGabinete`;
- decision: `overrideRequested`, `overrideGranted`, `overrideDenied`, `permissionCode`, `decisionReason`, `durationMs`;
- excepcion: `policy_exception` con datos operativos seguros.

## Razones de decision

| Reason | Significado |
|---|---|
| `permission_granted` | La politica permitio el override. |
| `permission_missing` | La causal era overrideable, pero el permiso requerido no existe. |
| `never_override` | La causal pertenece a integridad no anulable. |
| `rule_code_required` | `ruleCode` vacio. |
| `rule_code_unknown` | Codigo no catalogado. |
| `context_required` | Contexto nulo. |
| `request_id_required` | Falta `RequestId`, rompe trazabilidad. |
| `source_module_invalid` | Modulo no permitido para Delete. |
| `radicado_inventory_requires_produccion` | Inventario/radicado solo se anula desde `PRODUCCION`. |
| `nombre_gabinete_required` | Falta gabinete para validar permiso master por gabinete. |
| `policy_exception` | Falla defensiva de provider/policy. |

