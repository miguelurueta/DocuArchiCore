# Observación del Worker en el host API

Herramienta operativa de verificación, separada de la compilación del producto. No se instala como servicio ni se activa por defecto.

Compilar con `dotnet build Tools/email-worker-probe/EmailWorkerProbe.csproj`. En el proceso API observado, establecer temporalmente `DOTNET_STARTUP_HOOKS` a la ruta absoluta de `EmailWorkerProbe.dll` y `DOCUARCHI_WORKER_PROBE_REPORT` al archivo JSON privado de salida.

El hook observa el evento `HostBuilt`, espera el arranque de la aplicación y consulta el singleton `EmailWorkerStatus`, la tarea del recuperador y únicamente el health check `email-worker`. Escribe resultados controlados con número de instancias, muestras saludables y alias de destino. No modifica registros DI, no crea endpoints, no publica mensajes ni llama al proveedor de correo. El proceso API observado sí ejecuta sus consumidores reales según su configuración; revisar la cola y los Outbox antes de arrancarlo.

El proceso verificador debe detener la API al terminar, confirmar que la cola y los registros protegidos no cambiaron y conservar los logs privadamente. No trasladar las variables del hook a perfiles normales de ejecución.

La observación utiliza el mecanismo que emplea el resolver de host de .NET: [fuente oficial HostFactoryResolver](https://source.dot.net/Microsoft.AspNetCore.Mvc.Testing/src/243808fa70c4eb76/HostFactoryResolver.cs.html). La implementación observable se comprobó con el host real; este mecanismo no equivale por sí solo a certificar entrega de correos.
