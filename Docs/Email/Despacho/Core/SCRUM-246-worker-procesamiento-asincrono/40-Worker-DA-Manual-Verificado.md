# Worker DA verificado para ejecución manual

Se completó la tarea 10.7 en el entorno acordado: el equipo local de pruebas, con API y Worker dentro del mismo proceso y ejecución manual. No se instaló un servicio permanente de Windows ni IIS.

## Resultado real

Se arrancó la API real con DA, la configuración privada existente y Azure Service Bus real. Una observación interna del host verificó diez muestras saludables, exactamente un `EmailDispatchWorkerHostedService`, un `EmailOutboxRecoveryWorker`, la tarea de recuperación activa y `EmailWorkerStatus.IsRunning=true`. El health check `email-worker` confirmó acceso al repositorio de DA.

Service Bus se comprobó antes y después mediante metadatos y Peek: cola activa, sin mensajes activos, programados o en transferencia, sin sesiones ni forwarding. Los dos mensajes históricos de DLQ permanecieron intactos. Los cuatro Outbox cancelados continuaron en FALLIDO y no quedaron Outbox no terminales. No se crearon ni enviaron correos durante esta comprobación.

Se verificó primero el Worker con adjuntos deshabilitados. Después se habilitó el motor común de adjuntos y se repitió la comprobación, confirmando `Attachments.Enabled=true` y el origen documental de negocio `DeniedEmailAttachmentSource`. Finalmente se repitió el arranque con las credenciales leídas directamente del archivo privado central y únicamente opciones no sensibles en variables de entorno. Todas las fases terminaron con cierre ordenado y cero códigos de error del consumidor, broker o recuperación.

El estado saludable del repositorio no certifica por sí solo conectividad remota; los accesos a Service Bus se verificaron separadamente. La lectura diagnóstica ACS de una operación inexistente agotó la espera; no se presenta como fallo de envío ni como comprobación de nueva entrega. Esta continuación no reemplaza las pruebas previas de recepción y apertura de adjuntos.

## Cómo iniciarlo en este equipo

Perfil instalado en `DocuArchi.Api/Properties/launchSettings.json`: **EmailDaManual**. Se conservaron los demás perfiles. El instalador se ejecutó otra vez para comprobar su idempotencia.

Desde el terminal de Visual Studio Code, situado en DocuArchiCore:

```powershell
dotnet run --project ..\DocuArchi.Api\DocuArchi.Api.csproj --no-build --launch-profile EmailDaManual
```

La API escucha en `http://localhost:5022`. El Worker funciona mientras ese proceso está abierto; detener con Ctrl+C. La prueba automatizada ya terminó y no dejó el proceso ejecutándose.

Las credenciales activas se leen del archivo privado central `.local/email-tests/sanitization/private-api/appsettings.Development.private.json`. El perfil solo añade opciones de ejecución y rutas operativas sin secretos. Los snapshots privados generados para las pruebas no son la fuente activa del perfil. No se cambiaron las opciones deshabilitadas del perfil general: la activación de broker/adjuntos corresponde al perfil EmailDaManual.

El motor permite adjuntos preparados y autorizados, con el almacenamiento, scanner y conservación acordados. Esto no conecta automáticamente documentos del gabinete o del trámite: ese adaptador continúa denegado y diferido por decisión del usuario. WF sigue siendo origen explícito y DA el destino persistente único.

## Herramientas y límites

`Tools/email-worker-probe` es una biblioteca operativa de observación mediante un startup hook temporal; se excluyó de la compilación del producto y se validaron su compilación y restauración bloqueada. Usa [el evento HostBuilt de .NET](https://source.dot.net/Microsoft.AspNetCore.Mvc.Testing/src/243808fa70c4eb76/HostFactoryResolver.cs.html), sin registrar endpoints ni modificar servicios. El hook no quedó en el perfil normal de ejecución.

`Tools/email-attachments-ops/Install-EmailDaManualProfile.ps1` instala el perfil solo tras comprobar evidencia saludable, binarios y configuración; conserva los otros perfiles y rechaza cambios de configuración ajenos. El primer reemplazo atómico falló por el tratamiento de una ruta nula de respaldo en PowerShell; se corrigió usando un respaldo explícito. El archivo original se conservó y se retiró únicamente el temporal propio tras comprobar ruta y contenido.

El alcance verificado es una máquina y su identidad Windows de ejecución manual. Cambiar a IIS, servicio, otra identidad o varios nodos requiere volver a verificar permisos, almacenamiento y ejecución. No se declara despliegue productivo, nueva recepción real, publicación ni merge.

**Estado: 61/63 tareas completas. Pendientes: 8.4, publicación/CI y gates; 8.5, merges y cierre.** La revisión de seguridad y el bloqueo de facturación de CI documentados en 38 siguen vigentes; no se marca su resolución por este arranque local.

Evidencias: [Worker inicial](Evidencias/worker-da/worker-only-runtime-verification.json), [perfil central final](Evidencias/worker-da/runtime-verification.json), [observación interna](Evidencias/worker-da/runtime-probe.json), [instalación](Evidencias/worker-da/profile-installation.json), [estado DA posterior](Evidencias/worker-da/db-after.json), [cola antes](Evidencias/worker-da/azure-before.json), [cola después](Evidencias/worker-da/azure-after.json), [aislamiento de la herramienta](Evidencias/worker-da/product-isolation.json).
