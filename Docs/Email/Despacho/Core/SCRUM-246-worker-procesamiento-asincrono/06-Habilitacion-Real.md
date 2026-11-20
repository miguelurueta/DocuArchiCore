# Habilitación real de adjuntos

> Estado documental 2026-11-18: este documento conserva la evidencia y condiciones de su etapa. Arquitectura vigente: [43-Revision-Arquitectura-Email.md](43-Revision-Arquitectura-Email.md); prueba documental actual: [44-Prueba-Automatica-Documentacion.md](44-Prueba-Automatica-Documentacion.md). La operaci?n local manual y sus l?mites se documentan en [40-Worker-DA-Manual-Verificado.md](40-Worker-DA-Manual-Verificado.md). Las cifras hist?ricas no se suman con las pruebas actuales.


> Actualización 2026-11-05: código integrado al proyecto principal; resultado actual: 164 pruebas aprobadas, 0 fallidas y 2 omitidas. Véase [integración y límites](08-Integracion-Proyecto-Principal.md). Las referencias al workspace y pruebas previas que siguen son históricas.

El usuario solicita completar selección/autorización, almacenamiento, scanner, conservación, migración, despliegue y prueba de correo real. La autorización para avanzar está dada; faltan los datos concretos de destino y las reglas operativas para ejecutar las acciones dependientes.

## Inventario observado

Los archivos `DocuArchi.Api/appsettings.json` y `appsettings.Development.json` del workspace SCRUM-246 se inspeccionaron con el lector .NET que admite comentarios JSON. El informe solo expone campos permitidos. No se consultaron registros documentales ni se modificó la base de negocio.

- Alias de conexión presentes: DA, WF y WFR, además de ODBC. No se selecciona una base destino por inferencia.
- Adjuntos y broker deshabilitados en estos archivos.
- Carpeta de copias de correo no definida.
- Credenciales de Azure Email y Service Bus no presentes en estos archivos. No se afirma su ausencia en otros hosts o almacenes de secretos.
- Scanner no configurado; no se encontró ClamAV en las ubicaciones locales examinadas.
- Retención no definida. Borrado automático permanece deshabilitado.
- No existe inventario confirmado de todos los Workers desplegados.

## Herramienta de preflight

`Tools/email-attachments-ops/EmailAttachmentOps.csproj` realiza inventario de solo lectura, con salida permitida y errores controlados. No muestra JSON de configuración, cadenas de conexión, contraseñas, tokens ni mensajes crudos de excepción.

```powershell
dotnet run --project Tools/email-attachments-ops/EmailAttachmentOps.csproj -- `
 --config ../DocuArchi.Api/appsettings.json `
 --config ../DocuArchi.Api/appsettings.Development.json
```

Una vez confirmado el entorno y alias por el usuario, se puede agregar `--alias DA --check-db`. Solo ejecuta SELECT de versión y metadatos de tablas Email. No aplica el DDL ni lee documentos. La versión mínima para la migración entregada es MySQL 8.0.16; no se supondrá compatible una instancia antigua ni MariaDB por su número de versión.

El informe marca como no verificadas las condiciones de almacenamiento compartido, todos los consumidores actualizados y adaptadores de negocio; no las convierte en aprobadas porque exista una bandera de configuración.

## Scanner preparado, no instalado ni activado

Se agrega el adaptador `ClamAvEmailAttachmentScanner` como alternativa configurable. Usa ClamD INSTREAM sobre loopback con timeout y tamaño acotados. Solo acepta PDF con firma `%PDF-` y respuesta exacta `stream: OK`; detecciones bloquean preparación y errores del daemon producen `EMAIL_ATTACHMENT_SCANNER_UNAVAILABLE` sin detalles crudos. No ejecuta comandos de shell ni transmite rutas del gabinete.

Para seleccionar esta alternativa, cambiar `EmailDispatch:Attachments:Scanner:Provider` a `ClamD` cuando el daemon esté instalado y probado. `Disabled` sigue siendo el default y conserva la denegación. No se instala un antivirus sin confirmar cuál utiliza el entorno.

La configuración del daemon debe mantener firmas actualizadas, `StreamMaxLength` compatible con el límite local, detección de límites de análisis (`AlertExceedsMax`) y política de documentos cifrados. TCP ClamD no autentica ni cifra: el adaptador rechaza direcciones remotas; cualquier túnel local requiere validación operativa.

Referencia: [protocolo oficial ClamD](https://docs.clamav.net/manual/Usage/ClamdProtocol.html). Las pruebas de protocolo usan un servidor TCP sintético; no equivalen a un análisis antivirus real.

## Conexión de los trámites

**Decisión posterior del usuario:** este apartado se conserva como contexto de una integración futura, fuera de la entrega actual del motor común. Por ahora se deja el punto de extensión y la opción de habilitarlo después. La ausencia de esa integración mantiene bloqueada la preparación documental de ese trámite, sin impedir entregar la infraestructura ni enviar correos sin adjuntos.

Para respuesta de correspondencia se confirmó que `ra_respuesta_radicado` expone `ID_IMAGEN_RESPUESTA` y `GABINETE_RESPUESTA`; los anexos provienen de `ra_anexos_respuesta`. Es información para localizar, no autorización de envío.

La preparación existente valida permiso de gestión, empresa, área y propietario. Sin embargo, `PoliticaPreparacionRespuesta` mantiene `PREPARACION_CANAL_NO_INTEGRADO` y el envío electrónico no está conectado. No se elimina ese bloqueo ni se inventa un estado de aprobación/firma para dar por finalizado el envío. Debe integrarse el punto que acredita documento definitivo y autorización de salida.

Radicación de salida y documento oficial todavía necesitan confirmar la asociación de documentos con su operación. Cada productor debe indicar principal y anexos seleccionados; el origen autorizado debe acreditar la versión elegida antes de copiar.

## Datos solicitados para ejecutar

1. Entorno destino confirmado: equipo local del usuario para pruebas. Falta definir alias/base y verificar cómo se ejecutarán los Workers antes de activar.
2. Recurso compartido para copias, scanner del entorno y plazo/política de conservación.
3. Dirección autorizada para la prueba real con archivos sintéticos. No se eligen destinatarios de los registros de negocio.

Sin una política definida no se eliminan copias. Sin confirmar destino y consumidores no se ejecuta la migración ni se activa la cola. Sin destinatario no se envía una prueba externa. La confirmación de recepción exige acceso autorizado al buzón o verificación del destinatario; la aceptación de Azure no prueba llegada.

## Secuencia al disponer de los datos

1. Comprobar versión/esquema, configuración efectiva y consumidores del entorno elegido.
2. En el alcance futuro que defina la arquitectura documental, conectar los adaptadores y el permiso de envío y ejecutar sus pruebas. Este paso condiciona habilitar ese trámite, no entregar ahora el motor común.
3. Provisionar carpeta exclusiva de Email, permisos, scanner y backup; verificar lectura desde API y cada Worker.
4. Aplicar el DDL Email con consumidores detenidos, validar esquema y desplegar todos los consumidores actualizados.
5. Activar primero la preparación para pruebas controladas, enviar un correo sintético al destinatario autorizado y cotejar nombres, cantidad y hashes de archivos recibidos.
6. Registrar evidencia de recepción y habilitar el trámite autorizado. La limpieza se incorpora únicamente con política y coordinación que impidan borrar copias en uso o ambiguamente comprometidas.
