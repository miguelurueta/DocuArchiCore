# Resultados y cobertura E2E exigidos

El catálogo mínimo contiene 83 casos trazados a RQ-01 a RQ-09 en `Tools/e2e-agent/scenarios/scrum-421-coverage.json`. Se agrupan en identidad/tarea, consistencia Ruta/Flujo, filtros de cada fuente, normalización, paridad, contrato HTTP, cambios de configuración y regresiones del motor. Los IDs son estables y describen el comportamiento a comprobar; no representan resultados ejecutados.

Cada resultado debe registrar:

- ID y requisito, fixture aislado y commits de los cuatro repositorios probados.
- Resultado esperado y observado, incluidos HTTP/código funcional cuando corresponda.
- Aserciones verificadas y snapshots persistidos anteriores/posteriores. Para rechazo: ninguna transición parcial. Para éxito: destino/estado correctos, efectos esperados y ausencia de duplicación.
- Fecha, transporte HTTP real, base MySQL real y referencia a evidencia sanitizada; nunca credenciales, tokens o cadenas de conexión.
- Limpieza comprobada y cero residuos de los fixtures del ensayo.

Se agregó `Tools/e2e-agent/src/scrum421Coverage.js` para detectar resultados ausentes, duplicados, desconocidos, omitidos, simulados o sin observaciones. Su salida es únicamente una validación de integridad del reporte: no sustituye el runner HTTP ni demuestra por sí misma que una observación sea verdadera. La revisión debe contrastar las evidencias con las aserciones de la prueba real.

```powershell
node --test Tools/e2e-agent/test/scrum421Coverage.test.js
node Tools/e2e-agent/src/scrum421Coverage.js <reporte-real.json>
```

Resultado de la verificación del control de cobertura: 3 pruebas locales aprobadas. Evaluado sin reporte real: **83 pendientes, 0 E2E aprobadas, salida 1**. Evidencia local: `.tmp/scrum421-e2e-coverage-pending.json`. Estas tres pruebas validan el control, no la aplicación.

El catálogo es una base mínima: duplicados incompatibles debe expandir todos los campos D-04, flags debe comprobar cada flag y valores inválidos, y paridad debe comprobar las opciones de ambas fuentes. No atribuir cobertura exhaustiva únicamente porque exista una fila por familia.

Autorización posterior recibida del usuario: utilizar el ambiente/perfil existente de SCRUM-419 y crear/limpiar datos desechables, entregando por cada prueba su resultado real y resumen entendible. No se requiere volver a pedir esa autorización para cada caso. Los casos que requieran modificar conectores se ejecutarán únicamente sobre fixtures aislados. No se permite alterar esquema para fabricar estados prohibidos por PK/FK; esos casos deben mostrar la restricción real y cobertura complementaria, sin transformarlos en un PASS E2E ficticio.

## Repetición de bloques reales

Ejecutar desde Core, secuencialmente y preservando el informe de cada corrida antes de iniciar otra. El runner reutiliza el perfil local existente, compila la API y deshabilita el despachador de correo. No incluir secretos en la línea de comandos.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum419-real.ps1 -Port 5022 -CanonicalSelection -Radicado 2600506700066 -Phase technical
```

| Fase | Escenarios adicionales al token y transición normal |
|---|---|
| `route` | Ruta con flujo cero, solicitudes inválidas, autenticación, destino ordinario y replay |
| `flow` | Consistencia, filtros y normalización sobre un flujo desechable |
| `normalization` | Duplicados, ocho flags, tres conectores, eliminación/recreación y usuario fuente NULL/0/efectivo |
| `technical` | Fallos reales de tabla dinámica, responsables contradictorios, tarea inexistente y flujo dinámico negativo |
| `regression` | Finalización con configuración desechable y replay; orden ordinal sobre otro flujo desechable |
| `ordering` | Orden ordinal de destinos `A_upper`, `Z_upper` y `a_lower`, con sufijo único de tarea |
| `identity` | Identidad ausente/duplicada, grupo NULL, claim de usuario desactualizado y pérdida de autorización; relaciones temporales expresamente autorizadas y restauradas |
| `groups` | Nuevo grupo sin acceso al conector de Ruta y nuevo grupo que conserva el acceso; restauración por caso y configuración desechable |
| `revalidation` | Preview sin escrituras; flujo que pasa a ser inconsistente; revalidación de permiso, conector no disponible y contexto falso enviado por cliente; solo configuración desechable |
| `spoof` | Repetición focal del cuerpo con contexto falso: el DTO rechaza campos adicionales con HTTP 400; sin transición y con limpieza de configuración desechable |
| `transactions` | Destino ordinario, replay, auditoría única, conflicto de contenido para la misma clave y dos confirmaciones simultáneas con claves distintas sobre otro clon |
| `selection` | Tres filtros de Ruta; agregar conector y renombrar destino; paridad de Flujo y responsable virtual; requisito activado tras preview y seis requisitos documentales sin lector disponible |
| `route-edges` | Grupo/actividades propios y relación temporal autorizada: prioridad contraria al nombre, ID cero permitido por el esquema y cambio administrativo de destino eliminando/recreando el conector; restauración con huella |
| `advanced` | Destino administrado con clones de Workflow/Radicación, cancelación del POST real bajo bloqueo de su fila desechable, casos de `route-edges` y responsable virtual de radicación |
| `managed` / `cancellation` / `filing` / `route-order` | Ejecuciones focales de cada bloque avanzado para conservar resultados y limpieza por separado |
| `rollback` | Kestrel y MySQL reales con un decorador exclusivo de prueba que falla después del INSERT real del sucesor; comprobación del error HTTP y reversión de la transacción |

Las fases descritas son mecanismos disponibles, no resultados aprobados. `rollback` registra explícitamente la inyección controlada: conserva el repositorio real de escritura y la transacción de producción, pero agrega un fallo desde un host de pruebas separado. No simula una caída espontánea del ambiente ni utiliza una base en memoria. `route-edges` también incluye la cancelación real. El caso de notificación en `selection` comprueba el límite con el despachador deshabilitado; no acredita entrega de correo ni creación de eventos outbox.

El informe actual queda en `Tools/e2e-agent/reports/scrum-421-workflow-token-version-live/summary.json`. Los estados `preparing` y `running` no son resultados terminados. Después de la salida del proceso y la verificación de limpieza, `recordScrum421Evidence.js` preserva una copia con nombre único y actualiza la cobertura; `renderScrum421Results.js` genera el resumen por prueba. Tener una fase implementada no acredita que haya pasado: consultar siempre su evidencia observada.

El bloque `identity` registra antes de modificar los valores de relación originales y huellas SHA1 (compatibles con el MySQL del ambiente) de las filas completas de usuario/grupo, sin exponer credenciales. El respaldo queda en `.tmp/scrum421-identity-restore-<tarea>.json`. La restauración normal ocurre en `finally` después de cada GET/POST. Si el proceso se interrumpiera, `node Tools/e2e-agent/src/restoreScrum421Identity.js .tmp/scrum421-identity-restore-<tarea>.json` restaura las relaciones autorizadas, elimina únicamente el usuario auxiliar identificado y compara las huellas. No ejecutar esa recuperación en paralelo con una corrida activa.
