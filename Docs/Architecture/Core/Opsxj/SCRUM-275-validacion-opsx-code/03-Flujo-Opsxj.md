# Flujo OPSXJ

## Flujo Esperado

```text
opsxj:orchestrate:new
  -> genera proposal/design/spec/tasks/sync
  -> tasks.md nace alineado al backend-architecture-review
  -> implementacion
  -> revision arquitectonica
  -> architecture-review.json ligado al HEAD
  -> opsxj:orchestrate:publish
  -> gates existentes
  -> gate arquitectonico
  -> PRs satelite
```

## Reglas

- `orchestrate:new` debe generar tareas que prevengan deuda tecnica estructural.
- `Program.cs` no debe recibir nuevos registros DI de modulo; la tarea generada debe exigir extension method.
- Repositorios nuevos deben usar `DapperCrudEngine + QueryOptions`.
- Documentacion tecnica por SCRUM debe vivir bajo `Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`.
- Cambios grandes o end-to-end deben usar `Tools/e2e-agent/`.

## Publish

`opsxj:orchestrate:publish` requiere evidencia arquitectonica vigente cuando `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE` esta en `required`.

Si el usuario modifica codigo despues de la revision, el HEAD cambia y la evidencia queda desactualizada. En ese caso se debe ejecutar una nueva revision y regenerar `architecture-review.json`.

La evidencia puede quedar versionada como un commit propio. En ese caso, `architecture-review.json.commitSha` debe apuntar al commit revisado y el HEAD actual debe ser un commit que modifica solamente:

```text
openspec/changes/<change>/architecture-review.json
```

Si despues de ese commit de evidencia aparece otro commit de codigo, el gate vuelve a fallar por evidencia desactualizada.

## Modos

```text
required -> bloquea publish si falla el gate
advisory -> reporta fallos sin bloquear publish
off      -> desactiva explicitamente el gate
```

Default:

```text
required
```
