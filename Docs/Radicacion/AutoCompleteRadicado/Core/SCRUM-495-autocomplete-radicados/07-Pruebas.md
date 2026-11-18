# Pruebas — SCRUM-495

| Tipo de comprobación | Resultado registrado | Evidencia |
|---|---|---|
| HTTP Production, repositorio, composición DI y OpenAPI controlados | 67/67 aprobadas. | [pruebas-controladas.json](Evidencias/pruebas-controladas.json) |
| Regresión focal resolver/selector/Consulta Previa/copia/acciones | 225/225 aprobadas en ejecución separada. | [Comandos, TRX y hashes](Evidencias/pruebas-controladas.json) |
| E2E API real con MySQL local y login existente | 18 casos observados; resultado global parcial. | [e2e-real-actual.json](Evidencias/e2e-real-actual.json) |
| Ausencia de escrituras | Snapshots iguales antes/después; host propio detenido y puerto cerrado. | [no-escrituras.json](Evidencias/no-escrituras.json) |
| Medición SQL directa y EXPLAIN | Lecturas realizadas; existen escaneos/filesort/subconsultas dependientes. | [medicion-sql-local.json](Evidencias/medicion-sql-local.json), [plan de consulta](Evidencias/plan-coste-consulta.json) |
| Validación documental local DOC | Se actualiza tras esta reubicación, separada de aceptación funcional. | [validacion-documental-local.json](Evidencias/validacion-documental-local.json) |

## Pruebas controladas

`SugerenciasRadicadosHttpProductionTests`, `SugerenciasRadicadosRepositoryTests` y `SugerenciasRadicadosComposicionTests` verifican serialización HTTP en Production con controller/servicio/DI reales y dependencias controladas. Cubren binding, tipos, rangos/null, selección/contexto, fecha civil, límite/hasMore, once códigos, causa conocida/desconocida/nula, liberación/log secundarios y sanitización con datos sensibles después de 4000 caracteres. Se generó OpenAPI y se resolvió DI; no fueron comprobaciones sólo textuales.

Repositorio verifica SQL parametrizado, aislamiento tabla/plantilla, orden/límite, referencias cruzadas, esquema, cancelación y ausencia de llamadas de escritura. Las 225 regresiones corresponden a la corrida indicada por su TRX; no se atribuyen a DLL posteriores. Una ejecución anterior fallida de OpenAPI se conserva como histórica, sin presentarla como aprobada.

Comandos de la ejecución registrada, con el `SatelliteRoot` local completo y los hashes de TRX/fuentes, en `pruebas-controladas.json`:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Debug -property:SatelliteRoot=<raiz-local-del-grafo> -property:RestorePackagesWithLockFile=true -property:RestoreLockedMode=true --filter 'FullyQualifiedName~SugerenciasRadicados' --logger trx --results-directory .tmp/scrum495-pruebas-cierre
```

El marcador de raíz anterior explica cómo reproducir el comando; el comando efectivamente ejecutado está íntegro en la evidencia. Para regresiones se conserva allí también el filtro completo, `--no-build --no-restore` y el directorio de resultados correspondiente.

## E2E real ejecutada

```powershell
node Tools/e2e-agent/run-scrum495-autocomplete-real.cjs --live --current-test-db
```

Se ejecutó después de verificar entrega development, con host Production propio, autenticación real, datos existentes y oráculo SQL independiente. No utiliza JWT sintético. Entrantes: búsqueda exacta y por fragmentos, límites 1/20 y hasMore, caracteres literales, resultado vacío, repetición, rechazo 409 de ambigüedad y GET de detalle sobre la misma identidad. Se observaron además 401/400/404 y error 500 de configuración saliente. Ver [entrantes](Evidencias/e2e-real-entrante.json), [compatibilidad de detalle](Evidencias/compatibilidad-detalle-real.json), [saliente](Evidencias/e2e-real-saliente.json) y [muestras HTTP sanitizadas](Evidencias/muestras-http-sanitizadas.json).

El resultado global sigue siendo **parcial**. La plantilla saliente 69 tiene marca predeterminada 0: falta autorizar el [ajuste acotado](Plan-Ajuste-Saliente.md) y repetir el caso exitoso HTTP. Los tres perfiles locales disponibles corresponden a un solo contexto: falta un segundo contexto real autorizado para [aislamiento](Evidencias/aislamiento-contexto.json). No se modificaron configuración, documentos, relaciones ni consecutivos para forzar resultados. No hay E2E visual React ejecutada por este ticket.

## Coste y alcance de las medidas

Datos locales: 948 entradas y 436 salidas; cuatro consecutivos entrantes duplicados y tres duplicidades del índice. Búsquedas HTTP entrantes entre 17 y 210 ms; detalle 118 ms. SQL directo, cuatro lecturas por plantilla: entrada entre 0,20 y 22,62 ms; salida entre 0,35 y 4,52 ms. El cronómetro SQL incluye ejecución/lectura y excluye arranque de PowerShell. El tiempo de los helpers originales no es latencia pura del query.

EXPLAIN usa SQL capturado del repositorio/motor y reproducido en el MySQL local; la equivalencia de mayúsculas/minúsculas de tablas corresponde a ese entorno. No se ejecutó DDL. Esta medida no sustituye el éxito HTTP saliente ni demuestra capacidad a volumen de producción.

## Evidencia y conservación

Los reportes publicados conservan fuentes, commits y hashes de sus ejecuciones. Las respuestas originales privadas permanecen bajo `.tmp/scrum495-real-1795010230097/http-private.json`; no se publican nombres, asuntos ni credenciales. Los inventarios y la validación DOC sólo comprueban consistencia estructural/documental, no fidelidad funcional completa.

La [reubicación documental](Evidencias/reubicacion-documental.json) conserva las evidencias ejecutadas byte a byte, con las rutas que tenían al generarse. El runner se actualiza únicamente para escribir futuras evidencias en esta carpeta; esta corrección no se atribuye como nueva E2E ni cambia la fecha/huella del runner ejecutado previamente. El recibo de entrega development es histórico y no se renueva por mover documentación.

La [matriz de aceptación](Evidencias/matriz-aceptacion.json) y el [plan E2E](Plan-E2E.md) mantienen separados los casos aprobados y los pendientes. La reubicación no ejecuta CI ni workflows.
