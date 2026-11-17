# Baseline y pruebas pendientes

La compilación oficial development de siete repositorios pasó antes del baseline. Su [recibo](Evidencias/checkpoint-development-baseline.json) fija las fuentes y el comando ejecutado. Acredita el conjunto anterior a la corrección; debe repetirse cuando cambie el código productivo.

El [baseline](Evidencias/baseline-http.json) usó API completa Production, MySQL local existente y login/JWT real. Todas las peticiones autenticadas de acción llevaban Confirmar=false; no se ejecutó el runner antiguo que firma JWT y limpia parejas históricas.

| Caso | Respuestas | Resultado observado |
|---|---:|---|
| Preview entrante, una por acción | 2 | HTTP 200; Aplicado=false |
| Sin JWT, una por acción | 2 | HTTP 401 |
| Request inválido, modo inválido, temporal sin destino real | 6 | HTTP 400 |
| Origen inexistente, una por acción | 2 | HTTP 404 |
| Destino inexistente, una por acción | 2 | HTTP 400 |
| Destino saliente existente, una por acción | 2 | HTTP 400: defecto actual reproducido |
| Relación antecedente, respuesta y otro | 3 | HTTP 200; Aplicado=false |
| Preview remplaza, una por acción | 2 | HTTP 200; Aplicado=false |

Total: 21 respuestas. Anexar publica RequiereConfirmacion=true; el DTO de relacionar no contiene ese campo y no se exigió ni añadió. Se conservaron estructura serializada, códigos, correlación y hashes; no se publicaron documentos, credenciales o JWT. No se fabricó un actor para afirmar una prueba real 403: ese caso sigue pendiente de prueba controlada o actor real autorizado sin permiso.

El oráculo SQL comparó las filas documentales/índice seleccionadas, los tres conjuntos completos de vínculos, la identidad/configuración de plantillas y los consecutivos del sistema. Los hashes anterior y posterior coinciden. El host propio terminó y su puerto quedó cerrado. No se detuvo un proceso ajeno.

[Intentos anteriores](Evidencias/intentos-baseline.json): selección inicial sin índice concordante, acceso denegado de Windows Event Log bajo sandbox y una comprobación del arnés que pedía a relacionar un campo inexistente en su DTO. Se corrigieron selección, entorno y comprobación; no son fallos de implementación corregidos ni PASS de producto. Los archivos scrum493-baseline-http.cjs y scrum493-candidatos-fixtures.cjs dentro de Evidencias son snapshots de los scripts ejecutados desde .tmp, con su resolución original de rutas; sirven para revisar la ejecución y no son nuevos entrypoints desde esta carpeta.

Pendientes: implementar las tareas de producción, pruebas HTTP/ERR en Production, rollback/concurrencia sobre persistencia propia, escrituras reales de ambas acciones y limpieza verificada. El [plan de fixtures](Plan-E2E.md) está preparado y no ejecutado. Este baseline no acepta SCRUM-493 ni permite marcar architecture-review como passed.

La primera unidad implementada aprobó [74 pruebas controladas](Evidencias/pruebas-lecturas-controladas.json), sin skips: 17 nuevas de identidad y 57 de regresión. Contrasta tablas resueltas, filtros completos, ausencia/ambigüedad/contradicción, propagación de causa disponible o ausente y cancelación. No incluye confirmaciones ni es la E2E de escritura.

Después de integrar localmente los commits de contexto/lecturas, la [comparación real antes/después](Evidencias/comparacion-preview-antes-despues.json) verificó 21 casos en Production con login real: los dos destinos salientes pasaron a HTTP 200/Aplicado=false; los otros 19 conservaron status, success, códigos de error y schema serializado. El oráculo SQL final siguió idéntico. Este resultado no incluye Confirmar=true ni acepta la parte transaccional pendiente. La compilación de la unidad parcial está en [su recibo](Evidencias/checkpoint-development-lecturas.json).

## Confirmaciones reales y limpieza

[Resultado ejecutado](Evidencias/e2e-real-propiedad-aprobada.json): 18 casos, login/JWT real, API completa Production y MySQL local existente. Anexo confirmó entrante→saliente y saliente→entrante; repetir conservó la misma PK del vínculo. Relacionar evitó duplicado y dos solicitudes concurrentes terminaron con un vínculo (una aplicada y otra duplicada). Remplaza consolidó dos padres del hijo solicitado y preservó el otro hijo. Antecedente/otro comparten la familia histórica de relacionado; respuesta usa su propia tabla.

Se verificaron las columnas de las identidades completas mediante SQL independiente después de cada grupo y los seis encabezados al finalizar. Se limpiaron 14 registros propios y 5 vínculos, sin cambios en el ámbito anterior; el host/puerto propios quedaron detenidos/cerrados. Los 17 resultados de acción que alcanzaron el controller tienen correlación observable con logs; el 401 se resuelve en autenticación. Los intentos fallidos del seed se conservan y no se cuentan como PASS; la restauración del segundo está acreditada aparte.

La prueba de rollback, fallos por escritura/commit, cancelación e intercalado sobre MySQL se ejecutará como integración controlada, distinguida de estas confirmaciones HTTP reales. No se declara cierre del ticket todavía.
