# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T18:48:23.289Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Versión numérica del estado | HTTP 200; HTTP 200 | APROBADO | GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia. |
| Finalizar sin tarea sucesora | GET 200; POST 200; Repetición 200; Estado creado 2680; Actividad final 97, usuario NULL comprobado: sí, campos de flujo 0/0/0 | APROBADO | Debe cerrar el estado, crear el estado final en la misma tarea y permitir repetir la solicitud sin duplicar efectos. |
| Flujo positivo consistente | GET 200; Conectores [310] | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1 Excepción al llamar a "ExecuteNonQuery" con los argumentos "0": "Duplicate entry 'A-9' for key .
Clon de finalización 1036: **cleaned**.
Configuración desechable de finalización: **cleaned**.
Configuración aislada: **cleaned**; 10 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
