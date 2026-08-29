# Exploración detallada — terminación desde Radicación

> **Estado:** referencia de diseño obligatoria para los prompts Backend y Frontend;
> no es un prompt de implementación ni convierte las condiciones legacy observadas en
> una matriz funcional aprobada.

## Propósito y resultado de la exploración

Este documento fija el comportamiento observado y la frontera de responsabilidades para terminar una actuación desde **Radicación / Documentos**. Es una referencia de diseño para FE-00 a FE-05 y para los prompts Backend 00 a 07; no es una especificación ejecutable ni autoriza que React replique reglas legacy.

La conclusión central es que el frontend parte de una sola identidad: `idEstadoRadicado`, que corresponde a `ra_rad_estados_modulo_radicacion.id_estado_radicado`. Con ella, el backend resuelve las capacidades autorizadas. El navegador las representa; no decide por su cuenta entre terminar, enviar a gestión o seleccionar un conector.

```text
idEstadoRadicado
      |
      v
GET política de terminación (backend decide)
      |
      +-- WorkflowManagedDestination  -> confirmación humana; destino resuelto en servidor
      +-- WorkflowConnectorSelection  -> preview de conectores; AppTable
      +-- CloseRadication              -> cierre del registro; no es Workflow
```

## Alcance y exclusiones

Dentro del alcance:

- La composición inicial en `RadicacionPostRegistroPage -> CapDocument`.
- La consulta declarativa de política por estado de radicación.
- Los dos flujos que terminan una tarea Workflow: destino gestionado y selección de conector.
- El cierre de radicación como tercer caso explícitamente separado.
- La integración de conectores planos exclusivamente mediante `AppTable`.

Fuera del alcance:

- Copiar clases VB, ejecutar WebForms o invocar endpoints legacy como fallback.
- Evaluar `util_tipo_modulo_envio`, `requiere_respuesta`, plantilla, trámite o destinatario en React.
- Elegir o exponer usuario, grupo, actividad, ruta, permisos, SQL, alias o tokens técnicos.
- Usar `AppTreeTable` en la capacidad de terminación. Puede existir en el workbench documental por otra razón, pero no es dependencia ni renderer de este flujo.

## Evidencia de identidad y origen de la decisión

| Hecho verificado | Fuente legacy | Implicación para el nuevo frontend |
| --- | --- | --- |
| El estado de radicación contiene plantilla, radicado y tarea Workflow asociados. | `radicador/Class_estados_modulo_radicacion.vb`, `Solicita_datos_estructura_estado_radicado` (aprox. línea 1066). | La entrada correcta es `idEstadoRadicado`; no usar `idRadicado` ni `idTareaWorkflow` como sustitutos. |
| El estado mantiene `system_plantilla_radicado_id_Plantilla`, `id_radicado` e `id_tarea_workflow`. | Misma consulta a `ra_rad_estados_modulo_radicacion`. | El servidor puede encadenar de manera confiable los datos necesarios; el cliente no debe reconstruirlos. |
| La plantilla permite resolver el tipo documental. | `radicador/Class_system_plantilla_radicado.vb` y `Class_plantillas_radicacion.vb`. | La relación plantilla/tipo documental se resuelve sólo en backend con consultas parametrizadas y metadatos confiables. |
| El tipo documental provee el módulo de envío y si requiere respuesta. | `radicador/Class_tipo_doc_entrante.vb`, consultas próximas a las líneas 481 y 609. | React no recibe ni calcula estos campos; recibe el modo de la política ya resuelto. |
| El autoenvío legacy obtiene destinatario desde la plantilla y lo mapea a usuario/grupo/actividad Workflow. | `workflow/ClassWorkflow.vb` (aprox. 2710–2871), `Gestion/Classgestionrespuesta.vb` (aprox. 6780) y `Class_Listado_Actividades_workflow.vb`. | El destino gestionado no es un selector de usuarios. La UI sólo confirma la intención; el backend recalcula y valida el destino. |
| Terminar el radicado actualiza el estado de Radicación, sin terminar una tarea Workflow. | `radicador/WebFormRadicacionEntrante.aspx.vb` (aprox. 2391). | `CloseRadication` tiene caso de uso y comando propios; nunca llama a `POST /api/workflow/tareas/{idTarea}/terminaciones`. |

### Por qué `idEstadoRadicado` es el parámetro correcto

En la aplicación React ya existe el camino de contexto de ese identificador:

```text
Ruta Documentos(idEstadoRadicado)
  -> RadicacionPostRegistroPage
    -> RadicacionDocumentosContext
      -> CapDocument
        -> RadicationCompletionPolicyPanel
          -> GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

`CapDocument` obtiene `idEstadoRadicado` desde `useRadicacionDocumentalContext()`. Aunque `RadicacionDocumentosPanel` declara una prop homónima, aún no la consume para esta capacidad. El panel de política debe ser una región independiente en `CapDocument`; no debe insertarse en el árbol/listado de documentos ni alterar el workbench existente.

No son parámetros válidos para la política:

| Valor disponible | Por qué no se usa como parámetro de política |
| --- | --- |
| `idRadicado` | Puede identificar el registro lógico, pero no determina la fila de estado, la tarea asociada ni la política vigente. |
| `idTareaWorkflow` | Es un dato derivado de la fila de estado. No cubre el cierre que no es Workflow y permitiría saltar el contexto de Radicación. |
| Parámetro de URL, nombre de trámite o fila seleccionada | No tienen la semántica ni la autoridad del estado de radicación. |

## Política de decisión que debe quedar aprobada en backend

El backend resuelve la plantilla y su tipo documental asociado, y aplica la regla heredada sin trasladarla al navegador:

| Condición interna de servidor | `mode` expuesto | Intención visible | Naturaleza |
| --- | --- | --- | --- |
| `util_tipo_modulo_envio = 2` y política gestionada aprobada, con actividad, instancia y permisos válidos | `WorkflowManagedDestination` | Enviar a gestión | Terminación Workflow solicitada por una persona; destino resuelto por servidor. |
| `util_tipo_modulo_envio = 2` y política de conectores aprobada, con actividad, instancia y permisos válidos | `WorkflowConnectorSelection` | Enviar a flujo | Terminación Workflow tras selección de conector autorizado. |
| `util_tipo_modulo_envio = 3` | `CloseRadication` | Terminar radicado | Cambio de estado del registro de Radicación, independiente de Workflow. |

`requiere_respuesta` es un requisito declarativo que puede participar en la política,
pero no constituye por sí solo una fuente suficiente para seleccionar el modo. La
evidencia de visibilidad legacy incluye además `TIPOACTIVIDADWF = ENLASE`, estado
abierto y permisos. `WorkflowManagedDestination` no significa
`TransitionKind.Automatico`: una persona inicia y confirma la acción, y el servidor
debe verificar de nuevo autorización, estado, respuesta requerida, destinatario,
mapeo de grupo/actividad, concurrencia e idempotencia. `CloseRadication` tampoco
equivale a `TransitionKind.Final`.

## Contrato de lectura: política de terminación

La única lectura que decide la presentación es:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Precondición del frontend: `idEstadoRadicado` debe ser un entero positivo. Si no lo es, el hook no consulta. La query key incluye únicamente la identidad necesaria, por ejemplo `['radicacion', 'completion-policy', idEstadoRadicado]`; no incluye tokens, datos de formulario ni destinos.

El contrato de alto nivel es `RadicationCompletionPolicy`. Sus campos relevantes para la UI son los siguientes:

| Campo | Uso permitido en React | Uso prohibido |
| --- | --- | --- |
| `policyVersion` | Conservarlo opacamente para el comando posterior. | Interpretarlo, persistirlo, usarlo como decisión local. |
| `mode` | Escoger una de las tres ramas de presentación validadas. | Inventar un modo de respaldo. |
| `action.key`, `action.label`, `requiresConfirmation`, `confirmationMessage` | Etiqueta, accesibilidad y confirmación de la acción autorizada. | Reemplazar la regla con un texto/botón hardcodeado. |
| `workflow.taskId` | Entregarlo a FE-01 sólo en la rama manual o conservarlo en la intención gestionada. | Derivarlo desde URL, estado local o documento. |
| `workflow.transitionsPreviewUri` | Referencia contractual si el backend la expone. | Componer una URI desde valores de UI. |
| `workflow.managedDestinationPreview.destinationLabel` | Mostrarlo sólo si el servidor lo considera seguro. | Mostrar usuario técnico, grupo, actividad, alias o ruta. |
| `workflow.managedDestinationPreview.previewToken` | Conservarlo opacamente para la intención posterior. | Registrar, serializar, interpretar o convertirlo en destino. |
| `nextAction.operation`, `commandUri` | Validar coherencia de la política y encaminar al caso de uso correspondiente. | Ejecutar una mutación desde FE-00 o construir rutas alternas. |

El normalizador debe rechazar una respuesta parcial, un modo desconocido, una combinación incoherente de `mode`/`action.key`/`nextAction.operation`, una tarea Workflow ausente cuando se necesita o una URI de acción ejecutable inválida. El resultado es un error funcional seguro, no un fallback que altere el comportamiento.

## Flujo 1: destino Workflow gestionado por servidor

Este flujo cubre el equivalente controlado del autoenvío legacy. La interfaz no lista personas ni conectores porque la selección del destino no pertenece al usuario.

```text
Usuario abre Documentos
        |
        v
CapDocument obtiene idEstadoRadicado del contexto
        |
        v
GET política de terminación
        |
        +-- mode = WorkflowManagedDestination
                |
                v
       Botón declarado por action.label
                |
                v
      AppModal de confirmación accesible
      - action.confirmationMessage seguro
      - destinationLabel opcional y seguro
      - cancelar / Escape / foco gestionado
                |
                +-- cancelar -> cerrar modal; no hay escritura
                |
                +-- confirmar -> emitir intención tipada
                                (tarea + policyVersion + previewToken opacos)
                                      |
                                      v
                         FE-02/FE-03 realiza el comando canónico
                                      |
                                      v
                         backend revalida y resuelve destino actual
                                      |
                                      v
                         invalida política y previews relacionados
```

### Comportamiento de interfaz

- La rama usa botón compartido y `AppModal`, no `AppTable` y nunca una fila automática simulada.
- El modal sólo presenta información autorizada por el servidor. Aceptar no revela ni solicita `idUsuario`, grupo, actividad, destinatario real, permisos o ruta.
- FE-00 es de lectura y preparación: al confirmar emite una intención tipada. La escritura vive en el corte que implementa la mutación canónica.
- Cancelar, pulsar Escape o cerrar el modal destruye la intención pendiente. Cambiar de `idEstadoRadicado`, invalidar o recargar la política también destruye confirmación y tokens locales obsoletos.

### Revalidación necesaria en el comando

La mutación no confía en el preview. Debe confirmar que la política y versión siguen vigentes, que la tarea existe y pertenece al estado, que el usuario está autorizado, que se cumplen los prerrequisitos de respuesta/aprobación, y que el destino que hoy resulte de la configuración sigue siendo válido. El frontend no reintenta automáticamente con otra idempotency key.

## Flujo 2: selección manual de conector Workflow

Este flujo permite que la persona elija una transición de las que el motor autorizó. Radicación sólo es el consumidor; el módulo reusable `src/modules/Workflow/Terminar/` conserva la consulta, estados, adaptador y tabla de conectores.

```text
Usuario abre Documentos
        |
        v
CapDocument -> GET política por idEstadoRadicado
        |
        +-- mode = WorkflowConnectorSelection
                |
                v
   FE-00 entrega sólo workflow.taskId autorizado a FE-01
                |
                v
GET /api/workflow/tareas/{idTarea}/transiciones
                |
                v
Normalizador + adaptador de filas seguras
                |
                v
AppTable (conectores planos permitidos)
  - clic de celda, cards o Enter: sólo onCellClicked
  - selección única
                |
                v
onConnectorSelect(ResolvedTransitionConnector)
                |
                v
FE-02 evalúa requisitos declarados y solicita confirmación
                |
                v
FE-03 envía terminación normal canónica
  idConector + tokenVersion + Idempotency-Key
                |
                v
Backend revalida conector, versión, permisos y concurrencia
                |
                v
Invalidar política y preview; refrescar sólo las queries pertinentes
```

### Contrato operativo de `AppTable`

Los conectores son planos, finitos y declarativos. FE-01 debe importar el componente compartido directamente y usar el contrato siguiente:

```tsx
<AppTable
  rows={rows}
  columns={columns}
  loading={isLoading}
  getRowId={(row) => row.id}
  rowSelection="single"
  suppressRowClickSelection={false}
  rowClickAffordance
  rowClickTooltip="Seleccionar transición"
  onCellClicked={({ row }) => selectConnector(row)}
/>
```

El adaptador crea `WorkflowTransitionTableRow` con `id: String(idConector)` y campos seguros exclusivamente para render. Mantiene un lookup inmutable `rowId -> ResolvedTransitionConnector` para que la selección recupere el objeto contractual. No usa índices como key ni expone IDs de actividad, rutas internas, alias, permisos o metadatos de enrutamiento.

`onCellClicked` es el único disparador semántico. Con `rowClickAffordance` cubre clic, cards y teclado Enter. Agregar `onRowClicked` para la misma acción duplicaría el disparo en algunos escenarios y queda prohibido. Antes de emitir, `selectConnector` valida `permitida === true`.

### Estados de esta rama

| Estado | Respuesta visible | No hacer |
| --- | --- | --- |
| `taskId` inválido | No consultar; mantener estable la región documental. | Construir una tarea desde otros valores. |
| Cargando preview | Pasar `loading` a `AppTable`. | Inventar conectores. |
| Lista vacía | Mensaje funcional fuera de la tabla: no hay transiciones disponibles. | Inferir finalización. |
| Error 403/404/500 | `UserMessage` sanitizado y `Code`/`requestId` para soporte; recarga explícita. | Mostrar payload crudo o reintentar silenciosamente. |
| Conector no permitido | No se emite selección ni comando. | Filtrar/forzar permiso del lado cliente. |

## Flujo 3: cerrar el registro de Radicación

No es uno de los dos flujos Workflow, pero debe existir de forma visible para evitar que se implemente erróneamente como transición.

```text
GET política por idEstadoRadicado
        |
        +-- mode = CloseRadication
                |
                v
Acción declarada: Terminar radicado
                |
                v
Caso de uso de Radicación (comando propio)
                |
                v
Actualiza estado de ra_rad_estados_modulo_radicacion
```

En esta rama FE-00 no monta FE-01, no obtiene preview, no construye `idConector` y no llama al endpoint de terminación de tarea Workflow. Mientras el comando específico no exista, la acción se muestra como estado funcional bloqueado; no se debe fabricar una mutación o redirigir a un flujo Workflow.

## Arquitectura propuesta y responsabilidades

```text
src/modules/radicacion/terminar/
  types/       contrato de política y modelo validado de presentación
  services/    GET de política mediante clienteApi
  hooks/       React Query y su invalidación de política
  adapters/    validación/normalización pura de la política
  components/  RadicationCompletionPolicyPanel y confirmación
        |
        | compone sólo cuando el modo lo ordena
        v
src/modules/Workflow/Terminar/
  types/ services/ hooks/ adapters/ components/
  index.ts      API pública de preview, selección y continuación
```

| Unidad | Es responsable de | No es responsable de |
| --- | --- | --- |
| `CapDocument` | Obtener el `idEstadoRadicado` ya presente en contexto y ubicar la región de política. | Calcular política, consultar conectores directamente o manejar el árbol documental. |
| `RadicationCompletionPolicyPanel` | Carga/error/validación de política, representación de las tres ramas y confirmación gestionada. | Terminar Workflow, cerrar Radicación, elegir destino técnico. |
| Módulo reusable Workflow/Terminar | Preview de conectores, adaptador, `AppTable`, selección y estados de la lista. | Conocer Radicación, rutas, contexto documental o cierre de radicado. |
| FE-02 / FE-03 | Requisitos, confirmación final y mutación Workflow bajo contrato. | Derivar política de tipo documental. |
| Caso de uso de Radicación | Mutación específica para `CloseRadication`. | Reutilizar arbitrariamente el comando Workflow. |
| Backend | Política, autorización, datos legacy, rutas, destino, validación final, concurrencia e idempotencia. | Confiar en que el navegador aplicó una regla. |

La dependencia sólo va de Radicación hacia la API pública de Workflow/Terminar; el módulo reusable no importa contextos, rutas, servicios, hooks, tipos ni componentes de Radicación.

## Ciclo de vida, caché y consistencia

```text
idEstadoRadicado cambia
  -> desechar modal, intención, previewToken y selección anterior
  -> consultar política para la nueva identidad válida
  -> si es manual, crear/usar query preview por su taskId autorizado

mutación confirmada con éxito
  -> invalidar query de política por idEstadoRadicado
  -> invalidar preview de tarea Workflow que corresponda
  -> invalidar/actualizar sólo contexto y queries documentales afectadas
  -> no recargar la página, no remount global, no cambiar React key como refresh
```

La política y el preview son fotografías de lectura. `policyVersion` y `tokenVersion` permiten al servidor detectar que una de ellas quedó obsoleta. El frontend no transforma una versión ni hace reintentos automáticos de una transición con una idempotency key nueva: ante conflicto o error muestra el mensaje seguro y solicita una nueva acción del usuario si aplica.

## Seguridad, privacidad y antirregresión

- Toda respuesta se normaliza contra el contrato. Valores desconocidos y respuestas parciales bloquean acciones.
- Sólo se presenta `UserMessage` sanitizado. `Code` y `requestId` se conservan para soporte bajo las convenciones de la aplicación, sin exponer payload, SQL, tokens o datos documentales.
- Los valores opacos (`policyVersion`, `tokenVersion`, `previewToken`) no se guardan en URL, localStorage, logs ni telemetría no autorizada.
- `clienteApi` es la única frontera HTTP. No se usa Axios directo en componentes ni se modifica `Clienteaxios.ts` para este flujo.
- No hay botones fijos operativos, reglas locales, mocks operativos ni fallback legacy. Si el contrato falta o es inválido, la acción se bloquea explícitamente.
- La interfaz debe comunicar carga, vacío, error y deshabilitación a teclado y lectores de pantalla. El modal debe restaurar foco y permitir Escape/cancelación según el componente compartido.

## Matriz de pruebas que debe conservarse

| Capa | Casos esenciales |
| --- | --- |
| Service/hook de política | Ruta con `idEstadoRadicado`, no consulta con valor inválido, `AppResponses`, error seguro y query key sin secretos. |
| Normalizador de política | Tres combinaciones válidas; rechaza modo, operación, workflow o URI incoherentes. |
| Destino gestionado | Modal seguro, cancelación/Escape/foco, emite intención y no crea destino ni mutación desde FE-00. |
| Selección manual | Recibe la tarea autorizada, usa sólo `AppTable`, un único `onCellClicked`, no emite conector no permitido y no usa `AppTreeTable`. |
| Cierre de Radicación | No monta FE-01, no genera `idConector` y bloquea explícitamente mientras no exista comando propio. |
| Consistencia | Cambio de estado de radicación, refetch o invalidación descartan selección, tokens y modal anteriores. |
| Integración | `CapDocument` propaga `idEstadoRadicado` desde su contexto sin modificar la ruta, el workbench de documentos ni sus reglas de disponibilidad. |
| Validación técnica | Vitest/Testing Library focal, lint aplicable y build/`tsc`; reportar resultados reales y limitaciones. |

## Decisiones abiertas que requieren contrato antes de implementar escritura

1. El comando exacto y los campos de la mutación para `WorkflowManagedDestination` deben quedar alineados con el contrato canónico de terminación. El cliente no debe sustituir ese vacío enviando usuario, actividad o un destino fabricado.
2. El caso de uso, endpoint, permisos, confirmación e invalidaciones del comando `CloseRadication` requieren un prompt/contrato específico de Radicación.
3. Debe definirse la relación exacta entre `previewToken` de política y los valores que exige el comando de terminación, sin revelar su semántica ni permitir que el cliente lo interprete.
4. Si la política autoriza más de una variante futura, el backend debe expresarla contractualmente; React no añade ramas basadas en campos legacy.

## Criterio de cierre de diseño

El diseño está listo para implementación cuando Backend Prompt 00 exponga la política tipada y validada, FE-00 consuma sólo `idEstadoRadicado`, FE-01 reciba únicamente una tarea autorizada y los comandos de escritura definan de forma explícita sus contratos e invalidaciones. Hasta entonces, la UI puede representar de manera segura los estados de lectura, pero no inventar ni ejecutar operaciones.

