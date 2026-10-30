# Prompt FE-RT-02 — Corregir lectura del JSON de política de terminación en React

Fecha: 2026-10-29. Estado: prompt de corrección frontend, preparado para Jira. Asignar un SCRUM nuevo; este documento no acredita una implementación ejecutada.

## ROL Y REPOSITORIO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript. Implementa una corrección focal en:

```text
D:/imagenesda/React/DocuArchiCore.react
```

Inspecciona las instrucciones locales y las convenciones existentes de parsers, cliente Axios, React Query, errores, pruebas y documentación antes de editar. Reutiliza los componentes implementados; no reconstruyas los recorridos Workflow.

## PROBLEMA

La API responde HTTP 200 y una política válida en el servidor, pero el frontend la rechaza por diferencias entre los nombres de propiedades del JSON real y el contrato que presupone el parser.

Endpoint existente:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

El host `DocuArchi.Api`, en `Program.cs`, configura:

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = null);
```

En consecuencia, `AppResponses<T>` conserva `success`, `message`, `data`, `meta` y `errors` en minúscula, mientras los DTO internos conservan `Status`, `RequestId`, `ResponseVersion`, `Mode`, `Action`, `Workflow`, etc.

El parser actual exige exclusivamente camelCase:

```typescript
meta.status === "ok"
meta.responseVersion === "1.0"
data.mode
data.action
data.workflow
```

La primera validación falla porque `meta.status` es `undefined` cuando el servidor devuelve `meta.Status`. Se lanza `RadicationCompletionPolicyContractError` con el mensaje «No fue posible validar las acciones disponibles para este radicado». El servicio propaga ese error y la interfaz presenta «No se pudo consultar», aunque la respuesta de transporte sea exitosa.

Las pruebas actuales incluyen una expectativa explícita de rechazo de PascalCase y fixtures camelCase basados en documentación. Deben actualizarse para representar el contrato serializado real.

## EVIDENCIA Y LÍMITES DEL DIAGNÓSTICO

El log del controller para el estado 255 / usuario Gestión 141 registró HTTP 200, `Success=True`, modo `WorkflowManagedDestination` y presencia de tarea, versión, destinatario, preview token y URI del comando. `HasTransitionsPreviewUri=False` es esperado en ese modo; esa URI corresponde a selección manual de conectores.

La reproducción local serializó los DTO reales con la política de nombres del host y ejecutó el parser TypeScript actual: el JSON fue rechazado. Con los mismos datos sintéticos en camelCase fue aceptado. Esta reproducción no fue una captura HTTP de la petición del navegador ni una ejecución real de terminación.

Antes de implementar, contrastar el JSON real de Network o una respuesta HTTP de prueba del host. Conservar solo evidencia sanitizada: no guardar JWT, preview tokens reales, nombres de destinatarios ni datos documentales. No pegar el response completo en consola o en el ticket.

## OBJETIVO Y ALCANCE

Adaptar la frontera de lectura del frontend al JSON que entrega la API existente y mantener un modelo interno tipado en camelCase.

Incluye el parser de política, sus tipos/comentarios, fixtures y pruebas de parser, servicio, hook y componente afectadas. El servicio puede ajustarse mínimamente si resulta necesario para integrar el parser. Conservar sus firmas y comportamiento público cuando sea posible.

La normalización debe estar limitada a las propiedades conocidas de esta política. Preservar validaciones de identidad de tarea, tokens, modos, confirmación, URI y contexto. Conservar autenticación, cancelaciones y manejo de errores HTTP.

No incluye cambios en backend, `Program.cs`, DTOs C#, política de negocio, configuración global de Axios, creación de tareas, envío gestionado, resolución de conectores ni ejecución de `CloseRadication`.

## ANTECEDENTES Y RUTAS

Leer el [prompt FE-RT-01](01-politica-terminacion-y-acciones-workflow.md) como antecedente de la capacidad implementada. Las pruebas actuales identifican SCRUMCORE-437; localizar su documentación real y enlazarla desde el nuevo SCRUM. No incorporar esta corrección a la carpeta de aquella implementación.

Archivos frontend prioritarios, relativos al repositorio React:

```text
src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.ts
src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.test.ts
src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.types.ts
src/modules/radicacion/terminarTarea/tests/completion.fixture.ts
src/modules/radicacion/terminarTarea/services/radicationCompletionPolicy.service.ts
src/modules/radicacion/terminarTarea/services/radicationCompletionPolicy.service.test.ts
src/modules/radicacion/terminarTarea/hooks/useRadicationCompletionPolicy.ts
src/modules/radicacion/terminarTarea/hooks/useRadicationCompletionPolicy.test.tsx
src/modules/radicacion/terminarTarea/policies/radicationCompletionActionPolicy.ts
src/modules/radicacion/terminarTarea/policies/radicationCompletionActionPolicy.test.ts
src/modules/radicacion/terminarTarea/components/RadicationCompletionAction.tsx
src/modules/radicacion/terminarTarea/components/RadicationCompletionAction.test.tsx
src/modules/radicacion/terminarTarea/components/RadicationCompletionStatus.tsx
src/api/Clienteaxios.ts
src/shared/api/appResponseError.ts
```

Fuentes backend de contrato para inspección de solo lectura:

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/Program.cs
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/DTOs/Utilidades/AppResponses.cs
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs
D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
```

## EJEMPLO SINTÉTICO DEL CONTRATO REAL

Forma mínima relevante de una respuesta gestionada. Los valores son exclusivamente sintéticos; no usarlos como datos operativos ni tokens ejecutables. El host puede incluir campos adicionales o propiedades nulas.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "PolicyVersion": "1.0",
    "Mode": "WorkflowManagedDestination",
    "Action": {
      "Key": "send-to-management",
      "Label": "Enviar a gestión",
      "RequiresConfirmation": true,
      "ConfirmationMessage": "¿Confirma el envío a gestión?"
    },
    "Workflow": {
      "TaskId": "101",
      "TokenVersion": 501,
      "TransitionsPreviewUri": null,
      "ManagedDestinationPreview": {
        "DestinationLabel": "Equipo de prueba",
        "PreviewToken": "synthetic-preview"
      }
    },
    "NextAction": {
      "Operation": "CompleteWorkflowTask",
      "CommandUri": "/api/workflow/tareas/101/terminaciones"
    }
  },
  "meta": {
    "Status": "ok",
    "RequestId": "synthetic-request",
    "ResponseVersion": "1.0"
  },
  "errors": []
}
```

## CAMBIOS REQUERIDOS

### 1. Adaptación explícita del contrato

Mantener el envelope real (`success`, `message`, `data`, `meta`, `errors`) y adaptar únicamente las propiedades conocidas de sus objetos tipados:

| Objeto | Propiedades del servidor que deben leerse |
|---|---|
| `meta` | `Status`, `RequestId`, `ResponseVersion`. |
| `data` | `PolicyVersion`, `Mode`, `Action`, `Workflow`, `NextAction`. |
| `Action` | `Key`, `Label`, `RequiresConfirmation`, `ConfirmationMessage`. |
| `Workflow` | `TaskId`, `TokenVersion`, `TransitionsPreviewUri`, `ManagedDestinationPreview`. |
| `ManagedDestinationPreview` | `DestinationLabel`, `PreviewToken`. |
| `NextAction` | `Operation`, `CommandUri`. |

Conservar también la lectura de las variantes camelCase ya aceptadas, mediante correspondencias explícitas por propiedad, como compatibilidad del frontend. No cambiar los nombres del envelope a PascalCase sin evidencia de otro contrato.

No aplicar conversión recursiva universal de nombres ni modificar el interceptor global. No alterar valores, claves de contenido libre o metadata ajena a esta funcionalidad. Si aparecen ambas variantes de una misma propiedad en el mismo objeto, rechazar la ambigüedad en lugar de escoger una silenciosamente. Agregar pruebas para este caso.

El parser debe devolver el mismo modelo normalizado camelCase usado por los hooks/componentes, con los tipos y la inmutabilidad actuales. Actualizar los comentarios que afirman que el wire contractual es exclusivamente camelCase.

### 2. Conservar las validaciones estrictas

La adaptación de nombres no debe relajar el contenido:

- Mantener la validación de objeto y envelope de éxito, `Status/status = "ok"`, versión soportada, RequestId no vacío y ausencia de errores en un resultado exitoso.
- Seguir rechazando envelope incompleto, modo desconocido, versiones no soportadas y propiedades requeridas inválidas.
- `TaskId` del servidor es string decimal positivo. Conservar validación y conversión segura al número del modelo interno; no aceptar espacios, notación exponencial, IDs no positivos o fuera de `Number.MAX_SAFE_INTEGER`.
- `TokenVersion` del servidor es number entero positivo seguro. No convertir silenciosamente strings a números ni sustituir una versión ausente por un valor inventado.
- Conservar `RequiresConfirmation` booleano y las reglas vigentes del mensaje de confirmación. El envío gestionado requiere sus datos de confirmación, destinatario, preview token y URI del comando.
- En `WorkflowManagedDestination`, `TransitionsPreviewUri` ausente o null no es un error si están completos los campos de ese modo.
- En `WorkflowConnectorSelection`, exigir la URI de transiciones y conservar las validaciones existentes de ese recorrido.
- En `CloseRadication`, preservar el parsing y las restricciones de ejecución vigentes. Reconocer la respuesta no autoriza habilitar el cierre si el componente lo mantiene fuera de alcance.
- Preservar `evaluateRadicationCompletionAction`: tarea local positiva, coincidencia con la tarea de política y URI canónica correspondiente. No aceptar una URI incompatible para hacer aparecer el botón.

### 3. Mantener transporte, estado y seguridad

Conservar `loadRadicationCompletionPolicy`, `clienteApi`, ruta HTTP, validación del ID de estado, scope de sesión, `AbortSignal`, cancelaciones y rechazo de respuestas no exitosas. No asumir éxito por HTTP 200 sin validar el contrato funcional.

Mantener React Query, query key, invalidaciones y guardias contra respuestas obsoletas. Conservar el componente de error y su reintento para contratos realmente inválidos; la corrección debe hacer que una política válida llegue al modelo y no ocultar los errores.

No registrar la política completa, el preview token ni datos del destinatario. No inventar valores de política o metadata. La prueba de éxito debe mostrar el botón indicado por el servidor y su confirmación; no debe realizar automáticamente un POST de terminación.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Se corrige un consumidor del contrato existente sin modificar respuestas HTTP ni manejo de errores backend. Referencia normativa: [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md).

Conservar Code, UserMessage, RequestId, HTTP status y significado de message mediante los mecanismos compartidos existentes. La adaptación de nombres no debe transformar un 403/409/503 en éxito ni ocultar un fallo de contrato.

Mantener presentación y diagnóstico sanitizados; no registrar JWT, tokens, SQL, conexiones, contenido documental o datos personales. No capturar errores para devolver una política permisiva. No prometer Console ni correlación observable sin prueba del comportamiento correspondiente.

En la revisión arquitectónica del nuevo SCRUM declarar el alcance frontend y justificar `apiErrorReview.scope = not_applicable` respecto de cambios al contrato/manejo de errores del servidor. Adjuntar evidencia de compatibilidad del consumidor y sanitización de sus errores. Esa declaración no certifica cumplimiento backend ni autoriza omitir pruebas frontend. Si aparece una necesidad real de modificar el servidor, documentarla como alcance separado con la aplicabilidad ERR correspondiente.

## PRUEBAS OBLIGATORIAS

### Parser

1. Aceptar respuestas del contrato real PascalCase para los tres modos y obtener el modelo camelCase esperado.
2. Mantener compatibilidad con las respuestas camelCase que ya aceptaba el parser.
3. Rechazar propiedades duplicadas ambiguas PascalCase/camelCase en meta, data y objetos anidados; conservar las validaciones de tipos y obligatoriedad.
4. Gestionado con `TransitionsPreviewUri = null` o ausente debe aceptarse si sus demás campos son válidos.
5. Rechazar gestionado sin destinatario, preview token, URI del comando o mensaje de confirmación requerido.
6. Rechazar token string, cero, decimal, inseguro o ausente; rechazar TaskId inválido/no seguro.
7. Conservar rechazos de modo/versión desconocidos, falso éxito y errores presentes.
8. Mantener los objetos normalizados inmutables y sin modificación del payload original.

Sustituir la prueba que rechaza PascalCase por pruebas de lectura del contrato real. Mantener los casos negativos de contenido inválido. No eliminar aserciones para hacer pasar la suite.

### Servicio y componentes

1. Axios responde 200 con JSON equivalente al del servidor: el servicio retorna una política normalizada y el hook no entra en estado de error de contrato.
2. El componente muestra `Action.Label` y permite abrir la confirmación gestionada con tarea/contexto válidos, sin enviar automáticamente el POST.
3. Un contrato inválido sigue mostrando el mensaje de error y su reintento.
4. Una tarea local distinta, URI incompatible o sesión/contexto obsoletos siguen bloqueando la ejecución.
5. Errores HTTP 403/409/503 y cancelaciones conservan su comportamiento y diagnóstico sanitizado.
6. No aparecen tokens ni payload completo en logs o mensajes visibles de error.

Agregar fixtures sintéticos de los DTO serializados reales, identificados como tales. No depender únicamente de fixtures escritos según la documentación anterior ni convertir los fixtures existentes a un falso éxito.

## VERIFICACIÓN

Desde el repositorio React, verificar los comandos reales y ejecutar como mínimo las suites afectadas:

```powershell
npm.cmd test -- --run src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.test.ts src/modules/radicacion/terminarTarea/services/radicationCompletionPolicy.service.test.ts src/modules/radicacion/terminarTarea/hooks/useRadicationCompletionPolicy.test.tsx src/modules/radicacion/terminarTarea/policies/radicationCompletionActionPolicy.test.ts src/modules/radicacion/terminarTarea/components/RadicationCompletionAction.test.tsx
```

Ejecutar también el chequeo TypeScript y el build conforme al repositorio, y lint focal de los archivos cambiados. Registrar comandos exactos, resultados, omisiones y bloqueos. No atribuir a la corrección errores preexistentes sin revisar su origen ni modificar áreas ajenas para forzar el build.

Verificar en navegador, con datos de prueba autorizados, que el GET 200 válido deja de producir el error de contrato y presenta la acción. Para este ticket basta consultar y abrir la confirmación; no terminar tareas reales. Si no hay entorno disponible, registrar ese pendiente y distinguirlo de las pruebas automatizadas aprobadas.

## DOCUMENTACIÓN Y TRAZABILIDAD

Crear documentación propia del nuevo SCRUM dentro del área Radicación/Terminar del repositorio React, siguiendo su convención real. En el coordinador, si se registra evidencia adicional, usar una carpeta propia bajo `Docs/Radicacion/Terminar/Core/SCRUM-<nuevo>-react-contrato-json-politica/`.

Enlazar la documentación previa de SCRUMCORE-437 y FE-RT-01. Registrar causa, contrato serializado de referencia, normalización implementada, compatibilidad, archivos/commits, pruebas y limitaciones. No guardar los cambios o evidencias nuevos dentro de las carpetas de SCRUM anteriores.

El traspaso al repositorio React debe incluir este prompt, el [AGENTS del coordinador](../../../../../../AGENTS.md), la norma ERR, las rutas reales de evidencia y commits revisados. Las instrucciones del coordinador no se heredan automáticamente en el frontend; leer también sus instrucciones locales.

## CRITERIOS DE ACEPTACIÓN Y ENTREGABLE

- La respuesta JSON real de la política se convierte al modelo interno sin error por casing.
- Se mantienen compatibilidad camelCase, validaciones estrictas y rechazo de ambigüedades.
- Se conserva el bloqueo por tarea/URI/contexto y el tratamiento de errores genuinos.
- El modo gestionado válido acepta URI de transiciones nula y conserva confirmación explícita.
- No se modificaron backend, interceptor global, reglas de negocio ni otros endpoints.
- Pruebas, TypeScript y verificaciones focales ejecutadas con resultados trazables.
- Documentación del nuevo SCRUM separada y enlazada a los antecedentes.

Entregar archivos y commits modificados, ejemplo sintético antes/después, pruebas ejecutadas con conteos, evidencia de compatibilidad, verificación de navegador o limitación explícita y riesgos residuales. No declarar corregidos todos los recorridos de terminación por resolver el parsing de esta política.
