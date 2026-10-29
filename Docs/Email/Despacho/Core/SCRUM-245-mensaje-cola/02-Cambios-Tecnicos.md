# Cambios técnicos
- Publicación mediante ServicioColaCorreo; nombre lógico configurado `email-dispatch`. `correo.enviar.v1` permanece como etiqueta de telemetría, no determina la cola física.
- Azure usa `EmailDispatch:Broker:QueueName` y la subcola DLQ estándar del broker. `DeadLetterQueueName` no se utiliza para enrutar en esta implementación.
- ACK/NACK están definidos en IMessageBus, pero los métodos del publicador Azure lanzan NotSupportedException. Complete/Abandon/DeadLetter se realizan en AzureServiceBusEmailConsumer con el lock recibido.
- Modo local: MessageBus en memoria y consumidor NoOp. Modo Azure: transporte durable, consumidor, handler y recuperación implementados; ver evidencias y límites en 05-Pruebas.md.

## Remitente institucional por empresa

El nombre oficial de la tabla es `ra_email_configuracion_empresa`. El remitente se resuelve usando el `IdEmpresa` del contexto autenticado, se limita a registros activos y se persiste en `ra_email_outbox.from_email`. ACS usa ese valor persistido; no usa SenderAddress como alternativa global.

## DDL y registro de prueba

El [DDL MySQL y el INSERT de prueba](../../../../../tests/EmailRepository.Tests/Database/schema.sql) incluyen los campos `nombre_remitente`, `estado`, `fecha_creacion`, `fecha_actualizacion` y `creado_por` despues de `from_email`. La aplicacion debe gestionar `fecha_actualizacion`; no se actualiza automaticamente.

La relacion `id_empresa` con `empresa_gestion_documental.ID_EMPRESA` utiliza `ON UPDATE CASCADE` y `ON DELETE RESTRICT`. La combinacion de empresa y correo es unica.

El registro aplicado en pruebas corresponde a la empresa `2`, correo `notificaciones@empresa.com`, nombre `Notificaciones de la empresa`, estado `1` y creador `admin`. La empresa debe existir antes del INSERT. Si el registro ya fue aplicado, no se debe repetir el INSERT. El DDL no renombra columnas de tablas existentes.


## Integración implementada

La configuración empresarial reemplaza el remitente global en ServicioDespachoCorreo. FromEmail es selector opcional y el nombre se obtiene de nombre_remitente. La empresa se valida en el claim emp y se pasa como parámetro obligatorio al servicio. La consulta usa DapperCrudEngine y QueryOptions, limitando a dos resultados para detectar ambigüedad.

La clave de idempotencia ahora incluye ámbito de empresa. Ver compatibilidad de claves históricas y despliegue conjunto en [Implementación](04-Implementacion.md). El mensaje V1 sigue referenciando el outbox y el publicador exige un identificador persistido positivo.

Se corrigió la prueba DI desactualizada que esperaba ausencia de servicio/publicador: el engine ya los registra. La prueba HTTP opt-in ahora se reporta omitida cuando no se habilita, en lugar de pasar sin ejecutar HTTP.

Diagramas de la implementación: [despacho HTTP](Diagramas/02-Secuencia.md), [consumo](Diagramas/05-Flujo-Tecnico-Completo.md) y [recuperación](Diagramas/06-Recuperacion.md). Las firmas exactas y sus archivos están en [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md).

El [esquema técnico de texto](Diagramas/05-Flujo-Tecnico-Completo.txt) detalla el recorrido de la petición, las decisiones y las salidas HTTP reales. Se contrastaron adicionalmente DapperCrudEngine.Despacho.cs y DapperCrudEngine.Transactions.cs para representar las condiciones, commit y rollback del camino transaccional invocado; esto no constituye una revisión general del motor SQL compartido.
