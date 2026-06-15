# Flujo OPSXJ

## Publish

`opsxj:orchestrate:publish` valida temprano que la estrategia de composicion de PRs sea cerrable.

Regla:

```text
si Strategy != docs_only
entonces debe existir PR Plan con final_integration + full_reconstruct
```

Objetivo: impedir que se publiquen PRs que luego fallaran en `archive`.

## Archive

`opsxj:orchestrate:archive` conserva el flujo oficial:

1. validar tareas;
2. validar revision OpenSpec;
3. validar estrategia PR;
4. ejecutar workspace guard;
5. validar merges de repos impactados;
6. limpiar artefactos temporales;
7. actualizar `sync.md`;
8. ejecutar archive;
9. limpiar worktrees, metadata, logs y locks.

La diferencia clave es el orden: la limpieza previa queda despues de validar merges.

## Squash merge

Cuando el commit de la rama SCRUM no queda como ancestro de `main`, el comando valida el PR de GitHub:

```text
sync.md -> PR -> GitHub merged=true
```

Si GitHub confirma el merge, el cierre continua.

## Evidencia tooling

Para cambios en `Tools/jira-open`, el flujo debe incluir evidencia formal:

```text
openspec/changes/<change>/tooling-governance.json
```

Esto reduce dependencia de titulos de PR, body de PR o mensajes de commit.
