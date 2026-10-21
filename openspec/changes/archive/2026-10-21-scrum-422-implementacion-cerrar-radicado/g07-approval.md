# G-07: aprobación funcional y contraste con el legado

Estado: APROBADO funcionalmente. Fecha: 2026-10-21.

Responsable de la aprobación: usuario solicitante de SCRUM-422 en esta conversación. No se atribuye un nombre personal que no haya sido proporcionado.

Evidencia de aprobación explícita, después de presentar el contrato y solicitar confirmación de G-07:

> aprobado inclusieve cmprueba en el repo viejo revisa quirurgicamente D:\imagenesda\DocuachiNet\DocuArchiNet\

## Alcance aprobado

- Comando propio de Radicación para módulo de envío tipo 3; estado elegible 0 y estado terminal 2.
- Autenticación, pertenencia al propietario efectivo y confirmación humana.
- Revalidación de autorización y elegibilidad bajo la transacción antes de una escritura nueva.
- Idempotencia/replay autorizado, conflicto 409 para reutilización incompatible o concurrencia sin replay.
- Actualización, auditoría e idempotencia atómicas; rollback ante fallos.
- Sin crear, leer o terminar tareas Workflow por este comando.
- Contrato y precisiones FE-RT-13 contenidos en design.md, incluida la separación entre autorización de replay y elegibilidad de nuevas escrituras.

La aprobación no acredita implementación, compatibilidad del esquema real, integración HTTP ni pruebas ejecutadas; tampoco autoriza DDL o pruebas destructivas sobre producción. Los controles técnicos del ticket permanecen pendientes hasta aportar evidencia.

## Contraste quirúrgico del legado

Repositorio leído: `D:/imagenesda/DocuachiNet/DocuArchiNet`.
HEAD consultado: `b2e93b726f221868cf2b82d43200a8e568871117`.
Revisión estática del checkout; sin edición del legado ni ejecución contra base de datos.

| Evidencia física, líneas al revisar | Hallazgo |
|---|---|
| `radicador/Class_ra_rad_estados_modulo_radicacion.vb:1767` | La rama de sesión de módulo 3 asigna `terminar_radicado = 1`, deshabilita envío a usuario/actividad y auto-terminación, y muestra el panel de terminar radicado. |
| `radicador/WebFormRadicacionEntrante.aspx:362` | La acción visible llama a `prevent_terminar_radicado`. |
| `js/radicacion/WebFormRadicacionEntrante.js:2646` | Solicita confirmación mediante `confirm`; solo al aceptar pulsa el botón servidor. |
| `radicador/WebFormRadicacionEntrante.aspx.vb:2392` | El handler verifica que exista identificador en sesión y llama a `Actualiza_estado_registro_modulo_radicacion(id, 2)`. No llama al motor de terminación Workflow. |
| `radicador/Class_ra_rad_estados_modulo_radicacion.vb:726` | La función de persistencia ejecuta `UPDATE ... SET estado = <estado> WHERE id_estado_radicado = <id>`, mediante conexión de Radicación. No condiciona el estado previo ni el propietario en ese UPDATE. |
| `radicador/Class_ra_rad_estados_modulo_radicacion.vb:1325` | Después del cierre, `Asignar_radicado(0, ...)` limpia contexto y retorna antes de consultar el registro; no representa otra terminación Workflow. |
| `js/radicacion/WebFormRadicacionEntrante.js:1411` | La respuesta exitosa restaura la vista inicial y limpia controles de la selección. |
| `radicador/Class_ra_rad_estados_modulo_radicacion.vb:1906` | Una consulta de pendientes exige estado 0 y usuario de Radicación. Este filtro de lectura no sustituye autorización ni concurrencia en la escritura. |

## Decisión de migración

Conservar módulo 3, confirmación, estado terminal 2 y separación de Workflow. No trasladar al backend moderno las limitaciones del UPDATE legado: ausencia de condición de estado, falta de comprobación de propietario en la escritura, ausencia de reserva idempotente y auditoría de cierre en el recorrido revisado, SQL concatenado y exposición directa de mensajes de excepción.

La evidencia demuestra intención funcional del legado; no demuestra que este implemente las garantías de concurrencia, atomicidad, autorización y diagnóstico seguro exigidas por SCRUM-422. Esas garantías deben implementarse y probarse en el backend moderno según el contrato aprobado.
