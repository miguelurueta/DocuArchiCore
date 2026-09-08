# Prompts de implementación — Frontend de terminación Workflow

Esta serie implementa el consumidor React de `Workflow / Terminar` en cortes dependientes. Parte de la exploración de frontend y de los prompts Backend; no autoriza reutilizar WebForms ni convertir el navegador en fuente de verdad.

## Repositorio y punto de integración

- Repositorio objetivo: `D:\imagenesda\GestorDocumental\DocuArchiCore.react`.
- Módulo reutilizable destino: `src/modules/Workflow/Terminar/`.
- Primer consumidor: `src/modules/radicacion/`, en la ruta `RADICACION_ROUTES.documentos(idEstadoRadicado)` (`/dashboard/radicacion/registro/:idEstadoRadicado/documentos`).
- Punto de composición: `RadicacionPostRegistroPage → CapDocument → RadicacionDocumentosPanel`; recibe `idTareaWorkflow` del contexto documental de Radicación y reutiliza las primitivas de `src/modules/documentalWorkbench/`.

`DocuArchiCore.Web` es un shell legacy opcional y queda fuera de esta serie salvo decisión explícita.

## Orden de ejecución

1. [FE-01 — Preview y conectores declarativos](01-preview-y-conectores-declarativos.md)
2. [FE-02 — Requisitos y confirmación sin mocks](02-requisitos-y-confirmacion-sin-mocks.md)
3. [FE-03 — Transición normal idempotente](03-transicion-normal-idempotente.md)
4. [FE-04 — Finalización explícita](04-finalizacion-explicita.md)
5. [FE-05 — Rollout, errores y evidencia](05-rollout-errores-y-evidencia.md)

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
Abrir Documentos de un radicado con tarea Workflow activa
  -> GET preview autorizado
  -> elegir conector permitido y completar requisitos contractuales
  -> confirmar intención
  -> POST con tokenVersion + Idempotency-Key
  -> resultado confirmado por Workflow/Radicación
  -> refrescar el contexto documental y la vista de Documentos según resultado
```

El preview es de solo lectura. La escritura para `Normal` requiere BE-03 y sus gates; `Final` requiere BE-05 y sus decisiones. `Automatico` y `Reasignacion` siguen diferidos.
