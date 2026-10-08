# Prompt FE-RT-01 — Política de terminación y acciones Workflow en Radicación Entrante

## Rol

Actúa como arquitecto frontend y desarrollador senior React/TypeScript de
`DocuArchiCore.react`. Implementa en Radicación Entrante el consumo declarativo de la
política de terminación y sus dos recorridos Workflow: selección de conector por
ruta/flujo y envío a gestión con destino calculado por el servidor.

Antes de modificar código, inspecciona completamente las convenciones reales del
repositorio para React Query, `clienteApi`, `AppResponses<T>`, manejo de errores,
modales, botones, accesibilidad, pruebas y composición de `CapDocument`. No copies
WebForms, no uses endpoints legacy y no reconstruyas reglas de negocio en React.

## Dependencias y gates obligatorios

No iniciar la integración ejecutable ni crear mocks contractuales mientras no estén
disponibles y verificados estos contratos backend:

1. `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion` accesible desde
   el mismo host/API pública consumida por React.
2. Prompt Backend 12 aplicado: preview y ejecución manual resuelven conectores con las
   mismas reglas y sin límite artificial de dos conectores.
3. Prompt Backend 13 aplicado: `IWorkflowTerminationPolicyGateway` tiene una
   implementación real; no está registrado
   `UnavailableWorkflowTerminationPolicyGateway`.
4. Prompt Backend 14 aplicado: `WorkflowManagedDestination` produce un preview real y
   el POST canónico puede ejecutarlo sin conector.
5. `tokenVersion` tiene el mismo tipo y significado en política, preview y ejecución.
6. `GET /api/workflow/tareas/{idTarea}/transiciones` está disponible desde la API
   pública consumida por React.
7. `POST /api/workflow/tareas/{idTarea}/terminaciones` acepta tanto la forma manual
   como la forma gestionada acordadas.

Si falta cualquiera de estos contratos, fallar cerrado y documentar el bloqueo. No
crear endpoints alternos, adaptadores temporales, datos estáticos, tokens simulados ni
fallback al sistema antiguo.

## Objetivo

Al abrir la vista documental posterior al registro de un radicado, consultar su
política de terminación usando exclusivamente `idEstadoRadicado` y presentar una sola
acción coherente con la respuesta autoritativa del backend:

```text
GET política de terminación
  |
  +-- WorkflowConnectorSelection
  |     -> mostrar action.label
  |     -> consultar workflow.transitionsPreviewUri
  |     -> mostrar todos los conectores autorizados
  |     -> seleccionar y confirmar
  |     -> POST manual con idConector + tokenVersion
  |
  +-- WorkflowManagedDestination
  |     -> mostrar action.label
  |     -> presentar managedDestinationPreview.destinationLabel
  |     -> confirmar explícitamente
  |     -> POST gestionado con policyVersion + tokenVersion
  |        + managedDestinationPreviewToken
  |
  +-- CloseRadication
  |     -> reconocer el modo y mostrar únicamente la acción contractual
  |     -> no ejecutar hasta que exista commandUri backend ejecutable
  |
  +-- error, modo desconocido o contrato incompleto
        -> no mostrar acción ejecutable
```

React presenta y ejecuta la intención declarada. No consulta
`util_tipo_modulo_envio`, `requiere_respuesta`, plantilla, respuesta, aprobaciones,
grupo, ruta o actividad para decidir el modo.

## Evidencia actual que debe revisarse

### Backend

```text
D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchi.Api/
  Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs
  Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.DTOs/
  DTOs/Radicacion/Terminar/RadicationCompletionPolicyDtos.cs
  DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs
  DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs
  Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs
  Service/Workflow/Terminar/CompleteWorkflowTaskService.cs
```

### Frontend

```text
D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/
  pages/RadicacionPostRegistroPage.tsx
  components/CapDocument.tsx
  context/RadicacionDocumentosContext.tsx
  context/radicacionDocumentosContextValue.ts
  hooks/useRadicacionDocumentalContext.ts
  hooks/useRadicacionDocumentosContext.ts
  types/radicacionDocumental.types.ts
  types/radicacionDocumentos.types.ts

D:/imagenesda/React/DocuArchiCore.react/src/modules/Workflow/
D:/imagenesda/React/DocuArchiCore.react/src/api/Clienteaxios.ts
```

Confirmar expresamente que `RadicacionDocumentalState` ya conserva
`idEstadoRadicado` e `idTareaWorkflow`. El identificador principal de esta consulta es
`idEstadoRadicado`; `idTareaWorkflow` sólo funciona como guardia adicional para modos
Workflow.

## Punto de integración obligatorio

Integrar la acción de terminación en la experiencia posterior al registro:

```text
RadicacionPostRegistroPage
  -> RadicacionDocumentosProvider
  -> CapDocument
  -> región/acción de terminación declarativa
```

No agregar esta acción a `RadicacionFormFooter.tsx`: ese componente pertenece al
formulario previo a la creación del radicado y contiene la acción `Radicar`. Tampoco
acoplar la política al digitalizador, al visor PDF, al gabinete o a la tabla de
documentos.

La composición visual puede ubicarse en la barra superior de `CapDocument` o en un
componente hijo especializado, respetando el diseño actual. La lógica HTTP, los tipos,
las queries y las mutaciones deben permanecer fuera del componente de presentación.

## Arquitectura frontend esperada

Crear una capacidad separada por responsabilidades, ajustando nombres y casing a las
convenciones reales, por ejemplo:

```text
src/modules/radicacion/terminarTarea/
  types/
    radicationCompletionPolicy.types.ts
  services/
    radicationCompletionPolicy.service.ts
  hooks/
    useRadicationCompletionPolicy.ts
    useCompleteRadicationWorkflowTask.ts
  policies/
    radicationCompletionActionPolicy.ts
  components/
    RadicationCompletionAction.tsx
    WorkflowConnectorSelectionPanel.tsx
    ManagedDestinationConfirmationModal.tsx
  index.ts
```

Si ya existe `src/modules/Workflow/Terminar/`, reutilizar sus contratos, services,
hooks y componentes genéricos de preview/terminación. Radicación debe aportar solamente
el adaptador de política y la composición visual. No duplicar un segundo cliente de
Workflow ni introducir una dependencia de Radicación dentro del módulo reutilizable de
Workflow.

Separación mínima:

- `service`: conoce rutas HTTP y `clienteApi`.
- `hook/query`: conoce ciclo remoto, query keys, invalidación y cancelación.
- `policy` pura: valida exhaustivamente el discriminador y produce un estado visual.
- `component`: presenta exclusivamente el estado ya resuelto.
- `CapDocument`: integra la capacidad mediante su API pública, sin contener el switch
  completo ni llamadas HTTP directas.

## Contrato TypeScript de política

Modelar el contrato como unión discriminada, sin convertir `mode` en un `string`
abierto que habilite acciones por defecto:

```ts
type RadicationCompletionMode =
  | "WorkflowConnectorSelection"
  | "WorkflowManagedDestination"
  | "CloseRadication";

type RadicationCompletionAction = {
  key: string;
  label: string;
  requiresConfirmation: boolean;
  confirmationMessage?: string | null;
};
```

Cada variante exige sus campos contractuales:

```text
WorkflowConnectorSelection
  -> policyVersion
  -> action
  -> workflow.taskId positivo
  -> workflow.transitionsPreviewUri relativa y allowlisted

WorkflowManagedDestination
  -> policyVersion
  -> action
  -> workflow.taskId positivo
  -> workflow.tokenVersion canónico
  -> workflow.managedDestinationPreview.destinationLabel
  -> workflow.managedDestinationPreview.previewToken opaco
  -> nextAction.operation = CompleteWorkflowTask
  -> nextAction.commandUri relativa y allowlisted

CloseRadication
  -> policyVersion
  -> action
  -> nextAction.operation = CloseRadication
  -> commandUri obligatoria antes de permitir ejecución
```

No tolerar silenciosamente campos críticos ausentes. Un contrato incompleto se mapea a
un estado no ejecutable y muestra un mensaje funcional seguro. No completar valores con
`idTareaWorkflow` local, rutas conocidas o constantes.

## Consulta de política

Crear un servicio que invoque exclusivamente:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Requisitos:

1. Usar `clienteApi`; no crear Axios/fetch paralelo.
2. Validar `idEstadoRadicado > 0` antes de consultar.
3. Usar una query key estable que incluya `idEstadoRadicado`.
4. Cancelar o descartar datos anteriores cuando cambia el radicado.
5. No conservar tokens de una política anterior.
6. No usar `idTareaWorkflow` como identidad del endpoint.
7. No derivar `mode` desde propiedades locales del radicado.
8. No consultar automáticamente preview de conectores hasta que la política válida
   retorne `WorkflowConnectorSelection`.

Estados mínimos:

```text
sin idEstadoRadicado  -> no consultar y no mostrar acción
loading               -> acción no disponible; indicador accesible
success válido        -> una única acción según mode
error                 -> sin acción ejecutable + UserMessage seguro + reintento
modo desconocido      -> sin acción ejecutable
contrato incompleto   -> sin acción ejecutable
```

## Regla autoritativa para mostrar botones

La UI no debe combinar condiciones para inventar el botón. El orden correcto es:

1. Debe existir una política exitosa y estructuralmente válida.
2. `policy.mode` determina el único recorrido visible.
3. `policy.action.label` determina el texto visible del botón.
4. Para modos Workflow, `policy.workflow.taskId` debe ser positivo.
5. `idTareaWorkflow` local es una guardia defensiva: si es nulo/no positivo o contradice
   `policy.workflow.taskId`, ocultar/deshabilitar la acción, invalidar la política y
   solicitar recarga. Nunca corregir la respuesta localmente.
6. `CloseRadication` no depende de `idTareaWorkflow`; nunca ocultarlo sólo porque la
   tarea sea nula.
7. Sólo puede existir una acción principal de terminación a la vez.

No codificar localmente los textos `Enviar a gestión`, `Enviar por ruta`, `Enviar a
flujo` o `Terminar radicado` como criterio de decisión. Pueden existir como fallback
puramente accesible únicamente si el contrato formal lo autoriza; la acción no se
habilita sin `action.label` válido.

## Recorrido `WorkflowConnectorSelection`

Cuando la política retorna este modo:

1. Mostrar solamente el botón descrito por `policy.action`.
2. Al activarlo, consultar `workflow.transitionsPreviewUri` mediante el service/hook
   reutilizable de Workflow.
3. Validar que la URI sea relativa, comience por `/api/` y corresponda al `taskId`
   contractual. No ejecutar esquemas, hosts ni rutas arbitrarias recibidas del servidor.
4. Presentar todos los conectores autorizados; no truncar a dos, no escoger el primero
   automáticamente y no ordenar de manera que cambie la prioridad contractual.
5. Diferenciar Ruta/Flujo únicamente con el dato seguro devuelto por el preview
   (`connectorSource` o equivalente). No inferirlo con `idRutaWorkflow` local.
6. Conservar el `tokenVersion` exacto del preview sin interpretarlo ni recalcularlo.
7. Exigir selección explícita de un conector permitido.
8. Confirmar la intención cuando el contrato lo requiera.
9. Ejecutar el POST canónico con body manual:

```json
{
  "tokenVersion": 123,
  "idConector": 456
}
```

Usar el tipo real aprobado para `tokenVersion`; el ejemplo numérico no autoriza una
conversión si el contrato final define otro tipo.

No enviar usuario, grupo, actividad, ruta, flujo, alias, respuesta, plantilla ni destino.

## Recorrido `WorkflowManagedDestination`

Cuando la política retorna este modo:

1. No consultar el endpoint de conectores.
2. Mostrar el botón descrito por `policy.action`.
3. Al activarlo, presentar un modal de confirmación con:
   - `action.confirmationMessage`;
   - `managedDestinationPreview.destinationLabel`;
   - advertencia accesible de que el servidor volverá a validar el destino.
4. Tratar `destinationLabel` sólo como texto visible; nunca extraer IDs, usuario,
   actividad o grupo desde la etiqueta.
5. Al confirmar, ejecutar `nextAction.commandUri` con body gestionado:

```json
{
  "tokenVersion": 123,
  "policyVersion": "1.0",
  "managedDestinationPreviewToken": "opaque"
}
```

6. No incluir `idConector` ni campos de destino.
7. Si faltan `tokenVersion`, `policyVersion`, `previewToken`, `destinationLabel` o
   `commandUri`, no abrir una confirmación ejecutable.
8. Si cambia la política, el radicado o la tarea, cerrar el modal y descartar el token.

El frontend no determina el usuario destino. El backend ya lo resolvió mediante la
cadena aprobada:

```text
Remit_Dest_Interno_id_Remit_Dest_Int
  -> remit_dest_interno.Relacion_Workflow
  -> usuario_workflow.idU_suario
```

React no debe conocer, consultar ni reproducir esa cadena.

## Idempotencia, concurrencia y ejecución

Para cada intención confirmada:

1. Generar `Idempotency-Key` con `crypto.randomUUID()`.
2. Mantener la misma llave para un reintento explícito del mismo payload.
3. Crear una intención nueva y otra llave si cambia modo, tarea, conector, token o
   política.
4. Bloquear doble clic, `Enter` repetido y confirmaciones concurrentes mientras el POST
   está pendiente.
5. No realizar actualización optimista del estado del radicado o de la tarea.
6. Informar éxito sólo después de una respuesta exitosa del servidor.
7. Después del éxito, invalidar:
   - la política del `idEstadoRadicado`;
   - el preview de la tarea, si fue consultado;
   - la fuente autoritativa que alimenta `RadicacionDocumentalContext`.
8. Ante `409`, token vencido, política desactualizada, `404` o conflicto funcional,
   cerrar cualquier intención obsoleta, invalidar y volver a consultar la política.
9. No reenviar automáticamente con otra llave ni degradar de gestión a conector.

## Manejo de `CloseRadication`

Este prompt debe reconocer el modo para que no sea confundido con una acción Workflow.
Mientras el backend no entregue un `commandUri` ejecutable para `CloseRadication`:

- no llamar `/terminaciones`;
- no consultar preview de conectores;
- no inventar una ruta;
- presentar un estado no ejecutable controlado o mantener oculta la acción según el
  patrón UX aprobado.

Cuando exista el contrato completo, su ejecución debe implementarse en un corte
separado porque pertenece al dominio Radicación y no al comando Workflow.

## Errores y recuperación

Reutilizar los helpers reales del repositorio, incluidos
`getUserVisibleAppResponseMessage`, `getAppResponseErrorCode` y
`getAppResponseRequestId` cuando estén disponibles.

Comportamiento mínimo:

| Condición | Comportamiento |
|---|---|
| `401/403` | No mostrar acción ejecutable; presentar mensaje seguro. |
| `404` | Invalidar contexto/política y permitir recarga controlada. |
| `409` | Descartar intención, refrescar política y no asumir éxito. |
| Token/política vencidos | Cerrar modal/selección y consultar política nuevamente. |
| `422` | Mostrar la regla funcional devuelta; no corregirla localmente. |
| `503` | Conservar contexto visual seguro y permitir reintento explícito. |
| Error de red incierto después del POST | Reusar la misma idempotency key únicamente para el mismo payload. |
| Modo desconocido o DTO incompleto | Fallar cerrado y registrar diagnóstico sanitizado. |

No mostrar `error.message` técnico, stack trace, payload, token, alias, SQL, IDs internos
de destino ni contenido documental.

## Experiencia y accesibilidad

- Usar los componentes compartidos existentes para botón, modal, alerta, carga y lista.
- El botón principal debe tener nombre accesible derivado de `action.label`.
- Mover el foco al modal al abrirlo y devolverlo a la acción al cancelar/cerrar.
- Permitir `Escape` para cancelar cuando no hay mutación pendiente.
- No permitir cerrar accidentalmente una confirmación mientras el POST está pendiente.
- Los estados de carga y error deben anunciarse con roles accesibles.
- La selección de conectores debe funcionar con teclado y no depender sólo del color.
- Nunca mostrar simultáneamente el selector de conectores y el modal de gestión.

## Restricciones críticas

- No leer ni interpretar `util_tipo_modulo_envio` o `requiere_respuesta` en React.
- No decidir el modo usando nombres, IDs, `idRutaWorkflow` o presencia de respuesta.
- No usar únicamente `idTareaWorkflow` para mostrar botones.
- No ocultar `CloseRadication` por ausencia de tarea Workflow.
- No consultar conectores para `WorkflowManagedDestination`.
- No enviar destino autoritativo desde frontend.
- No crear un conector sintético para Enviar a gestión.
- No seleccionar automáticamente el único/primer conector.
- No limitar la lista a dos conectores.
- No usar `RadicacionFormFooter` como punto de integración.
- No llamar `clienteApi` desde componentes.
- No modificar `Clienteaxios.ts` ni crear otro cliente HTTP.
- No persistir preview tokens o idempotency keys en `localStorage`/`sessionStorage`.
- No agregar fallback WebForms, ASMX o Batch.
- No modificar la captura, digitalización, visor, gabinete o carga documental salvo la
  composición mínima necesaria en `CapDocument`.

## Pruebas obligatorias

### Contratos y servicio

1. El servicio construye exactamente el GET con `idEstadoRadicado` positivo.
2. No consulta con ID nulo, cero, negativo o no finito.
3. Normaliza correctamente `AppResponses<T>` sin perder `Code`, `UserMessage` ni
   `requestId`.
4. Rechaza `mode` desconocido y campos críticos ausentes.
5. Rechaza `transitionsPreviewUri` y `commandUri` absolutas, externas o no allowlisted.

### Query y estado

1. Query key estable por `idEstadoRadicado`.
2. Loading, éxito, vacío/error y reintento.
3. Cambio de radicado descarta política, preview, selección, modal y tokens anteriores.
4. No se consulta preview antes de recibir `WorkflowConnectorSelection` válido.
5. No se consulta preview para `WorkflowManagedDestination` ni `CloseRadication`.

### Visibilidad de acciones

1. `WorkflowConnectorSelection` muestra solamente `action.label` y abre preview.
2. `WorkflowManagedDestination` muestra solamente `action.label` y abre confirmación de
   destino.
3. Modo Workflow con `idTareaWorkflow` nulo/no positivo no queda ejecutable.
4. Contradicción entre tarea local y `workflow.taskId` falla cerrado y refresca.
5. `CloseRadication` no se oculta por tarea nula, pero no ejecuta sin `commandUri`.
6. Error o modo desconocido no deja botones residuales de una política anterior.

### Conectores

1. Renderiza cero, uno, dos y más de dos conectores sin truncarlos.
2. Sólo permite seleccionar conectores autorizados.
3. Conserva `tokenVersion` sin transformación.
4. No selecciona automáticamente un conector.
5. El POST manual contiene únicamente `idConector` y `tokenVersion`.

### Enviar a gestión

1. Presenta `destinationLabel` como texto, sin interpretarla.
2. Usa `confirmationMessage` contractual.
3. No consulta conectores.
4. El POST gestionado contiene únicamente `tokenVersion`, `policyVersion` y
   `managedDestinationPreviewToken`.
5. No envía usuario, grupo, actividad, ruta ni conector.
6. Política/token vencido cierra la intención y recarga la política.

### Idempotencia y concurrencia

1. Doble clic o `Enter` repetido produce un solo POST.
2. Reintento explícito del mismo payload conserva la misma llave.
3. Cambio de intención genera una llave nueva después de confirmación explícita.
4. No existe actualización optimista.
5. `409` invalida política y preview sin asumir éxito.

### Integración y regresión

1. `CapDocument` consume la capacidad mediante una API pública y no contiene llamadas
   HTTP directas.
2. `RadicacionFormFooter` permanece sin acciones de terminación.
3. Digitalización, visor, gabinete, rótulo y documentos conservan su comportamiento.
4. Módulo 2 con respuesta muestra gestión; módulo 2 sin respuesta muestra selección de
   conector, siempre según la política devuelta.
5. Módulo 3 sin tarea no se degrada a Workflow.
6. Accesibilidad de foco, teclado, carga, error y confirmación.

## Verificación técnica

Ejecutar las pruebas focales creadas y las pruebas existentes de las áreas tocadas,
ajustando rutas a los nombres reales:

```powershell
npm test -- src/modules/radicacion/terminarTarea
npm test -- src/modules/radicacion/pages/RadicacionPostRegistroPage.spec.test.tsx
npm test -- src/modules/radicacion/components/CapDocument.spec.test.tsx
npm run build
```

Si el repositorio usa otro script para Vitest, TypeScript o lint, usar el script real
de `package.json`. Reportar comandos exactos, pruebas aprobadas/fallidas/omitidas y
limitaciones reproducibles. No desactivar pruebas, lint o type checking para obtener un
resultado verde.

## Documentación

Actualizar la documentación frontend canónica de Radicación/TerminarTarea y registrar:

- contrato y ejemplo de cada `mode`;
- tabla de visibilidad de acciones;
- query keys e invalidaciones;
- ciclo de preview y terminación;
- reglas de idempotencia;
- tratamiento de errores y concurrencia;
- diferencia entre gestión, conector y cierre de radicado;
- dependencias backend y gates de activación.

No crear documentación paralela si ya existe una sección canónica.

## Criterios de aceptación

- React consulta la política únicamente con `idEstadoRadicado`.
- `policy.mode` determina una sola acción visible y `action.label` determina su texto.
- `IdTareaWorkflow` es sólo una guardia adicional para modos Workflow.
- `WorkflowConnectorSelection` consulta el preview y muestra todos los conectores
  autorizados sin límite artificial.
- `WorkflowManagedDestination` no consulta conectores y confirma el destino presentado
  por el backend.
- El frontend no calcula ni envía usuario, grupo, actividad o ruta destino.
- Ambos recorridos usan el POST canónico con su forma de request correspondiente e
  `Idempotency-Key` estable.
- No hay actualizaciones optimistas ni fallback legacy.
- Conflictos y tokens vencidos fuerzan una nueva consulta de política.
- `CloseRadication` se reconoce como dominio distinto y no llama al comando Workflow.
- La integración vive en la experiencia posterior al registro y no en
  `RadicacionFormFooter`.
- Las pruebas focales y el build finalizan correctamente o se reportan bloqueos
  verificables.

## Fuera de alcance

- Implementar o corregir backend.
- Implementar el comando backend `CloseRadication`.
- Resolver usuario, grupo o actividad destino en React.
- Cambiar la matriz de módulos 2 y 3.
- Cambiar reglas de respuesta o aprobaciones.
- Crear conectores o configuraciones Workflow.
- Modificar el motor de digitalización/documentos.
- Migrar componentes no relacionados.
- Consumir servicios legacy.

## Entregable final

Entregar:

1. Lista de archivos modificados.
2. Contratos TypeScript implementados.
3. Evidencia de la matriz `mode -> acción`.
4. Evidencia de que gestión no consulta conectores.
5. Evidencia de preview completo sin límite artificial.
6. Requests exactos manual y gestionado, sin campos no autorizados.
7. Evidencia de idempotencia, bloqueo de doble envío e invalidaciones.
8. Pruebas ejecutadas y resultados.
9. Documentación actualizada.
10. Dependencias o riesgos residuales del backend.
