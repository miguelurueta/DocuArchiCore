# SCRUM-496 — Pruebas y limitaciones

Estado parcial. Un resultado unitario no acredita aceptación completa, proveedor real, respuesta HTTP ni E2E.

## Baseline previo

Se ejecutó el filtro focal registrado en `Evidencias/baseline-inicial.json` sobre fuentes satélite sin modificar, en copias locales aisladas de los HEAD documentados. Resultado: 309 casos, 295 aprobados, 13 omitidos y uno fallido.

El caso `RadicacionControllerContractTests.RegistrarEntrante_CuandoServiceLanzaExcepcion_Retorna500Controlado` invoca directamente el controller sin HttpContext. El catch actual consulta TraceIdentifier y causa NullReferenceException. Es un fallo previo del arnés; no demuestra un fallo del endpoint bajo un host HTTP real. Debe corregirse la preparación del contexto de prueba al verificar compatibilidad, manteniendo el baseline original.

Los trece casos omitidos no acreditan persistencia real. No se convierten en PASS ni se atribuyen a las E2E de SCRUM-496.

## Selector: pruebas focales locales

Proyecto dedicado `tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj`, creado para verificar el selector independientemente de la migración en curso de los consumidores. Complementa el proyecto compartido; no lo sustituye.

Comando ejecutado, con salida y TRX locales referidos en `Evidencias/selector-unitarias.json`:

```powershell
dotnet test tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj --configuration Release -p:SatelliteRoot=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\scrum496-workspaces --logger "trx;LogFileName=selector-unitarias.trx" --results-directory .tmp/scrum496-baseline --verbosity quiet
```

Resultado: 17 aprobadas, cero fallos y cero omitidas. Comprueban dirección desconocida, criterios reales de QueryOptions sin marca/orden por ID, dos activas con una o ambas marcadas, cero activas, activa sin marca, metadata inválida, fallo sin excepción, conservación de causa y diagnóstico seguro, conexión/transacción del llamador e identidad esperada.

Límites: IDapperCrudEngine se simula mediante su interfaz; no se mockea Dapper. Las transacciones también son dobles. No se ha demostrado todavía SQL generado/ejecutado, aislamiento, índices, bloqueo ante activación concurrente, comportamiento de los once endpoints ni correlación con logs Production.

## Integración con MySQL local

Por autorización explícita del usuario se utiliza el servidor MySQL local, sin Docker. La inspección de proveedor/esquema original es de solo lectura; los casos mutantes crean esquemas independientes con datos sintéticos y limpieza propia. Ver [estrategia e índices](02-Cambios-Tecnicos.md) y [proveedor observado](Evidencias/proveedor-local.json).

Comando ejecutado:

```powershell
$env:SCRUM496_LOCAL_MYSQL='1'
$env:SCRUM496_LOCAL_API_ROOT='D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api'
dotnet test tests/PlantillaPredeterminadaDireccion.Tests/PlantillaPredeterminadaDireccion.Tests.csproj --configuration Release --no-restore -p:SatelliteRoot=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\scrum496-workspaces --logger 'trx;LogFileName=selector-mysql-local-v2.trx' --results-directory .tmp/scrum496-baseline --verbosity quiet
```

Resultado: **22 aprobadas, cero fallos y cero omitidas**: 17 unitarias más cinco métodos de integración con motor real. Estos últimos incluyen una matriz de ocho configuraciones inválidas. El opt-in ausente omite explícitamente las cinco pruebas locales; una conexión o preparación fallida no se convierte en PASS.

| Método de integración real | Observado |
|---|---|
| DireccionesAliasesNormalizacionEHistoricoConMotorReal | Entrante ID 11 frente a saliente 999, normalización bajo collation binario, segundo alias ID 22 e histórica inactiva por ID 55. |
| ConfiguracionesInvalidasSeRechazanSinFallbackNiEscrituras | Sin entrante, marca solo inactiva, única activa sin marca, dos activas con una/ambas/ninguna marcadas, tabla e ID inválidos. Cuenta persistida sin alteración por el selector. |
| ErrorRealDeProveedorConservaCausaYSoloPublicaCodigoSeguro | Error MySQL 1146 real en tabla del esquema propio, misma causa disponible internamente y código seguro sin SQL/conexión/nombre de esquema en respuesta. |
| CambioEntrePrevalidacionYTransaccionNoSustituyeLaIdentidad | Cambio ya confirmado antes de revalidar rechaza el ID diferente; conexión sigue abierta y el llamador revierte. |
| LecturaBloqueanteImpideActivacionConcurrenteHastaFinalizarTransaccion | LOCK WAIT del competidor observado con dos conexiones y una observadora; activación termina tras commit y la duplicidad posterior se rechaza. |

La primera ejecución real tuvo cinco fallos: cuatro asociados al conector AND omitido en la condición SQL y uno a intentar configurar un timeout de sesión no modificable en MySQL 5.1. Se corrigieron consulta y mecanismo de observación, sin cambiar configuración global. Se conserva esa ejecución como antecedente, separado del resultado aprobado posterior.

La evidencia vigente y hashes se registran en `Evidencias/selector-mysql-local.json`. Se complementa la evidencia unitaria inicial, cuyos hashes corresponden a una iteración anterior. La inspección independiente posterior confirmó cero esquemas de estos fixtures remanentes. Para repetir esa inspección de solo metadata: `node Tools/e2e-agent/src/scrum496LocalProviderProbe.cjs`.

Estas pruebas verifican el selector/repositorio y el bloqueo, sin autenticación HTTP: no acreditan E2E, los once endpoints, correlación Production ni la transacción completa del alta.

## Alta: regresión transaccional con dobles

Pasaron 26 casos de `RegistrarRadicacionEntranteRepositoryTransactionTests`, sin omitidos, registrados en `Evidencias/alta-transacciones-unitarias.json`. Los dos subcasos nuevos comprueban que la revalidación utiliza la misma conexión/transacción, solicita `RepeatableRead` y ocurre después de Q01; una contradicción de identidad o tabla provoca rollback, conserva diagnóstico y no alcanza Q02/Q03. Se mantienen los casos existentes de Q04 y commit/rollback.

El arnés se adaptó para devolver los campos reales que ahora requiere la selección. También se corrigió una expectativa previa del builder: SCRUM-485 ya asignaba `ID_USER` al destinatario 9 (long), mientras la prueba esperaba al actor 77. El builder productivo permanece intacto. La ejecución inicial fallida se conserva separada del resultado posterior. Estas pruebas usan conexiones/transacciones simuladas y no sustituyen el alta real ni E2E.

## Inventario local E2E

Comandos ejecutados sin APIs:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope radicacion --format json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope "fecha limite" --format json
```

Salidas: [radicación](Evidencias/inventario-radicacion.txt) y [fecha límite](Evidencias/inventario-fecha-limite.txt). Son inventario de archivos locales, no resultados de E2E.

| Cobertura previa a inspeccionar/reutilizar | Runners de Tools/e2e-agent/test | Motivo y límite |
|---|---|---|
| Default y estructura | scrum345PlantillaDefaultRadicacion, scrum341ValidacionDinamicaRadicacion | Reutilizar helpers/requests; no acreditan la política nueva. |
| Fecha | scrum340FechaLimiteFechaBase | Conservar calendario y fechaBase; agregar rechazo de trámite contradictorio. |
| Alta | scrum326ModuloRegistroRadicacion, scrum329TipoModuloEnvioRadicacion, scrum485PropietarioInicialRadicacion | Reutilizar preparación solo tras revisar mutaciones y opt-in. |
| Pendientes | scrum318PendientesRadicacion, scrum319EstadoActivoRadicacion, scrum320ContadorPendientesRadicacion, scrum321EnviarPendienteRadicacion, scrum322TomarPendienteRadicacion | Reutilizar recorridos y contrastar identidad/total contra persistencia propia. |
| Autocomplete token | Cobertura dedicada pendiente de incorporación | El inventario no acredita E2E-PD-03. |

No ejecutar por defecto runners live que descubren configuración o datos del usuario. Las futuras pruebas reales deben usar esquema desechable, autenticación/pipeline productivos, comprobación independiente de persistencia y limpieza solo de datos propios.

## Aceptación pendiente

Mantener completas las matrices PD-01..10 y E2E-PD-01..14 del prompt BE-06, incluidos GET/POST del listado separados y escenarios transversales. Registrar por subcaso perfil, precondiciones, request, HTTP/body seguro, requestId, aserciones, persistencia independiente, duración, limpieza, comando/commits/hashes y resultado real. Docker/credenciales/base/host/Workflow faltantes se registrarán como impedimento u omitido, sin PASS completo.

## Integración HTTP Production del selector

Resultado ejecutado: **72 aprobadas, cero fallos y cero omitidas**. [Reporte y comando](Evidencias/http-production.json); los 72 cuerpos/logs sanitizados se guardan por caso en `Evidencias/Http-production/`. Incluye cinco fallos por cada par HTTP (55), once solicitudes sin JWT, cuatro vacíos válidos, rollback secundario y logging secundario.

Usa Kestrel y JwtBearer en Production, controllers/servicios/selector reales y dependencias de datos dobladas explícitamente. No abre la base de negocio ni ejecuta login real. No se presenta como E2E ni sustituye el baseline positivo de los once pares, que sigue pendiente. Se verifican códigos y mensajes funcionales, metadata técnica, sanitización con secretos antes/después de más de 2000 caracteres, causa interna, correlación y ausencia de identidades documentales en los eventos nuevos.

La primera ampliación de cinco casos tuvo cuatro aprobados y un fallo del arnés: el alta conserva un aviso previo de política de soporte además del evento del rechazo. La aserción se corrigió para identificar la operación de revalidación y revisar sanitización de todos los eventos; no se eliminó ese aviso productivo. La matriz posterior de 72 quedó aprobada.

La regresión de consumidores posterior terminó con **313 aprobadas, 13 omitidas y cero fallos**, 326 casos totales (`regresion-consumidores-v2.trx`). Los omitidos opt-in no acreditan persistencia. Además pasó un caso nuevo de MySQL real que distingue cero días válido, trámite de otra plantilla y cuatro días configurados (`tramite-dias-mysql.trx`).

La revisión de legibilidad inventarió 35 miembros productivos y `-Verify` quedó sin hallazgos, con excepciones de nombres concretas por framework/compatibilidad y XML completado. Se conserva revisión semántica en `Evidencias/legibilidad-semantica.json`; no equivale a aprobación completa de errores, documentación o E2E.
