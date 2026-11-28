# Matriz sintética Docker — SCRUM-488

La instrucción más reciente del usuario autoriza pruebas sintéticas y exige Docker con el resultado de cada caso. Sustituye la restricción anterior para preparar fixtures; la evidencia de [datos reales](07-Pruebas.md) se conserva con sus brechas. El documento `2600496700168` se encontró como carga directa de Workflow, en `dat_adic_tarcontabilidadccv`, tarea 1150, y no se usó como fixture ni se modificó.

## Resultado vigente

**24/24 aprobadas, cero fallidas y cero omitidas.** API completa con Program real, Kestrel en Production, middleware JwtBearer, servicios y repositorios reales dentro de Linux Docker; MySQL 8.0.36 en otro contenedor. Los datos y el JWT son sintéticos. No hay dobles de dominio o datos y no se certifica un login E2E.

- [Tabla individual de los 24 casos](evidencias/docker-runs/scrum488matrix-3273f5468e7f/docker/resultados.md).
- [Resultado, imágenes, commits, hashes de fuentes/binarios y limpieza](evidencias/docker-runs/scrum488matrix-3273f5468e7f/docker/resultados.json).
- [TRX original](evidencias/docker-runs/scrum488matrix-3273f5468e7f/docker/scrum488-docker.trx).

Se comprobaron vínculo ausente manual/gestionado; lookup vacío por falta de selección y ambiguo; identidad ausente/inválida; relación de radicador inválida; propietario ajeno/asignación inconsistente; respuesta requerida/ambigua/incompatible/incompleta; aprobación pendiente; destino inválido; excepción real de MySQL por objeto ausente; éxitos manual Ruta/Flujo, gestionado y CloseRadication; y controles 401/400/bandera/registro ausente.

Cada GET conservó todas las tablas de su esquema: 24 pares de huellas iguales. Las 23 solicitudes que alcanzan el controlador conservaron RequestId, status y contexto de log; el 401 sin token se produce antes del controlador. El éxito gestionado emitió un token que validó el servicio real de Data Protection. Los códigos 409/503 son rechazos esperados, no fallos de ejecución de las pruebas.

## Aislamiento y reproducción

El [runner](../../../../../Tools/e2e-agent/docker/run-scrum488.ps1) exporta siete repositorios con Git archive, sin checkout, clone o worktree, y aplica únicamente el overlay explícito de [la prueba](../../../../../tests/TramiteDiasVencimiento.Tests/Radicacion/Terminar/RadicationCompletionPolicyDockerTests.cs). No incluye appsettings.Production.json privado ni Tools/e2e-agent/.env. El [Compose](../../../../../Tools/e2e-agent/docker/scrum488.compose.yml) monta las fuentes en lectura, artefactos en una carpeta .tmp y paquetes NuGet como fallback de lectura. No publica MySQL ni Kestrel en puertos del equipo.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/docker/run-scrum488.ps1
```

Requiere Docker Desktop iniciado y las imágenes `mysql:8.0.36` y `mcr.microsoft.com/dotnet/sdk:10.0.401`. El usuario autorizó iniciar Docker y descargar el SDK oficial. No se modificó su instalación IIS, configuración privada ni API de Visual Studio.

Cada caso genera `scrum488_<GUID>`, crea datos propios y valida un marcador de propiedad antes de DROP DATABASE. La conexión de prueba se acepta solo dentro de Linux Docker con host `mysql` y catálogo bootstrap sintético. Los aliases DA/WF/WFR apuntan al mismo esquema propio durante cada caso. Después se retira el proyecto Compose exclusivo con sus volúmenes; exit 0 y cero contenedores restantes en la corrida vigente. Se conservan fuentes exportadas, artefactos y evidencia para revisión.

## Historia y límites

La [primera corrida](evidencias/docker/resultados.json) falló en los 24 casos antes de crear esquemas o iniciar la API: `SslMode=None` no es un valor admitido por MySql.Data 9.5.0. Se corrigió a `SslMode=Disabled` en Compose y se repitió toda la matriz, con resultados nuevos y separados. No se cambió código productivo para obtener el PASS.

Las fixtures son un esquema mínimo reproducible, no una copia completa de tablas/constraints/datos productivos. MySQL 8.0.36 difiere del servidor legado observado anteriormente; esta corrida no certifica esa otra versión, IIS, navegador ni login. Tampoco acredita ejecución de los POST de terminación: las pruebas consultan el GET y comparan contratos/diagnósticos. La regresión focal/HTTP histórica y las pruebas React conservan su alcance previo.

El inventario documental de producción sigue cubriendo las fuentes declaradas y sus 333 símbolos. Esta nueva clase C# es infraestructura de verificación de Core, excluida del inventario de métodos productivos por ese motivo; no cambia firmas/contratos del módulo ni agrega métodos de producción sujetos a LEG. El cierre general requiere actualizar snapshot/checkpoint y ejecutar las revisiones e integración final previstas; esta matriz no declara completado SCRUM-488 ni publica PRs o cambia visibilidad.

La ampliación posterior de UserMessage y su verificación actual se documentan en [mensajes funcionales detallados](12-Mensajes-Funcionales-Detallados.md); los resultados anteriores conservan su alcance histórico.
