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

Seguir el [orden canónico de implementación](../../../../Workflow/Terminar/Prompt/FrontEnd/README.md):
construir y probar FE-01…FE-04 como núcleo antes de componer sus capacidades disponibles
desde Radicación. Este prompt no vuelve a implementar preview, AppTable, preparación ni
comando manual. También incorpora el ítem 10 / FE-RT-10 mediante la sección de guardias
de este documento; no existe una dependencia adicional a un archivo FE-RT-10 separado.

Verificar los contratos backend por capacidad antes de habilitarla:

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

El GET de política es una precondición común. Para selección manual, verificar preview,
resolución de conectores y POST manual, con gates de Normal/Final según corresponda.
Para destino gestionado, verificar gateway real, preview gestionado y POST sin conector.
La ausencia de una capacidad bloquea ese recorrido, no autoriza sustituciones ni impide
probar otros modos disponibles. Para CloseRadication, reconocer la política y aplicar
las guardias aquí; la ejecución depende exclusivamente de FE-RT-13 y SCRUM-422.
Documentar capacidades bloqueadas sin declarar todo el flujo completado. No crear
endpoints alternos, adaptadores temporales, datos operativos estáticos, tokens simulados
ni fallback antiguo para eludir gates.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Consume contratos backend existentes sin modificarlos. Leer y aplicar
la [norma ERR-01…ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) para revisar
consumidores y evidencia backend. Conservar Code, UserMessage, RequestId, significado
de message y HTTP status; probar serialización compatible y presentación sanitizada.
Exigir evidencia backend de causa preservada, correlación y diagnóstico en Production,
sin declararla demostrada por build o prompt-review. Reportar brechas al ticket backend
responsable; no ampliar este alcance para migrar APIs. Incluir norma, rutas de evidencia
y commits revisados en traspasos a repos hermanos.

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
  -> región documental consumidora del núcleo Workflow

Orquestador posterior al registro de Radicación
  -> política por idEstadoRadicado
  -> acción declarativa del modo vigente
  -> cierre independiente FE-RT-13 fuera de guardias exclusivas de Documentos
```

No agregar esta acción a `RadicacionFormFooter.tsx`: ese componente pertenece al
formulario previo a la creación del radicado y contiene la acción `Radicar`. Tampoco
acoplar la política al digitalizador, al visor PDF, al gabinete o a la tabla de
documentos.

La composición visual puede ubicarse en la barra superior de `CapDocument` o en un
componente hijo especializado, respetando el diseño actual. La lógica HTTP, los tipos,
las queries y las mutaciones deben permanecer fuera del componente de presentación.

Para el cierre independiente, usar el orquestador accesible que determine FE-RT-13 si
las guardias de Documentos impiden montar esa barra. No debilitar las guardias de
digitalización/visor para hacer visible una acción de Radicación.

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

Reutilizar el núcleo construido en FE-01…FE-04 bajo `src/modules/Workflow/Terminar/`
o su ruta real comprobada: contratos, services, hooks y componentes de preview/terminación.
Si falta una capacidad, registrar el corte pendiente; no crear una copia en Radicación.
Radicación debe aportar solamente
el adaptador de política y la composición visual. No duplicar un segundo cliente de
Workflow ni introducir una dependencia de Radicación dentro del módulo reutilizable de
Workflow.

El preview de FE-01 es una capacidad de lectura independiente incluso de los comandos
Workflow FE-03/04. Radicación consulta su política, valida modo/identidad y decide cuándo
montarlo o activarlo; le entrega sólo tarea, activación y callbacks de su API pública.
No le pasa `idEstadoRadicado`, política, providers documentales ni navegación. Otros
consumidores pueden usar ese mismo núcleo sin consultar la política de Radicación.

Recibir una selección no ejecuta el POST: el adaptador conserva conector, tarea y token
del mismo preview para el paso de preparación/confirmación correspondiente. Al recibir
invalidación, limpiar la preparación anterior. No duplicar el parser ni enriquecer la
selección con tipo Normal/Final o reglas inferidas. El GET público inspeccionado no
expone esa clasificación ni evaluación detallada. Normal/Final lo resuelve backend al
ejecutar: FE-03 usa confirmación neutral y FE-04 presenta el resultado final. No bloquear
ese recorrido por ausencia de tipo en preview ni ampliar el GET sólo para reproducir
una decisión del servidor. Documentar por separado la evaluación de requisitos pendiente
de FE-02 y bloquear sólo los pasos que realmente dependan de ella.

Los nombres orientativos `useCompleteRadicationWorkflowTask` y
`WorkflowConnectorSelectionPanel` representan adaptadores/composición del núcleo, no
otro servicio POST ni otro selector. Para destino gestionado, extender de forma tipada
la capacidad de comando Workflow conforme al contrato real, sin conector sintético;
Radicación prepara la intención gestionada desde su política. Cada comando tiene un
único dueño de llave, payload y estado pending. Nunca reutilizar esa intención para
el comando CloseRadication.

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

### Ítem 10 / FE-RT-10 — Guardia sin tarea Workflow (incorporado)

Esta sección y sus pruebas satisfacen la dependencia de FE-RT-13 denominada FE-RT-10.
Evaluar política por `idEstadoRadicado` aunque la tarea sea nula, cero o inválida.
Aplicar la guardia de tarea sólo a modos Workflow: ID contractual positivo, identidad
local compatible y contratos del recorrido disponibles. CloseRadication no usa esa
guardia, incluso si existe una tarea positiva; sin FE-RT-13 o sin su contrato backend,
mantener el cierre no ejecutable, pero nunca convertirlo a Workflow.

Revisar guardias superiores de tabs, página y contexto documental. Un bloqueo de
gabinete/documentos no debe ocultar el cierre autorizado en el orquestador posterior al
registro. No consultar preview ni ejecutar Workflow para CloseRadication, ni consultar
conectores para destino gestionado. Durante carga, error, contradicción o cambio de
política, retirar la acción anterior y descartar selección/confirmación obsoletas.

Probar con el consumidor completo tareas null, cero, inválidas y positivas cruzadas
con los tres modos; probar ausencia de gabinete y cambio de modo durante confirmación.
Antes de FE-RT-13 verificar visibilidad/estado no ejecutable del cierre; después,
completar la prueba de acceso y ejecución exclusiva de `/cierre`.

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

1. Delegar en el núcleo Workflow la generación de `Idempotency-Key` con
   `crypto.randomUUID()` al confirmar; el adaptador no genera otra llave.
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

El consumidor sincroniza explícitamente el contexto mediante sus setters/limpieza
reales; invalidar una query no modifica por sí solo el `useState` de los providers.
Verificar la reconciliación y evitar rehidratar resultados obsoletos. El núcleo emite
el resultado tipado y no importa los contextos ni decide navegación de Radicación.

## Manejo de `CloseRadication`

Este prompt debe reconocer el modo para que no sea confundido con una acción Workflow.
Mientras el backend no entregue un `commandUri` ejecutable para `CloseRadication`:

- no llamar `/terminaciones`;
- no consultar preview de conectores;
- no inventar una ruta;
- presentar un estado no ejecutable controlado o mantener oculta la acción según el
  patrón UX aprobado.

Cuando exista el contrato completo, su ejecución debe implementarse en un corte
separado: [FE-RT-13](13-implementar-terminar-radicado-close-radication.md), porque
pertenece al dominio Radicación y no al comando Workflow. Tener commandUri sin ese
corte implementado y probado no habilita el POST. No confundirlo con un conector Final.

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
7. Evidencia del ítem 10 / FE-RT-10 incorporado: matriz de tareas null/cero/inválidas/
   positivas por modo, guardias superiores y ausencia de contexto documental.
8. Cambio de modo descarta selección/modal y no deja dos acciones ni requests cruzados.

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
- evidencia del ítem 10 incorporado y capacidades pendientes por modo/tipo;
- reutilización de FE-01…FE-04 y propietario único de cada intención Workflow.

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
