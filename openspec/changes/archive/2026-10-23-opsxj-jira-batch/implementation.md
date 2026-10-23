# Publicación de prompts a Jira con opsxj

Implementación del cambio `opsxj-jira-batch`. Acepta un prompt Markdown o una carpeta. El programa construye el plan automáticamente; el operador revisa su contenido y ejecuta `apply`. No requiere redactar un `plan.json`.

Esta entrega no tiene un SCRUM asignado. Su documentación y evidencias están separadas en este cambio OpenSpec; al asignarlo, enlazar este contenido desde la carpeta técnica propia de ese SCRUM. Antecedentes: [comandos existentes](../../../../Tools/jira-open/README.md), [diseño](design.md) y [especificación](specs/jira-prompt-batch/spec.md).

Implementación integrada mediante PR #728, merge `72f845f601cee485b62a78297da8781802edcd1d`. Cambio archivado el 2026-10-23 con sus 14 tareas completas y [especificación principal sincronizada](../../../specs/jira-prompt-batch/spec.md). Consultar [cierre](closure.md) para la evidencia de entrega.

## Comandos

Ejecutar desde la raíz del repositorio. Se requieren Node 22 o superior, PowerShell y las credenciales Jira que ya utiliza `Tools/jira-open/.jira-open.env`, o sus variables de entorno. `--help` funciona sin credenciales. El comando batch no ejecuta operaciones Git, inicia sprints ni dispara workflows. La revisión backend reutiliza el comando `prompt-review` existente con sus validaciones locales.

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- --help

# Archivo individual. Sustituir los destinos por IDs verificados de su proyecto.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- plan "Docs/ruta/PROMPT.md" --project SCRUM --issue-type 10003 --assignee-id "ACCOUNT_ID" --sprint-id 1888 --labels backend,agente

# Carpeta. Publica Markdown del nivel elegido; --recursive incluye subcarpetas.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- plan "Docs/ruta/Prompts" --project SCRUM --issue-type 10003 --assignee-id "ACCOUNT_ID" --sprint-id 1888

# Creación explícita de sprint futuro, solo si no existe un destino inequívoco.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- plan "Docs/ruta/Prompts" --project SCRUM --issue-type 10003 --assignee-id "ACCOUNT_ID" --sprint-name "NOMBRE-CORTO" --board-id 1 --create-sprint

# React o revisión humana: registrar evidencia concreta; no certifica backend.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- plan "Docs/ruta/FE.md" --project SCRUM --issue-type 10003 --assignee-id "ACCOUNT_ID" --sprint-id 1888 --review manual --review-note "Revisión contra contratos HTTP y componentes: ruta/informe.md"

# Estos comandos reciben el ID que imprimió plan/update.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- apply PLAN-ID
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- resume PLAN-ID
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- verify PLAN-ID

# Actualización: crea otro plan. Revisarlo y ejecutar apply con su nuevo ID.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- update SCRUM-456 "Docs/ruta/PROMPT.md" --project SCRUM
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- update "Docs/ruta/Prompts" --project SCRUM

# Adoptar el prompt que ya está publicado, sin agregar otra copia.
npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- update SCRUM-456 "Docs/ruta/PROMPT.md" --project SCRUM --adopt-existing
```

Las rutas relativas se resuelven desde el directorio del operador (`INIT_CWD` cuando se usa npm). Archivos y anexos deben estar dentro de este repositorio; los enlaces simbólicos de una carpeta se excluyen. Para fuentes de otro repositorio, preparar una copia revisable dentro del coordinador antes de planificar. Máximo 100 prompts, 200000 bytes por archivo. README, archivos `00-`, carpetas ocultas y archivos distintos de Markdown se excluyen del descubrimiento. Un archivo `00-` puede seleccionarse explícitamente o añadirse como anexo.

La selección de destinos es explícita mediante opciones/configuración; no hay preguntas interactivas ni resolución aproximada de nombres de usuario. Si faltan datos, el comando falla y muestra qué opción completar. `JIRA_PROJECT_KEY` es únicamente un valor de respaldo; configuración de grupo y opciones explícitas prevalecen.

## Grupos, anexos y dependencias opcionales

Una carpeta puede incluir `.opsxj-batch.json`; es configuración de destinos, no un plan manual:

```json
{
  "defaults": {
    "project": "SCRUM",
    "issueType": "10003",
    "assigneeId": "ACCOUNT_ID",
    "sprintId": 1888,
    "labels": ["agente"],
    "review": "backend"
  },
  "groups": {
    "react": {
      "sprintId": 1889,
      "labels": ["frontend", "react"],
      "review": "manual",
      "reviewNote": "Compatibilidad documentada en informe-react.md"
    }
  }
}
```

Cada prompt puede contener un único comentario:

```markdown
<!-- opsxj: {"id":"contexto-solicitud-fe","group":"react","summary":"Integrar contexto de solicitud","annexes":["00-contrato.md"],"dependsOn":["contexto-solicitud-be","SCRUM-430"]} -->
```

`dependsOn` indica predecesores: se crean vínculos **predecesor Blocks este ticket**. Puede referenciar IDs explícitos de otros prompts del lote o keys Jira del mismo proyecto. Sin `id`, la identidad es la ruta relativa desde la raíz del repositorio. No se infieren dependencias por numeración, títulos o texto. Un ID explícito permite conservar identidad al mover el archivo. No mover un archivo sin ID estable después de publicarlo: requeriría resolver su vínculo anterior.

Las opciones CLI prevalecen sobre grupos. Para mantener destinos diferentes, dejar los valores de destino en los grupos y no pasar un `--sprint-id` global. Se lee la configuración junto a la carpeta seleccionada o junto al archivo individual; no se combinan configuraciones de subcarpetas.

## Qué hace cada operación

| Operación | Lecturas y validaciones | Escrituras |
|---|---|---|
| plan/update | Fuentes, anexos, revisión, campos obligatorios, permisos, usuario asignable, sprint/tablero/proyecto, identidades y ciclos alcanzables | Solo plan local |
| apply | Hashes, host, destinos vigentes, conflictos, identidades, lectura posterior de cada escritura | Sprints futuros expresamente solicitados, tickets, bloques de descripción y vínculos declarados; journal y mappings locales |
| resume | Mismas comprobaciones y reconciliación de intenciones anteriores | Solo operaciones pendientes que nunca se intentaron; ninguna repetición automática de una escritura incierta |
| verify | Contenido/destino y ambas direcciones de los vínculos | Ninguna escritura Jira; devuelve diferencias |

`update` modifica únicamente `description`: no cambia resumen, responsable, sprint, etiquetas, estado, comentarios ni vínculos existentes. Si el prompt tiene dependencias explícitas, `apply` puede agregar esos vínculos, pero no elimina ninguno. El resumen de un ticket nuevo sale de metadata `summary`, del primer título Markdown o del nombre de archivo.

`--adopt-existing` requiere `update KEY archivo` y un ticket aún sin mapping. Busca una única referencia `Fuente: <ruta relativa> SHA256: <hash>` seguida de uno o varios bloques Markdown consecutivos. Deben coincidir tanto el hash de los bytes del archivo actual como el texto completo publicado (normalizando CRLF/LF). Reemplaza solamente esa referencia y los bloques reconocidos por el bloque administrado; conserva introducción, anexos y notas exteriores. El plan muestra índices, hashes de lo reconocido/conservado y tamaño final. No registra el mapping hasta aplicar y verificar.

Esta adopción no acepta anexos nuevos, referencias ambiguas, menciones/formato inline dentro del bloque, marcadores administrados existentes ni un archivo que ya difiera del publicado. Si el archivo cambió, recuperar primero la versión exacta publicada para adoptarla; después modificar el archivo y usar `update` normal. No se elige una coincidencia aproximada ni se deduce automáticamente el ticket por su título. Sin la opción, la vinculación inicial conserva el comportamiento de anexar un bloque.

El contenido fuente se conserva íntegro como bloques ADF de código Markdown, incluidos los anexos declarados. No se pretende convertir Markdown a formato visual enriquecido Jira. Límite conservador: documento ADF serializado de 32767 caracteres; se rechaza el exceso, no se recorta. Resumen máximo 255 caracteres; sprint nuevo máximo 29 caracteres.

## Arquitectura y estado

```text
Operador / npm
    → jira-batch.ps1
    → opsxj.ps1: jira-batch (carga compartida de credenciales)
    → jira-batch-cli.cjs (argumentos, revisión, resultados y exit code)
    → jira-batch-core.cjs / BatchService (plan, aplicación, recuperación)
        → Store (.opsxj/jira-batch, reemplazo atómico y lock exclusivo)
        → jira-batch-repository.cjs (Jira Cloud REST)
    ← JSON: plan revisable / tickets confirmados / diferencias
```

No se crea una API ASP.NET ni un Controller HTTP. Las credenciales pasan temporalmente al proceso Node por entorno, se retiran en Node y se restaura el entorno del wrapper; nunca se escriben en planes, argumentos o logs. Las respuestas de error Jira se reducen a código HTTP/transporte; no se vuelcan cuerpos con información sensible.

Archivos ignorados por Git en `.opsxj/jira-batch/`:

- `ID.plan.json`: ADF exacto, hashes de fuentes/configuración, destinos, revisiones y snapshots previos; digest de integridad.
- `ID.journal.json`: intención antes de cada petición y resultado confirmado por lectura posterior.
- `mappings.json`: identidad host/proyecto/fuente → key Jira y hash del bloque administrado.
- `publisher.lock`: PID, máquina y fecha del proceso que tiene la publicación.

Conservar estos archivos para actualizar o recuperar publicaciones. No incluyen credenciales, pero contienen los prompts y descripciones; protegerlos como documentación interna. El digest detecta modificaciones accidentales, no es una firma contra un operador que pueda reescribir todos los archivos.

## Recuperación y límites operativos

1. Si falla una petición, ejecutar `verify ID` y después `resume ID`. Una creación aceptada con respuesta perdida se reconcilia por key recibida o etiqueta de identidad. Un sprint se reconcilia por tablero, nombre y marcador único en `goal`.
2. Si la búsqueda aún no devuelve la creación, el estado sigue incierto: Jira indexa búsquedas de forma eventual. No se reenvía POST; otro plan de esa identidad también queda bloqueado. Esperar y volver a verificar. Si sigue sin poder resolverse, un operador debe investigar la petición y documentar su resolución; no borrar journals ni crear otro lote para eludirla.
3. Un proceso interrumpido puede dejar `publisher.lock`. Comprobar PID/máquina y que no quede ejecución activa antes de retirarlo. El programa no roba locks automáticamente.
4. Usar un único workspace de publicación por destino. El lock local no evita dos publicadores en equipos distintos ni reemplaza una transacción distribuida.
5. Los cambios manuales dentro del bloque administrado se rechazan. Los nodos exteriores se preservan. Antes del PUT se compara descripción completa y `updated`; Jira no ofrece aquí un compare-and-swap verificado. Existe una ventana entre lectura y PUT: coordinar la edición concurrente. La lectura posterior detecta diferencias, pero no garantiza impedir toda carrera remota.
6. Los campos obligatorios desconocidos, ausencia de campo Sprint, asignado no disponible, tablero no compatible y tipo `Blocks` ambiguo detienen la publicación. No se inventan valores por defecto. Se exige que los campos administrados estén disponibles en el esquema de creación, y descripción sea editable al actualizar.
7. Grafo máximo 500 tickets alcanzables y paginación acotada a 100 páginas por consulta. Los errores no se resuelven quitando relaciones. No hay borrados ni rollback remoto de tickets ya confirmados.

Código de salida: `0` operación completada; `2` diferencias en verify; `1` validación, conflicto, incertidumbre o error de transporte. La revisión automática bloquea tanto `BLOCKER` como `MAJOR` aunque `prompt-review` declare PASS. La revisión manual queda registrada como humana; ninguna revisión textual demuestra compatibilidad runtime de un prompt.

## Verificación y fuentes técnicas

Suite local: `npm.cmd --prefix Tools/jira-open run opsxj:test-jira-batch`. Usa repositorio inyectado, transporte simulado y credenciales ficticias en la prueba del wrapper. No crea tickets reales. Ver [evidencia de ejecución](verification.md) y [aplicabilidad API](architecture-review.json).

Contratos consultados: [Jira Cloud issues y creación](https://developer.atlassian.com/cloud/jira/platform/rest/v3/api-group-issues/), [sprints](https://developer.atlassian.com/cloud/jira/software/rest/api-group-sprint/), [tableros](https://developer.atlassian.com/cloud/jira/software/rest/api-group-board/). La validación en un Jira real queda pendiente de la primera ejecución operativa de `plan`/`apply`; las pruebas locales no se presentan como evidencia de publicación productiva.
