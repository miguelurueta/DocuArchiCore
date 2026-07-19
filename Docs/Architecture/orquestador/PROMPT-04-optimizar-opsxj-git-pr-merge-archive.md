# PROMPT-04 - Optimizar `opsxj` para reducir tiempos de Git/PR/Merge/Archive

## Metadata

| Campo | Valor |
| --- | --- |
| Tipo | Implementacion enterprise de tooling |
| Dominio | Arquitectura / Orquestador |
| Componente | `Tools/jira-open/opsxj.ps1` |
| Flujo impactado | Jira + OpenSpec + Git + GitHub + CI |
| Comandos impactados | `orchestrate:new`, `orchestrate:publish`, `orchestrate:archive`, `orchestrate:status` |
| Evidencia base | Corrida SCRUM-343 |
| Prioridad | Alta |
| Objetivo | Reducir tiempo operativo sin bajar gobernanza |

## Prompt

````text
## ROL ESPERADO

Actua como arquitecto senior de plataforma interna para DocuArchiCore, experto en PowerShell, Git CLI, GitHub CLI, OpenSpec, Jira, CI/CD y gobernanza multi-repo enterprise.

Necesito implementar una mejora quirurgica del orquestador `opsxj` para reducir los tiempos de ejecucion observados en SCRUM-343, donde la fase Git/GitHub/PR/Merge/Archive tomo mas tiempo que el cambio de codigo y la prueba E2E real.

El objetivo NO es quitar controles. El objetivo es ordenar, compactar y hacer transaccional el flujo para que los controles ocurran una sola vez, en el momento correcto y solo sobre repositorios realmente impactados.

---

# Restricciones criticas

No crear endpoints HTTP, controllers, DTOs, models, repositories ni services de negocio para este cambio.

Si durante la implementacion aparece una necesidad real de API/controller, detenerse y exigir ruta fisica canonica:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Todo controller futuro deberia cumplir `[ApiController]`, `[Authorize]`, `AppResponses<T>`, sin SQL directo y sin acceso directo a repositorios; debe delegar a service/use case. Si se crea API nueva, exigir Swagger/OpenAPI, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Sanitizacion, requestId, Code y UserMessage.

Si durante la implementacion aparece una necesidad real de repository, detenerse y exigir DapperCrudEngine y QueryOptions.

Este prompt no autoriza crear SQL, modelos de tabla ni componentes fuera de `Tools/jira-open/`.

Prohibido loguear tokens, passwords, connection strings, contenido documental o SQL sensible.

---

# Contexto operativo

El CLI oficial esta en:

```text
Tools/jira-open/opsxj.ps1
```

Los comandos principales son:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- <ISSUE-KEY> -NonInteractive
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- <ISSUE-KEY>
```

El flujo debe seguir siendo compatible con:

```text
Jira
OpenSpec
Git local
GitHub PRs
GitHub Actions
repos privados
ventana temporal public/private cuando CI lo requiera
workspace multi-repo
modo -NonInteractive
```

---

# Diagnostico base de SCRUM-343

En SCRUM-343 el cambio funcional fue pequeno y localizado:

```text
MiApp.Services
```

La prueba E2E real paso rapido:

```text
RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js
```

Evidencia:

```text
POST /api/gestor-documental/almacenamiento = 200
idAlmacen = 10014
idRegistroProduccion = 23089
idIndiceElectronico = 4868
idExpediente = 576
idRespuestaRadicado = 672
```

Pero el cierre operativo incluyo:

```text
PR backend
PR coordinador
ventana public/private
rerun/checks
merge backend
merge coordinador
archive posterior
PR adicional de archive
merge de archive
cleanup manual del change activo
status fallando porque buscaba tasks.md solo en openspec/changes
```

Problema observado:

```text
El orden y la granularidad del flujo Git/GitHub aumentaron el tiempo total y generaron trabajo duplicado.
```

---

# Objetivo principal

Implementar una version optimizada del flujo `opsxj` para que un cambio focal como SCRUM-343 cierre en un unico flujo ordenado:

```text
1. preflight
2. deteccion de impacto real
3. validaciones focales
4. publicacion solo de repos con diff
5. CI/checks bajo una unica ventana public/private cuando aplique
6. merge de PRs en orden de dependencias
7. archive OpenSpec antes o dentro del cierre coordinador
8. cleanup automatico
9. status correcto para activo o archivado
10. verificacion final de privacidad y limpieza
```

---

# Reglas de arquitectura obligatorias

## 1. No bajar gobernanza

No eliminar:

```text
OpenSpec validate
docs-review
prompt-review cuando aplique
architecture-review.json
build focal
E2E real cuando el cambio sea end-to-end o de almacenamiento/API
trazabilidad Jira
PRs obligatorios para repos funcionales
verificacion final de repos privados
```

La mejora debe reducir redundancia, no cobertura.

## 2. Modo fix focal

Agregar o formalizar un modo de decision interna llamado conceptualmente:

```text
Focused Fix
```

No necesariamente debe ser un parametro publico nuevo si el orquestador puede inferirlo.

Debe activarse cuando:

```text
solo uno o pocos repos tienen diff funcional
los demas repos no tienen diff real
el coordinador solo contiene OpenSpec/docs/evidencia
no hay cambio de contrato API/DTO/modelo compartido
```

En este modo:

```text
no crear PRs vacios
no ejecutar trazabilidad pesada sobre repos sin diff
no esperar checks de repos no impactados
reportar explicitamente repos descartados por no diff
```

## 3. Preflight obligatorio antes de publicar

Antes de `orchestrate:publish`, validar y fallar temprano si existe:

```text
branch usada por otro worktree
worktree temporal bloqueante
repo sucio no atribuible al change
remote branch inconsistente
PR existente incompatible
archive pendiente
change activo ya archivado
repos requeridos inaccesibles
CI bloqueado por privacidad sin permiso de public/private
```

El resultado debe quedar en salida clara y, si existe metadata del change, en evidencia estructurada.

## 4. Ventana public/private transaccional

Cuando se requiera hacer repos publicos temporalmente para ejecutar CI, el orquestador debe manejar una unica ventana transaccional por corrida:

```text
capturar privacidad inicial de cada repo
abrir visibilidad solo para repos requeridos
ejecutar pushes/checks/merges necesarios
restaurar privacidad original siempre, aun si falla un paso intermedio
verificar privacidad final
reportar repos restaurados y repos con falla de restauracion
```

No repetir public/private por cada PR si se puede agrupar de forma segura.

Si falla la restauracion de privacidad:

```text
FAIL CRITICO
mostrar comando manual de reparacion
no marcar flujo como completo
```

## 5. Orden correcto de PR y merge

El flujo debe construir un grafo minimo de dependencias:

```text
repos funcionales primero
repo coordinador despues
archive antes del merge coordinador final o incluido en el mismo PR coordinador
cleanup del active change en el mismo commit de archive
```

Orden esperado:

```text
1. PRs funcionales con diff real
2. validacion/checks de PRs funcionales
3. merge de PRs funcionales
4. actualizar coordinador con evidencia final y referencias de PRs mergeados
5. archivar OpenSpec en coordinador antes del merge final
6. merge coordinador una sola vez
7. verificar que no queda openspec/changes/<change>
8. verificar que si queda openspec/changes/archive/<date-change>
9. transicionar Jira a Done/Finalizado
```

No debe ocurrir:

```text
merge coordinador
archive posterior
PR adicional solo para archive
cleanup manual posterior
```

## 6. `orchestrate:status` debe entender estado archivado

Si el comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:status -- SCRUM-343
```

no encuentra:

```text
openspec/changes/<change>/tasks.md
```

debe buscar en:

```text
openspec/changes/archive/*-<change>/tasks.md
```

Debe reportar:

```text
estado = archived
ruta archive
tasks completadas
spec valida
commits/PRs registrados si existen
Jira status si esta disponible
```

No debe fallar por ausencia de carpeta activa si existe archive valido.

## 7. Cleanup automatico post-archive

El archive debe ser atomico:

```text
mover/copy archive segun mecanismo actual
actualizar openspec/specs
eliminar openspec/changes/<change>
validar spec final
incluir todo en el mismo commit coordinador
```

Debe existir prueba que garantice que no quedan ambas rutas:

```text
openspec/changes/<change>
openspec/changes/archive/<date-change>
```

Solo debe quedar archive.

## 8. Medicion de tiempos

Agregar medicion estructurada por fase.

Minimo:

```text
preflightMs
impactDetectionMs
validationMs
localBuildMs
e2eMs
publishMs
publicPrivateWindowMs
githubChecksMs
mergeMs
archiveMs
cleanupMs
totalMs
```

La salida humana debe mostrar resumen tipo:

```text
Timing summary
- preflight: 4.2s
- validations: 38.1s
- publish/github: 6m 12s
- archive: 12.4s
- total: 7m 03s
```

La salida maquina debe quedar disponible como JSON cuando ya exista patron local o como archivo dentro de metadata/logs del change.

## 9. No revalidar lo que no cambio

Si un commit posterior solo actualiza metadata de PR, archive o evidencia:

```text
no repetir E2E real
no repetir build pesado salvo que el repo funcional haya cambiado
reusar evidencia previa si el commit funcional SHA no cambio
registrar reuseReason
```

La reutilizacion debe ser explicita y auditable.

## 10. Salidas no interactivas confiables

Con `-NonInteractive`:

```text
no pedir input
no abrir UI
no depender de prompts
fallar con codigo de salida distinto de cero cuando falte permiso/estado
emitir diagnostico accionable
restaurar privacidad antes de salir cuando aplique
```

---

# Alcance de implementacion

Implementar cambios quirurgicos en:

```text
Tools/jira-open/opsxj.ps1
Tools/jira-open/package.json si requiere nuevos scripts
Tools/jira-open/test-*.ps1
openspec/specs/* si corresponde
Docs/Architecture/orquestador/* documentacion tecnica
```

No reescribir todo el orquestador.

No migrar el CLI a otro lenguaje.

No cambiar contratos de Jira/GitHub si no es estrictamente necesario.

---

# Pruebas obligatorias

Crear o actualizar pruebas automatizadas PowerShell existentes.

Minimo cubrir:

```text
1. orchestrate:status resuelve change archivado cuando no existe carpeta activa.
2. archive elimina active change y conserva archive.
3. publish no crea PR para repo sin diff.
4. publish reporta repos no impactados por no diff.
5. preflight falla temprano cuando branch esta bloqueada por worktree.
6. public/private window restaura privacidad en caso de error simulado.
7. orden de cierre evita PR adicional solo para archive.
8. timing summary se emite en salida humana.
9. timing JSON contiene fases obligatorias.
10. -NonInteractive no solicita input.
```

Ejecutar pruebas focales:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-status.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-archive-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-publish-flow.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\jira-open\test-opsxj-orchestrate-worktree-flow.ps1
```

Ejecutar suite completa si el costo es razonable:

```powershell
npm.cmd --prefix Tools/jira-open test
```

Si la suite completa falla por fixture historico no relacionado:

```text
documentar el fallo
clasificarlo
no ocultarlo
corregirlo si esta dentro del alcance
```

---

# Validacion con corrida real

Despues de implementar pruebas unitarias/focales, ejecutar una corrida real o dry-run enterprise contra un ticket controlado.

Debe demostrar:

```text
no PR vacio para repos sin diff
archive incluido antes del merge coordinador final
cleanup automatico del change activo
status funcionando despues de archive
timing summary generado
privacidad final verificada
```

Si no se puede ejecutar corrida real por permisos GitHub/Jira:

```text
dejar evidencia de bloqueo
ejecutar simulacion con fixtures
listar comandos exactos para validacion real
```

---

# Documentacion tecnica obligatoria

Antes de crear documentacion nueva, ubicar y actualizar documentacion existente del orquestador. Si la ruta existente no es suficiente, solicitar ruta o crear carpeta SCRUM bajo la ruta enterprise indicada.

Crear documentacion en:

```text
Docs/Architecture/orquestador/
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Debe incluir:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
05-Pruebas.md
diagnostico SCRUM-343
flujo actual vs flujo optimizado
diagrama de estados
diagrama de secuencia Git/PR/Merge/Archive
contrato de timing summary
reglas de public/private transaccional
reglas de Focused Fix
riesgos y rollback
pruebas ejecutadas
funciones, parametros, retorno y errores
requestId
usuarioId
durationMs
errorCode
metaStatus
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

---

# Criterios de aceptacion

La implementacion se acepta solo si:

```text
1. `orchestrate:status <ISSUE>` funciona para changes activos y archivados.
2. `orchestrate:archive` no deja duplicado active + archive.
3. `orchestrate:publish` no genera PRs para repos sin diff real.
4. El orden merge/archive evita un PR adicional exclusivo para archive.
5. La ventana public/private se ejecuta una sola vez por corrida cuando aplique.
6. La privacidad final de repos se verifica y se reporta.
7. Existe timing summary humano y maquina.
8. Las pruebas focales pasan.
9. La documentacion tecnica queda en `Docs/Architecture/orquestador/`.
10. No se reduce la cobertura de validacion enterprise existente.
```

---

# Entrega esperada

Al finalizar, responder con:

```text
archivos modificados
comandos ejecutados
resultado de pruebas
tiempos medidos antes/despues si hay corrida real
riesgos residuales
estado de repos privados
estado de Jira/OpenSpec
```

# Entregable final

El entregable final debe incluir codigo, tests, OpenSpec, documentacion enterprise, resultado de `docs-review`, resultado de pruebas focales, diagnostico de suite completa si falla, y evidencia de que no se redujo gobernanza.

No cerrar el flujo si:

```text
quedan repos publicos accidentalmente
queda change activo despues de archive
orchestrate:status falla para archived
hay PR adicional generado solo por archive
hay tests focales fallando sin diagnostico
```
````
