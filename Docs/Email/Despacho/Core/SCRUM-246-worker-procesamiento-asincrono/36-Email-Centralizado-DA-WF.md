# Email centralizado en DA para solicitudes de DA y WF

El usuario autorizó continuar con esta arquitectura. La implementación está aplicada en el proyecto principal local; no se declara merge, CI remota ni despliegue productivo.

## Funcionamiento implementado

El controlador conserva el alias y la empresa del JWT. `ServicioDespachoCorreo.SolicitarEnvioAsync` acepta el alias de destino habitual o un origen enumerado en `EmailDispatchOptions.AcceptedSourceDbAliases`. El conjunto está vacío por defecto: no se habilitan otros módulos automáticamente.

En el perfil privado de desarrollo se configuró `DefaultDbAlias=DA` y `AcceptedSourceDbAliases=[WF]`. Las solicitudes de WF consultan catálogos y remitentes y persisten idempotencia, Outbox, estados y adjuntos en DA. WF conserva sus datos de Workflow y no recibe tablas Email.

Para adjuntos se conserva el contexto original WF/empresa/usuario, validado por `HttpEmailAttachmentContextAccessor`; no se transforma la identidad de la sesión a DA. Una referencia preparada para otro alias, usuario o empresa sigue siendo rechazada. Las claves de idempotencia de solicitudes enrutadas distinguen el origen dentro del hash. Las llamadas directas conservan su formato anterior y su compatibilidad de mayúsculas/minúsculas.

Consumidor y recuperación siguen utilizando exclusivamente `EmailDispatch.DefaultDbAlias`. No cambia el sobre `EmailQueueMessageV1`, no hay rutas nuevas ni selección de base desde el cuerpo del DTO. Esta ampliación permite solicitar correos desde WF; no agrega automáticamente eventos de notificación a todos los procesos de Workflow.

La lista se implementó con `HashSet<string>` para soportar el registro repetido de opciones que ya realiza la composición API. Se validan entradas vacías, sintaxis, longitud, cardinalidad y casos inconsistentes. El enlace repetido de la misma configuración tiene una prueba específica.

## Configuración y persistencia real

- DA ya tiene las dos columnas de manifiesto añadidas con respaldo y ensayo previo, según [35-Preparacion-DA-WF.md](35-Preparacion-DA-WF.md).
- Se actualizó únicamente el remitente activo de empresa 2 al previamente verificado con ACS, con respaldo privado del valor anterior. No se cambiaron las empresas ni los destinatarios o remitentes persistidos en correos históricos.
- Se incorporaron al perfil privado DA las credenciales y ajustes existentes de Azure, scanner y almacenamiento. No se publicaron valores ni se modificaron recursos Azure.
- Los cuatro Outbox históricos permanecen exactamente iguales al respaldo; son LOGIN_OTP y tienen IDs 1–4.
- `Broker.UseAzureServiceBus=false` y `Attachments.Enabled=false` se mantienen expresamente en el perfil de desarrollo mientras no se complete la activación. No se presenta HTTP de encolado como prueba de entrega real.

## Comprobaciones ejecutadas

| Verificación | Resultado | Alcance |
|---|---|---|
| Pruebas focales iniciales y enlace repetido | 45 aprobadas, 0 fallidas | Orígenes permitidos, empresa, idempotencia y contexto de adjuntos |
| API/Repository/Worker con MySQL 5.1 temporal | 26 aprobadas, 0 fallidas | Incluye solicitud WF autenticada, persistencia central, procesamiento y rechazos de otro origen |
| Regresión completa Email con MySQL 8 temporal | 258 aprobadas, 0 fallidas, 2 omitidas | Ejecución final única; no se suman baterías solapadas |
| Documentación y compatibilidad focal | 30 aprobadas, 0 fallidas | Incluida gramática Mermaid y correspondencia de símbolos |
| Compilaciones API y herramienta | 0 errores | Binarios locales, no CI remota |
| Arranque del perfil privado de desarrollo | Aprobado | JWT anterior rechazado, proceso detenido; consumidores externos deshabilitados |
| Scanner con el perfil DA | Aprobado | Análisis real y detección de malware de prueba en memoria |
| Almacenamiento configurado para DA | Aprobado para un solo equipo | Escritura durable, lectura desde otro proceso, copia local y hash |

Las pruebas con MySQL temporal utilizan proveedor y scanner simulados cuando ejercitan el flujo HTTP/Worker. El scanner real se verificó por separado. No hubo nuevos correos reales en esta continuación. Las dos pruebas externas omitidas no cuentan como aprobadas. Las bases temporales fueron eliminadas y las API propias detenidas.

La primera regresión completa detectó cinco fallos: dos por compatibilidad del alias directo, dos por el nuevo miembro no inventariado y uno por sintaxis Mermaid. Se corrigieron el comportamiento directo, el inventario y el diagrama; una ejecución posterior detectó una identidad CLR faltante en el contrato de documentación. La ejecución final completa aprobó 258 y omitió 2. No se alteraron las aserciones de compatibilidad para ocultar los fallos. Los intentos anteriores se conservaron privadamente.

## Criterios operativos para el entorno elegido

El destino acordado es el equipo local de pruebas con ejecución manual y API/Worker alojados en el mismo proceso. Ambos usan el mismo `StorageRoot` y configuración. Se comprobó escritura y lectura desde procesos separados con la identidad Windows de ejecución manual. La política vigente es `RetainAllDuringTests`, sin borrado automático y con `RetentionDays=null`. Solo se retiró el archivo canario creado para la comprobación; no se borraron snapshots de correo.

La copia comprobada es local al mismo disco. No acredita respaldo externo, tolerancia a pérdida del equipo, acceso de otra cuenta IIS ni almacenamiento multinodo. Si cambia la identidad o la topología, se deben repetir permisos, acceso compartido, scanner y política. Las banderas conservadoras del inventario genérico (`sharedStorageAndBackupVerified`, `allConsumersUpdatedVerified`) no certifican por sí solas estos criterios: las evidencias específicas documentan lo verificado y sus límites.

Se completan 9.10 y 10.4 para ese entorno local: scanner/conservación/almacenamiento comprobados y destino DA con estructura Email validada, WF como origen explícito y consumidor/recuperación identificados en la composición API. Esto no completa 10.7: no se ha activado el consumidor de DA sobre los pendientes históricos.

## Pendientes

1. Resolver la [propuesta sobre cuatro LOGIN_OTP heredados](37-Propuesta-Correos-OTP-Heredados.md). La cancelación no está ejecutada ni autorizada todavía.
2. Desplegar y verificar consumidores sobre DA antes de habilitar nuevos adjuntos: tarea 10.7.
3. Integrar estos cambios locales en la composición de entrega, actualizar revisión/manifiestos y obtener CI/gates reales: tarea 8.4. La revisión anterior no cubre automáticamente estos cambios.
4. Realizar merges y cierre formal: tarea 8.5. Los repositorios permanecen privados; la revisión del historial sensible sigue pendiente.

La integración documental de negocio y Certimail continúan fuera de esta entrega. No se habilitan adaptadores documentales por copiar la configuración.

**Estado: 60/63 tareas completadas; pendientes 8.4, 8.5 y 10.7.**

Evidencias: [resumen de pruebas](Evidencias/wf-centralization/validation-summary.json), [flujo HTTP y Worker](Evidencias/wf-centralization/native-tests.json), [preservación de históricos](Evidencias/wf-centralization/operational-readiness.json), [remitente](Evidencias/wf-centralization/sender-report.json), [scanner](Evidencias/wf-centralization/da-scanner-readiness.json), [almacenamiento](Evidencias/wf-centralization/storage-readiness.json), [arranque privado](Evidencias/wf-centralization/development-runtime.json).
