# 15 — Implementar reversión controlada de respuesta en React

## ROL ESPERADO

Actúa como desarrollador senior React y TypeScript e implementa esta capacidad en `D:/imagenesda/React/DocuArchiCore.react`, respetando instrucciones locales, design system y cambios previos del usuario. Entrega código, pruebas y documentación técnica: un diagnóstico o una propuesta sin implementación no satisface este prompt. Este archivo es documentación del coordinador y no autoriza modificar backend ni proveedor de correo.

## CONTEXTO Y DEPENDENCIAS

Leer [reglas aprobadas](../../Exploracion/Exploracion-Reversion-Controlada-Respuesta.md), [BE-14](../BackEnd/14-BE-reversion-controlada-respuesta.md), [barrera histórica BE-16](../../../IntegracionContextoHistorico/Prompts/BackEnd/16-BE-integracion-ciclo-respuesta-historico.md), [preparación FE-11A](../../../Implementacion/FrontEnd/11A-FE-preparacion-formulario.md), [progreso FE-11](../../../Implementacion/FrontEnd/11-FE-formalizacion-respuesta.md) y [ubicación contrastada](../../../Exploracion/Exploracion-Progreso-Formalizacion-React.md).

Leer además la [guía frontend del backend implementado en SCRUM-472](../../../../../../../GestionCorrespondencia/GestionRespuesta/Core/SCRUM-472-preparacion-formulario/06-Documento-Tecnico-Frontend.md). La revisión base inspeccionó React `07f93dc22870695e639b45908774611c3fcef0be`; revalidar HEAD, archivos y contratos antes de editar. No extrapolar ese checkout a otros despliegues.

### Puntos reales de implementación

Las rutas siguientes son relativas al repositorio React; las abreviadas pertenecen a `src/modules/gestionCorrespondencia/`:

| Área | Archivo | Evidencia de partida y trabajo requerido |
|---|---|---|
| Contexto de tarea | `routes/GestionCorrespondenciaRoute.tsx` | Resuelve estructura legacy y entrega tarea/respuesta al detalle; revisar gate de carga, vacío enclavado y respuestas tardías. |
| Composición | `pages/GestionRespuesta.tsx` | Monta MainTabContent y provider documental en tabs/parallel. Completar propagación de cambios pendientes. |
| Acción/editor | `components/gestionRespuestaMainTab/GestionRespuestaMainTabContent.tsx` | Toolbar real, tarea por props, respuesta desde `useGestionRespuestaDocumentos`, guardado y estado dirty existentes. Punto inicial de integración. |
| Formulario actual | `components/gestionRespuestaMainTab/modalGestionDocumento/GestionDocumentoModal.tsx` | Recibe solo `open/onClose` y contiene catálogos/metadatos fijos. No acredita FE-11A integrado. |
| Confirmación actual | `components/gestionRespuestaMainTab/modalGestionDocumento/ConfirmacionEnvioModal.tsx` | Muestra éxito y genera TXT local sin acreditar operación backend. No usar como resultado de reversión. |
| Consultas | `hooks/useEstructuraRespuestaIdTarea.ts` y `services/solicitaEstructuraRespuestaIdTarea.service.ts` | TanStack Query y cliente existentes; consultan estructura legacy por tarea, no preparación de reversión. |
| Errores | `utils/gestionRespuestaAppResponseError.ts` y `src/shared/api/appResponseError.ts` | Reutilizar adaptador de mensajes/diagnóstico; comprobar compatibilidad con el contrato consumidor. |
| Permisos | `src/app/auth/Infraestructura/authClaimsAdapter.ts` | Existen `extractEffectivePermissions` y `hasPermissionClaim`; revalidar su uso y sesión real. |

`pages/GestionCorrespondencia.tsx` maneja reasignación, que no equivale a reversar. `wf.respuesta.reversar` existe en backend; acreditar su exposición en sesión/claims, sin confundirlo con permisos de reversión de radicación o correspondencia.

### Distinción obligatoria de preparaciones y activación

SCRUM-472 implementó `GET /api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/preparacion?idTareaWf={idTareaWf}` para preparar la formalización. Es lectura sin escrituras: no requiere `Idempotency-Key`, no devuelve `operationId`, no inicia polling y no formaliza/reversa ni guarda selecciones. `puedeConfirmar` siempre es `false`; el servicio inspeccionado siempre agrega bloqueo de aprobación. `referenciaPreparacion` no concede autorización ni acredita snapshot transaccional entre lecturas. El permiso de esa lectura es `ra.gestion.respuesta`, distinto del de reversión.

No usar esos bloqueos, `puedeConfirmar` o esa referencia como elegibilidad/versionado de reversión. Las políticas de firmante/correo/casillas no prueban ausencia de envío ni posibilidad de reversar. La preparación de reversión debe venir de BE-14 y tener su propio contrato publicado. No agregar una regla de aprobación desde React para compensar información faltante.

FE-11A es dueño de conectar SCRUM-472 y retirar datos/éxitos simulados del formulario inicial; no duplicar ese trabajo en FE-15 ni hacer que la carga inicial dependa de reversión. Si FE-11A ya existe al ejecutar, reutilizar su servicio/claves para refrescarlo después del resultado real; si no existe, registrar la dependencia.

Para activar la mutación se requieren preparación/ejecución BE-14, consulta/recuperación durable y evidencia backend de barrera de envío y vigencia histórica BE-16. Reutilizar FE-11 solo si sus piezas están implementadas y son compatibles con reversión. Si falta backend, completar las piezas frontend independientes contra contratos acordados y verificables en pruebas aisladas, manteniendo la mutación no operativa; no inventar contratos públicos para rellenar dependencias ni declarar integración completa.

## OBJETIVO

Ofrecer Reversar respuesta como acción independiente de reasignar, devolver envío, reintentar formalización y terminar tarea. Consultar impacto real, exigir motivo y confirmar; mostrar seguimiento durable y conservar radicado, antecedentes y documentos.

## IMPLEMENTACION REQUERIDA

1. **Fijar contratos de consumo.** Inspeccionar OpenAPI/documentación y código disponibles de BE-14 y seguimiento. Registrar rutas/métodos, casing, DTOs serializados, permiso, límite del motivo, referencia/versionado, clave idempotente, estados terminales, conflictos y correlación. Incluir recuperación por operación y por respuesta/tarea tras perder la respuesta del comando. Distinguir implementado, contrato acordado y dependencia pendiente; no deducir rutas de reversión desde SCRUM-472 ni elegir límites/códigos por conveniencia.

2. **Implementar piezas y comando contextual.** Reutilizar `clienteApi`, TanStack Query y adaptadores. Añadir tipos, servicio, hooks y componentes dentro del módulo según convenciones existentes, evitando duplicados. Integrar acción secundaria «Reversar respuesta» en la toolbar de MainTabContent. No usar Enviar, reasignar, devolver envío o terminar tarea para reversar. No inventar action IDs ni registros de menú en BD. Obtener tarea por contexto/props y respuesta desde el provider vigente; no confundirlas con IDs de imagen, documento o ruta. Sin permiso o contrato operativo no ofrecer una mutación ejecutable. Actor, tenant y autorización por objeto pertenecen al servidor.

3. **Completar protección del borrador.** Revalidar y conectar `GestionCorrespondenciaRoute -> GestionRespuesta -> GestionRespuestaMainTabContent`: la ruta entrega `onEditorDirtyChange` y MainTabContent lo emite, pero la página inspeccionada no lo reenvía. Probar el enlace. Bloquear confirmación con edición pendiente, guardado en curso o versión remota por resolver; permitir resolver mediante acciones reales de guardado/conflicto y luego consultar otra vez el impacto. No guardar, descartar o sobrescribir automáticamente por abrir el modal, invalidar una consulta o recibir una respuesta tardía. Conservar protección de navegación/cierre.

4. **Consultar preparación real de reversión.** Abrir AppModal y consultar BE-14 con contexto vigente. Usar claves de consulta por identidad y scope de sesión/empresa del repo, cancelación GET y descarte de respuestas de otro contexto. Limpiar datos sensibles al cambiar sesión/contexto; caché no sustituye revalidación. Mostrar radicado conservado, estado/tarea, versión/documento, antecedentes/incorporación preservados e intenciones cancelables. No reconstruir el impacto desde la preparación de formalización ni usar valores fijos. Diferenciar carga, denegación, bloqueo funcional, error técnico, elegibilidad y obsolescencia; ausencia de información nunca habilita confirmar.

5. **Validar motivo y explicar efectos.** Mostrar bloqueos backend de tarea terminada, envío ejecutado/incierto, aprobación incompatible, concurrencia o información insuficiente. No inferir elegibilidad desde ESTADO_ENVIO=0, fecha no nula, devolución de envío o semáforo. Motivo obligatorio con límite real, validación accesible y sin truncado silencioso. Explicar conservación de radicado, documento firmado e incorporación como antecedentes, nueva versión/formalización y plazos sin reinicio; cancelación solo de intenciones acreditadas como no ejecutadas. No pedir credenciales administrativas ni enviar `valida_usuario`; no prometer revocar firma, borrar expediente o retirar correo enviado.

6. **Ejecutar y recuperar con idempotencia.** Confirmar solo con permiso, contexto consistente, edición resuelta, preparación vigente/elegible y motivo válido. Enviar identidad, motivo, referencia/versionado y clave según DTO BE-14; bloquear doble clic y solicitudes simultáneas. Misma intención conserva clave y contenido. Tras timeout o pérdida de respuesta localizar resultado persistido antes de crear otra intención; no repetir POST automáticamente ni convertir fallo de transporte en reversión fallida. Si falta certeza, mostrar recuperación pendiente y bloquear otra ejecución incompatible. Ante cambio de motivo/versionado aplicar política contractual; ante conflicto refrescar impacto y exigir confirmación renovada. No persistir motivo, documentos ni payload sensible en localStorage, ni estado autoritativo del backend.

7. **Conectar progreso durable.** Reutilizar componentes/hook FE-11 implementados y compatibles; distinguir tipo reversión de formalización/cierre/entrega. La consulta vive fuera del modal y debe poder recuperarse tras recarga mediante contrato autorizado. Una sola consulta compartida por operación en tabs/parallel; sin polling duplicado/solapado ni timers, porcentaje o ETA ficticios. Aplicar cancelación de GET, backoff, pausa oculto/offline, actualización al volver y parada en terminal/revocación según contrato. Descartar otro ID o menor versión. Un fallo GET deja el último snapshot desactualizado; no transforma trabajo remoto en fallido. Cerrar consulta no cancela la operación.

8. **Presentar resultado autoritativo.** Mostrar en curso, bloqueada, incierta o en reconciliación conforme al backend. Aceptación HTTP, cierre de modal o limpieza de campos no acreditan finalización. Declarar completada únicamente cuando BE-14 confirme terminal y barreras de vigencia/envío. Distinguir fecha/hora actuales nulas de la formalización anterior en auditoría; no restaurar valores cacheados para aparentar vigencia. No habilitar reapertura ni corrección posterior al envío.

9. **Refrescar consumidores conservando historia.** Tras finalización confirmada, invalidar claves reales de respuesta, estructura/bandeja, editor/documento, preparación de formalización si existe y seguimiento, por identidad. Revisar el vacío enclavado `isEmptyLatched` del hook legacy antes de elegir refresco; no transferirlo como bloqueo permanente a la reversión. Sin reload global ni sobrescritura de borrador. Etiquetar «Antecedente reversado» frente a versión vigente con lecturas/descargas autorizadas. No modificar PDF firmado ni copiarlo como nueva respuesta. Recuperar nueva elaboración/borrador según contrato, conservando radicado y política de nueva aprobación/firma; no inventar rutas de historial o recuperación.

10. **Completar interacción accesible.** Reutilizar AppModal/AppToolbar/inputs, foco inicial/restaurado, teclado, labels, errores asociados y móvil. Estados anunciados sin ruido; no superponer confirmación y progreso. Mantener las reglas en el módulo de dominio, sin introducirlas en el núcleo preview o UI genérica. No modificar Jira, proveedor de correo, datos maestros ni implementar APIs faltantes dentro de este corte frontend.

### Ubicación esperada de piezas nuevas

Después del inventario, si no existen equivalentes, usar dentro de `src/modules/gestionCorrespondencia/`: `types/reversionRespuesta.types.ts`, `services/reversionRespuesta.service.ts`, `hooks/usePreparacionReversionRespuesta.ts`, `hooks/useOperacionReversionRespuesta.ts` y `components/reversionRespuesta/ReversionRespuestaModal.tsx`. Son archivos propuestos para esta implementación, no componentes ya disponibles. Ajustar nombres a convenciones comprobadas, conservar la separación tipos/servicio/hooks/presentación y registrar la ubicación final. Ubicar pruebas junto a los tests reales del módulo, sin introducir rutas backend en React.

## REGLAS DE ARQUITECTURA Y CALIDAD FRONTEND

- Aplicar Clean Architecture y SOLID con separación de responsabilidades: UI para presentación e interacción, hooks para orquestación, services para transporte con `clienteApi`, adapters para mapping y types para contratos tipados. Mantener dependencias hacia contratos estables y responsabilidad única; no introducir capas vacías ni una infraestructura paralela.
- Usar TypeScript estricto en modelos, props, eventos, errores y DTOs; no introducir `any`, casts amplios ni supresiones para ocultar contratos desconocidos. Validar datos externos como `unknown` antes de consumirlos y conservar las comprobaciones estrictas existentes.
- Seguir convenciones React y patrones existentes del repo para componentes, hooks, services, adapters, imports, estilos y pruebas. Esta capacidad pertenece al módulo funcional: ubicar sus piezas en `src/modules/gestionCorrespondencia/components/reversionRespuesta/`, `src/modules/gestionCorrespondencia/hooks/`, `src/modules/gestionCorrespondencia/services/`, `src/modules/gestionCorrespondencia/adapters/` y `src/modules/gestionCorrespondencia/types/`, según responsabilidad y reutilización comprobada. Reutilizar componentes compartidos desde su ubicación existente en `src/app/Components/` o `src/shared/`; mantener reglas de reversión dentro del dominio.
- Declarar ownership del estado y fuente única de verdad: provider/editor para borrador, TanStack Query para snapshots remotos y estado local del modal para motivo e interacción. No duplicar estado derivado; derivar elegibilidad, bloqueos y progreso de contratos y contexto vigentes. Conservar la propagación explícita de dirty y la consulta compartida fuera del modal.
- Usar keys estables de dominio en listas dinámicas de bloqueos, intenciones y antecedentes; no usar índices como key ni generar identidades aleatorias en cada render. Si el contrato no proporciona identidad suficiente, registrar la limitación y resolverla sin inventar IDs de negocio.
- Revisar re-renders innecesarios y estabilidad de props, callbacks y objetos al integrar toolbar, editor, visor y tabs/parallel. Aplicar memoización solo con impacto justificado; no cambiar keys, provocar remount ni reinicializar el editor para refrescar la operación.
- Aplicar reglas de validación de formulario, props, contexto y datos requeridos: identidad vigente, permiso, motivo y límite contractual, preparación/versionado, edición y guardado. Resolver estados inválidos con errores controlados y confirmación bloqueada, sin reemplazar la validación autoritativa del backend.
- No agregar librerías nuevas si las dependencias existentes cubren la necesidad. Cualquier dependencia nueva requiere documentar justificación, alternativa evaluada e impacto en mantenimiento, bundle y compatibilidad antes de incorporarla.

## RESTRICCIONES CRITICAS

Implementación exclusivamente frontend: no crear controllers, repositories, SQL, operaciones backend o proveedor ficticio para completar el flujo. No habilitar por datos locales o permiso visual; el servidor revalida objeto, empresa, área, versión y concurrencia. Conservar edición local y evidencia histórica. No modificar APIs, otros módulos, datos maestros o el núcleo preview por conveniencia de esta pantalla. Contratos no publicados y barreras no acreditadas son impedimentos de activación, no autorización para inventarlos.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Consumir contrato público BE-14 y adaptador común existente sin migrar otros módulos ni cambiar APIs. Leer [ERR-01 a ERR-08](../../../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md); las instrucciones del coordinador no se heredan automáticamente al repo React, por eso este traspaso incluye obligaciones de consumo, compatibilidad y evidencia.

Priorizar `errors[].UserMessage` y código estable; conservar semántica de `message`, casing, HTTP status y correlación `meta.RequestId`/header admitido. Los bloqueos SCRUM-472 usan `data.bloqueos[].code/userMessage`, distintos de errores; para reversión respetar contrato real. HTTP 200 puede contener impedimentos. Contemplar 401 del host y fallos de transporte sin sobre AppResponses. Desconocimiento/errores nunca habilitan la acción.

No comparar textos traducidos para decidir acciones ni mostrar TechnicalDetail, stack traces, rutas, SQL o datos personales como mensaje funcional. No registrar tokens, passwords, connection strings, motivos libres, contenido documental ni payload completo. Diagnóstico técnico seguro disponible en Network/Production pertenece al backend; conservar correlación sin prometer Console automática.

Al revisar disponibilidad BE-14 exigir referencias a evidencia ERR-01..08: respuestas HTTP serializadas, propagación de causa, sanitización, correlación, compatibilidad y Production, con rutas y commits revisados. En `architecture-review.json.apiErrorReview` declarar `scope:not_applicable` con razón para este cambio frontend sin cambios de API y enlazar revisiones backend disponibles. No certificar cumplimiento backend desde componentes o fixtures. Un PASS de prompt-review valida únicamente instrucciones textuales, no ejecución ni integración.

## PRUEBAS OBLIGATORIAS Y ACEPTACION

Inventariar y ampliar pruebas unitarias, de servicios/hooks y componentes reales del módulo y realizar exploración E2E registrando runners, cobertura reutilizable y decisión. Reutilizar Vitest, Testing Library y Playwright existentes; fixtures HTTP de contratos acordados y sanitizados, aislados de producción. No crear tests que copien implementación ni mocks activables como éxito real. Verificar resultados visibles y solicitudes. Justificación formal de herramientas: la interfaz se verifica con Playwright en React; `Tools/e2e-agent/` del coordinador puede aportar evidencia backend reutilizable, pero no sustituye E2E de UI ni debe copiarse como infraestructura nueva al frontend. E2E autorizado con BE-14 y seguimiento disponibles:
- Permiso ausente/revocado e ID ajeno; cero bypass mediante flag o solicitud directa.
- Modal de impacto correcto, radicado estable, motivo vacío/excesivo, cancelación de vista sin mutación.
- Tarea finalizada, envío devuelto pero previamente ejecutado, incertidumbre y aprobación bloquean según backend.
- Doble clic/timeout/recarga; recuperación de misma reversión sin repetición; preparación obsoleta y confirmación renovada.
- Envío/cierre concurrentes y operación pendiente de reconciliación sin éxito local.
- Nueva versión y formalización con mismo radicado, antecedente firmado e incorporación consultables; ningún reinicio visual de plazos.
- Query tardía de otra respuesta descartada, borrador sin guardar preservado, invalidación focal, accesibilidad/foco/móvil.
- Propagación dirty entre ruta/página/MainTabContent, guardado en curso y conflicto de versión remota; ninguna pérdida de borrador al consultar o invalidar.
- Regresión SCRUM-472: `puedeConfirmar:false` y su referencia no autorizan ni sustituyen preparación de reversión; la lectura inicial no emite POST ni inicia progreso durable.
- Consulta compartida tabs/parallel, snapshot anterior, pausa offline/oculto, regreso y error GET sin cambiar el estado remoto a fallido.
- HTTP 200 bloqueado y 401 sin sobre; contrato/backend ausente deja la mutación no operativa, sin endpoints ni éxito inventados.

Ejecutar `npm.cmd run build` (incluye TypeScript), pruebas focales con `npm.cmd run test -- --run <archivos-reales>` y lint aplicable según convenciones locales. Seleccionar rutas después del inventario; no ejecutar placeholders literalmente. Documentar comandos/resultados y distinguir dobles, integración y E2E real. Escenarios de carreras, autorización y barrera histórica exigen backend real; no acreditarlos con tests de componentes. Las pruebas que reviertan datos requieren fixture identificado y ambiente autorizado.

## CRITERIOS DE ACEPTACION

Aceptar integración completa solo con contratos operativos, barreras de activación acreditadas y escenarios aprobados. Confirmar que la acción usa contexto real, los bloqueos provienen del backend, el borrador se preserva y la operación se recupera sin duplicación tras timeout/recarga. Si faltan dependencias, entregar piezas frontend comprobables y el impedimento preciso; no presentar compilación, fixtures o componente visual como reversión operativa.

## DOCUMENTACION TECNICA Y ENTREGABLE FINAL

Ubicar y actualizar documentación existente del módulo y su índice. Crear carpeta propia del ticket real bajo `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/` conforme a convenciones locales. Si el ticket frontend pertenece al proyecto SCRUMCORE, el patrón es `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/SCRUMCORE-000-reversion-controlada/`, donde `000` es únicamente un marcador que debe sustituirse por el número real antes de crear esa carpeta. Usar la clave real si pertenece a otro proyecto. Mientras no exista ticket usar `docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/15-reversion-controlada/`; no inventar SCRUM ni SCRUMCORE, consultar o modificar Jira como parte de esta implementación.

Enlazar SCRUM-472/FE-11A como antecedentes, manteniendo separados los cambios, contratos, pruebas y evidencias de esta reversión. No acumular esta entrega en la documentación original de SCRUM-472. Enlazar BE-14/BE-16, aprobación de reglas, documentación frontend de los backend y commits React/backend inspeccionados. Registrar evidencia accesible y limitaciones reales.

Organizar la carpeta propia con el siguiente paquete documental y contenido obligatorio:

| Archivo | Contenido obligatorio |
|---|---|
| `00-Indice.md` | Objetivo, alcance, componentes, hooks/adapters/servicios, módulos, dependencias y listado documental con enlaces al paquete y antecedentes. |
| `01-Arquitectura.md` | Decisiones arquitectónicas, reutilización, responsabilidades, desacople y alternativas descartadas; componentes de presentación, contenedores, hooks, servicios, adapters/mappers e infraestructura realmente utilizada. Explicar fronteras de dominio y ownership del estado. |
| `02-FlujoIntegracion.md` | Flujo desde usuario y renderizado hasta carga de datos, requests backend, responses, estado e interfaz UI; preparación, confirmación, recuperación, seguimiento compartido e invalidación focal. Documentar batch/lote solo si aplica al contrato real, sin introducir ejecución masiva. |
| `03-ContratoUploadYMapping.md` | Nombre heredado del paquete documental del validador; en esta entrega contiene el contrato de consumo de reversión. Documentar props, contexto, DTOs, request/response, modelos, transformación/mapping, deduplicación por identidad contractual, metadata/correlación y frontera frontend/backend. Incluir rutas/métodos publicados, permisos, límite del motivo, referencia/versionado, idempotencia, recuperación, query keys e invalidación. Upload no aplica a este corte y el nombre no autoriza implementarlo. Los callbacks onStored y onBatchComplete no participan en la reversión: no crearlos ni conectarlos para ejecutar, confirmar o refrescar esta operación; conservar sus contratos y efectos existentes si están presentes en el editor. Separar implementado, acordado y pendiente. |
| `04-EstadosErroresYAntiregresion.md` | Estado inicial, carga/loading, éxito autoritativo, errores, datos incompletos, estados parciales y respuestas inválidas; bloqueos, incertidumbre, obsolescencia y reconciliación. Antirregresión de borrador, dirty, remount, refresh, recargas silenciosas, duplicación y lógica heredada; no introducir soluciones temporales para aparentar integración. Documentar mensajes, códigos y correlación sin exponer diagnóstico sensible. |
| `05-PruebasEvidencia.md` | Pruebas unitarias, integración, manuales y E2E: comandos, resultados, evidencias sanitizadas, entorno/fixture autorizado, limitaciones y riesgos. Distinguir dobles de backend real y escenarios pendientes. |
| `06-Diagramas.md` | Diagramas Mermaid de componentes, secuencia, flujo principal, flujo alterno, casos de uso y estados. Enlazar archivos individuales en `Diagramas/` y representar las barreras de activación y recuperación reales. |
| `07-Metadata.md` | Clave real de ticket y proyecto (SCRUMCORE cuando corresponda; pendiente si no existe), branch/rama, fecha, estado, archivos modificados, prompts de origen, commits inspeccionados, dependencias, riesgos y deuda técnica. Registrar si la mutación quedó operativa y la evidencia o impedimento de cada barrera. |

Incluir en `01-Arquitectura.md` o `03-ContratoUploadYMapping.md` una tabla de funciones creadas/modificadas con columnas `Función | Ruta | Ubicación | Parámetros | Retorno | Errores | Responsabilidad`. Aplicarla a hooks, services, adapters/helpers y componentes públicos modificados; documentar parámetros, efectos y retornos reales. No llenar la tabla con funciones hipotéticas.

Si existen `01-Resumen.md`, `02-Cambios-Tecnicos.md` o `05-Pruebas.md` del mismo ticket, conservar sus referencias y enlazarlos desde el índice, evitando duplicar contenido. El paquete anterior organiza esta entrega; documentar únicamente funciones, componentes y operaciones que existan o se implementen efectivamente. Mantener `architecture-review.json.apiErrorReview` con la aplicabilidad frontend justificada y enlaces a evidencia backend, sin certificarla mediante fixtures.

En la respuesta final indicar código implementado, archivos afectados, pruebas/comandos/resultados, si la acción quedó operativa y qué contratos/evidencias faltan para activarla. No publicar, desplegar, mergear ni actualizar Jira por ejecutar este prompt.
