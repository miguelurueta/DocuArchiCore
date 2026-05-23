# PROMPT ARQUITECTÓNICO — Ticket 09 BE
# Crear API + Service: SolicitaEstructuraRespuestaIdTarea (ra_respuesta_radicado por ID_TAREA_WF)

Rol esperado:
Arquitecto de software senior backend (.NET, C#, ASP.NET Core, controllers, services, repositorios, Dapper, seguridad por claims, contratos).

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
OBJETIVO
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Exponer un endpoint API que permita consultar la estructura de respuesta asociada a una tarea de workflow, filtrando únicamente por `ID_TAREA_WF`, utilizando el repositorio `SolicitaEstructuraRespuestaIdTarea...` a través de un servicio intermedio.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CONTEXTO EXISTENTE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Patrón de Controller con claims + AppResponses<T>:
DocuArchi.Api/Controllers/Radicacion/Tramite/SolicitaEstructuraRutaWorkflowController.cs

Patrón de Controller con request/claims:
DocuArchi.Api/Controllers/WorkflowInboxGestion/WorkflowInboxController.cs

Patrón de Service:
MiApp.Services/Service/Workflow/RutaTrabajo/SolicitaEstructuraRutaWorkflowService.cs

Repositorio/modelo del ticket previo:
Docs/Architecture/GestionCorrespondencia/tuket-solicita-estructura-respuesta-id-trea.md

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
UBICACIÓN ESPERADA
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Controller:
DocuArchi.Api/Controllers/GestorDocumental/SolicitaEstructuraRespuestaIdTareaController.cs

Service:
MiApp.Services/Service/GestorDocumental/ServiceSolicitaEstructuraRespuesta.cs

Repositorio:
MiApp.Repository/Repositorio/GestionCorrespondencia/

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
RUTA OFICIAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Base controller:
[Route("api/gestor-documental")]

Acción:
GET /api/gestor-documental/solicita-estructura-respuesta-id-tarea?idTareaWf={ID_TAREA_WF}

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CONTRATO OFICIAL
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Parámetro:
- idTareaWf (querystring, requerido)

Response:
- AppResponses<List<RaRespuestaRadicado>>

REGLA:
- sin resultados → success = true, data = [], message = "Sin resultados"

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLAS DE SEGURIDAD / CLAIMS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar obligatoriamente:
- defaulalias

Usar:
- IClaimValidationService

Regla:
- si claim inválido o ausente, retornar BadRequest(validation.Response)

No validar usuarioid salvo requerimiento explícito del negocio.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLAS DE IMPLEMENTACIÓN — CONTROLLER
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

1. Inyectar:
   - IClaimValidationService
   - IServiceSolicitaEstructuraRespuesta

2. Validar claim defaulalias

3. Validar idTareaWf:
   - requerido
   - > 0

4. Invocar service:
   - SolicitaEstructuraRespuestaIdTareaAsync(idTareaWf, defaultDbAlias)

5. Si el resultado es inválido según el estándar actual del proyecto:
   - retornar BadRequest(result)

6. Si el resultado es exitoso:
   - retornar Ok(result)

REGLA:
- el controller no consulta repositorio directamente
- el controller no contiene lógica de negocio

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REGLAS DE IMPLEMENTACIÓN — SERVICE
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Nombre:
ServiceSolicitaEstructuraRespuesta

Interface:
IServiceSolicitaEstructuraRespuesta

Método:
Task<AppResponses<List<RaRespuestaRadicado>>> SolicitaEstructuraRespuestaIdTareaAsync(
    long idTareaWf,
    string defaultDbAlias
);

Reglas:

- encapsular en try/catch
- validar defensivamente defaultDbAlias
- llamar al repositorio correspondiente
- propagar message / errors según estándar
- no transformar a DTO adicional en esta fase
- no meter lógica de controller en el service

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
REPOSITORIO A UTILIZAR
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Interface:
ISolicitaEstructuraRespuestaIdTareaRepository

Método:
SolicitaEstructuraRespuestaIdTareaAsync(...)

Regla crítica:
- filtrar únicamente por ID_TAREA_WF

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
PRUEBAS OBLIGATORIAS
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Controller:
- defaulalias faltante → 400
- idTareaWf inválido → 400
- success con resultados → 200
- success sin resultados → 200 con success = true y data = []
- error controlado del service/repository → comportamiento consistente con el estándar actual

Service:
- defaultDbAlias inválido → error controlado
- success con lista
- success sin resultados → data = []
- excepción del repositorio → error controlado

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
ENTREGABLES
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- DocuArchi.Api/Controllers/GestorDocumental/SolicitaEstructuraRespuestaIdTareaController.cs
- MiApp.Services/Service/GestorDocumental/ServiceSolicitaEstructuraRespuesta.cs
- interface IServiceSolicitaEstructuraRespuesta
- registro en DI de service y repository
- pruebas relacionadas

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
CRITERIOS DE ACEPTACIÓN
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- existe endpoint GET oficial por ID_TAREA_WF
- usa claim defaulalias
- usa service intermedio
- usa repository existente
- response mantiene AppResponses<List<RaRespuestaRadicado>>
- sin resultados retorna data = []
- no se rompe el patrón arquitectónico actual

## FIX SCRUM-212 / SCRUM-213 - Sincronizacion ID_TAREA_WF por RADICADO

### Problema observado

- En algunos casos, `GET api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={long}` devolvia `data=[]`.
- La causa era inconsistencia en `ra_respuesta_radicado.ID_TAREA_WF` (`NULL` o `0`) aun existiendo relacion funcional por `RADICADO`.

### Flujo antes

1. Controller valida `defaulalias` e `idTareaWf`.
2. Service consulta repository por `ID_TAREA_WF`.
3. Si no hay filas, retorna `success=true`, `message="Sin resultados"`, `data=[]`.

### Flujo despues del FIX

1. Controller mantiene contrato y ruta (sin cambios).
2. Service ejecuta consulta primaria por `ID_TAREA_WF`.
3. Si hay datos, responde igual que antes.
4. Si no hay datos:
   - Resuelve radicado por tarea workflow usando `ISolicitaGabineteRadicadoWorkflowService`.
   - Si hay radicado valido, llama sincronizacion tecnica en repository.
   - Si update afecta filas, reconsulta por `ID_TAREA_WF`.
5. Si fallback no recupera relacion, se conserva respuesta vacia estandar.

### Reglas de decision

1. No se crea endpoint nuevo de update.
2. No se cambia contrato `AppResponses<List<RaRespuestaRadicado>>`.
3. Solo se sincronizan filas con `ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0`.
4. Reconsulta solo si `RowsAffected > 0`.
5. Si falla fallback/sync, no se rompe compatibilidad: se mantiene semantica de vacio controlado.

### SQL tecnico de sincronizacion

```sql
UPDATE ra_respuesta_radicado
SET ID_TAREA_WF = @idTareaWf
WHERE RADICADO = @radicado
  AND (ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0);
```
