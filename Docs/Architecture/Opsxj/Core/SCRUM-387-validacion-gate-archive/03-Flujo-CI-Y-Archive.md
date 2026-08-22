# Flujo CI y archive

```text
detect-plan ──► multirepo-build (sólo si es necesario) ──► validation-gate
     │                         publica schema 2                 │
     └── reutiliza atestación remota si sólo hay evidencia ──────┘
                                                               merge permitido
```

1. `detect-plan` fija el rango del evento, el manifest y el plan normalizado.
   Un cambio activo aporta su propio `build-manifest.json`, que fija los siete
   heads de la unidad funcional, incluido el commit funcional de
   `DocuArchiCore` que se debe reconstruir. La ruta de archive se habilita únicamente si
   el diff contiene el manifiesto archivado; no basta con que exista un
   manifiesto histórico en el repositorio.
2. Si no existe evidencia reutilizable, el workflow reutilizable construye la
   unidad inmutable y publica la atestación schema 2.
3. `validation-gate` se ejecuta siempre después del job pesado opcional. En el
   caso pesado descarga el artefacto del mismo run; en reutilización recibe la
   atestación remota que el detector verificó. El gate es el único check que se
   propone como requerido.
4. Un PR de archive usa primero el `runId` de validación de su estado
   orquestado. Si ese dato no quedó persistido, deriva la misma unidad desde
   `validationProfiles` del manifiesto inmutable y busca su atestación remota
   por nombre de artefacto. Después aplica la allowlist al diff del archive,
   incluido únicamente el `openspec/specs/<capacidad>/spec.md` sincronizado por
   ese archive marcado. No
   programa restore, build ni suite completa por abrir, sincronizar o fusionar
   el archive.
5. La revisión arquitectónica admite la SHA revisada o un equivalente de merge
   squash solamente cuando el diff entre ambos árboles contiene exclusivamente
   `architecture-review.json`; cualquier otra diferencia continúa bloqueando la
   publicación o el archive.
6. La recuperación idempotente considera sólo PRs abiertos para la rama de
   archive. Un PR cerrado es histórico: al reutilizar la rama, se crea un PR
   nuevo para el commit y las comprobaciones actuales.

## Archive idempotente

Antes de mover el cambio OpenSpec, el worktree dedicado versiona:

- intención de archive en `orchestration-state.json`;
- `operationalSnapshot.json` con rama de recuperación del PR;
- `flow-metrics.json`.

Todo entra en el único commit `opsxj: archive <change>`. La URL y número del PR
son observaciones remotas; si no se versionaron aún, `Resume` los recupera por
la rama `archive/<change>`. Se mantienen la verificación de `origin/main`, el
checkout llamador intacto y el cierre de Jira únicamente después de comprobar el
merge remoto.

El archive sólo se fusiona si el estado de checks contiene `Immutable validation
gate` exitoso. Un `docs_only` genérico no sustituye ese requisito.

Las tareas señaladas con `<!-- opsxj:post-publish -->` son acciones terminales
de entrega. Se excluyen de los gates de publicación y archive para evitar un
ciclo; cualquier otra tarea pendiente sigue bloqueando el flujo.
