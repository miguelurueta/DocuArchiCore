# SCRUM-421 — resultados observados por escenario

Ejecución: 2026-10-19T16:31:38.129Z. Estado de la corrida: **failed**. HTTP real sobre Kestrel y MySQL real.

Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.

| Prueba | Resultado observado | Estado | Explicación |
|---|---|---|---|
| Preview inicial de Flujo | HTTP 200 | APROBADO | Comprueba el token numérico y el conector visible. |
| Flujo positivo consistente | GET 200 | APROBADO | Debe mostrar únicamente el conector del flujo desechable. |
| Duplicados equivalentes del JOIN | GET 200 | APROBADO | Debe devolver un solo conector por ID. |
| Duplicados con nombres contradictorios | GET 409; POST 409; WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE | APROBADO | Debe rechazar toda la selección, sin lista parcial. |

## Limpieza

Clon principal: **passed**.

Motivo registrado de detención de la corrida: Command failed: powershell.exe -NoProfile -ExecutionPolicy Bypass -File D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1 Excepción al llamar a "ExecuteNonQuery" con los argumentos "0": "Cannot delete or update a parent row: a foreign key  constraint fails (`workflowtconta`.`wf_registro_actividaes_flujos_trabajo`, CONSTRAINT  `wf_registro_actividaes_flujos_trabajo_ibfk_1` FOREIGN KEY (`listado_actividades_workflow_Id_Actividad`) REFERENCES  `listad)" En D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\src\mysqlExecute.ps1: 27 Carácter: 5 +     $affected = $command.ExecuteNonQuery() +     ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~     + CategoryInfo          : NotSpecified: (:) [], ParentContainsErrorRecordException     + FullyQualifiedErrorId : MySqlException   .
Configuración aislada: **cleaned**; 6 registros identificados para limpieza.

Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.
