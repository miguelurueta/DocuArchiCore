# Documento técnico de frontend — preparación SCRUM-472

## Objetivo y estado implementado

SCRUM-472 implementa la consulta backend que prepara datos y políticas del formulario. **No implementa el formulario React ni su conexión a esta ruta.** Este documento describe el contrato existente y sus consecuencias para un consumidor. Las tablas de presentación no acreditan componentes, hooks o interacciones visuales ya implementados.

Backend y archivo integrados: PRs Core [737](https://github.com/miguelurueta/DocuArchiCore/pull/737) y [738](https://github.com/miguelurueta/DocuArchiCore/pull/738). La presente corrección es documental; no modifica lógica de aplicación.

## Fuentes de código revisadas

Rutas relativas a la raíz de cada repositorio. No son componentes hipotéticos de React.

| Repositorio | Archivo | Clase o interfaz / métodos relevantes |
|---|---|---|
| DocuArchi.Api | `Controllers/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaController.cs` | `PreparacionRespuestaController.Get(long idRespuestaRadicado, long idTareaWf, CancellationToken ct)` devuelve `Task<ActionResult<AppResponses<PreparacionRespuestaDto?>>>`. |
| DocuArchi.Api | `Infrastructure/Filters/PreparacionModelStateAttribute.cs` | `PreparacionModelStateAttribute.OnActionExecuting(ActionExecutingContext context)` devuelve `void`; rechaza model binding inválido antes de `Get`. |
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaService.cs` | `PreparacionRespuestaService.Preparar`, `ComponerPreparacionAsync`, `EstadoSolicitud`, `EsCorreo`, `Hash`, `LeerOperacionConocidaAsync<T>`: autorización, composición y bloqueos. |
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PoliticaPreparacionRespuesta.cs` | `IPoliticaPreparacionRespuesta` / `PoliticaPreparacionRespuesta.Resolver`: tres casillas y bloqueos de configuración. |
| MiApp.Services | `Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaErrorResponseFactory.cs` | `PreparacionRespuestaErrorResponseFactory.Failure`, `HttpStatus` y catálogo de errores. |
| MiApp.Services | `Service/Seguridad/Autorizacion/CurrentClaim/CurrentUserService.cs` | `ICurrentUserService` / `CurrentUserService`: usuario, alias, claims y permisos. |
| MiApp.DTOs | `DTOs/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaDto.cs` | Records de salida con `[JsonPropertyName]`; `PreparacionRespuestaDto.PuedeConfirmar` siempre devuelve `false`. |

El consumidor histórico de estructura se conserva como antecedente en [02-Inventario-Y-Compatibilidad.md](02-Inventario-Y-Compatibilidad.md). Esa inspección anterior no demuestra integración visual de la nueva preparación. Las firmas completas y sus propietarios se incorporan al inventario estructural de esta revisión.

## Seguridad y request

```http
GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf={idTareaWf}
Authorization: Bearer <token de la sesión existente>
```

| Elemento | Contrato implementado | Consecuencia para frontend |
|---|---|---|
| `idRespuestaRadicado` | `long` de ruta con restricción `:long`; debe ser positivo. | Usar la respuesta del contexto vigente. Una URL que no satisface la restricción puede no llegar a la acción: no prometer AppResponses 400 para cualquier ruta mal formada. |
| `idTareaWf` | `long` de query `[FromQuery]`; debe ser positivo. | Debe corresponder a esa respuesta. Ausente/0 llega a validación; texto no convertible activa el filtro de model binding. |
| Body | No aplica. | No se envían selecciones ni snapshot autoritativo del formulario. |
| Actor y permiso | `[Authorize]`; usuario, claim `emp`, alias y `ra.gestion.respuesta` resueltos por servidor. | No enviar usuario, empresa, alias, plantilla o destinatario para sustituirlos. Ocultar un control no reemplaza autorización. |
| Pertenencia | Identidad activa y habilitada, empresa, área y responsable operativo y asignación Workflow acreditada. | Una respuesta inaccesible devuelve 403 sin divulgar si existe. |
| Idempotencia | No requiere `Idempotency-Key`. | No existe operación durable ni polling para esta lectura. |
| Caché | Acción y filtro asignan `Cache-Control: no-store`. | Una recarga consulta de nuevo; una respuesta anterior no acredita permiso vigente. |
| Correlación | `HttpContext.TraceIdentifier`, `X-Request-Id` y `meta.RequestId` en acción/filtro. | Conservar el ID de un fallo para soporte. El challenge 401 pertenece al host y puede no contener ese sobre. |

## Response y valores que frontend debe conservar

Sobre implementado: `AppResponses<PreparacionRespuestaDto?>`, con `success`, `message`, `data`, `meta`, `errors`. Los campos de `data` usan camelCase explícito. El sobre conserva `meta.Status`, `meta.RequestId`, `meta.ResponseVersion` y errores `Code`, `UserMessage`, `Message`, `Type`. Los bloqueos funcionales de `data` usan **`code` / `userMessage`**, distintos de `errors[]`.

| Campo JSON | Tipo / nulabilidad | Significado y uso |
|---|---|---|
| `contexto.idRespuestaRadicado`, `contexto.idTareaWf` | `long` | Correlacionar con la respuesta y tarea abiertas. |
| `contexto.radicado` | `string` | Dato informativo comprobado por servidor. |
| `contexto.destinatario` | `string?` | Puede faltar; no usarlo para reconstruir el correo principal. |
| `contexto.fechaVence` | `DateTime` | Se lee, no se calcula aquí. No inferir zona horaria si el valor serializado no la declara. |
| `correoPrincipal.valor` | `string?` | Dirección leída; esta API no permite editarla. |
| `correoPrincipal.estado` | `string` | `VALIDO`, `AUSENTE`, `INVALIDO` o `CONFIGURACION_INSUFICIENTE`. |
| `correoPrincipal.soloLectura` | `bool`, default del record `true` | El servicio lo mantiene en `true`. Copias no sustituyen este dato. |
| `aprobacion.estado` | `string` | Agregado actual: `PENDIENTE` o `EVIDENCIA_NO_VERIFICADA`; no hay aprobación verificada. |
| `aprobacion.requerida` | `bool?` | El servicio asigna `null`, que no equivale a `false`. |
| `aprobacion.solicitudes[]` | `id: long`, `estado: string`, `versionDocumentoVerificada: bool` | Se muestran estados; la verificación de versión se asigna siempre `false`. |
| `firmantes[]` | `id: long`, `nombre: string`, `cargo: string` | Candidatos actuales; no acredita certificado digital. |
| `firmanteSeleccionadoId` | `long?` | Solo conserva el último firmante del formato si sigue en candidatos. No elige automáticamente el único candidato disponible. |
| `razonSeleccionFirmante` | `string` | Razón funcional del servidor; no permite escoger fuera de lista. |
| `tiposRespuesta[]` | `id: long`, `descripcion: string` | Catálogo activo. No existe `tipoRespuestaSeleccionadoId` en el DTO. |
| `politica.envioElectronico`, `politica.firmaDigitalPdf`, `politica.centroEnvio` | Cada opción tiene `valorInicial`, `aplicable`, `obligatoria`, `editable`: `bool`; `razon: string` | Mantener separadas esas decisiones; véanse matrices siguientes. |
| `politica.correoCertificado` | `bool?` | Modalidad independiente de firma PDF y disponibilidad del canal. |
| `politica.canalElectronicoOperativo` | `bool` | Siempre `false` en el resolvedor actual. |
| `referenciaPreparacion` | `string`: prefijo `v1:` y SHA-256 hexadecimal | Conservar con el snapshot vigente; no es permiso ni sustituye una relectura futura. |
| `bloqueos[]` | `code: string`, `userMessage: string` | Condiciones funcionales de un HTTP 200. |
| `puedeConfirmar` | `bool` calculado | Siempre `false`, incluso con listas y valores locales completos. |

No hay HTML, archivos, listado/cantidad de adjuntos, `operationId`, certificados, copias ni resultado de formalización/envío en este payload. No existe endpoint de persistencia de selecciones en este corte.

## Tabla de flujo

Describe la interacción permitida por la implementación backend; no afirma que React ya la ejecute.

| Evento | Respuesta / comportamiento existente | Consecuencia para el consumidor |
|---|---|---|
| Apertura | GET con respuesta y tarea reales. | Representar carga; no presentar datos de otra respuesta como vigentes. |
| Sesión ausente o inválida | 401 estándar del host. | Aplicar la infraestructura real de sesión; no asumir DTO ni `errors[]`. |
| Request o claims inválidos | 400 `PREPARACION_REQUEST_INVALID`. | Mostrar mensaje funcional; no cargar un formulario con defaults como si hubiera éxito. |
| Falta de permiso o pertenencia | 403 `PREPARACION_FORBIDDEN`. | Impedir acceso a datos; repetir con el mismo actor no concede permiso. |
| Tarea/ruta/radicado inconsistente | 409 `PREPARACION_CONTEXT_CONFLICT`. | Revisar el contexto; no fabricar otra tarea ni reparar Workflow desde el cliente. |
| Fallo de lectura | 500 `PREPARACION_READ_FAILED`, `data:null`. | Mostrar error y correlación; no convertirlo en listas vacías. |
| Lecturas correctas | 200, `success:true`, `message:"OK"`, `meta.ResponseVersion:"preparacion-v1"`. | Mostrar datos y bloqueos; HTTP 200 no habilita confirmar. |
| Corrección externa autorizada del principal o borrador | Un nuevo GET relee y recalcula la referencia. | Reemplazar el snapshot completo tras recargar, sin simular cambios locales del principal. |
| Cambio de contexto o cierre con consulta pendiente | El controlador recibe `CancellationToken`; su alcance tiene límites descritos abajo. | Descartar respuestas tardías del contexto anterior; esa protección de UI está pendiente de implementación/verificación React. |
| Intento de confirmar | `puedeConfirmar:false`; no hay operación de confirmación en esta API. | Mantener deshabilitada la acción; no iniciar POST, PDF, firma, expediente o correo. |

## Casillas: configuración y reglas efectivas

Orden de cada cuádrupla: **valorInicial / aplicable / obligatoria / editable**. Los valores son los devueltos por `PoliticaPreparacionRespuesta.Resolver`; no describen disponibilidad de ejecutores posteriores.

| `Canal` leído | `envioElectronico` | `centroEnvio` | Condición adicional |
|---|---|---|---|
| `0` | `false / true / false / true` | `true / true / true / false` | No agrega bloqueo de canal desconocido; operativo sigue en `false`. |
| `1` | `true / true / true / false` | `false / true / false / true` | Agrega `PREPARACION_CANAL_NO_INTEGRADO`. |
| Fuente ausente, `null` u otro valor | `false / false / false / false` | `false / false / false / false` | Agrega `PREPARACION_CANAL_DESCONOCIDO`. |

| `FirmaDigital` leída | `firmaDigitalPdf` | Resultado |
|---|---|---|
| Fuente existente, `1` | `true / true / true / false` | Firma exigida por política; no ejecuta firma. |
| Fuente existente, `0` o `null` | `false / false / false / false` | No exigida; sin autorización acreditada para ofrecer firma opcional. |
| Fuente ausente u otro valor | `false / false / false / false` | `PREPARACION_FIRMA_CONFIGURACION_INVALIDA`. |

`CorreoCertificado`: 0 o `null` → `false`; 1 → `true`; otro valor → `null` con `PREPARACION_CORREO_CONFIGURACION_INVALIDA`. Si falta la fuente completa también se agrega ese bloqueo, aunque el valor proyectado sea `false`.

`editable:true` solo permite representar una elección local en un consumidor futuro. Esta API no recibe ni guarda elecciones; ese valor no anula `canalElectronicoOperativo:false`, los bloqueos ni `puedeConfirmar:false`.

## Correo principal, aprobación y selección

| Estado del principal | Condición implementada | Tratamiento derivado del contrato |
|---|---|---|
| `CONFIGURACION_INSUFICIENTE` | IDs de plantilla/destinatario insuficientes o repositorio diagnóstico informa configuración faltante. | Distinguir configuración de dato vacío; no ofrecer edición local como reparación. |
| `AUSENTE` | Lectura correcta con correo vacío tras resolver configuración. | Mostrar ausencia y bloqueo. |
| `INVALIDO` | `MailAddress.TryCreate` falla o su dirección no coincide con el valor completo. | No sustituir ni normalizar desde el cliente como válido. |
| `VALIDO` | Valor no vacío aceptado por esa comprobación. | Solo lectura; no se comprueba remotamente existencia del buzón o entrega. |

Cualquier estado distinto de `VALIDO` agrega `PREPARACION_CORREO_PRINCIPAL_NO_DISPONIBLE`, incluso cuando el canal no exige envío electrónico. No hay aquí una ruta de corrección del principal ni una pantalla de destino acreditada: no inventar un enlace de navegación.

Mapeo real de solicitudes: 4 → `ANULADA` aun con fecha; 0 sin fecha de decisión → `PENDIENTE`; 1 con fecha → `APROBACION_NO_VERIFICADA`; 2 → `DESFAVORABLE`; 3 → `ARCHIVADA`; resto → `DESCONOCIDA`.

Una solicitud `PENDIENTE` agrega `PREPARACION_APROBACION_PENDIENTE`. En todos los demás casos se agrega `PREPARACION_APROBACION_NO_VERIFICADA`. **El código actual siempre agrega un bloqueo de aprobación**: ni una lista vacía, ni una fecha, ni un estado histórico acreditan aprobación documental vigente.

Firmantes: se leen autorizaciones actuales, se agrega la identidad del gestor, se excluyen IDs no positivos/nombres vacíos, se agrupa por ID tomando el primero y se ordena por ID. Se conserva el último firmante del formato solo si aún está autorizado; la ausencia de selección no habilita escoger actor, primer candidato o certificado por defecto. Cero candidatos agrega `PREPARACION_SIN_FIRMANTES`.

Tipos: `ra_tipo_respuesta.estado=1`, orden por `orden`, límite 500. Vacío correcto agrega `PREPARACION_TIPOS_VACIOS`. Las listas limitadas no acreditan exhaustividad y esta API no ofrece paginación.

## Estados UI y manejo de errores

Los nombres siguientes son **conceptuales**, no enums ni componentes React existentes.

| Estado conceptual | Condición observable | Acciones compatibles |
|---|---|---|
| Cargando | GET pendiente. | Evitar datos de un contexto anterior. |
| Sesión requerida | HTTP 401. | Resolver sesión con el cliente existente. |
| Rechazado | HTTP 400/403/409. | Mensaje funcional y correlación si está disponible. |
| Fallo de lectura | HTTP 500 o fallo de transporte. | Nueva lectura explícita; un fallo de transporte puede no contener AppResponses. |
| Datos con bloqueos | 200 y `data.bloqueos` no vacío. | Mostrar contexto, principal, aprobación, listas y razones; confirmar deshabilitado. Es el éxito funcional alcanzable con el agregado de aprobación actual. |
| Datos sin bloqueos | Posibilidad del DTO, pero no alcanzada por `ComponerPreparacionAsync` debido al bloqueo de aprobación incondicional. | No presentarlo como rama probada ni como confirmación habilitada. |
| Consulta obsoleta | Cambió el contexto antes de recibir la respuesta. | Descartar resultado anterior; implementación y prueba React pendientes. |

Priorizar `errors[].UserMessage` para fallos de acción/filtro; `message` es un código estable. Los bloqueos usan `data.bloqueos[].userMessage`. `meta.Metadata` contiene soporte seguro (`Stage`, `Operation`, `TechnicalDetail`, `TechnicalCode` solo cuando se conoce). No convertir ese detalle en mensaje funcional ni registrar correo, nombres, radicado, HTML, JWT o payload completo.

El backend no escribe mensajes en la Console del navegador. El diagnóstico se observa en Network, también en Production, para las respuestas que produce esta frontera. Un logger frontend sería implementación adicional no acreditada aquí.

### Cancelación y consistencia

`Get` pasa `ct` a `Preparar`. Las nuevas lecturas comprueban cancelación antes y después de `IDapperCrudEngine.GetAllAsync<T>`, pero esa firma no recibe token: no se garantiza cancelar SQL ya iniciado. Las sobrecargas legacy de correo, firmas y tipos tampoco reciben token. Las consultas no comparten transacción de snapshot; la referencia no prueba atomicidad entre lecturas.

## Frontend existente inspeccionado y brecha de integración

Repositorio `DocuArchiCore.react`, checkout `D:/imagenesda/React/DocuArchiCore.react`, commit inspeccionado `07f93dc22870695e639b45908774611c3fcef0be`. Las rutas siguientes son relativas a ese repositorio. La búsqueda en `src` de `/preparacion`, `referenciaPreparacion`, `puedeConfirmar` y `PreparacionRespuesta` no encontró referencias. Esto acredita la ausencia de referencias con esos nombres en ese checkout, no el estado de otros despliegues o ramas.

| Tipo | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |
|---|---|---|---|---|---|---|---|
| Función | `src/modules/gestionCorrespondencia/services/solicitaEstructuraRespuestaIdTarea.service.ts` | No aplica | `getSolicitaEstructuraRespuestaIdTarea` | `idTareaWf: number` | `Promise<SolicitaEstructuraRespuestaIdTareaResponse>` | GET legacy `/api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea` con query `idTareaWf`. | `clienteApi.get`; diagnóstico resumido de estructura. |
| Hook | `src/modules/gestionCorrespondencia/hooks/useEstructuraRespuestaIdTarea.ts` | No aplica | `useEstructuraRespuestaIdTarea` | `idTareaWf?: number` | `UseEstructuraRespuestaIdTareaResult` | Habilita consulta solo con ID finito positivo; `retry:false`, `staleTime:5000`; acepta `success/Success`, normaliza objeto/lista y usa primer elemento. | TanStack `useQuery`, servicio legacy y adaptador. |
| Función | `src/modules/gestionCorrespondencia/adapters/mapEstructuraRespuesta.ts` | No aplica | `mapEstructuraRespuesta` | `item?: SolicitaEstructuraRespuestaBackendItem` | `GestionRespuestaEstructuraRespuesta` | Mapea radicado, destinatario, trámite e IDs con variantes de casing; valida ID de ruta positivo. | Tipos de estructura legacy. |
| Alias de tipos | `src/modules/gestionCorrespondencia/types/gestionRespuestaEstructura.types.ts` | `GestionRespuestaEstructuraRespuesta`, `SolicitaEstructuraRespuestaBackendItem` | Tipos de estructura legacy | No aplica | `SolicitaEstructuraRespuestaIdTareaResponse = ApiResponse<SolicitaEstructuraRespuestaBackendItem[]>` | Modelo de estructura; no contiene el contrato nuevo de políticas y aprobación. | Servicio, hook y adaptador anteriores. |

El hook devuelve `estrucTuraRespuesta`, `loading`, `fetching`, `error`, `isEmpty`, `isEmptyLatched` y `resolved`. El vacío queda enclavado para la tarea hasta cambiar de ID. Su función de consulta no propaga un AbortSignal al servicio. `normalizeError` construye un Error con HTTP y destino para errores Axios; no hay evidencia de que ya trate `AppError.UserMessage` de preparación.

Se inspeccionó además el tramo de selección de contexto en `src/modules/gestionCorrespondencia/routes/GestionCorrespondenciaRoute.tsx`: llama ese hook legacy, deriva los estados existentes `loading`, `ready` y `blocked-empty`, y entrega `idTareaWf`, `idRutaWf`, radicado e ID de respuesta al detalle. Esta revisión del tramo no es una auditoría completa de la ruta ni del editor. El contenido principal existente utiliza editor y documentos; no demuestra un formulario de preparación conectado.

La nueva API necesita su propio contrato de consumo y manejo de bloqueos. Los componentes compartidos existentes no prueban que estén conectados a este GET. Este cambio solo documenta la brecha: no modifica React. Los símbolos TypeScript anteriores fueron inspeccionados estáticamente; están fuera de la resolución automática C# de esta entrega y no aparecen como participantes `[code]` en los diagramas. No se declara inventario exhaustivo de todo React ni validación estructural automática de esos símbolos.

## Checklist de validación y pendientes

| Verificación | Evidencia / estado |
|---|---|
| Ruta, autorización, filtro, nulabilidad y casing | Fuentes de la tabla inicial y [05-Contratos-Api.md](05-Contratos-Api.md). |
| Respuestas, bloqueos, causa y Production | Evidencia histórica [06-Pruebas-Implementacion.json](Evidencias/06-Pruebas-Implementacion.json); no se presenta como nueva ejecución en esta revisión. |
| Login/JWT real y lecturas | Evidencia histórica [09-E2E-Login-Real.json](Evidencias/09-E2E-Login-Real.json); no es una prueba visual React. |
| Símbolos y sintaxis de diagramas | 9 pruebas C# correctas, 0 fallidas/omitidas; 363 símbolos en 24 fuentes y seis diagramas requeridos. 12 controles Node correctos, incluidos fixtures negativos y YAML. Comandos y alcance en [08-Validacion-Documentacion.md](08-Validacion-Documentacion.md) y [evidencia](Evidencias/13-Revision-Documentacion.json). No es una prueba visual o funcional React. |
| Servicio/hook React que consume `/preparacion` | No encontrado en el checkout inspeccionado; el consumidor existente consulta la estructura legacy, como se detalla arriba. Integración pendiente. |
| Modal, carga, descarte de consultas tardías y controles | Implementación/verificación visual React pendiente; no se afirma uso efectivo de AppModal, AppCheckbox o TanStack Query para esta API. |
| Navegación para corregir principal | No se acredita una ruta o pantalla concreta. |
| Confirmación, persistencia de elecciones, firma, expediente y envío | Fuera de esta implementación. |

La prueba automática de documentación valida existencia y correspondencia estructural. No demuestra por sí sola fidelidad completa del comportamiento, cobertura de todos los casos de uso ni interacción visual frontend.
