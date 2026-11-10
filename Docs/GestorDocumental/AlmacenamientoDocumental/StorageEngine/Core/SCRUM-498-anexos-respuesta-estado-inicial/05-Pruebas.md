# Pruebas y evidencia por fase

| Validación | Resultado observado | Alcance |
|---|---|---|
| Reproducción antes del FIX | 16 casos; 10 correctos y 6 fallidos | Tres estados 0/aprobación null, 0 y positiva fallan en validador y tres en coordinador |
| Fase 4 focal posterior | 60 correctos, 0 fallidos, 0 omitidos | ValidatorTests, TransactionCoordinatorAnexoRespuestaTests y ErrorTests |
| LEG de miembros modificados | 3 miembros verificados, sin hallazgos | Interfaz ValidateParent, implementación y auxiliar privado |
| HTTP serializado Production | Pendiente, fase 6 | Contrato y H-01, causa conocida/desconocida, sanitización/correlación |
| MySQL real y persistencia física | Pendiente, fase 6 | Inserción única, gabinete, inventario, relación y archivo |
| E2E-01..05 | Pendientes, fase 6 | 0/null, 0/0, positivo, 0/negativa y padre inexistente |

Evidencia ejecutada: [fase 4](Evidencias/01-Fase4-Implementacion.json), [LEG](Evidencias/02-Legibilidad-Fase4.json). Se conservaron los tres archivos API preexistentes por SHA256. Las interacciones de conexión/transacción de los tests son mocks con validador real: no se presentan como E2E ni como escritura real de base de datos.

Comando focal ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~StorageAnexoRespuestaValidatorTests|FullyQualifiedName~StorageTransactionCoordinatorAnexoRespuestaTests|FullyQualifiedName~StorageAnexoRespuestaErrorTests" --logger "trx;LogFileName=fase4-focal.trx" --results-directory .tmp/scrum498-tests --verbosity quiet
```

La matriz verifica inserción de una sola relación con la misma conexión/transacción antes de commit, ausencia de rollback en casos permitidos y preservación de ID/estados del padre. Los negativos conservan padre ausente, ID inválido, estado/aprobación negativos, duplicado y fallo FK.

Las E2E deberán usar login real, entorno Production y recursos propios con PDF sintético, incluyendo upload init/chunks/status/complete y POST final. Antes de escribir se acredita aislamiento; después de verificar persistencia se limpia únicamente lo propio. No usar la respuesta 758, tarea 1124, radicado 2600456700139 ni el PDF del incidente. Un skip de integración por Docker no satisface las cinco E2E obligatorias.
