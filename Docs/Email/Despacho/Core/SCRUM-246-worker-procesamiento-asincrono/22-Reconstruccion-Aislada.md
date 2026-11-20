# Reconstruccion aislada y revision de errores HTTP

Se completa 1.5 con siete baselines Git identificados, archivos Email del arbol de trabajo con hashes verificados, SDK fijado, inventario E2E revisado y compilacion/pruebas fuera de los proyectos principales. No se sustituye la reconstruccion de versiones publicadas exigida por 8.3: los cambios siguen sin commits remotos de implementacion certificados.

Ejecucion: `f3c7e3f00c7e4ad6958c957fa3c06fd8`. La copia privada esta en `.local/r/f3c7e3f00c7e`, con un directorio por proyecto. El archivo `local-reconstruction.json` identifica HEAD y SHA256 del archivo Git de cada baseline, ademas de las 600 copias de archivos verificadas. [Snapshot](Evidencias/reconstruction-local/source-snapshot.json), [resultado](Evidencias/reconstruction-local/result.json).

## Reconstruccion y dependencias corregidas

`Tools/email-attachments-ops/reconstruct-local-email.py` extrae archivos Git de los HEAD locales y agrega exclusivamente el alcance Email y sus dependencias de build declaradas. No altera los proyectos principales, no hace commits ni publica. La extraccion valida que las rutas queden dentro de su carpeta; un resume exige el diario de la misma ejecucion y que no hayan cambiado sus HEAD baseline. Se usa soporte de rutas largas de Windows. No se copia el perfil privado `.local/email-tests/email.local.json` ni se inicia la API.

El primer ensayo revelo omisiones del inventario: el baseline fijaba SDK 10.0.302, mientras el checkout actual requiere 10.0.401; faltaban la interfaz de despacho del engine y las clases compartidas de diagnostico/rollback. Se incorporaron `global.json`, los archivos de proyecto/lock y `DapperCrudEngine.Despacho.cs`, `DapperCrudEngine.Transactions.cs`, `DatabaseOperationDiagnostics.cs`. Estos archivos son dependencias reales; no se inventaron nuevas implementaciones para hacer pasar la compilacion.

Se reutilizaron `Tools/documentation-tests/test-reconstructed-workspace.ps1` y el runner existente `tests/EmailRepository.Tests/Run-LocalMySql.ps1`. El primero instala las dependencias documentales y valida diagramas/contratos compilados; el segundo crea MySQL temporal independiente y detiene su propio servidor al terminar. No se tocaron la base `email_s246_local`, el correo recibido, los adjuntos conservados ni las DLQ historicas.

| Verificacion aislada | Resultado |
|---|---|
| Pruebas Node documentales | 23 aprobadas, 0 fallidas |
| Contratos documentales compilados, Release | 13 aprobadas, 0 fallidas |
| Build DocuArchi.Api, Release | 0 errores; 211 advertencias |
| Build DocuArchiCore, Release | 0 errores; 197 advertencias |
| Regresion con MySQL real temporal | 247 aprobadas, 0 fallidas, 2 omitidas; 249 total |

Las pruebas documentales compiladas y las 12 pruebas HTTP focales estan incluidas en la regresion general: no se suman como pruebas distintas. Las omitidas siguen siendo el host HTTP externo de SCRUM-244 y la inspeccion de base desplegada de SCRUM-245. Las advertencias de compilacion fresca incluyen nulabilidad/plataforma y dependencias vulnerables; no equivalen a errores ni a una certificacion de seguridad.

[TRX MySQL aislado](Evidencias/reconstruction-local/email-mysql-isolated.trx), [documentacion](Evidencias/reconstruction-local/contracts-final.log), [API](Evidencias/reconstruction-local/api-final.log), [Core](Evidencias/reconstruction-local/core-final.log), [runner MySQL](Evidencias/reconstruction-local/mysql-final.log).

## Fuente normativa recuperada y ERR-01..08

Se recupero byte por byte `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md` desde el commit Git `999c05f5fd9f999d4295c6650ec0a7a7aa68eb1a`. [Procedencia y hash](Evidencias/reconstruction-local/normative-source.json). Esto resuelve la ausencia registrada en 21-Revision-Local-Final.md; no se redacto una norma nueva.

La ampliacion de adjuntos usa `apiErrorReview.scope=existing_api_errors`. Se ampliaron las pruebas HTTP existentes para observar siete escenarios reales con Kestrel en Production: acceso denegado, scanner no disponible, timeout, excepcion desconocida larga, resultado fallido de repositorio con causa conocida, resultado sin causa disponible y fallo secundario de rollback. Se comprueban estado HTTP, Code/UserMessage, significado de message, Stage/Operation/TechnicalDetail, causa controlada u omision explicita cuando se desconoce, separacion de rollback, requestId en logs y ausencia de SQL, secretos, rutas o texto arbitrario.

Los 12 casos focales pasan. [Resultado HTTP](Evidencias/reconstruction-local/api-error-review.trx). architecture-review.json contiene exactamente ocho requisitos ERR-01..08, con explicacion, comandos realmente ejecutados y hashes de codigo/prueba/resultado. Su estado general sigue siendo **local_checks_passed_commit_binding_pending**, `commitBindingVerified=false` y `publicationApproval=false`. Por eso 8.2 permanece abierta: aprobar controles locales no acredita la revision de un commit final.

## Coordinacion remota y pendientes

Se consulto GitHub mediante su conector: la busqueda `SCRUM-246` identifica la PR coordinadora [#756](https://github.com/miguelurueta/DocuArchiCore/pull/756). No devuelve PRs de los cinco satelites con ese identificador. Es una busqueda acotada, no prueba ausencia de PRs con otro nombre; tampoco retorna HEAD/SHA de implementacion ni estado de CI. [Respuestas de la consulta](Evidencias/reconstruction-local/github-pr-discovery.json).

Quedan ocho tareas: 1.4 (PRs/SHAs remotos), 8.2 (revision ligada al commit), 8.3 (reconstruccion de las referencias definitivas y regresion/validacion), 8.4/8.5 (publicacion, integracion y cierre), 9.10 (validacion operativa compartida), 10.4 (destino/esquema/todos los consumidores) y 10.7 (despliegue antes de habilitar productores de adjuntos). No se considera la copia privada una entrega remota ni una instalacion permanente.

Estado: **55 tareas completas y 8 pendientes**. Se mantiene la conservacion durante pruebas sin borrado automatico; la politica definitiva se revisara despues, conforme a 19-Conservacion-Adjuntos.md.
