# Prompt FE-RT-13 — Implementar Terminar radicado (`CloseRadication`)

## Rol

Actúa como desarrollador frontend senior especializado en React 19, TypeScript,
TanStack React Query, contratos HTTP, accesibilidad, concurrencia e idempotencia.

Implementa en:

```text
D:/imagenesda/React/DocuArchiCore.react
```

el recorrido frontend del **ítem 13 — Implementar Terminar radicado** de la
exploración de Terminar Tarea en Radicación Entrante.

## Objetivo

Cuando la política vigente indique `CloseRadication`, presentar una acción independiente
**Terminar radicado**, solicitar confirmación humana y ejecutar el comando propio de
Radicación.

```text
Política válida: CloseRadication
  -> botón independiente “Terminar radicado”
  -> confirmación explícita
  -> POST del comando de Radicación
  -> éxito confirmado o replay confirmado
  -> invalidar y recargar estado/política de Radicación
```

Este recorrido cambia el estado del radicado. **No termina, consulta, crea ni modifica
una tarea Workflow**.

## Alcance dentro de la exploración

Este prompt cubre exclusivamente el **ítem 13**.

Depende de:

- ítem 7: comando backend `CloseRadication` publicado y probado;
- ítem 9 / FE-RT-01: política de terminación tipada y validada;
- ítem 10 / FE-RT-10: guardia de visibilidad cuando no existe tarea Workflow;
- criterios frontend del ítem 14: idempotencia, concurrencia, errores e invalidación.

No implementa:

- `WorkflowManagedDestination` ni **Enviar a gestión**;
- `WorkflowConnectorSelection`, **Enviar por ruta** o **Enviar por flujo**;
- preview o selección de conectores;
- terminación de tareas Workflow;
- cambios en `AppWorkflowTransitionSelector`;
- el comando backend ni sus tablas;
- reglas inferidas desde `util_tipo_modulo_envio` en React.

## Inspección previa obligatoria

Antes de modificar:

1. Ejecutar `git status` y preservar cambios de otras tareas. En particular, no
   sobrescribir cambios existentes en `package-lock.json`, `AGENTS.md` u otros archivos.
2. Leer completamente las instrucciones `AGENTS.md` aplicables.
3. Revisar las implementaciones reales de:

```text
src/api/Clienteaxios.ts
src/shared/api/appResponseError.ts
src/api/ApiResponse.ts
src/modules/radicacion/context/RadicacionDocumentosContext.tsx
src/modules/radicacion/context/radicacionDocumentalContextValue.ts
src/modules/radicacion/hooks/useRadicacionDocumentalContext.ts
src/modules/radicacion/pages/RadicacionPostRegistroPage.tsx
src/modules/radicacion/components/CapDocument.tsx
src/modules/radicacion/types/radicacionDocumental.types.ts
```

4. Revisar FE-RT-01 y FE-RT-10 si ya fueron implementados. Reutilizar sus tipos,
   parser, query keys, guardias y estados; no crear una segunda política.
5. Revisar patrones reales de `useMutation`, invalidación de React Query, diálogos,
   botones, alertas, toasts, Vitest, React Testing Library y Playwright.
6. Confirmar que `idEstadoRadicado` proviene del contexto de Radicación y admite
   estados ausentes antes del registro.

No asumir que los nombres propuestos en este documento ya existen. Ajustar las rutas y
nombres a las convenciones comprobadas, documentando la ubicación final.

## Gate backend obligatorio

Antes de habilitar una acción ejecutable, comprobar mediante código backend, DTO,
Swagger y una prueba HTTP real que estén publicados en `DocuArchi.Api`:

```http
POST /api/radicacion/estados/{idEstadoRadicado}/cierre
Authorization: Bearer <token>
Idempotency-Key: <uuid>
Content-Type: application/json

{
  "policyVersion": "1.0",
  "confirmed": true
}
```

Comprobar también que el GET de política, para `CloseRadication`, entregue:

```text
mode = CloseRadication
nextAction.operation = CloseRadication
nextAction.commandUri = /api/radicacion/estados/{idEstadoRadicado}/cierre
```

La ruta y el casing definitivo deben obtenerse de la implementación y Swagger, no sólo
del prompt backend.

### Bloqueo obligatorio

Si el comando backend todavía no existe, no está registrado en DI, no aparece en
Swagger, no exige autorización o no cuenta con una prueba HTTP real:

- no simular éxito;
- no llamar un endpoint legado de actualización genérica;
- no llamar el POST de Workflow;
- no dejar un botón que parezca ejecutable;
- detener la integración ejecutable y reportar el archivo, contrato o despliegue
  faltante.

Puede implementarse estructura no ejecutable únicamente si el alcance aprobado lo
permite, pero debe quedar fallando cerrado y claramente documentado como bloqueado.

## Contrato autoritativo

### Identidad

La única identidad funcional aportada por el módulo consumidor es:

```ts
idEstadoRadicado: number; // entero seguro y positivo
```

El frontend no debe enviar:

- `idTareaWorkflow`;
- estado anterior o destino;
- tipo de módulo;
- usuario de Gestión o de Radicación;
- alias de base de datos;
- ruta, flujo, conector o actividad;
- permisos o indicadores de autorización.

El backend vuelve a resolver autorización, propiedad, estado y política vigente.

### Request

```ts
type CloseRadicationRequest = {
  policyVersion: string;
  confirmed: true;
};
```

No ampliar este body con valores técnicos del contexto local.

### Response

Definir los tipos a partir del DTO backend real. La forma funcional esperada es:

```ts
type CloseRadicationResultDto = {
  idEstadoRadicado: number;
  previousState: number;
  currentState: number;
  closedAtUtc: string;
  replayed: boolean;
  auditId: number;
};
```

La respuesta está envuelta en `AppResponses<T>`. Validar en runtime la envoltura y el
DTO antes de declarar éxito. No usar `any` ni confiar en un cast de TypeScript.

No mostrar como información principal `auditId`, estados numéricos ni detalles de
idempotencia. `replayed=true` es éxito confirmado, no error.

## Principio de autoridad y visibilidad

El botón sólo puede existir como acción ejecutable si se cumplen todas estas
condiciones:

1. La política terminó de cargar exitosamente.
2. El contrato de política pasó validación runtime.
3. `policy.mode === "CloseRadication"`.
4. `policy.nextAction.operation === "CloseRadication"`.
5. `idEstadoRadicado` es entero seguro positivo.
6. `commandUri` es relativa, pertenece al origen API configurado, coincide con la ruta
   allowlisted de cierre y contiene el mismo `idEstadoRadicado`.
7. `policyVersion` es una cadena no vacía soportada por el contrato.

No decidir la acción desde:

- `util_tipo_modulo_envio` local;
- presencia o ausencia de `idTareaWorkflow`;
- texto del botón;
- plantilla, respuesta, ruta o flujo;
- permisos inferidos en React.

`IdTareaWorkflow` puede ser `null`, cero, inválido o positivo: ninguno de esos valores
oculta ni convierte `CloseRadication` en una operación Workflow.

Si existe contradicción entre `mode`, `operation`, `commandUri`, versión o identidad,
fallar cerrado, limpiar cualquier intención pendiente e invalidar la política.

## Seguridad de `commandUri`

No ejecutar una URL arbitraria entregada por datos no validados.

Aceptar únicamente una URI que:

- sea relativa;
- no tenga esquema, host, credenciales, fragmento ni protocolo relativo (`//`);
- no contenga segmentos `..`, barras codificadas ni caracteres de control;
- coincida exactamente con el patrón backend aprobado;
- incluya el mismo `idEstadoRadicado` actual;
- no incluya query string con alias, usuario, estado o datos Workflow.

Preferir una función pura que valide y normalice el descriptor de acción. No concatenar
una URI recibida con `window.location`, ni usar `fetch` directo; usar `clienteApi`.

## Arquitectura requerida

Implementar una única capacidad dentro del dominio de Radicación, por ejemplo:

```text
src/modules/radicacion/terminarTarea/closeRadication/
  closeRadication.types.ts
  closeRadication.contract.ts
  closeRadication.service.ts
  closeRadication.errors.ts
  closeRadicationIdempotency.ts
  useCloseRadicationMutation.ts
  CloseRadicationAction.tsx
  index.ts
  tests/
    closeRadication.contract.test.ts
    closeRadication.service.test.ts
    closeRadicationIdempotency.test.ts
    useCloseRadicationMutation.test.tsx
    CloseRadicationAction.test.tsx
```

Si FE-RT-01 ya creó una estructura equivalente, ampliarla. No duplicar tipos de
política, adaptadores, query keys o componentes de confirmación.

Responsabilidades:

```text
contract/adaptador
  -> validar policyVersion, operation, commandUri y response

service
  -> ejecutar el POST exacto mediante clienteApi
  -> enviar Idempotency-Key como header
  -> aceptar AbortSignal si la convención vigente lo permite

hook
  -> controlar mutación, intención idempotente y estados
  -> no decidir visibilidad funcional

componente
  -> presentar botón, confirmación y feedback accesible
  -> emitir/integrar éxito sin conocer Axios

consumidor de Radicación
  -> entregar política e idEstadoRadicado
  -> invalidar/refrescar contexto, política y vistas relacionadas
  -> decidir navegación o cierre de la vista después del éxito
```

No introducir lógica de Radicación en componentes genéricos como `AppTable`.

## Servicio HTTP

Firma orientativa:

```ts
closeRadication(
  command: CloseRadicationCommand,
  options: {
    idempotencyKey: string;
    signal?: AbortSignal;
  }
): Promise<AppResponse<CloseRadicationResultDto>>
```

`CloseRadicationCommand` debe contener únicamente la identidad actual, la URI ya
validada y el body mínimo.

El servicio debe:

- usar `clienteApi.post`;
- enviar exactamente `policyVersion` y `confirmed: true`;
- enviar la llave sólo en `Idempotency-Key`;
- conservar cookies/interceptores/autenticación del cliente compartido;
- validar respuesta antes de retornarla;
- no registrar JWT, llave idempotente, alias, SQL, stack trace ni payload técnico;
- no transformar un error técnico en un mensaje inseguro.

## Idempotencia y doble envío

Una intención comienza cuando el usuario confirma el diálogo.

Reglas obligatorias:

1. Generar una llave nueva, criptográficamente adecuada, por intención confirmada.
2. Reutilizar la misma llave para reintentos técnicos del mismo request.
3. No generar otra llave por rerender, reintento automático, doble clic o remount.
4. No reutilizar la llave si cambia `idEstadoRadicado`, `policyVersion`, `commandUri` o
   el usuario inicia conscientemente una intención nueva.
5. No persistir la llave en `localStorage` ni `sessionStorage`.
6. No mostrar ni registrar la llave.
7. Bloquear botón, diálogo y segunda mutación mientras el request está pendiente.
8. Configurar la mutación sin reintentos automáticos indiscriminados.
9. Ante error de red o `503`, permitir un reintento explícito de la misma intención con
   la misma llave, mientras el contexto no haya cambiado.
10. Ante respuesta exitosa con `replayed=true`, ejecutar el mismo recorrido de éxito.

Usar `crypto.randomUUID()` si está disponible y es compatible con la plataforma
objetivo. Si se requiere fallback, debe usar `crypto.getRandomValues`; no usar
`Math.random()`, fecha sola ni contadores predecibles.

## Experiencia de usuario

### Acción

- Texto predeterminado: **Terminar radicado**.
- Preferir `policy.action.label` únicamente si el contrato validado lo autoriza.
- No presentar el botón como transición, ruta o flujo.
- No mostrar identificadores técnicos como texto principal.

### Confirmación

La confirmación debe explicar de forma breve:

```text
Esta acción finalizará el radicado. No terminará una tarea Workflow.
```

Debe incluir:

- título inequívoco;
- acción cancelar;
- acción destructiva/primaria etiquetada **Terminar radicado**;
- foco inicial seguro, preferiblemente en cancelar;
- cierre con `Escape` antes del envío;
- bloqueo de cierre accidental mientras se procesa, según las convenciones existentes;
- retorno del foco al disparador si se cancela o falla.

No mostrar confirmación ejecutable si la política o URI dejaron de ser válidas.

### Estados

Implementar estados distinguibles:

- política cargando: no conservar una acción anterior ejecutable;
- listo: botón disponible;
- confirmación abierta;
- enviando: progreso accesible y doble envío bloqueado;
- éxito confirmado;
- replay confirmado;
- conflicto funcional;
- sin autorización;
- no disponible;
- indisponibilidad temporal;
- error inesperado sanitizado.

El estado no debe depender únicamente de color. Usar texto y atributos accesibles,
incluidos `aria-busy`, nombres accesibles y región de estado cuando corresponda.

## Manejo de respuestas y errores

Usar `getUserVisibleAppResponseMessage` y las utilidades compartidas. Conservar el
`requestId` y código funcional para soporte sin mostrar detalles técnicos.

| HTTP | Conducta frontend |
|---:|---|
| 200 | Validar resultado; tratar `replayed` como éxito; invalidar y recargar. |
| 400 | Mostrar solicitud inválida segura; no reintentar automáticamente. |
| 401 | Delegar reautenticación al mecanismo compartido; no asumir éxito. |
| 403 | Mostrar falta de autorización y retirar la acción hasta recargar política. |
| 404 | Mostrar no disponible; invalidar política y contexto de Radicación. |
| 409 | Mostrar conflicto; invalidar y recargar política/estado antes de otra intención. |
| 503 | Mostrar indisponibilidad; permitir reintento explícito con la misma llave si el contexto no cambió. |
| 500/red | Mostrar error seguro y `requestId` disponible; no asumir éxito. |

Códigos backend que deben reconocerse como datos de soporte, no como texto visible:

```text
RADICATION_CLOSE_INVALID_REQUEST
RADICATION_CLOSE_ACCESS_DENIED
RADICATION_CLOSE_NOT_FOUND
RADICATION_CLOSE_POLICY_MISMATCH
RADICATION_CLOSE_CONCURRENCY_CONFLICT
RADICATION_CLOSE_IDEMPOTENCY_CONFLICT
RADICATION_CLOSE_ATOMICITY_UNAVAILABLE
RADICATION_CLOSE_UNEXPECTED_ERROR
```

Ante `404`, `409` o cambio de política durante la interacción:

- cerrar o invalidar la confirmación;
- limpiar la intención idempotente cuando ya no sea reutilizable;
- recargar política y contexto;
- no convertir el resultado en éxito local.

## Integración con Radicación

Integrar la acción en la experiencia posterior al registro identificada por la
inspección, previsiblemente `CapDocument` o su orquestador inmediato. No integrarla en
`RadicacionFormFooter` si éste pertenece al formulario previo.

Después de éxito o replay confirmado:

1. invalidar la query de política para el `idEstadoRadicado` actual;
2. refrescar el estado/contexto de Radicación;
3. invalidar las listas o bandejas afectadas mediante sus query keys existentes;
4. retirar **Terminar radicado** cuando la nueva política/estado ya no lo permita;
5. mostrar confirmación funcional;
6. navegar o cerrar la vista sólo según el comportamiento aprobado del consumidor.

No actualizar optimistamente el estado `0 -> 2` antes de recibir éxito confirmado.
No recargar toda la página como sustituto de invalidaciones si existen query keys.

Si el componente se desmonta o cambia `idEstadoRadicado` durante el request, ignorar
efectos visuales obsoletos y no aplicar el resultado a otro radicado.

## Separación estricta de Workflow

El código de este recorrido no debe importar ni invocar:

```text
AppWorkflowTransitionSelector
workflowTransitionPreview.service
CompleteWorkflowTaskService
POST /api/workflow/tareas/{idTarea}/terminaciones
```

Tampoco debe solicitar:

- `connectorId`;
- `tokenVersion` de Workflow;
- ruta o actividad;
- usuario o grupo Workflow.

Agregar pruebas que detecten estas dependencias prohibidas en el servicio y componente
de `CloseRadication`.

## Pruebas obligatorias

Agregar pruebas, como mínimo, para:

1. No mostrar la acción mientras la política está ausente, cargando o es inválida.
2. Mostrarla únicamente con `mode=CloseRadication` y contrato completo.
3. Mostrarla con `idTareaWorkflow=null`.
4. Mantenerla como acción de Radicación si existe una tarea Workflow positiva.
5. No mostrarla para modos Workflow.
6. Rechazar `idEstadoRadicado` ausente, cero, negativo, fraccional o inseguro.
7. Rechazar `commandUri` absoluta, externa, con `//`, `..`, query insegura o ID distinto.
8. Construir la URL exacta aprobada.
9. Enviar sólo `policyVersion` y `confirmed:true` en el body.
10. Enviar `Idempotency-Key` en header.
11. No enviar tarea, estado destino, usuario, alias, módulo, ruta ni permisos.
12. Abrir y cancelar la confirmación sin ejecutar el POST.
13. Ejecutar sólo después de confirmación explícita.
14. Bloquear doble clic y doble submit durante `isPending`.
15. Generar una sola llave por intención.
16. Reutilizar la llave al reintentar una falla de red/503 de la misma intención.
17. Generar una nueva llave para una intención nueva.
18. Limpiar la intención si cambia el radicado o la política.
19. Tratar éxito normal y `replayed=true` como éxito confirmado.
20. Validar el DTO de éxito y rechazar respuestas 200 malformadas.
21. Manejar 400, 401, 403, 404, todos los 409, 503, 500 y red.
22. Invalidar política/contexto/listas ante éxito.
23. Invalidar y recargar ante 404 o 409.
24. No actualizar optimistamente el estado.
25. No aplicar una respuesta tardía a otro `idEstadoRadicado`.
26. No mostrar SQL, stack trace, tokens, connection strings ni la llave idempotente.
27. Conservar `requestId` para soporte.
28. No llamar endpoints Workflow ni importar el selector de transiciones.
29. Navegación por teclado, foco, `aria-busy` y anuncios de estado.
30. Integración en el consumidor real posterior al registro.

## E2E obligatorio

Reutilizar la infraestructura Playwright existente y ejecutar contra APIs locales o un
ambiente QA autorizado, nunca producción.

Cubrir al menos:

```text
radicado módulo 3 en estado 0
  -> política CloseRadication
  -> botón visible aunque no exista tarea Workflow
  -> confirmación
  -> POST con Idempotency-Key
  -> respuesta exitosa
  -> refresco
  -> botón deja de estar disponible
```

Agregar escenarios de replay con la misma intención y conflicto por estado/política
obsoletos cuando el ambiente permita preparar los datos.

La prueba debe registrar de manera sanitizada:

- URL relativa y método;
- HTTP recibido;
- código funcional;
- `idEstadoRadicado` de prueba;
- estados anterior/nuevo;
- `replayed`;
- `requestId`;
- invalidaciones/refresco observados.

No registrar token, cookie, alias, llave idempotente completa ni secretos. Limpiar o
revertir los datos de prueba mediante el mecanismo autorizado.

Si el backend o fixture no están disponibles, conservar el escenario reproducible,
documentar el bloqueo exacto y no afirmar que la E2E pasó.

## Validación

Ejecutar como mínimo:

```text
npm test -- <pruebas focales creadas>
npm run build
npm run lint -- <alcance soportado por el repositorio>
npm run test:e2e -- <escenario CloseRadication>
```

Ajustar la sintaxis a los scripts reales de `package.json`. Reportar comandos exactos,
aprobadas, fallidas, omitidas y cualquier bloqueo ambiental.

## Límites

- No modificar el backend desde esta tarea frontend.
- No inventar un endpoint si el ítem 7 no está desplegado.
- No usar mocks como evidencia E2E real.
- No implementar lógica Workflow.
- No confiar en datos técnicos suministrados por props fuera del contrato aprobado.
- No persistir claves de idempotencia ni información sensible.
- No introducir `any` salvo justificación inevitable y localizada.
- No modificar componentes compartidos sin una necesidad genérica demostrable.
- No tocar archivos ajenos de otras tareas.

## Criterios de aceptación

- `CloseRadication` tiene una sola implementación frontend dentro de Radicación.
- El botón aparece únicamente por una política backend válida.
- Funciona aunque no exista tarea Workflow.
- El usuario confirma explícitamente antes del POST.
- La petición usa la ruta canónica, body mínimo e `Idempotency-Key` estable por intención.
- No existe doble envío.
- Replay confirmado se trata como éxito.
- Conflictos invalidan y recargan el estado autoritativo.
- Ningún valor Workflow participa en la operación.
- Los mensajes son seguros, accesibles y conservan `requestId` para soporte.
- Build, lint y pruebas focales pasan.
- Existe evidencia E2E real o un bloqueo ambiental explícito y reproducible.

## Entrega

Entregar:

1. inventario de archivos creados y modificados;
2. ubicación final del servicio, hook, componente e integración;
3. contrato backend verificado y evidencia Swagger/HTTP;
4. matriz de estados y errores implementada;
5. evidencia de idempotencia y ausencia de doble envío;
6. evidencia de que no se invocó Workflow;
7. resultados reales de build, lint, pruebas unitarias/integración y E2E;
8. riesgos, bloqueos y dependencias pendientes sin declarar cobertura inexistente.
