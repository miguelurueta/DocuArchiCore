# Pruebas sobre el entorno local histórico DA

Se ejecutaron pruebas en el mismo servidor local que atiende el alias `DA`: **MySQL 5.1.37-community**, base de origen `docuarchi`. Se reutilizó `http://localhost:5022` para una instancia controlada de la API completa. No se actualizó el servidor ni el esquema de la base habitual.

Resultado: **23 comprobaciones aprobadas, 0 fallidas y 1 condición de despliegue bloqueada**. Son comprobaciones del runner nativo, no 23 casos xUnit adicionales ni una entrega de correo real.

Evidencia: [native-da-latest.json](Evidencias/native-da-latest.json). Inicio UTC: 2026-11-04T00:52:01.2177151Z. Fin UTC: 2026-11-04T00:52:08.6209946Z.

## Cómo se aisló la prueba

- Se leyeron versión, columnas y `SHOW CREATE TABLE` de las tablas Email de DA.
- Se creó una base temporal `email_s246_test_92ef6d00a8704545` en el **mismo servidor**, copiando la estructura de nueve tablas Email, sin copiar sus datos. Se creó además una tabla mínima de empresa exclusivamente para satisfacer las relaciones del fixture.
- Los catálogos, remitente, destinatario y documentos usados fueron sintéticos. No se consultaron documentos, usuarios ni cuentas de correspondencia reales.
- Primero se verificó que la estructura actual rechaza el despacho con adjuntos y revierte la operación al faltar los campos del manifiesto.
- Luego se añadieron **solo en la base temporal** `cantidad_adjuntos` y `hash_manifiesto_adjuntos`, mediante ALTER compatibles con MySQL 5.1, para comprobar el resto del recorrido.
- La API completa se inició en Production con una clave JWT aleatoria exclusiva del fixture, sin reutilizar claves ni identidades reales. Todos sus alias MySQL apuntaron a la base temporal; sus carpetas de runtime, temporales y DataProtection apuntaron al directorio aislado del runner.
- El broker fue el bus local en memoria. Los Workers externos, OCR y Office quedaron deshabilitados. El procesamiento se llamó mediante el Worker real y el proveedor simulado.
- Al finalizar se detuvo únicamente la API creada por el runner y se eliminó la base temporal. Los archivos sintéticos de diagnóstico permanecen bajo `.tmp/native-da/<runId>`.
- La huella normalizada del esquema Email de DA fue idéntica antes y después. No se emitió DML ni ALTER sobre DA ni se modificó el gabinete.

## Comprobaciones funcionales

| Área | Comportamiento comprobado |
|---|---|
| Correo sin adjuntos | El despacho y Worker existentes funcionan sobre MySQL 5.1.37. El endpoint devuelve HTTP 200 sin adjuntos. |
| Correo con adjuntos | El servicio registra cantidad, hash de manifiesto y relación; el Worker recibe los bytes de la copia preparada. |
| Atomicidad | Un orden duplicado en adjuntos provoca MySQL 1062 en la etapa exacta `insert-attachment`; se revierte Outbox, reserva, estado y filas de adjuntos. La causa se inspecciona solo en memoria y no se serializa. |
| Idempotencia | Misma clave/archivos recupera la operación sin publicar otra; otro archivo produce conflicto. En HTTP se observa 409. |
| Reintento | Tras un rechazo confirmado, el Worker conserva la copia original aunque el origen cambie o deje de estar disponible. |
| Integridad | Copia ausente o modificada impide toda llamada al proveedor y deja FALLIDO durable. |
| Propiedad de la referencia | Un usuario distinto no puede usar la referencia preparada. HTTP devuelve 403. |
| Límites | Se rechaza el archivo que supera la política antes de persistir o publicar. |
| Relaciones | Se rechaza eliminar un correo con relaciones dependientes. |
| Autenticación HTTP | Solicitud sin JWT devuelve 401; con JWT del fixture devuelve 200 y el replay conserva el mismo Outbox. |
| Recorrido HTTP/DB/Worker | La API real registra el envío con adjunto en la base temporal; el Worker real recupera ese Outbox y procesa su copia. |

El runner conserva por separado dos observaciones: la API histórica estaba apagada al iniciar y no se ejercitó login con una cuenta existente. La autenticación del fixture demuestra validación JWT y contrato HTTP en la instancia controlada, no autenticación de un usuario real ni autorización documental del negocio.

## Bloqueo detectado en DA

`ra_email_outbox_adjunto` ya existe. A `ra_email_outbox` le faltan:

```sql
cantidad_adjuntos
hash_manifiesto_adjuntos
```

Por ello la condición `source_attachment_schema_ready` permanece bloqueada y el informe marca `deploymentReady: false`. Los dos ALTER de la base temporal no equivalen a una migración aplicada a DA.

La prueba demuestra que el recorrido técnico funciona en MySQL 5.1 con esos campos agregados. No certifica que MySQL 5.1 aplique los CHECK del DDL moderno; esa garantía no está disponible en esa versión. Tampoco completa las conexiones de documentos definitivos y autorización de cada trámite, el scanner real, la conservación/limpieza, Azure externo o recepción de correo.

## Reproducción

Desde el workspace aislado `DocuArchiCore`:

```powershell
dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore
dotnet build Tools/email-attachments-ops/EmailAttachmentOps.csproj --no-restore

dotnet run --project Tools/email-attachments-ops/EmailAttachmentOps.csproj --no-build --no-restore -- `
 --config C:/imagenesda/GestorDocumental/DocuArchi.Api/appsettings.json `
 --config C:/imagenesda/GestorDocumental/DocuArchi.Api/appsettings.Development.json `
 --alias DA --run-isolated-native-tests
```

El modo nativo admite únicamente un servidor local y requiere permiso para crear/eliminar su base temporal. Si 5022 está ocupado, no detiene el proceso ajeno: el fixture elige otro puerto libre y lo registra. La eliminación valida nombre generado, prefijo y diferencia respecto a la base origen.

**Proveedor de correo, scanner y autorizador de origen: simulados únicamente dentro del runner. No se enviaron correos reales ni se activó la funcionalidad en DA.**
