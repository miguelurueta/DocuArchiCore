> Corte historico de preparacion. La dependencia EMAIL-05 ya se implemento y publico mediante SCRUM-245. El estado vigente, pruebas reales y limites se documentan en Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/11-Cierre-Y-Trazabilidad.md.

# Revision de dependencias de SCRUM-242

Revision local: 2026-09-09. Estado actual: servicio y extension atomica implementados localmente; integracion real de EMAIL-05, MySQL y publicacion final pendientes.

## Avance posterior a la revision inicial

Tras la indicacion del usuario de continuar, se preparo IServicioColaCorreo como contrato compartido sin publicador de produccion, ServicioDespachoCorreo y fabrica determinista en MiApp.Services. Se implemento RegistrarDespachoAtomicoAsync con la extension IDapperCrudDispatchTransactionEngine para tres entidades, preservando el metodo legado. No se agrego infraestructura de broker ni codigo de Worker.

PartialSuccess se representa en meta.Status/Metadata del AppResponses existente. La huella se calcula sobre el contenido persistido canonizado; no requiere modificar DTOs ni tablas. El registro del servicio es optativo, deshabilitado por defecto, y falla DI si se habilita sin IServicioColaCorreo real. Estos cambios no significan que EMAIL-05 este implementado.

Pruebas: 42 aprobadas y 1 MySQL omitida por falta de Docker. Inventario E2E local sin cobertura especifica. Documentacion completa del alcance local y limites en Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/. La evidencia inicial siguiente explica las decisiones, no describe el estado final del codigo modificado.

## Evidencia observada antes de implementar

Las rutas de codigo siguientes son relativas a C:/imagenesda/GestorDocumental/.

| Dependencia | Evidencia local | Resultado |
|---|---|---|
| EMAIL-01 | MiApp.Models/Models/Email/ y MiApp.DTOs/DTOs/Email/ | Existen entidades, solicitud, respuesta y EmailQueueMessageV1. |
| EMAIL-02 | MiApp.Repository/Repositorio/Email/RepositorioCorreo.Transactions.cs:11 | RegistrarEnvioAtomicoAsync solo inserta Outbox e Idempotencia. No inserta RaEmailEstado. |
| Motor transaccional | MiApp.Repository/Repositorio/DataAccess/DapperCrudEngine.Transactions.cs:12 | InsertRelatedAtomicAsync recibe padre/hijo y confirma dos registros; no incorpora el tercer registro requerido. |
| EMAIL-05 / SCRUM-245 | Prompt arquitectonico compartido para el ticket SCRUM-245 | Aun no se ha ejecutado. Se conoce el contrato previsto de publicacion, pero no hay implementacion ni mecanismo de recuperacion disponible. SCRUM-242 queda preparado para consumirlo, pero no puede cerrar su integracion sin ese ticket. |
| Servicio previo | MiApp.Services/Service/Email/ServicioCorreo.cs | IServicioCorreo/ServicioCorreo registra envio e idempotencia. Preservar su contrato y consumidores. |
| Composicion | DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | Existe AddEmailDispatchEngine; extenderlo, sin duplicar registro ni renombrarlo arbitrariamente. |
| Respuesta | MiApp.DTOs/DTOs/Email/Core/RespuestaEnvioCorreoDto.cs | No declara PartialSuccess. Acordar representacion compatible en EMAIL-01 antes de modificar el contrato publico. |

## Bloqueos iniciales y condicion de salida

1. Extension atomica incluida localmente en la rama scrum-242-despacho-correo de MiApp.Repository. Falta ejecutar rollback/concurrencia contra MySQL real y publicar evidencia ligada al commit; el test no se sustituye por una simulacion del motor.
2. EMAIL-05 aun no tiene implementacion. El contrato propuesto permite preparar el servicio y pruebas unitarias con dobles de prueba, pero la integracion real, DI operativo y recuperacion permanecen pendientes. No crear un stub de produccion que devuelva exito ni incorporar Worker/DLQ en SCRUM-242.
3. Resuelto localmente sin modificar EMAIL-01: PartialSuccess en metadata y huella sobre el contenido canonico del Outbox. Revisar compatibilidad con consumidores antes de la exposicion API futura.
4. Reconciliar el plan de impacto: MiApp.Services y DocuArchi.Api requieren implementacion; el estado generado los marca traceability_only. No editar manualmente identidades, SHAs ni evidencia del estado inmutable para aparentar dependencias resueltas.

## Alcance confirmado

- Servicio en MiApp.Services/Service/Email/; repositorios reales como hermanos del coordinador, no carpetas nuevas dentro de DocuArchiCore.
- DI en DocuArchi.Api/Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs.
- No se requieren modelos/tablas nuevos en este ticket; reutilizar EMAIL-01/02. No inventar DDL.
- Documentacion futura en Docs/Email/Despacho/Core/SCRUM-242-servicio-despacho-correo/.
- Pruebas existentes de referencia: tests/EmailRepository.Tests/ServicioCorreoTests.cs y tests/TramiteDiasVencimiento.Tests/EmailContractsTests.cs.
- El contexto multirrepositorio generado contiene rutas antiguas de D:. Para esta revision se comprobo el codigo en C:/imagenesda/GestorDocumental/.
- Prevalecen las instrucciones especificas del ticket sobre reglas genericas antiguas: DI modular, archivos de interfaz indicados por el ticket y ausencia de endpoints nuevos.

## Validacion

Se inspeccionaron contratos y llamadas de persistencia y se busco la infraestructura de cola en codigo C# excluyendo bin/obj. No se implemento codigo funcional ni se ejecutaron pruebas nuevas del servicio. El PASS previo de build/Swagger corresponde al workspace existente; no acredita SCRUM-242.

## Aclaracion del prompt de EMAIL-05

El usuario confirma que EMAIL-05 no se ha ejecutado y aporta su alcance futuro. EMAIL-03 exige EMAIL-05 mientras EMAIL-05 enumera EMAIL-03 como implementado: existe un ciclo de planificacion. Propuesta de orden: fijar contrato compartido, preparar servicio contra ese contrato, implementar infraestrutura en EMAIL-05 y ejecutar integracion antes de aceptar el despacho completo. No declarar EMAIL-03 completado solo porque compilen pruebas con mocks.

Contrato previsto en MiApp.Services/Service/Email/Queue/IServicioColaCorreo.cs:

```csharp
using MiApp.DTOs.DTOs.Email.Queue;

namespace MiApp.Services.Service.Email.Queue;

public interface IServicioColaCorreo
{
    Task PublicarAsync(EmailQueueMessageV1 mensaje, CancellationToken ct);
}
```

Compatibilidad y precisiones pendientes para EMAIL-05:

- Reutilizar EmailQueueMessageV1 de EMAIL-01 en MiApp.DTOs/DTOs/Email/Queue/. No crear otro tipo homonimo en Services. IdEmailOutbox es long en el contrato existente; el int del prompt nuevo no debe reducirlo ni cambiar silenciosamente el contrato.
- El prompt no define un broker concreto y prohibe logica especifica del broker, pero exige publicacion real, conectividad, ACK/NACK y DLQ. Separar criterios de abstraccion de los de adaptador real; MessageBus no esta definido y EmailWorker pertenece a EMAIL-06, por lo que esos registros DI no son implementaciones disponibles.
- CorrelationId es trazabilidad y puede compartirse entre mensajes diferentes: no usarlo como clave unica de publicacion. No prometer ausencia absoluta de entregas duplicadas bajo semantica at-least-once.
- El Task de PublicarAsync debe completar solo al alcanzar la garantia de aceptacion acordada con el adaptador; errores/cancelacion deben propagarse. Un fallo puede dejar resultado incierto y no prueba que el broker no recibio el mensaje.
- ACK/NACK por MessageId requiere definir como el adaptador conserva el contexto de entrega; el contrato presentado no explicita ese contexto ni una operacion de recepcion.
- Retry/DLQ tras recibir un mensaje no recupera por si solo un Outbox cuyo publish nunca llego al broker. La recuperacion post-commit debe tener responsable y mecanismo explicitos en EMAIL-05/06.

El contrato aportado reduce la incertidumbre de la interfaz; no resuelve el bloqueo independiente de atomicidad de EMAIL-02 ni la representacion de PartialSuccess.
