# Prompt 09 — Cierre explícito de Radicación

## CONTEXTO Y GATE

`CloseRadication` cierra el registro de Radicación; no termina una tarea de Workflow,
no selecciona un conector y no equivale a `TransitionKind.Final`. Sólo puede
implementarse tras G-07, que aprueba su estado terminal, autorización, confirmación,
concurrencia, idempotencia y auditoría.

## OBJETIVO

Implementar el comando propio de Radicación que materializa una política previamente
resuelta por el Prompt 00, sin reutilizar el endpoint de terminación Workflow.

Una vez aprobado G-07, ejecutar el detalle transaccional y contractual del
[Prompt Backend 01 de CloseRadication](../../../../Radicacion/TerminarTarea/Exploracion/PromptBackend/01-implementar-close-radication.md),
incluido su DDL MySQL 5.1 adjunto. Ese documento especializa este gate; no define una
arquitectura paralela.

## CONTRATO

```text
POST /api/radicacion/estados/{idEstadoRadicado}/cierre
```

El request recibe `policyVersion` opaca y los datos funcionales de confirmación que la
política aprobada permita; `Idempotency-Key` es obligatorio. No recibe tarea Workflow,
conector, alias, estado final, plantilla, tipo documental, ruta, actividad ni usuario
destino. El backend vuelve a resolver el registro, la política `CloseRadication`, los
permisos y el estado seleccionable antes de escribir.

## FLUJO DE ESCRITURA

```text
validar G-07, claims, registro disponible y política CloseRadication vigente
  -> verificar token/policyVersion e idempotencia
  -> BEGIN en la unidad de Radicación aprobada
       actualizar condicionalmente el estado del registro
       insertar auditoría e idempotencia
     COMMIT
  -> devolver resultado de cierre
```

Un conflicto, una política obsoleta, una clave reutilizada con payload distinto, una
fila afectada inesperada o una excepción revierte la operación o impide iniciarla. No
se llama a `POST /api/workflow/tareas/{idTarea}/terminaciones` ni se inventa una tarea
desde datos del cliente.

## RESTRICCIONES Y PRUEBAS

- Probar autorización, registro no disponible, política distinta de `CloseRadication`,
  confirmación requerida, token obsoleto, doble clic, concurrencia, idempotencia y
  rollback.
- Verificar que el comando no lee ni modifica Workflow, conectores, sucesoras, outbox
  de Workflow o correo legacy, salvo una integración futura aprobada explícitamente.
- Aplicar .NET 10, Dapper parametrizado, `CancellationToken`, `AppResponses<T>`,
  `ErrorCatalog`, sanitización, DI modular y telemetría con `requestId`.

## ENTREGABLE

Entregar contrato OpenAPI, política de autorización y confirmación, modelo de
concurrencia/idempotencia, auditoría, pruebas focales y evidencia de G-07.
