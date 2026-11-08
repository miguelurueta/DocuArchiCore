## Context

`Invoke-OrchestrateNew` difiere satélites y registra estado 1.1. `Complete-OrchestratedArchiveAfterRemoteVerification` finaliza Jira antes de la conciliación, que solo cubre el coordinador. Las pruebas actuales permiten `completed` con conciliación pendiente. Véase proposal.md.

## Context Reference

`openspec/context/multi-repo-context.md` describe los siete repositorios. `repo-catalog.json` resuelve destinos habituales; un repo-map de ejecución no debe sustituir esos destinos. `OPSXJ_BACKEND_RULES.md` conserva contratos, CI y reconstrucción aislada. Solo se implementa tooling en DocuArchiCore; no hay métodos C# afectados, por lo que LEG-01..08 no requiere inventario de miembros ni renombrados. ERR-01..08 no aplica a contratos HTTP porque no se modifican APIs. Los futuros traspasos que modifiquen C# deben enlazar expresamente ambas normas.

## Goals / Non-Goals

Garantizar entrega local verificable, conservar trabajo y permitir reanudación tras fallos. No ejecutar altas ni mutaciones operativas, no arrancar servicios automáticamente durante archive, no sustituir CI, no garantizar interceptación de arranques manuales externos a OPSXJ. No publicar ni crear tickets sin instrucción del usuario.

## Decisions

### D-01 Política persistente y compatibilidad

Estado 1.1 recibe `localDelivery` aditivo con `policy=required`, `schemaVersion=1.0`, estado y checkpoints development/final. `new` no materializa satélites. Lectores aceptan estados anteriores como entrega no verificada; ninguna lectura concede PASS ni reescribe archivos históricos. Las rutas de cierre usan el guard común aun si el campo falta.

Al crear o retomar una política requerida, `new` vincula privadamente el checkout principal en git-common-dir/opsxj/local-delivery/workspace.json. El archivo no viaja con clones ni con el estado público; la entrega verifica esa vinculación y rechaza destinos situados en .tmp/.opsxj. No se publica una ruta personal en orchestration-state.json.

### D-02 Plan determinista y destinos

Añadir `orchestrate:local-delivery <SCRUM> -Stage development|final -NonInteractive`. Final usa los SHA inmutables de build-manifest.json y verifica pertenencia al remoto autorizado; desarrollo usa snapshots Git comprometidos de las ramas del cambio y dependencias fijadas. El coordinador final puede incluir el commit de archive únicamente si su árbol funcional coincide con el manifiesto, excluyendo Docs, openspec/changes y openspec/specs. Validar todos los repos requiredForBackendBuild, actualizar solo los que lo requieran. Rama destino final es la base permitida del catálogo; desarrollo conserva la rama del cambio. Rechazar destinos solapados, symlinks/reparse fuera del workspace, remoto incorrecto, repositorio anidado o rama ocupada en otro worktree.

### D-03 Conciliación recuperable

Un motor Node sin dependencias externas prepara todos los cambios antes de mutar. Guarda journal, HEAD/ramas, estado del índice, patches y archivos nuevos en git-common-dir/opsxj/local-delivery, nunca en evidencia pública. Bloqueo exclusivo por workspace. Verifica nuevamente hashes y refs antes de cada operación. Stash privado con untracked y rama de seguridad; no borrar stashes ni recursos con trabajo. Actualización por avance directo, sin reset duro ni limpieza general. Combinar en tres vías; colisión de archivo nuevo incompatible o conflicto bloquea antes de mutar. Cambios idénticos al destino o a un ancestro integrado se acreditan explícitamente. Restaurar residuales y estado preparado del índice, conservando respaldos.

### D-04 Evidencia efectiva y reanudación

Journal atómico por fase: planned, backed_up, updated, restored, verified. No hay transacción Git entre repositorios: se conservan avances y se reanudan con precondiciones por repo. Detectar cambios concurrentes y no sobrescribirlos. Recibo público sin secretos contiene commits, digests, alcance, resultado de compilación y pendientes. Recibo privado incluye rutas y referencias de respaldo. La verificación vuelve a calcular el digest efectivo, incluyendo archivos nuevos relevantes, y valida ProjectReference; no confía solo en una marca PASS anterior. Cambios de contenido, checkout o herramientas de entrega invalidan el recibo.

Las fases ejecutables por repositorio son planned/backup_pending/updating/restoring/restored. Los estados globales restored/building/build_failed distinguen una conciliación incompleta de un fallo de compilación posterior a restaurar todo el trabajo. Una corrección después de build_failed genera un plan nuevo con respaldo del contenido corregido; una edición durante una conciliación incompleta sigue bloqueando la reanudación. Los digests del recibo corresponden a la entrada anterior al build y se contrastan nuevamente al finalizar.

### D-05 Compilación y API gestionada

Compilar la solución/proyecto real del catálogo desde los destinos habituales, sin SatelliteRoot alternativo, con logs privados y resultado observable. `api-run` exige recibo vigente cuando un cambio activo adopta la política (si hay varios, requiere IssueKey); se comprueba antes de arrancar. El arranque gestionado recompila desde el mismo proyecto. No se promete identificar una API arrancada manualmente por otra herramienta. Las pruebas HTTP de negocio se ejecutan según el cambio de negocio, no mediante mutaciones automáticas genéricas del orquestador.

La evaluación MSBuild y la compilación fijan SatelliteRoot=.., correspondiente a los hermanos habituales del coordinador. Las referencias efectivamente evaluadas se contrastan con el catálogo. El comando de build se conserva en el recibo; no se infiere éxito desde un recibo de reconstrucción aislada.

api-run transmite el proyecto efectivo a `api-check-project`; el verificador contrasta su ruta física con el proyecto API del destino habitual del catálogo antes de aceptar el recibo. Esto impide usar un recibo habitual para arrancar la API relativa a un worktree aislado. La operación interna `api-check` anterior se conserva para compatibilidad; el arranque gestionado usa la comprobación del proyecto efectivo.

### D-06 Cierre condicionado y status

Antes de finalizar Jira se verifica integración remota, entrega final, compilación y conciliación del coordinador. Si algo falla: error no cero, `local_delivery_pending`, acción de reanudación y ningún cierre Jira. No eliminar recursos recuperables antes de completar la entrega. Status informa integración remota y entrega local por separado; publish -Resume mantiene su contrato de solo lectura. El cierre directo jira-done consulta cambios orquestados asociados y exige el mismo guard.

Los bloqueos de issue se guardan en git-common-dir/opsxj/locks y usan FileShare.None con OpenOrCreate: un bloqueo activo impide otra operación y un archivo residual cuyo handle fue liberado puede reutilizarse sin interferir con stash/checkout. El bloqueo exclusivo del motor añade protección de workspace entre issues distintos.

El comando legacy archive rechaza cambios con orchestration-state.json y dirige a orchestrate:archive, conservando el comportamiento de cambios no orquestados.

## Risks / Trade-offs

- Trabajo concurrente → bloqueo y comparación de estado; al detectar discrepancias conservar respaldos y devolver error.
- Configuración con secretos → archivos privados y logs sin volcar excepciones/patches a stdout.
- Repos con cambios productivos adicionales → digest distinto y compilación del conjunto efectivo; no reutilizar atestación CI como si fuese el mismo conjunto.
- Paquetes o permisos ausentes → estado pendiente reanudable; nunca aceptar warning como verificación de entrega.
- Estado histórico sin manifiesto → cierre pendiente con instrucción de reconstruir el manifiesto; no inferir los SHA desde main mutable.

## Migration Plan

Nuevos cambios adoptan automáticamente required. Estados antiguos se leen sin reescritura y deben acreditar entrega antes del cierre. Actualizar pruebas que certificaban cierre con pendientes. Reversión del código no elimina journals ni respaldos. La documentación del incidente SCRUM-490 se conserva como historia; esta mejora tiene carpeta técnica propia SCRUM-497 y conserva la evidencia anterior a asignar la clave.

## Publicación y CI

El job de tooling existente instala el SDK de global.json y ejecuta las pruebas nuevas. No se debilita el clasificador para evitar el coste del cambio de workflow: la integración usa un manifiesto completo y una validación remota de la unidad inmutable. El cambio OpenSpec ya implementado se adopta en el estado orquestado de SCRUM-497; esta adopción no se presenta como una ejecución histórica de orchestrate:new.

La identidad física de las rutas se resuelve con realpathSync.native y comparación sin distinción de mayúsculas en Windows. Esto aplica al checkout primario, binding, git-common-dir y fuentes registradas; una ruta 8.3 del runner debe identificar el mismo destino sin omitir los controles de pertenencia, remotos ni symlinks. La política PowerShell usa el mismo resolvedor al registrar o contrastar el binding. La regresión reproduce el alias corto real de Windows.

Los gitlinks históricos se conservan como entradas opacas solo cuando HEAD, destino e índice coinciden y Git no informa cambios dentro del enlace. Se incluye su entrada de índice y estado en el digest, sin reconciliar archivos del repositorio enlazado. Un enlace nuevo, eliminado, modificado o con trabajo local bloquea antes de mutar; los symlinks siguen sin soporte. Esta compatibilidad conserva el enlace histórico del frontend en .tmp sin declararlo parte del build backend ni alterar su contenido.

La firma de las herramientas normaliza BOM y saltos de línea como el inventario de texto. Un checkout con core.autocrlf no invalida por sí mismo el recibo; una edición efectiva sí lo invalida. La aceptación de desarrollo comprueba el recibo desde otro proceso después de entregar, evitando validar únicamente con el contexto previo al checkout.

Antes de devolver verified, el motor reconstruye el contexto desde el contenido materializado. Si la entrega cambió efectivamente sus propias herramientas o contratos, el contexto previo no puede conceder éxito: devuelve pendiente y el reintento con el contexto nuevo conserva la conciliación y recompila. Si el cambio pasó a archivo, vuelve a localizar su estado en la ruta vigente.

## PR Composition Strategy

Strategy: single_repo

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | full_reconstruct | none | multi-repo build success |
