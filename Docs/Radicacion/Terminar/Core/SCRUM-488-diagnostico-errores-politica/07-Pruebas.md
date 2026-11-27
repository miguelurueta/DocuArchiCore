# SCRUM-488 — Pruebas y datos reales

El usuario corrigió el enfoque: «utliza datos reales, mira que las pruebas de docker con datos ficticios no son serteras». La corrida vigente usa registros existentes de las conexiones locales configuradas, sin Docker ni creación/clonado/actualización/terminación/borrado de filas documentales. El prompt original se conserva por bytes; la instrucción posterior queda trazada en D-07/RQ-11.

## Resultados ejecutados

| Conjunto | Resultado | Alcance |
|---|---|---|
| Baseline .NET | 60/60 | Antes de implementar |
| Integración focal/HTTP/documental histórica | 143/143, cero omitidos | Incluye 28 HTTP Production con dobles explícitos; no son E2E real |
| Seis suites React | 182/182, cero omitidos | Parser, servicio, acciones, hook y componentes sin cambios |
| Corrida real Kestrel | Una prueba live; cinco registros existentes y cuatro controles | Production, login y MySQL reales, sin dobles de autenticación, servicios ni repositorios |
| LEG / DOC | PASS: 41 miembros / 333 símbolos y cuatro diagramas | Revisiones del alcance declarado; no certifican todos los casos |

[Resultados focales](evidencias/resultados-implementacion.json), [reporte real](evidencias/live-real-data.json), [TRX real](evidencias/real-data/real-data.trx). `ExecutionStatus` distingue ejecución de `AcceptanceStatus`: los casos observados pasan; los siete grupos completos siguen pendientes.

## Ejecución real vigente

Desde Core, con opt-in explícito:

```powershell
$env:RUN_SCRUM488_LIVE_E2E='1'
node --test Tools/e2e-agent/test/scrum488RadicationPolicyDiagnostics.live.e2e.test.js
```

El wrapper invoca `RadicationCompletionPolicyRealDataTests`. Compila mediante `--artifacts-path .tmp/scrum488-live-artifacts` para evitar los binarios que Visual Studio mantiene abiertos; no crea un worktree ni detiene la API habitual. Ejecuta el Program real de DocuArchi.Api sobre Kestrel y obtiene el puerto efectivo del servidor. Usa las conexiones locales existentes de API/Core con `Environment=Production`. La cuenta de la primera corrida es LUZ.AGUILERA. El login real emite y valida JWT con clave criptográfica efímera del host propio, sin cambiar claves/archivos/procesos de la aplicación existente. Credenciales y token no se imprimen ni guardan en evidencia.

Se retiran únicamente trabajos automáticos ajenos al GET del host propio: recuperación de tipologías, limpieza de uploads, OCR y Office. Se conserva la DI real de autenticación y negocio. El patrón ya existía en el harness local SCRUM-503; no se reutilizan sus resultados ni su token.

La exploración envía SELECT y el recorrido documental GET. Excluye 271/1070/1071 y prefijos técnicos SCRUM/E2E/TEST/PRUEBA/FIXTURE, limita la muestra y cuenta las coincidencias. No hay fallback a clonado. El caso de propietario ajeno comprueba 403 sobre un registro existente sin guardar contenido. Las referencias de registros se guardan como hashes; no se persisten DTOs completos, conexiones ni etiquetas.

Se observó un éxito manual, tres rechazos de registros no activos y un rechazo de propietario ajeno. Los controles adicionales son 401 sin token, 400 de ID inválido, 404 de ID ausente confirmado por SQL y 503 al apagar la bandera solo en memoria del host propio. Cada caso compara huellas de campos de política, estados Workflow y respuestas antes/después, verifica contrato público, ausencia de HTTP 500 inesperado y correlación HTTP/logs. Huellas iguales acreditan igualdad de los campos observados; no certifican toda la base ni excluyen actividad concurrente externa.

## Cobertura y brechas

| Grupo | Evidencia real actual | Pendiente |
|---|---|---|
| 1. Bandera, ausente, no activo | Controles y registros observados con JWT real | Sin brecha en estos controles |
| 2. Vínculo/selección/lookup | Éxito manual con oráculo SQL de identidad, tarea, propietario y vínculo | Sin registro activo propio con vínculo no positivo; falta lookup excluido |
| 3. Propiedad/identidad | 403 de propietario DA distinto | Identidad incompatible no se fabrica sobre datos reales |
| 4. Respuesta/aprobación/destino | Sin registro propio activo gestionado | Requiere otros registros/cuenta autorizados |
| 5. Fallo de datos | No se altera esquema ni se provoca caída de una base real | Focal/HTTP cubren causas con dobles; observación live aplicable pendiente |
| 6. Modalidades y Ruta/Flujo | Éxito manual real | Faltan gestionado, módulo 3 y completar topologías |
| 7. Production/correlación | Kestrel, IDs con dos puntos, respuesta y logs coincidentes | Ampliar a modalidades pendientes |

El descubrimiento de LUZ.AGUILERA encontró 0 activos sin vínculo, 1 activo manual con vínculo, 0 activos gestionados, 0 activos de módulo 3 y 294 no activos; la muestra toma tres no activos. Son conteos de esa corrida. No declarar completos los siete grupos ni inventar condiciones para conseguir PASS.

## Inventario e historia

`e2e:inventory -- --scope radicacion --format json` produjo 1551 hallazgos en modo `local_read_only`; [inventario seleccionado](evidencias/e2e-inventory.json). Los runners 417/418/428 pueden crear filas o ejecutar terminación y no se lanzaron sobre documentos reales. El enfoque previo de contenedor queda en Git y su preflight como evidencia histórica sustituida.

El runner real cambia el snapshot funcional del coordinador: actualizar checkpoint, manifiesto/plan CI y hashes antes de publicar. La aprobación ERR final y la aceptación completa mantienen las brechas declaradas.
