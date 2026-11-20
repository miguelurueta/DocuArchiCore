# Worker: validación real en Azure Service Bus

Se completan 4.3 y 6.3 con una cola temporal exclusiva, Service Bus real, MySQL local real y el consumidor/procesador de producción. Solo el proveedor de correo se simula: esta batería no envía correos ni sustituye la prueba ACS con PDF ya recibida y confirmada por el usuario.

Ejecución aprobada: `e95d6586b1054bb08300660b0574f888`, del 16 de noviembre de 2026, 02:21–02:22 UTC (15 de noviembre, 21:21–21:22 en Colombia). [Resultado verificable](Evidencias/worker-broker-real/azure-isolated-result.json).

## Resultados

| Comprobación | Evidencia |
|---|---|
| Éxito durable y ACK | ENVIADO y ProviderMessageId persistidos; mensaje retirado de la cola |
| Replay de ENVIADO | already_sent; una sola llamada al proveedor |
| Rechazo confirmado transitorio | Segundo intento exitoso; Intento=2 |
| Agotamiento | FALLIDO durable y DLQ provider_rejected tras dos llamadas |
| Republicación del agotado | DLQ manual_review_required; presupuesto sin reiniciar |
| Resultado incierto y replay | ENVIO_INCIERTO; ninguna segunda llamada al proveedor |
| Renovación automática | Proveedor simulado tarda 22.017 ms con lock remoto de 10 segundos; ACK válido |
| Pérdida real de lock | Renovación desactivada solo mediante cliente de prueba; proveedor tarda 15 segundos; redelivery=2 y cuarentena sin reenvío |
| Error nativo del SDK | Complete después del vencimiento devuelve MessageLockLost; nueva entrega comprobada |
| MaxDeliveryCount | Azure confirma valor 3; entregas 1/2/3 con Abandon terminan en DLQ MaxDeliveryCountExceeded |
| Apagado | Consumidor normal detiene en 59 ms; consumidor de pérdida de lock en 2 ms; estado IsRunning=false |
| Limpieza | Seis Outbox sintéticos y sus filas dependientes retirados; cola temporal vacía y eliminación remota comprobada |
| Históricos | Huella de Outbox idéntica antes/después; cola original conserva 0 activos y 2 DLQ |

Se usa `HandlerTimeoutSeconds=40`, renovación máxima de 50 segundos, shutdown de 15 segundos, concurrencia 1 y prefetch real 0. Las pruebas locales anteriores cubren cancelación enlazada y limpieza con callbacks en curso; esta ejecución añade broker real, vencimiento, renovación y detención. No cambia los límites del perfil persistente ni habilita un Worker permanente.

## Herramienta y protección de datos

`Tools/email-attachments-ops/Scrum246WorkerBrokerChecks.cs`, invocada con `--run-worker-broker-tests`, exige alias `email_local`, base `email_s246_local`, puerto 33460 y host 127.0.0.1, además de aislamiento confirmado. Cada ejecución crea un GUID nuevo y la cola `scrum246-worker-<GUID>` con etiqueta de propiedad exacta. La limpieza rechaza nombres/etiquetas ajenos y mensajes con correlación o identidad no publicadas por esta ejecución. No modifica DDL, configuración de empresa, los adjuntos conservados ni las DLQ históricas. Dos pruebas unitarias comprueban que estas protecciones rechazan recursos ajenos.

`--plan-worker-broker-tests` realiza comprobaciones de lectura sin crear cola ni filas. El modo de ejecución requiere permisos de administración para crear/eliminar su cola temporal, además de Send y Listen. No usa AutoDeleteOnIdle, rechazado por el namespace en el primer intento; realiza eliminación explícita y verificada. Si la limpieza no se verifica, el resultado general falla y queda el diario privado de propiedad para intervención precisa.

Una ejecución previa aprobó los casos de envío y renovación, pero la espera de DLQ de 15 segundos terminó antes de observar la redelivery del caso que deliberadamente tarda 15 segundos. Se aumentó esa espera a 45 segundos y se ejecutó nuevamente toda la batería. [Resultado previo, con limpieza verificada](Evidencias/worker-broker-real/earlier-timeout-result.json). No se cuenta como éxito ni demuestra un fallo del Worker.

## Regresión y alcance pendiente

La regresión inicial ejecutó 245 pruebas: 241 aprobadas, 3 omitidas y 1 fallo de inventario documental de SCRUM-245. Faltaban el constructor con logger y RecordProviderFailure del procesador compartido, agregados previamente para diagnosticar ACS. Se actualizaron el contrato y el inventario con sus firmas reales: la ejecución focal posterior aprobó sus cuatro pruebas (dos contratos documentales y dos protecciones de propiedad). Estas ejecuciones se superponen y no se suman como pruebas distintas; tampoco equivalen a una segunda regresión completa. [Resultados y hashes de fuentes](Evidencias/worker-broker-real/verification.json). Los omitidos no se cuentan como aprobados. La compilación de la herramienta pasó; persisten avisos previos NU1902/NU1903 de System.Security.Cryptography.Pkcs 9.0.4, fuera de la corrección del Worker.

Las tareas de commits/PR/CI, reconstrucción multi-repositorio, revisión final y despliegue de todos los consumidores siguen abiertas. La conservación temporal se mantiene conforme a [19-Conservacion-Adjuntos.md](19-Conservacion-Adjuntos.md), sin borrado automático y con política definitiva por acordar después. Estado tras estas tres tareas del turno: **53 de 63 completas; 10 pendientes**.
