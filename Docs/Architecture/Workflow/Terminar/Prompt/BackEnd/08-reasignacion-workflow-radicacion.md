# Prompt 08 — Reasignación coordinada de Workflow y Radicación

## CONTEXTO Y GATE

La reasignación legacy no es un conector Ruta/Flujo ni una terminación normal. Cambia
el responsable de la respuesta en Radicación, ajusta Workflow, puede balancear
usuarios y deja trazabilidad específica. Sólo puede implementarse tras G-06: política
aprobada de permisos, candidatos, relación Gestión/Workflow, propietario, respuesta
permanente, balanceo y auditoría.

## OBJETIVO

Implementar un caso de uso separado y auditable que permita reasignar una tarea activa
sin aceptar usuario, actividad, ruta, grupo o flags de balanceo desde el cliente.

## CONTRATOS

Exponer, tras autorización:

```text
GET  /api/workflow/tareas/{idTarea}/reasignaciones/destinos
POST /api/workflow/tareas/{idTarea}/reasignaciones
```

El `GET` devuelve candidatos opacos, nombre seguro y autorización requerida. El `POST`
recibe exclusivamente candidato opaco, motivo, `tokenVersion` e `Idempotency-Key`.
El servidor vuelve a resolver tarea, ruta, actividad, candidato, usuario Gestión,
usuario Workflow, permisos y reglas; nunca confía en valores técnicos del navegador.

## FLUJO DE ESCRITURA

```text
validar G-06, claims, tarea activa, permiso y candidato
  -> validar propietario, respuesta no permanente y relación Gestión/Workflow
  -> adquirir unidad WF + DA elegible o rechazar sin escribir
  -> BEGIN
       verificar token e idempotencia
       actualizar responsable en ra_respuesta_radicado
       actualizar estado/asignación Workflow resuelta en servidor
       aplicar balanceo aprobado
       insertar auditoría y log de reasignación
     COMMIT
```

Si la infraestructura exige atomicidad entre WF y DA, aplicar las mismas garantías de
G-01 del Prompt 03. No usar `id_conector = 0`, flags `activa_reasigna_*`, `Session`,
WebForms, SQL concatenado ni logs legacy como mecanismo de negocio.

## RESTRICCIONES Y PRUEBAS

- No reutilizar `POST .../terminaciones`, no crear sucesora y no clasificar la
  reasignación como `Normal`, `Automatico` o `Final`.
- Rechazar candidato no autorizado, tarea cerrada, propietario inválido, respuesta
  permanente, token obsoleto, idempotencia incompatible o unidad no elegible.
- Probar permiso, candidato alterado, concurrencia, misma key, rollback WF/DA,
  balanceo, auditoría y ausencia de doble reasignación.
- Aplicar .NET 10, Dapper parametrizado, `CancellationToken`, `AppResponses<T>`,
  `ErrorCatalog`, sanitización, DI modular y telemetría con `requestId`.

## ENTREGABLE

Entregar contratos OpenAPI, modelo de candidato opaco, caso de uso, unidad de trabajo,
errores sanitizados, pruebas de concurrencia/rollback y evidencia de G-06.
