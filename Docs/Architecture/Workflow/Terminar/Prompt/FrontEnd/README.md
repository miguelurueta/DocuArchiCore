# Prompts de implementación — Frontend de terminación Workflow

Esta serie implementa el consumidor React de `Workflow / Terminar` en cortes dependientes. Parte de la exploración de frontend y de los prompts Backend; no autoriza reutilizar WebForms ni convertir el navegador en fuente de verdad.

## Repositorio y punto de integración

- Repositorio objetivo inspeccionado: `D:/imagenesda/React/DocuArchiCore.react`.
- Módulo reutilizable destino: `src/modules/Workflow/Terminar/`.
- Primer consumidor: `src/modules/radicacion/`, en la ruta `RADICACION_ROUTES.documentos(idEstadoRadicado)` (`/dashboard/radicacion/registro/:idEstadoRadicado/documentos`).
- Punto de composición documental: `RadicacionPostRegistroPage → CapDocument → RadicacionDocumentosPanel`. Su activación corresponde a FE-RT-01: primero política por `idEstadoRadicado`, después el recorrido autorizado. La presencia de `idTareaWorkflow` no habilita por sí sola el preview ni el comando.

`DocuArchiCore.Web` es un shell legacy opcional y queda fuera de esta serie salvo decisión explícita.

## Orden de ejecución

Como capacidad transversal previa a integrar el diagnóstico ampliado, implementar
[FE transversal — Diagnóstico aditivo y compatible](../../../../Core/Prompts/FE-diagnostico-errores-aditivo-compatible.md).
Workflow reutiliza sus extractores; no crea un parser particular de Metadata. Este
corte conserva mensajes/errores de módulos existentes y centraliza la corrección del
logger mencionada en FE-05 y FE-RT-13, sin repetirla en cada consumidor. No bloquea
la construcción independiente del preview ni sustituye gates backend.

| Orden | Prompt / entrega | Motivo y límite |
|---:|---|---|
| 1 | [FE-01 — Preview y conectores declarativos](01-preview-y-conectores-declarativos.md) | Construye contratos, servicio, query y selector reutilizable con AppTable; sin activar todavía el consumidor Radicación. |
| 2 | [FE-02 — Requisitos y confirmación](02-requisitos-y-confirmacion-sin-mocks.md) | Prepara la selección y requisitos autorizados; todavía sin POST. |
| 3 | [FE-03 — Ejecución idempotente del conector](03-transicion-normal-idempotente.md) | Confirma la selección sin clasificarla; backend ejecuta Normal/Final y el núcleo valida ambos resultados. |
| 4 | [FE-04 — Resultado final confirmado](04-finalizacion-explicita.md) | Completa presentación y reconciliación de tipo Final; no agrega otro comando ni clasificación previa. |
| 5 | [FE-RT-01 — Política y composición de Radicación](../../../../Radicacion/TerminarTarea/Exploracion/PromptFront/01-politica-terminacion-y-acciones-workflow.md) | Activa el consumidor mediante política; reutiliza el núcleo e incorpora destino gestionado sin selector ni cliente paralelo. |
| 6 | Ítem 10 / FE-RT-10, incorporado en FE-RT-01 | Verifica guardias por modo y acceso desde el consumidor completo sin tarea Workflow. No requiere otro prompt ni implementación duplicada. |
| 7 | [FE-RT-13 — Terminar radicado](../../../../Radicacion/TerminarTarea/Exploracion/PromptFront/13-implementar-terminar-radicado-close-radication.md) | Agrega el comando independiente de Radicación tras SCRUM-422 y las guardias; no usa conectores. |
| 8 | [FE-05 — Rollout, errores y evidencia](05-rollout-errores-y-evidencia.md), más pruebas FE-RT-01/13 | Consolida regresión y E2E del consumidor; no sustituye pruebas de cada corte ni gates backend. |

Los pasos 1–4 construyen y prueban la API pública del núcleo sin activar el flujo en
Radicación. Sus pruebas de consumidor definitivas se completan en los pasos 5–8;
registrarlas como pendientes hasta entonces, nunca como aprobadas por mocks. Esto
evita una dependencia circular entre núcleo y política. No crear una pantalla operativa
alternativa para eludir la política.

El orden no sustituye contratos/gates backend. Antes de activar el comando manual, el
cliente debe manejar ambos resultados que el servidor puede producir; no puede ofrecer
un supuesto modo «sólo Normal» filtrando un tipo ausente del preview. Destino gestionado
tiene sus propios gates. Registrar capacidades pendientes y no declarar completado un
recorrido bloqueado. La seguridad y las pruebas focales se aplican desde cada paso.

## Composición y responsabilidades

FE-RT-01 es dueño de la política, adaptación y composición visual de Radicación.
FE-01…FE-04 son dueños del núcleo reutilizable de conectores, preparación y comando
Workflow; no importan Radicación. FE-RT-13 es dueño del comando de cierre de Radicación.
Compartir primitivas de UI y errores no significa compartir identidades o intenciones.
Un conector `Final` no equivale a `CloseRadication`.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Esta secuencia consume APIs existentes; no autoriza cambiar contratos
backend. Aplicar la [norma ERR-01…ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md)
al contrastar evidencia backend y consumidores: conservar Code, UserMessage, RequestId,
significado de message, casing y estados HTTP; exigir pruebas de compatibilidad,
sanitización, propagación de causa, correlación y Production del backend correspondiente.
Los prompts de esta serie deben leerse con este README. Incluir la norma y referencias
de evidencia/commits en traspasos; no atribuir cumplimiento runtime a prompt-review.

## Reglas transversales

- Usar React, TypeScript, `clienteApi`, React Query y componentes existentes; inspeccionar las convenciones antes de crear archivos.
- Separar `types`, `services`, `hooks` y componentes dentro de `Workflow / Terminar`. Una página o modal consumidor no llama Axios directamente ni duplica esa capacidad.
- El cliente propone sólo `idConector`, `tokenVersion` y campos declarados explícitamente por el contrato. No recibe ni deriva datos de seguridad o enrutamiento.
- Mostrar únicamente `UserMessage` sanitizado. Conservar `Code` y `requestId` para soporte sin imprimir payloads, tokens, SQL, alias o datos documentales sensibles.
- No usar datos estáticos locales como datos operativos ni confirmar correo/certificado localmente.
- Nunca reintentar una transición con una key nueva de forma automática, ni ejecutar la ruta legacy como fallback.
- El servidor evalúa feature flags, permisos, atomicidad, DryRun y rollout. El cliente no los decide ni los puede forzar.
- Cada prompt debe añadir pruebas focales con Vitest/Testing Library y ejecutar `npm test -- <archivos>` y `npm run build` cuando el repositorio y dependencias lo permitan.

## Flujo objetivo

```text
Abrir experiencia posterior al registro
  -> GET política por idEstadoRadicado (FE-RT-01)
     -> WorkflowConnectorSelection: FE-01/02 -> comando común FE-03
        -> backend resuelve Normal/Final -> FE-04 presenta Final confirmado
     -> WorkflowManagedDestination: confirmación gestionada, sin conectores
     -> CloseRadication: FE-RT-13 -> POST /cierre, sin Workflow
  -> éxito confirmado del comando correspondiente
  -> consumidor sincroniza contexto, política y vistas relacionadas
```

El preview es de solo lectura. La escritura para `Normal` requiere BE-03 y sus gates; `Final` requiere BE-05 y sus decisiones. `Automatico` y `Reasignacion` siguen diferidos.
