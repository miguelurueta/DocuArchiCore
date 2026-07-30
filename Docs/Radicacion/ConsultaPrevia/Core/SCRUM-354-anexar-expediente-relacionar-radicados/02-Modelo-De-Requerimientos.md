# Modelo De Requerimientos

| Elemento | Detalle |
|---|---|
| Actor | Usuario autenticado de radicación. |
| Precondición | JWT válido con `defaulalias`, `usuarioid` y permiso RA. |
| Postcondición dry-run | No cambia base de datos; retorna operación validada. |
| Postcondición confirmada | Registra relación en tabla real dentro de transacción. |
| Regla de negocio | Origen y destino deben existir en `rad_gestion`. |
| Restricción | No se aceptan identificadores de controles legacy. |
| Fuera de alcance | Relación contra radicación temporal sin radicado destino real. |

Casos:

| Caso | Resultado |
|---|---|
| Anexar con origen con expediente | `200`, `requiereConfirmacion=true` si no confirma. |
| Relacionar dry-run | `200`, `aplicado=false`. |
| Relacionar confirmado | `200`, `aplicado=true`. |
| Duplicado en agrega | `200`, `duplicadoEvitado=true`. |
| Modo invalido | `400`. |
| Origen inexistente | `404`. |
| Sin token | `401`. |

