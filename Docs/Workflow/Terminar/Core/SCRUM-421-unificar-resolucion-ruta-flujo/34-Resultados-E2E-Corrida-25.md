# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-20T11:32:43.538Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Orden por nombre frente a prioridad | GET 200; Conectores [43, 44] | APROBADO | A debe preceder a Z aunque sus prioridades numéricas sean 100 y 1 respectivamente. |
| ID de conector cero persistido | Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1 Excepción al llamar a "ExecuteNonQuery" con los argumentos "0": "Fatal error encountered during command execution." En D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1: 27 Carácter: 5 +     $affected = $command.ExecuteNonQuery() +     ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~     + CategoryInfo          : NotSpecified: (:) [], ParentContainsErrorRecordException     + FullyQualifiedErrorId : MySqlException    | failed | La lista completa debe rechazarse con 409 de configuración y POST de otro ID válido tampoco debe ejecutar. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1 Excepción al llamar a "ExecuteNonQuery" con los argumentos "0": "Fatal error encountered during command execution.".
Configuración de orden, ID cero y sustitución: **cleaned**.
Clon 1063: **cleaned**.
Restauración de la relación del usuario: **passed**.
Cambios temporales de grupo: **restored**; residuos de configuración: **0**.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
