# Corrección del transporte del plan de CI

El primer intento de Core [51150279241](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51150279241), head 90ea524f, aceptó el plan y publicó su artefacto. GitHub rechazó el job al publicar sus outputs: `Job outputs exceed 1,048,576 bytes`. No se ejecutó la reconstrucción ni compilación backend; no existe atestación aprobada de ese intento. [Diagnóstico](Evidencias/CI-Core/Primer-Intento/diagnostico.json), [plan real íntegro](Evidencias/CI-Core/Primer-Intento/plan-real.json), [manifiesto de ese intento](Evidencias/CI-Core/Primer-Intento/build-manifest.json).

## Implementación de la tarea 9.15

Tools/jira-open/ci-plan-transport.ps1 transporta el JSON completo con gzip y Base64, identificado por prefijo gzip:. El consumidor acepta también Base64 anterior sin prefijo. Los dos workflows existentes invocan el codificador/decodificador; conservan el artefacto JSON y las comprobaciones de estado ready, requiresHeavyValidation y validationUnitId. No se eliminan rutas, perfiles, revisiones ni requiredChecks. Se reserva margen de outputs mediante rechazo explícito si el transporte supera 524.288 bytes UTF-16. La política documental DOC/LEG sigue local; no se añade su validación al CI.

## Entradas y salidas verificadas

Contrato CLI de `Tools/jira-open/ci-plan-transport.ps1`:

| Modo | Entrada real | Salida | Rechazos |
|---|---|---|---|
| `Encode` | `-Mode Encode -InputPath <JSON completo>` | Una cadena `gzip:<Base64>`; conserva los bytes del archivo | `OPSXJ_PLAN_TRANSPORT_INPUT_MISSING` si falta el archivo; `OPSXJ_PLAN_TRANSPORT_OUTPUT_TOO_LARGE` si la salida supera 524.288 bytes UTF-16 |
| `Decode` | `-Mode Decode -Transport <cadena>` | El JSON UTF-8 completo; acepta gzip con prefijo y Base64 anterior sin prefijo | `OPSXJ_PLAN_TRANSPORT_INVALID` para transporte o UTF-8 inválidos |

`Mode` es obligatorio y solo acepta esos dos valores. El caller codifica el plan tras calcular sus revisiones/perfiles; el workflow reutilizable lo decodifica antes de sus comprobaciones existentes de estado, ejecución pesada y unidad. La compresión no sustituye la validación del contrato del plan.

Plan real: 417.415 bytes JSON; transporte anterior 1.113.112 bytes de output; gzip transportado 47.394 bytes. La comparación del JSON completo tras decodificar es idéntica y mantiene la unidad 891ddfbf850fc1f7ad44f595415655f1595332fa398bd547e9e224ab727ca68a. [Verificación](Evidencias/CI-Core/Transporte-Plan/plan-real-verificado.json).

Prueba de regresión Tools/jira-open/test-ci-plan-transport.ps1: 5.000 rutas, output anterior 2.692.920 bytes y nuevo 42.922; JSON íntegro, checks/unidad conservados, consumidor anterior compatible y payload malformado rechazado. Incluida en la batería OPSXJ existente. [Salida](Evidencias/CI-Core/Transporte-Plan/regresion-transporte.log.txt). También aprobó test-ci-pr-validation.ps1: [reglas de plan/atestación](Evidencias/CI-Core/Transporte-Plan/regresion-plan-inmutable.log.txt). Batería completa OPSXJ aprobada con exit 0. Segundo CI 51154627350: planificación y materialización del plan aprobadas, con unidad c371de1fe4ff1aa4c978b1c67d200bef57830135dd8f6a1dd0deaca076e1eae9 y perfiles backend/docs/e2e-node/opsxj. [Salida completa local](Evidencias/CI-Core/Transporte-Plan/opsxj-completa.log.txt), [recepción remota](Evidencias/CI-Core/Transporte-Plan/recepcion-remota.json), [segundo plan real](Evidencias/CI-Core/Transporte-Plan/segundo-plan-real.json). 9.15 completada; 61/66 tareas. El resultado global del segundo CI y el cierre siguen pendientes.

La corrección solo afecta tooling/transportes de CI de Core. No cambia las 39 fuentes productivas, contratos HTTP, base de datos ni los recorridos E2E de negocio acreditados. Se congelará un nuevo snapshot coordinador que incluya el helper y se conservará el intento fallido; la revisión arquitectónica global sigue bloqueada hasta reconstrucción y CI final.
