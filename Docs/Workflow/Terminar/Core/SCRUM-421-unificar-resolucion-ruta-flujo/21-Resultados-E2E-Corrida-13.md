# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T19:50:34.075Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlQuery.ps1 Excepción al llamar a "ExecuteReader" con los argumentos "0": "FUNCTION workflowtconta.SHA2 does not exist".

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
