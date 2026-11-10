# Pruebas y evidencia por fase

| Validación | Resultado observado | Alcance |
|---|---|---|
| Reproducción antes del FIX | 16 casos; 10 correctos y 6 fallidos | Tres estados 0/aprobación null, 0 y positiva fallan en validador y tres en coordinador |
| Fase 4 focal posterior | 60 correctos, 0 fallidos, 0 omitidos | ValidatorTests, TransactionCoordinatorAnexoRespuestaTests y ErrorTests |
| LEG de miembros modificados | 3 miembros verificados, sin hallazgos | Interfaz ValidateParent, implementación y auxiliar privado |
| HTTP serializado Production | 7 correctos, 0 fallidos, 0 omitidos | Contrato y H-01, causa conocida/desconocida, sanitización/correlación |
| MySQL real y persistencia física | 3 inserciones y 2 rollbacks verificados | Inserción única, gabinete, inventario, relación y archivo |
| E2E-01..05 | 5 correctas, 0 fallidas, 0 omitidas | 0/null, 0/0, positivo, 0/negativa y padre inexistente |

Evidencia ejecutada: [fase 4](Evidencias/01-Fase4-Implementacion.json), [LEG](Evidencias/02-Legibilidad-Fase4.json). Se conservaron los tres archivos API preexistentes por SHA256. Las interacciones de conexión/transacción de los tests son mocks con validador real: no se presentan como E2E ni como escritura real de base de datos.

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageAnexoRespuestaValidatorTests|FullyQualifiedName~StorageTransactionCoordinatorAnexoRespuestaTests|FullyQualifiedName~StorageAnexoRespuestaErrorTests" --logger "trx;LogFileName=fase4-focal.trx" --results-directory .tmp/scrum498-tests --verbosity quiet
```

La matriz verifica inserción de una sola relación con la misma conexión/transacción antes de commit, ausencia de rollback en casos permitidos y preservación de ID/estados del padre. Los negativos conservan padre ausente, ID inválido, estado/aprobación negativos, duplicado y fallo FK.

Las E2E ejecutaron login real, Production y PDF sintético propio: init/chunks/status/complete y POST final. Tras verificar filas, hash físico y ausencia de restos en los rechazos, se eliminaron los esquemas y rutas propias. No usar la respuesta 758, tarea 1124, radicado 2600456700139 ni el PDF del incidente. Un skip de integración por Docker no satisface las cinco E2E obligatorias.

## Resultado de fase 6

[Regresión y contrato HTTP](Evidencias/06-Regresion-Y-Http-Production.json): 483 regresiones aprobadas y 30 omitidas; siete pruebas HTTP serializadas aprobadas. Los dobles del host de contrato no se cuentan como E2E.

[E2E reales](Evidencias/07-E2E-Reales-Fase6.json) y [cierre](Evidencias/08-Cierre-Fase6.json):

| Caso | Estado | Aprobación | HTTP | Resultado observado |
|---|---:|---:|---:|---|
| E2E-01 | 0 | null | 200 | Gabinete, inventario, relación única y PDF verificado |
| E2E-02 | 0 | 0 | 200 | Gabinete, inventario, relación única y PDF verificado |
| E2E-03 | 1 | 1 | 200 | Gabinete, inventario, relación única y PDF verificado |
| E2E-04 | 0 | -1 | 500 | STORAGE_ANEXO_RESPUESTA_INACTIVE; rollback sin restos |
| E2E-05 | Sin padre | null | 500 | STORAGE_ANEXO_RESPUESTA_NOT_FOUND; rollback sin restos |

Se usó un equivalente aislado del flujo: gabinete sintético con estructura CORRESPO, inventario y tipo Fallo sintético. La copia de ESTADO_APROBACION admite signed para ejercitar -1; el esquema original es unsigned y se mantuvo intacto. La entrega development fue verificada antes del arranque. Los intentos previos fallaron en precondiciones del gabinete sintético y se conservaron en Historial, sin contarlos como E2E aprobadas.

Los esquemas se prepararon con estructuras clonadas e InnoDB. La evidencia acredita las transacciones de este recorrido aislado; no certifica equivalencia completa de claves foráneas, motores y catálogos de todas las bases de negocio.

La corrección ERR se verificó con 495 pruebas de regresión, cero fallos y 30 omitidas. Doce pruebas HTTP Production cubren el contrato, la causa conocida o desconocida, el resultado fallido sin causa y fallos secundarios de rollback y compensación. Las cinco E2E repitieron el recorrido real con la nueva entrega local. [Contrato HTTP](Evidencias/12-Contrato-HTTP-ERR-Production.json), [E2E posteriores a D-11](Evidencias/13-E2E-Reales-Revision-ERR.json).
