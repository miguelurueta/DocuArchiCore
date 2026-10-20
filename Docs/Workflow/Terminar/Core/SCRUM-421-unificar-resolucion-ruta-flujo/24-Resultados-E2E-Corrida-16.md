# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T21:51:52.073Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Flujo positivo consistente | Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlQuery.ps1 Excepción al llamar a "ExecuteReader" con los argumentos "0": "Timeout expired.  The timeout period elapsed prior to  completion of the operation or the server is not responding." En D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlQuery.ps1: 83 Carácter: 5 +     $reader = $command.ExecuteReader() +     ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~     + CategoryInfo          : NotSpecified: (:) [], ParentContainsErrorRecordException     + FullyQualifiedErrorId : MySqlException    | failed | Debe mostrar únicamente el conector del flujo desechable. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlQuery.ps1 Excepción al llamar a "ExecuteReader" con los argumentos "0": "Timeout expired.  The timeout period elapsed prior to .
Configuración aislada: **cleaned**; 4 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.

## Alcance no ejecutado

El timeout ocurrió en la consulta de persistencia previa al GET del flujo desechable. Los cinco casos nuevos no se ejecutaron y no aumentan la cobertura:

| Caso | Resultado |
|---|---|
| Preview sin escrituras | NO EJECUTADO |
| Fuente que pasa a ser inconsistente | NO EJECUTADO |
| POST revalida el contexto vigente | NO EJECUTADO |
| Conector no disponible, HTTP 409 | NO EJECUTADO |
| Contexto falso enviado por el cliente | NO EJECUTADO |

Limpieza final: tarea 1043 y estado 2691, seis conteos en cero; flujo 32, actividades 216/217 y conector 317, cuatro conteos en cero. El fallo se conserva en evidencias/attempt-16-revalidation-mysql-timeout.json. El acumulado histórico verificado hasta la corrida 15 sigue siendo 52/83; este intento no acredita una revalidación posterior del flujo consistente.
