# SCRUM-243 - ModuloRegistro en Reemplazo PDF

## Regla

`ModuloRegistro` no es texto libre efectivo. El servicio normaliza con `AuditModuleCatalog` antes de escribir auditoria.

## Comportamiento

| Entrada | Resultado |
|---|---|
| null o vacio | `DOCUARCHI` |
| `DA_CONSULTA_LIBRE` | `DOCUARCHI` |
| `GD_PRODUCCION` | `PRODUCCION` |
| `Workflow`, `WF`, `WORKFLOW DOCUMENTAL` | `WORKFLOW` |
| `RADICACION` | `RADICACION` |
| valor invalido explicito | error controlado, sin auditoria |

## Persistencia

El valor persistido en `logdocuarchi.MODULO_REGISTRO` debe ser siempre un modulo oficial:

- `DOCUARCHI`
- `WORKFLOW`
- `PRODUCCION`
- `RADICACION`

## Prueba

`ReemplazoPdfServiceTests.ExecuteAsync_ShouldRejectExplicitInvalidModuloRegistro` valida que un modulo invalido se rechaza antes de tocar almacenamiento temporal o auditoria.
