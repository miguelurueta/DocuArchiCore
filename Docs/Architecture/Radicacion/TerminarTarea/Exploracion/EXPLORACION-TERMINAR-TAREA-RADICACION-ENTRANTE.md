# Exploración: terminar tarea desde Radicación Entrante

Fecha de revisión: 2026-10-07  
Última ampliación: 2026-10-29, diagnóstico de identidad y propietario de la tarea 968 (sección 15).

Estado: exploración técnica; no constituye una implementación  
Repositorios revisados:

- Legado: `D:/imagenesda/DocuachiNet/DocuArchiNet`
- Backend moderno: `D:/imagenesda/GestorDocumental/DocuArchiCore`
- Frontend moderno: `D:/imagenesda/React/DocuArchiCore.react`

## 1. Objetivo

Establecer la política funcional real de **Terminar tarea** en Radicación Entrante, contrastarla con el sistema legado y determinar qué existe y qué falta en backend y frontend.

La expresión “terminar tarea” no representa una sola operación. El legado contiene tres comportamientos funcionalmente diferentes:

1. Enviar a gestión.
2. Enviar por ruta o por flujo.
3. Terminar el radicado sin terminar una tarea Workflow.

## 2. Conclusión ejecutiva

La matriz funcional que debe conservarse es:

| Configuración del radicado | Modo moderno | Acción de usuario | Operación real |
|---|---|---|---|
| `util_tipo_modulo_envio = 2` y `requiere_respuesta = 1` | `WorkflowManagedDestination` | **Enviar a gestión** | Terminar la tarea Workflow usando un destino calculado por el servidor. |
| `util_tipo_modulo_envio = 2` y `requiere_respuesta != 1`, tarea basada en ruta | `WorkflowConnectorSelection` | **Enviar por ruta** | Mostrar actividades/conectores autorizados de ruta y terminar con la selección. |
| `util_tipo_modulo_envio = 2` y `requiere_respuesta != 1`, tarea basada en flujo | `WorkflowConnectorSelection` | **Enviar a flujo** | Mostrar conectores autorizados del flujo y terminar con la selección. |
| `util_tipo_modulo_envio = 3` | `CloseRadication` | **Terminar radicado** | Cambiar el estado del registro de Radicación; no terminar una tarea Workflow. |
| Cualquier otra combinación | Sin capacidad | Ninguna | Fallar cerrado; no inventar una operación alternativa. |

`Ruta` y `Flujo` no requieren dos modos distintos en la política de Radicación. Son variantes internas de `WorkflowConnectorSelection`, determinadas por el estado real de la tarea Workflow y devueltas explícitamente por el backend.

## 3. Regla crítica de `IdTareaWorkflow`

La regla correcta es:

> Si `IdTareaWorkflow` es `null`, cero o inválido, no se debe mostrar ni habilitar ninguna acción que termine una tarea Workflow.

Esto deshabilita:

- Enviar a gestión.
- Enviar por ruta.
- Enviar a flujo.

No obstante, **no deshabilita `CloseRadication`**. Un radicado de módulo 3 puede no tener tarea Workflow y aun así debe poder mostrar **Terminar radicado**, porque esa acción pertenece al dominio de Radicación.

El frontend tampoco debe confiar únicamente en la presencia de `IdTareaWorkflow`. La autorización final procede de la política calculada por el backend.

## 4. Evidencia del sistema legado

### 4.1 Decisión por tipo de módulo

La decisión visual se encuentra en:

`radicador/Class_ra_rad_estados_modulo_radicacion.vb`

- Líneas 1590-1765: comportamiento del módulo tipo 2.
- Líneas 1622-1641 y 1692-1717: respuesta obligatoria; activa la alternativa de envío a gestión.
- Líneas 1642-1671 y 1718-1764: respuesta no obligatoria; presenta la selección Workflow.
- Líneas 1767-1784: módulo tipo 3; presenta exclusivamente terminar radicado.

### 4.2 Enviar a gestión requiere confirmación

Aunque el legado usa el nombre `Auto_terminar`, la operación no es automática:

1. El usuario pulsa Enviar a gestión.
2. Se valida la tarea seleccionada.
3. El servidor calcula el destinatario.
4. Se presenta el destinatario al usuario.
5. El usuario confirma.
6. Se termina la tarea Workflow.

Evidencia:

- `radicador/WebFormRadicacionEntrante.aspx.vb`, desde la línea 1582.
- La confirmación termina llamando a `Terminar_Tarea_Workflow_Bacth`, alrededor de la línea 1664.
- La resolución del destino está en `workflow/ClassWorkflow.vb`, desde la línea 3997.

El destino se deriva aproximadamente así:

```text
Tarea Workflow
  -> radicado asociado
  -> plantilla del radicado
  -> usuario de gestión de la plantilla
  -> usuario Workflow relacionado
  -> grupo Workflow
  -> actividad destino del grupo
```

Por seguridad y consistencia, el frontend no debe enviar usuario, grupo, actividad destino ni alias como datos autoritativos. El backend debe resolverlos nuevamente al ejecutar el comando.

### 4.3 Enviar por ruta o por flujo

La separación real ocurre en:

`radicador/WebFormRadicacionEntrante.aspx.vb`, método `Button_tool_terminar_Click`, aproximadamente líneas 1720-1820.

Comportamiento:

- Si no existe tarea seleccionada, la operación finaliza sin habilitar terminación Workflow.
- Si la tarea tiene `Id_flujo_trabajo > 0`, establece el contexto `FLUJO` y consulta conectores del flujo.
- En caso contrario, establece el contexto `RUTA` y consulta actividades autorizadas para el grupo y actividad actuales.

Ejecución:

- Flujo: aproximadamente líneas 1919-1960.
- Ruta: aproximadamente líneas 2173-2212.
- Ambas terminan usando `Terminar_Tarea_Workflow_Bacth`.

Catálogos heredados:

- Ruta: `workflow/Class_grupos_workflow.vb`, aproximadamente líneas 134-240.
- Flujo: `workflow/Class_flujo_trabajo_workflow.vb`, aproximadamente líneas 920-1059.

### 4.4 Terminar radicado no termina Workflow

En módulo tipo 3, el legado actualiza:

```text
ra_rad_estados_modulo_radicacion.estado = 2
```

Evidencia:

`radicador/WebFormRadicacionEntrante.aspx.vb`, alrededor de la línea 2392.

No se llama a `Terminar_Tarea_Workflow_Bacth`. Por tanto, `CloseRadication` debe implementarse como un comando independiente de Radicación.

## 5. Estado del backend moderno

### 5.1 Política declarativa existente

Existe el endpoint:

```http
GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion
```

Componentes revisados:

- `DocuArchi.Api/Controllers/Radicacion/Terminar/RadicationCompletionPolicyController.cs`
- `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`

La matriz actual distingue correctamente:

- Módulo 2 con respuesta: `WorkflowManagedDestination`.
- Módulo 2 sin respuesta: `WorkflowConnectorSelection`.
- Módulo 3: `CloseRadication`.

También valida pertenencia y estado activo del registro de Radicación.

### 5.2 Bloqueante: gateway Workflow no operativo

La inyección de dependencias registra:

`UnavailableWorkflowTerminationPolicyGateway`

Este gateway devuelve una respuesta no disponible. En consecuencia, los casos de módulo 2 no pueden obtener una política ejecutable en producción, aunque existan pruebas con dobles o mocks.

Se requiere implementar y registrar un adaptador real de `IWorkflowTerminationPolicyGateway`.

### 5.3 Previsualización de conectores

Existe la consulta:

```http
GET /api/workflow/tareas/{idTarea}/transiciones
```

El servicio moderno ya diferencia internamente:

- Tarea con flujo: busca conectores de flujo.
- Tarea sin flujo: busca conectores de ruta.

Cada alternativa puede informar `ConnectorSource` con valor `Ruta` o `Flujo`. Existen pruebas unitarias para ambos casos.

Por tanto, el motor moderno sí contiene soporte para ruta y flujo en la previsualización. Lo que falta es cerrar el contrato y la integración de extremo a extremo.

### 5.4 Comando de terminación Workflow

Existe el comando canónico:

```http
POST /api/workflow/tareas/{idTarea}/terminaciones
Idempotency-Key: <uuid>
```

El comando contempla:

- `idConector` para selección manual.
- Un token de destino administrado para Enviar a gestión.
- Resolución de conectores de ruta y de flujo.

Sin embargo, se encontraron diferencias bloqueantes entre consulta y ejecución.

#### Incompatibilidad del token

- La previsualización produce un `tokenVersion` opaco de tipo `string`.
- El request del comando declara `tokenVersion` como `long`.

El token consultado no puede enviarse sin pérdida o transformación inválida al comando. Debe existir un único tipo y una única semántica compartida.

#### Diferencias al resolver conectores

La previsualización de ruta filtra por grupo, actividad origen, ruta y ruta destino. La resolución usada al ejecutar no reproduce exactamente esos filtros.

Además, la consulta de ejecución limita el resultado a dos registros. Esto puede provocar que una opción mostrada en la previsualización sea rechazada posteriormente sin que haya cambiado el estado del sistema.

La consulta y el comando deben reutilizar una resolución canónica o aplicar reglas exactamente equivalentes.

### 5.5 Falta el comando `CloseRadication`

La política puede devolver `CloseRadication`, pero no se identificó un endpoint ejecutable que materialice esa intención.

El comando requerido debe:

- Autorizar al usuario sobre el radicado.
- Actualizar condicionalmente `estado = 0` a `estado = 2`.
- Responder `409 Conflict` cuando el estado ya haya cambiado.
- Ser idempotente.
- Registrar auditoría.
- No invocar el comando de terminación Workflow.

### 5.6 Distribución entre proyectos API

La revisión inicial localizó la previsualización únicamente en el host raíz
`DocuArchiCore`. Ese hallazgo quedó superado: el commit `63ce869` publicó también
`WorkflowTransitionPreviewController` en `DocuArchi.Api`, junto a la política y el
POST de terminación.

`DocuArchi.Api` registra `IConsultarTransicionesDisponiblesService`, autenticación JWT
y autorización, y expone
`GET /api/workflow/tareas/{idTarea}/transiciones`. Por tanto, la distribución entre
hosts ya no es un bloqueante vigente. Debe conservarse como prueba de regresión que
política, preview y comando continúen alcanzables desde la API pública.

## 6. Estado de `TomarRadicadoPendiente`

El caso de uso debe distinguir el tipo de módulo usando la configuración canónica del backend.

| Tipo | Comportamiento requerido |
|---|---|
| Módulo 2 | Validar una tarea Workflow existente o crearla/asociarla antes de ofrecer terminación Workflow. |
| Módulo 3 | No crear tarea Workflow. Es válido responder `IdTareaWorkflow = null`. |
| Tipo desconocido | Fallar cerrado; no inferir módulo 2. |

El `IdTareaWorkflow` recibido desde el frontend no debe ser autoritativo. El backend debe resolver la relación persistida y aplicar la política del tipo de módulo.

La documentación anterior que exige siempre un identificador positivo de tarea para tomar un radicado es demasiado amplia: esa regla sólo es válida para el módulo 2.

## 7. Estado del frontend React

En `src/modules/Workflow` se encontró principalmente estructura inicial y documentación. No se encontró una implementación fuente que consuma integralmente:

- La política de terminación de Radicación.
- La previsualización de transiciones.
- El POST de terminación Workflow.
- Los modos `WorkflowManagedDestination`, `WorkflowConnectorSelection` y `CloseRadication`.
- `ConnectorSource`, `idConector` y `tokenVersion` como un flujo completo.

### 7.1 Tomar radicado

El modelo del frontend admite `idTareaWorkflow?: number | null` y transmite el valor asociado a la fila al caso de uso de tomar pendiente.

La activación del contexto documental no exige actualmente un identificador positivo de tarea. Esto permite que un módulo 3 con tarea nula abra el contexto documental si las demás banderas son válidas, lo cual es compatible con la política propuesta.

Debe verificarse el comportamiento posterior de los hooks que intentan cargar gabinete o contexto Workflow cuando no existe tarea, para evitar llamadas equivocadas en módulo 3.

### 7.2 Renderizado requerido

El frontend debe consultar la política por `idEstadoRadicado` y renderizar exclusivamente el modo devuelto:

```text
WorkflowManagedDestination
  -> mostrar “Enviar a gestión”
  -> presentar destinationLabel
  -> pedir confirmación
  -> ejecutar POST con managedDestinationPreviewToken

WorkflowConnectorSelection
  -> consultar transitionsPreviewUri
  -> mostrar únicamente conectores autorizados
  -> identificar Ruta/Flujo con información segura del backend
  -> ejecutar POST con idConector y tokenVersion

CloseRadication
  -> mostrar “Terminar radicado”
  -> confirmar
  -> ejecutar el comando independiente de Radicación
```

El frontend no debe interpretar directamente:

- `util_tipo_modulo_envio`.
- `requiere_respuesta`.
- Plantilla.
- Grupo Workflow.
- Actividad destino.
- Usuario destino.
- Ruta o flujo a partir de campos internos no contractuales.

## 8. Brechas de implementación

| Prioridad | Capa | Brecha | Consecuencia actual |
|---:|---|---|---|
| 1 | Backend | `TomarRadicadoPendiente` debe separar módulos 2 y 3. | Puede exigir o crear una tarea donde no corresponde. |
| 2 | Backend | Falta el gateway real de política Workflow. | Enviar a gestión/ruta/flujo no queda habilitado en producción. |
| 3 | Backend | `tokenVersion` no tiene el mismo contrato en preview y POST. | La previsualización no puede ejecutarse correctamente. |
| 4 | Backend | Preview y ejecución no resuelven conectores con las mismas reglas. | Una selección mostrada puede ser rechazada o revalidada de forma inconsistente. |
| 5 | Backend | Límite de dos conectores en ejecución. | Opciones válidas pueden quedar fuera de la revalidación. |
| 6 | Backend | Falta el comando `CloseRadication`. | Módulo 3 tiene política declarativa, pero no operación ejecutable. |
| 7 | API | Exposición conjunta verificada en `DocuArchi.Api`. | Resuelto por `63ce869`; conservar prueba de regresión de rutas, DI y autenticación. |
| 8 | Frontend | No consume la política ni implementa los tres recorridos. | No existe terminación integrada de extremo a extremo. |
| 9 | Pruebas | Faltan pruebas de integración y E2E de la matriz completa. | Las piezas aisladas no demuestran el comportamiento del producto. |

## 9. Resumen de implementación backend y frontend

La siguiente tabla convierte las brechas encontradas en trabajo concreto y explica de manera funcional qué debe conseguir cada implementación. Solamente se relacionan las rutas físicas de los prompts creados durante esta exploración, para identificarlos y crear los Jira correspondientes.

| Orden | Capa | Implementación | Descripción clara | Resultado esperado |
|---:|---|---|---|---|
| 1 | Backend | Corregir `TomarRadicadoPendiente` | El backend debe consultar `util_tipo_modulo_envio`. Para módulo **2**, debe reutilizar normalmente la tarea creada atómicamente durante el registro y usar la recuperación existente sólo ante un registro antiguo o inconsistente. Para módulo **3**, no debe crear ni exigir una tarea y puede devolver `IdTareaWorkflow = null`. El frontend no decide esta diferencia.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Radicacion/Core/PROMPT-11-BE-CORRECCION-TOMAR-PENDIENTE-MODULOS-2-Y-3.md`. | Cada radicado queda preparado según su tipo real. |
| 2 | Backend | Activar el gateway de política Workflow | Reemplazar `UnavailableWorkflowTerminationPolicyGateway` por una implementación real que autorice al usuario, valide la tarea y despache por modalidad. Para **Enviar a gestión**, el gateway consume la capacidad complementaria del ítem 5 y no debe anunciarla mientras no sea ejecutable.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/13-activar-gateway-politica-workflow.md`. | La política puede habilitar realmente **Enviar a gestión** o **Enviar por ruta/flujo**. |
| 3 | Backend | Corregir el contrato del token | La previsualización devuelve actualmente un `string` calculado como SHA-256 de estado/tarea/ruta/actividad, mientras el comando probado espera un `long` y lo compara directamente con el `StateId` activo. Se debe preservar la ejecución y cambiar el preview para devolver exactamente `task.StateId` como `long`; cualquier `tokenVersion` expuesto por la política debe conservar esa misma semántica. No existe todavía consumidor funcional en React, por lo que no hay código frontend que migrar: la futura implementación debe nacer sobre el contrato numérico corregido.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/15-corregir-contrato-token-version-preview-ejecucion.md`. | El token recibido al consultar opciones puede enviarse sin transformación al terminar la tarea, y un estado obsoleto se rechaza mediante la concurrencia existente. |
| 4 | Backend | Unificar la resolución de conectores | La consulta de opciones y el comando deben aplicar exactamente los mismos filtros: ruta, grupo, actividad origen, usuario y flujo. También se debe eliminar el límite incorrecto de dos conectores.<br>**Prompts Jira:** retirar el límite con `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/12-correccion-sin-limite-conectores-ejecucion.md` y unificar la resolución con `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/16-unificar-resolucion-ruta-flujo-preview-ejecucion.md`. | Una opción mostrada por el backend puede ejecutarse mientras no haya cambiado el estado. |
| 5 | Backend | Completar **Enviar a gestión** | Calcular el destinatario en el servidor sin exigir ni crear un conector, exigir una respuesta completa y confirmada sin aprobaciones pendientes, generar un token temporal y volver a validar todo al confirmar. El frontend no envía usuario, grupo ni actividad destino como datos autoritativos. La transición gestionada actualiza atómicamente Workflow y Radicación `0 -> 2`, preservando la rama manual.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/14-completar-enviar-a-gestion.md`. | El usuario ve el destinatario y confirma la terminación de manera segura. |
| 6 | Backend | Completar **Enviar por ruta/flujo** | El backend debe determinar si la tarea opera por `Ruta` o `Flujo`, devolver únicamente conectores autorizados y aceptar el conector seleccionado. Preview y ejecución deben compartir la misma fuente, identidad efectiva y filtros, pero el POST conserva la revalidación autoritativa.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/16-unificar-resolucion-ruta-flujo-preview-ejecucion.md`; depende además de los prompts 12 y 15. | Se soportan las dos variantes sin que el frontend interprete reglas internas. |
| 7 | Backend | Implementar `CloseRadication` | Crear un comando propio de Radicación que cambie condicionalmente el estado de `0` a `2`, con autorización, auditoría, idempotencia y `409 Conflict` si el estado ya cambió. No debe llamar a Workflow.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Radicacion/TerminarTarea/Exploracion/PromptBackend/01-implementar-close-radication.md`.<br>**Gate:** ejecutar únicamente después de aprobar G-07 en el prompt canónico Backend 09. | El módulo 3 puede ejecutar **Terminar radicado** correctamente. |
| 8 | Backend/API | Conservar contratos en la API pública | Verificar por prueba de regresión que política, previsualización y terminación sigan disponibles desde `DocuArchi.Api`, con DI y autenticación activas. El preview fue publicado allí por `63ce869`; no crear proxy ni otro controller alternativo. | El frontend puede completar todo el recorrido usando rutas realmente alcanzables. |
| 9 | Frontend | Consultar la política de terminación | Al seleccionar el radicado, llamar a `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion`. `policy.mode` determina el único recorrido visible y `action.label` determina el texto del botón; el frontend no debe leer `util_tipo_modulo_envio` ni `requiere_respuesta`. Este prompt integra además las guardias del ítem 10 y los recorridos Workflow de los ítems 11 y 12, con gates explícitos para no habilitarlos antes de que sus contratos backend sean ejecutables.<br>**Prompt Jira:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Radicacion/TerminarTarea/Exploracion/PromptFront/01-politica-terminacion-y-acciones-workflow.md`. | La interfaz se construye exclusivamente con la decisión segura del backend. |
| 10 | Frontend | Controlar botones cuando no existe tarea | Si `IdTareaWorkflow` es `null`, cero o inválido, no mostrar **Enviar a gestión**, **Enviar por ruta** ni **Enviar a flujo**. Esto no debe ocultar **Terminar radicado** cuando la política indique `CloseRadication`.<br>**Prompt relacionado:** FE-RT-01 registrado en el ítem 9. | No se intentan operaciones Workflow sin una tarea válida. |
| 11 | Frontend | Implementar **Enviar a gestión** | Mostrar el destino calculado por el backend, solicitar confirmación y enviar `tokenVersion`, `policyVersion`, `managedDestinationPreviewToken` e `Idempotency-Key`, sin enviar el destino como autoridad.<br>**Prompt relacionado:** FE-RT-01 registrado en el ítem 9; exige previamente los prompts backend 13 y 14. | Recorrido funcional sin trasladar decisiones sensibles al navegador. |
| 12 | Frontend | Implementar **Enviar por ruta/flujo** | Consultar `transitionsPreviewUri`, mostrar todos los conectores autorizados sin límite artificial y enviar el seleccionado. La interfaz puede usar `ConnectorSource: Ruta/Flujo` proporcionado por el backend, pero no debe inferirlo con datos locales.<br>**Prompt relacionado:** FE-RT-01 registrado en el ítem 9; exige previamente la paridad backend de preview/ejecución. | El usuario selecciona una opción válida y termina la tarea. |
| 13 | Frontend | Implementar **Terminar radicado** | Cuando el modo sea `CloseRadication`, mostrar un botón independiente y llamar al comando específico de Radicación.<br>**Prompt FE-RT-13:** `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Radicacion/TerminarTarea/Exploracion/PromptFront/13-implementar-terminar-radicado-close-radication.md`.<br>**Dependencia:** ejecutar después del comando backend del ítem 7 y reutilizar FE-RT-01/FE-RT-10. | El módulo 3 termina el radicado sin involucrar Workflow. |
| 14 | Backend y frontend | Manejar concurrencia y errores | Enviar `Idempotency-Key`. Ante `404`, `409` o un token vencido, volver a consultar la política y no asumir que la operación terminó correctamente. | Se evitan duplicados y decisiones basadas en información desactualizada. |
| 15 | Backend y frontend | Agregar pruebas integrales | Probar módulo 2 con gestión, ruta y flujo; módulo 3 con tarea nula; más de dos conectores; cambios concurrentes; tokens vencidos y permisos inválidos. El escenario E2E completo de Radicación Entrante debe incorporarse al Jira integral. | Se verifica el comportamiento completo, no solamente servicios aislados. |

La política visible puede resumirse así:

| Condición | Acción permitida |
|---|---|
| Módulo 2, requiere respuesta y existe tarea válida | **Enviar a gestión**. |
| Módulo 2, no requiere respuesta y la tarea opera por ruta | **Enviar por ruta**. |
| Módulo 2, no requiere respuesta y la tarea opera por flujo | **Enviar a flujo**. |
| Módulo 3 | **Terminar radicado**, aunque `IdTareaWorkflow` sea `null`. |
| Acción Workflow con `IdTareaWorkflow` nulo, cero o inválido | No mostrar ni habilitar el botón. |

## 10. Orden recomendado de implementación

1. Corregir `TomarRadicadoPendiente` para separar módulo 2 y módulo 3.
2. Unificar el contrato de `tokenVersion` entre previsualización y comando.
3. Unificar las reglas de resolución de conectores en consulta y ejecución, sin el límite de dos.
4. Implementar el adaptador real de `IWorkflowTerminationPolicyGateway`.
5. Confirmar que política, preview y comando estén publicados mediante rutas alcanzables.
6. Implementar el consumo de política en React.
7. Implementar Enviar a gestión con previsualización y confirmación.
8. Implementar selección de conector para ruta/flujo.
9. Implementar el comando backend y la interfaz frontend de `CloseRadication`.
10. Agregar pruebas integrales de seguridad, concurrencia, idempotencia y expiración.

## 11. Escenarios mínimos de aceptación

| Escenario | Resultado esperado |
|---|---|
| Módulo 2 con respuesta obligatoria y tarea válida | Se muestra Enviar a gestión con destino calculado por backend. |
| Módulo 2 sin respuesta y tarea de ruta | Se muestran sólo conectores autorizados de ruta. |
| Módulo 2 sin respuesta y tarea de flujo | Se muestran sólo conectores autorizados de flujo. |
| Módulo 2 sin tarea | No se habilita terminación Workflow; se informa inconsistencia controlada. |
| Módulo 3 sin tarea | Se permite Terminar radicado; no se crea tarea Workflow. |
| Política o token vencido | Se rechaza la operación y se vuelve a consultar la política. |
| Cambio concurrente de estado | Se responde `409 Conflict`; el frontend refresca la política. |
| Más de dos conectores autorizados | Todos se muestran y cualquiera puede revalidarse al ejecutar. |
| Conector ajeno al grupo/ruta/flujo actual | El backend lo rechaza aunque el frontend intente enviarlo. |
| Reintento con la misma llave idempotente | No se duplica la terminación. |

## 12. Decisiones consolidadas

1. La identidad de consulta de política es `idEstadoRadicado`, no el número de radicado ni directamente `idTarea`.
2. La presencia de una tarea es necesaria para las acciones Workflow, pero no para `CloseRadication`.
3. La fuente canónica del tipo de módulo está en backend.
4. El backend determina si una selección corresponde a ruta o flujo.
5. El frontend presenta decisiones; no reconstruye la política del negocio.
6. Enviar a gestión siempre requiere una confirmación humana.
7. `CloseRadication` no es un conector final de Workflow.
8. Ante inconsistencias se falla cerrado; no se degrada automáticamente de gestión a ruta o flujo.

## 13. Resultado de la exploración

Existe una base parcial en backend: matriz de política, previsualización y comando de terminación. Sin embargo, **Enviar a gestión**, **Enviar por ruta**, **Enviar a flujo** y **Terminar radicado** todavía no están operativos de extremo a extremo.

Los bloqueantes principales son el gateway Workflow no disponible, la incompatibilidad del token, la falta de paridad al resolver conectores, la ausencia del comando `CloseRadication` y la falta de integración en React.

Esta exploración es documental y de sólo lectura respecto del código funcional. No se implementaron endpoints, servicios ni componentes de interfaz.

## 14. Auditoría quirúrgica de los ítems sin prompt

La revisión confirma que varios ítems sin prompt siguen pendientes, pero no todos requieren una implementación completa. Algunos ya tienen una base sólida y sólo necesitan una corrección diferencial. Crear prompts amplios para esos casos sí podría introducir regresiones.

### 14.1 Dictamen ejecutivo

| Ítem | Estado real | ¿Necesita prompt? | Decisión arquitectónica |
|---:|---|---|---|
| 3 | No cubierto; incompatibilidad bloqueante | Sí | Corregir el preview para conservar el contrato probado de ejecución. |
| 6 | Parcialmente cubierto | Sí, pero solamente diferencial | No reimplementar terminación; corregir paridad preview/ejecución e integración. |
| 7 | No cubierto | Sí | Crear comando independiente `CloseRadication`. |
| 8 | No cubierto; topología actualmente inconsistente | Sí | Consolidar las rutas en la API consumida por React. |
| 9 | No cubierto en React | Sí | Implementar consulta y estado de política. |
| 10 | Infraestructura de datos presente, política visual ausente | Integrarlo con el ítem 9 | No necesita Jira independiente. |
| 11 | No cubierto en React | Sí | Implementar después del backend de Enviar a gestión. |
| 12 | No cubierto en React; backend parcial | Sí | Implementar selección manual después de estabilizar contrato backend. |
| 13 | No cubierto en ninguna punta ejecutable | Sí | Depende completamente del ítem 7. |
| 14 | Backend cubierto; frontend ausente | No como backend; sí como criterio transversal FE | Incorporarlo en los prompts frontend. |
| 15 | Pruebas backend abundantes; recorrido integral ausente | Sí, al final | Prompt exclusivamente de integración/E2E. |

### 14.2 Ítem 3 — Corregir el contrato del token

**Estado: no cubierto y bloqueante.**

El preview devuelve:

```csharp
public string TokenVersion { get; init; }
```

Evidencia: `MiApp.DTOs/DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs`, desde la línea 3.

Además, el valor no es el identificador del estado. Es un SHA-256 construido con:

```text
StateId + TaskId + RouteId + ActivityId
```

Evidencia: `MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs`, desde la línea 231.

La ejecución, en cambio, exige:

```csharp
long TokenVersion
```

Evidencia:

- `MiApp.DTOs/DTOs/Workflow/Terminar/CompleteWorkflowTaskDtos.cs`, desde la línea 17.
- `MiApp.Models/Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs`, desde la línea 120.

Posteriormente compara ese número directamente con `task.StateId`:

- `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, línea 38.
- `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTaskTransitionRepository.cs`, desde la línea 122.

No existe un traductor, almacén de tokens o mecanismo que convierta el hash del preview en el `StateId` requerido por ejecución.

#### Decisión

Debe crearse un prompt, pero con alcance quirúrgico:

- Preservar el `long TokenVersion` de ejecución.
- Hacer que el preview entregue el mismo token de concurrencia numérico.
- No modificar el motor transaccional probado.
- Si se quiere conservar el hash, debe publicarse como otro campo con otra semántica, no como `tokenVersion`.

### 14.3 Ítem 6 — Completar Enviar por ruta/flujo

**Estado: parcialmente implementado, pero no ejecutable de extremo a extremo.**

#### Lo que ya está cubierto

El preview diferencia Ruta y Flujo:

- Para Flujo consulta `FindFlowAsync`.
- Para Ruta consulta `FindRouteAsync`.
- Devuelve `ConnectorSource`.
- Devuelve requisitos configurados.
- Comprueba tarea activa y propietario.

Evidencia: `MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs`, desde la línea 65.

La ejecución también soporta ambos orígenes mediante `TransitionConnectorResolver`:

- `MiApp.Services/Service/Workflow/Terminar/TransitionConnectorResolver.cs`, desde la línea 13.

El motor ya puede:

- Volver a resolver el conector.
- Validar reglas.
- Cerrar la tarea.
- Crear el estado sucesor.
- Actualizar Radicación cuando corresponda.
- Manejar idempotencia y concurrencia.

Por tanto, **no debe crearse un prompt para reimplementar el motor**.

#### Lo que no está cubierto

Preview y ejecución no resuelven con las mismas reglas.

##### Ruta

El preview filtra por:

- Ruta.
- Actividad origen.
- Grupo Workflow.
- Ruta de la actividad destino.

Evidencia: `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`, desde la línea 133.

La ejecución sólo filtra por:

- Ruta.
- Actividad origen.

No recibe ni filtra el grupo Workflow y tampoco valida mediante join que el destino pertenezca a la ruta:

- `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`, desde la línea 31.

##### Flujo

El preview acepta conector con usuario fuente:

```text
NULL, 0 o usuario autenticado
```

La ejecución acepta:

```text
NULL o usuario autenticado
```

El caso configurado con `0` puede aparecer en preview y desaparecer al ejecutar.

Evidencia:

- Preview: `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs`, desde la línea 171.
- Ejecución: `MiApp.Repository/Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs`, desde la línea 57.

##### Determinación Ruta/Flujo

El preview determina la fuente leyendo `FLUJO_TRABAJO_WF` desde `DAT_ADIC_TAR{ruta}`.

La ejecución decide usando `estados_tarea_workflow.ID_FLUJO_TRABAJO`.

Son fuentes diferentes y pueden divergir.

#### Decisión

El ítem no está completamente cubierto, pero debe tratarse como una corrección diferencial:

- Eliminar el límite mediante el Prompt 12 ya creado.
- Crear un prompt nuevo para hacer que preview y ejecución compartan el mismo resolver.
- Incluir la corrección del ítem 3.
- No tocar el motor transaccional salvo la entrada contractual indispensable.

Después de aplicar esas correcciones y activar el gateway con el Prompt 13, el ítem 6 debería quedar satisfecho sin una reimplementación general.

### 14.4 Ítem 7 — Implementar `CloseRadication`

**Estado: no cubierto.**

La política sí identifica módulo 3 y devuelve:

```text
Mode = CloseRadication
Operation = CloseRadication
```

Evidencia: `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`, desde la línea 200.

Pero no devuelve `CommandUri` y no existe:

- Controller de cierre.
- Servicio de aplicación.
- Repositorio específico.
- Idempotencia del cierre.
- Auditoría del cierre.
- Update condicional `estado = 0`.
- Respuesta `409` por concurrencia.

Existe `ActualizaEstadoModuloRadicacio`, pero no sirve como implementación del comando porque:

- Exige `idTareaWorkflow > 0`.
- Módulo 3 puede no tener tarea.
- Actualiza por identificador sin condición sobre el estado actual.
- No maneja idempotencia.
- No maneja auditoría propia.
- Expone `ex.Message`.

Evidencia: `MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaRadEstadosModuloRadicacionR.cs`, desde la línea 93.

#### Decisión

Necesita un prompt nuevo construido contra el código actual. No debe reutilizarse el repositorio genérico como comando público ni terminar Workflow.

### 14.5 Ítem 8 — Exponer los contratos en una API accesible

**Estado: cubierto; requiere regresión.**

La revisión vigente confirmó en `DocuArchi.Api`:

- `Controllers/Workflow/Terminar/WorkflowTransitionPreviewController.cs` con
  `[ApiController]`, `[Authorize]` y
  `GET /api/workflow/tareas/{idTarea}/transiciones`;
- registro de `IConsultarTransicionesDisponiblesService` en
  `WorkflowTerminarServiceCollectionExtensions`;
- `AddAuthentication`, `UseAuthentication` y `UseAuthorization` en el host público;
- política y POST de terminación en el mismo host consumido por React.

La exposición proviene del commit `63ce869` (`fix(workflow): host transition preview
in public API`). No se requiere un proxy por ruta ni un nuevo prompt de exposición.

#### Decisión

Mantener pruebas de contrato, DI, autenticación y rutas en `DocuArchi.Api`. No crear
otro controller ni reintroducir dependencia del host raíz para el frontend. Esto no
resuelve los bloqueantes independientes de `tokenVersion`, paridad de conectores o
gateway de política.

### 14.6 Ítem 9 — Consultar la política desde React

**Estado: no cubierto.**

No existe en React ninguna referencia a:

```text
/api/radicacion/estados/{id}/politica-terminacion
```

Tampoco existen:

- Tipos de política.
- Servicio API.
- Query key.
- Hook React Query.
- Estados loading/error/success.
- Invalidación o recarga de política.

El frontend sí conserva `idEstadoRadicado`, por lo que dispone de la identidad necesaria:

- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/types/radicacionDocumental.types.ts`, desde la línea 26.
- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/context/RadicacionDocumentosContext.tsx`, desde la línea 18.

#### Decisión

Necesita prompt frontend nuevo. Debe ser el primer prompt frontend de esta funcionalidad.

### 14.7 Ítem 10 — Controlar botones cuando no existe tarea

**Estado: infraestructura parcial; comportamiento no implementado.**

React ya modela correctamente:

```typescript
idTareaWorkflow?: number | null
```

Y su estado inicial es `null`:

- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/types/radicacionDocumental.types.ts`, línea 30.
- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/context/radicacionDocumentalContextValue.ts`, desde la línea 8.

También propaga el valor al contexto documental:

- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/context/RadicacionDocumentosContext.tsx`, desde la línea 36.

Pero no existen botones de terminación ni una función que determine:

```text
sin tarea -> ocultar acciones Workflow
sin tarea + CloseRadication -> conservar Terminar radicado
```

El footer actual sólo contiene Documentos IA, Limpiar y Radicar:

- `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/components/RadicacionFormFooter.tsx`, desde la línea 20.

#### Decisión

No amerita un prompt separado. Debe ser criterio obligatorio del prompt del ítem 9:

- Primero manda `policy.mode`.
- `IdTareaWorkflow` funciona como guardia adicional para modos Workflow.
- Nunca debe ocultar `CloseRadication`.

### 14.8 Ítem 11 — Frontend Enviar a gestión

**Estado: no cubierto.**

No existen en React:

- `WorkflowManagedDestination`.
- `managedDestinationPreviewToken`.
- `policyVersion`.
- Presentación del destinatario.
- Modal de confirmación.
- POST de terminación gestionada.
- `Idempotency-Key` para este recorrido.

Además, el backend todavía rechaza esta rama en `WorkflowTerminationPreparationResolver`, porque sólo acepta selección manual con conector:

```csharp
if (!command.HasManualSelection || command.ConnectorId is not > 0)
    return Unavailable();
```

Evidencia: `MiApp.Services/Service/Workflow/Terminar/WorkflowTerminationPreparationResolver.cs`, desde la línea 38.

#### Decisión

Necesita prompt frontend, pero sólo después de implementar los prompts backend 13 y 14. Antes de eso, el frontend no tendría un contrato ejecutable real.

### 14.9 Ítem 12 — Frontend Enviar por ruta/flujo

**Estado: no cubierto en React.**

No existen:

- Consumo de `transitionsPreviewUri`.
- Tipos de preview.
- Lista de conectores.
- Uso de `ConnectorSource`.
- Selección de `idConector`.
- Envío del `tokenVersion`.
- POST `/terminaciones`.

Aunque backend ya tiene gran parte de la lectura y ejecución, actualmente:

- El token no es compatible.
- Los filtros no tienen paridad.
- El gateway sigue desactivado.

#### Decisión

Necesita prompt frontend, pero debe ejecutarse después de los ítems 2, 3, 4, 6 y 8. Implementarlo antes obligaría a crear adaptaciones temporales que después habría que retirar.

### 14.10 Ítem 13 — Frontend Terminar radicado

**Estado: no cubierto.**

React no conoce `CloseRadication`, no muestra el botón y no tiene un endpoint al cual llamar.

El backend sólo tiene la declaración de política, no el comando.

#### Decisión

Necesita prompt frontend, pero sólo después del nuevo prompt backend del ítem 7. Puede ser un prompt pequeño porque no comparte la selección de conectores ni la terminación Workflow.

### 14.11 Ítem 14 — Concurrencia y errores

**Estado: backend cubierto; frontend no cubierto.**

#### Backend cubierto

El POST exige `Idempotency-Key`:

- `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs`, desde la línea 58.

El motor soporta:

- Reserva idempotente.
- Replay del resultado confirmado.
- Conflicto si se reutiliza la clave con otro payload.
- Bloqueo de la tarea.
- Validación del token.
- Rollback.
- Errores tipados `404`, `409`, `422`, `503`.

Evidencia:

- `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, desde la línea 430.
- `MiApp.Services/Service/Workflow/Terminar/Errors/WorkflowTerminationErrors.cs`, desde la línea 37.

#### Frontend pendiente

El interceptor Axios sólo registra los errores. No vuelve a consultar la política ni distingue el contexto funcional de terminación:

- `D:/imagenesda/React/DocuArchiCore.react/src/api/Clienteaxios.ts`, desde la línea 29.

#### Decisión

No crear un prompt backend para este ítem: produciría duplicación y riesgo de regresión.

La conducta frontend debe incorporarse como requisito transversal en los prompts 9, 11, 12 y 13:

- Una clave nueva por intención del usuario.
- La misma clave para reintentos técnicos del mismo request.
- Ante `404`, `409` o token obsoleto, invalidar y recargar la política.
- No asumir éxito.
- Si la respuesta es replay exitoso, tratarla como éxito confirmado.

### 14.12 Ítem 15 — Pruebas integrales

**Estado: cobertura de componentes alta; cobertura funcional completa ausente.**

Se ejecutó la suite focalizada de Workflow/Terminar y política:

```text
285 superadas
8 omitidas
0 fallidas
293 total
```

Las ocho omitidas corresponden principalmente a integraciones MySQL/SQL Server que requieren infraestructura externa.

Existe buena cobertura de:

- Preview.
- Repositorios.
- Controller de terminación.
- Idempotencia.
- Replay.
- Rollback.
- Concurrencia.
- Transacción MySQL y SQL Server.
- Política declarativa.
- Destinos virtuales.

Pero no existe cobertura para:

- Gateway real de política.
- Política → preview → selección → ejecución.
- Enviar a gestión completo.
- `CloseRadication`.
- Más de dos conectores después de la corrección.
- React consumiendo la política.
- Matriz módulo 2/módulo 3.
- E2E del navegador.

Los Playwright actuales de Radicación cubren otras funcionalidades, no terminación de tarea.

#### Decisión

Necesita un prompt final de pruebas, pero exclusivamente después de completar los contratos y recorridos. No debe volver a probar o reimplementar aisladamente todo el motor existente.

### 14.13 Orden arquitectónico recomendado

```text
Backend estable
    │
    ├─ Ítem 3: unificar token
    ├─ Ítem 6: paridad diferencial preview/ejecución
    ├─ Ítem 7: comando CloseRadication
    └─ Ítem 8: conservar regresión de endpoints en la API pública (cubierto)
             │
             ▼
Frontend
    ├─ Ítems 9 + 10: política y visibilidad
    ├─ Ítem 11: Enviar a gestión
    ├─ Ítem 12: Enviar por ruta/flujo
    └─ Ítem 13: Terminar radicado
             │
             ▼
Ítem 14: criterios transversales de error/concurrencia
             │
             ▼
Ítem 15: integración y E2E
```

### 14.14 Conclusión de la auditoría

Hacen falta prompts nuevos, pero deben ser diferenciales. El mayor riesgo de regresión está en el ítem 6: el motor de ejecución ya está bien desarrollado y probado; allí debe corregirse solamente el acoplamiento con preview, no reconstruir la terminación.

La revisión se mantuvo de sólo lectura conforme a `openspec-explore`; no se modificó código funcional durante la auditoría.

## 15. Diagnóstico de identidad y propietario de la tarea 968

Registro de la exploración: 2026-10-29. Los datos siguientes proceden de las consultas `SELECT` efectuadas durante esta sesión; no se volvieron a consultar al redactar esta ampliación y pueden cambiar. No se modificaron usuarios, asignaciones ni tareas.

Esta sección complementa el [diagnóstico consolidado de política y envío](DIAGNOSTICO-POLITICA-Y-ENVIO-RADICACION-2026-10-28.md). Las afirmaciones de las secciones anteriores conservan su contexto histórico; no constituyen una descripción actualizada de todos los componentes desplegados.

### 15.1 Síntoma y punto de rechazo

El usuario encontró el rechazo en `WorkflowTerminationPolicyGateway.ResolveAsync`:

```csharp
var owner = EffectiveOwner(task);
if (owner is null || owner.Value != identity.WorkflowUserId)
    return Reject(request, RadicationCompletionPolicyErrorCatalog.AccessDenied, "task.owner_denied");
```

La tarea existe y está asignada. El problema observado es la diferencia entre su propietario Workflow y la identidad Workflow correspondiente a `luz.aguilera`, usuaria de Gestión que realiza la consulta. La condición siguiente, `task.invalid`, no es el origen de este rechazo.

### 15.2 Datos comprobados

Se consultaron las conexiones configuradas para `wf` y `DA` del backend local, sin escrituras ni exposición de credenciales.

| Dato | Valor observado |
|---|---:|
| Tarea Workflow | 968 |
| Estado Workflow | 2510 |
| Estado de Radicación asociado | 223 |
| Estado del registro de Radicación | 0 |
| Usuario radicador del registro | 27 |
| Módulo / requiere respuesta | 2 / 1 |
| Ruta / actividad de la tarea | 9 / 116 |
| Flujo / actividad de flujo | 19 / 91 |
| `Id_Usuario` de la tarea | **136** |
| `ID_USUARIO_WORKFLOW_FLUJO_TRABAJO` | 0 |
| `ESTADO_TAREA` / tarea abierta | 0 / sí, `FECHA_FIN IS NULL` |
| `FECHA_SELECCION` | NULL |
| `ESTADO_ACTIVIDA_MODULO_RAD` | 0 |
| Respuesta asociada | 711 |
| Responsable de esa respuesta | Gestión **140**, relacionado con Workflow **136** |

La identidad de `luz.aguilera` se resolvió en ambas bases:

```text
Gestión: id_Remit_Dest_Int = 141
Radicación: Relacion_Id_Usuario_Radicacion = 27
Relación hacia Workflow: Relacion_Workflow = 137
Workflow: idU_suario = 137, Relacion_Gestion = 141
Usuario Workflow activo, grupo 44, ruta 9
```

El propietario 136 está activo y tiene `Relacion_Gestion = 140`, grupo 63 y ruta 9. No es el usuario Workflow 137 de `luz.aguilera`.

También se encontró otro usuario de Gestión relacionado con el radicador 27: Gestión 32, con relación Workflow 63. Esa relación adicional no cambia la identidad resuelta para `luz.aguilera` y no justifica escoger un usuario arbitrario por compartir el radicador.

Estos datos pertenecen al caso **tarea 968 / estado 223**. Son distintos de la tarea 1070 / estado 254 y del incidente inicial del estado 203.

### 15.3 De dónde sale `owner`

El [repositorio de preview Workflow](../../../../../../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowPreviewRepositories.cs) proyecta desde `estados_tarea_workflow`:

```text
etw.Id_Usuario                           -> task.WorkflowUserId
etw.ID_USUARIO_WORKFLOW_FLUJO_TRABAJO     -> task.FlowWorkflowUserId
```

En [WorkflowTerminationPolicyGateway.cs](../../../../../../MiApp.Services/Service/Radicacion/Terminar/WorkflowTerminationPolicyGateway.cs), `EffectiveOwner` aplica estas reglas:

1. Si hay usuario específico de flujo positivo, lo utiliza; si ambos usuarios están informados y son diferentes, devuelve `null` por inconsistencia.
2. Si no hay usuario específico de flujo, utiliza el `WorkflowUserId` positivo de la tarea; de lo contrario, devuelve `null`.

Para la fila consultada:

```text
task.WorkflowUserId = 136
task.FlowWorkflowUserId = 0
owner = 136
```

No se obtiene `owner` del login ni del ID de Gestión autenticado: procede de la asignación persistida de la tarea.

### 15.4 De dónde sale `identity.WorkflowUserId`

[WorkflowPreviewAuthorizationService](../../../../../../MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs) lee `currentUser.UsuarioIdInt`, obtiene el alias del claim `defaulaliaswf` y llama a `FindByManagementUserAsync`.

`WorkflowPreviewIdentityRepository` busca en `usuario_workflow` por `Relacion_Gestion = managementUserId`, exige una identidad única y proyecta `idU_suario` como `WorkflowUserId`. El servicio comprueba los identificadores de usuario, grupo y ruta antes de construir `WorkflowPreviewIdentity`.

Para la cuenta consultada, la resolución esperada es:

```sql
SELECT idU_suario
FROM usuario_workflow
WHERE Relacion_Gestion = 141;
-- Resultado observado: 137
```

Por tanto, con una petición cuyo claim `usuarioid` corresponda a Gestión 141:

```text
identity.ManagementUserId = 141
identity.WorkflowUserId = 137
owner = 136
136 != 137 -> task.owner_denied
```

La comparación utiliza dos IDs Workflow. No está comparando directamente el ID de Gestión 141 con el propietario Workflow 136. La consulta confirma que las relaciones 141 -> 137 y 137 -> 141 son consistentes. Los claims efectivos de una petición concreta deben comprobarse en el debugger; no se capturó su JWT durante la exploración.

### 15.5 Contradicción entre pertenencia al radicado y propiedad de la tarea

El servicio de política admite la pertenencia de `luz.aguilera` al registro porque su radicador relacionado es 27, igual al guardado en el estado de Radicación 223. Luego el gateway exige que sea propietaria Workflow de la tarea, cuyo propietario es 136 y corresponde a Gestión 140.

La cuenta puede superar la primera comprobación y fallar la segunda sin que haya un error en la conversión de su identidad. La tarea está asignada, pero a otra identidad, coincidente con el responsable/destinatario de la respuesta 711.

Para este caso, la configuración 2 / 1 selecciona el modo gestionado y su búsqueda de tarea activa no exige selección previa. Que `FECHA_SELECCION` sea nula no explica `task.owner_denied`: es un rechazo anterior a la resolución del destino por diferencia de propietario.

### 15.6 Punto del alta moderna que requiere revisión

La inspección de [RegistrarRadicacionEntranteService.cs](../../../../../../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs) identificó esta cadena:

1. `ValidarUsuarioWorkflowInternoAsync`, línea aproximada 821, consulta `requestCanonico.Destinatario.id_Remit_Dest_Int`.
2. Resuelve `destinatarioInterno.data.Relacion_Workflow`, línea aproximada 852.
3. `ValidarActividadRelacionadaGrupoAsync` obtiene el grupo/actividad de ese usuario Workflow.
4. `RegistrarTareaWorkflowInternaAsync` pasa `gruposWorkflow.id_Actividad` y `usuarioWorkflowInterno.idU_suario` al repositorio que crea el estado inicial, líneas aproximadas 1231-1232.

Así, el código revisado puede crear la tarea inicial con usuario y actividad del destinatario. La asignación 136 del caso observado coincide con el responsable/destinatario 140.

En contraste, `radicador/Class_ra_rad_estados_modulo_radicacion.vb` del legado, llamada a `Registra_flujo_documento` alrededor de la línea 1475, utiliza `Session("Id_actividad_Workflow")` y `Session("Id_Usuario_Workflow")` como actividad y usuario iniciales. La resolución del destinatario corresponde a la operación posterior de envío.

Este hallazgo obliga a revisar la separación entre **actor/origen de Radicación** y **destinatario de gestión** antes de decidir una corrección sobre el gateway o el POST. El código de alta es una explicación compatible con los datos, pero no se verificó qué versión o escritor creó históricamente la tarea 968 ni si existieron cambios posteriores de asignación.

### 15.7 Error público y pérdida de causa

El gateway genera `RADICACION_COMPLETION_ACCESS_DENIED` y la fase `task.owner_denied`. Después, [RadicationCompletionPolicyService.ResolveWorkflowErrorCode](../../../../../../MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs), alrededor de la línea 271, no conserva `AccessDenied` en su lista explícita y, para modo gestionado, lo transforma en `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`.

El catálogo de política asigna HTTP 503 a ese último código. Esto explica cómo un rechazo de propiedad puede presentarse externamente como destino gestionado no disponible, sin haber entrado al resolvedor de destino. No demuestra que esta sea la causa del RequestId histórico del estado 203.

### 15.8 Puntos de interrupción para retomar la revisión

1. `WorkflowPreviewAuthorizationService.ResolveAsync`: observar `managementUserId`, `workflowAlias`, las filas resueltas y la identidad construida.
2. `WorkflowTerminationPolicyGateway.ResolveAsync`, después de `EffectiveOwner(task)`: observar ambos usuarios de la tarea y `identity.WorkflowUserId`.
3. `WorkflowTerminationPolicyGateway.Reject`: observar `code` y `stage` antes de cualquier mapeo HTTP.
4. `BuildWorkflowPolicyAsync`, en `if (!resolution.Success)`: observar `resolution.ErrorCode` antes de llamar a `ResolveWorkflowErrorCode`.
5. Si se reproduce el alta con datos de prueba autorizados: observar el usuario y actividad que se entregan a `RegistrarTareaWorkflowAsync`, distinguiendo actor y destinatario.

Para `luz.aguilera` y los datos registrados en esta sección se esperan Gestión 141, Workflow 137 y `owner = 136`. Si el debugger muestra otra identidad, comprobar claims, alias e instancia antes de atribuir el resultado al mismo caso.

### 15.9 Alcance de la corrección pendiente

No se implementó una corrección ni se autorizó reparar la asignación de la tarea. La siguiente revisión debe identificar el escritor/versionado del alta y validar funcionalmente quién debe ser propietario de la actividad inicial de Radicación, manteniendo separado al destinatario.

No eliminar la comprobación de propietario ni sustituir el usuario de la tarea por el autenticado para superar el rechazo. Tampoco cambiar solamente `Id_Usuario`: actividad, grupo, ruta, flujo y situación de la tarea deben conservar coherencia y trazabilidad.

La verificación posterior debe cubrir al menos actor distinto del destinatario, actor igual al destinatario, relaciones de identidad inconsistentes o ambiguas y estabilidad de las autorizaciones de Workflow/Gestión de Respuesta. Las reparaciones de registros existentes requieren revisión individual de historial y estado; este diagnóstico no ordena una migración ni una reasignación masiva.

La ampliación es documental. Si se modifica el alta, el contrato o el manejo de errores, el cambio debe tener su propio SCRUM, pruebas ejecutadas y evidencia de compatibilidad/diagnóstico según la norma del repositorio. No se atribuye cumplimiento runtime ni ausencia de regresión a esta exploración.
