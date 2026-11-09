# Exploracion arquitectonica - CI remoto y garantia de reconstruccion local

Actualización operativa: la [entrega local obligatoria de OPSXJ](Core/SCRUM-497-entrega-local-obligatoria/01-Diseno-y-operacion.md) añade la conciliación y compilación verificadas de los checkouts habituales antes del cierre. Esta obligación complementa la reconstrucción limpia descrita aquí y conserva su evidencia histórica.

## Pregunta evaluada

Existe un desgaste importante al ejecutar GitHub Actions para cada iteracion de un SCRUM. La pregunta es si ese workflow garantiza que, al descargar el codigo desde Git, pueda reconstruirse localmente, o si puede omitirse.

Respuesta corta: **no, el workflow remoto no es necesario para que una persona reconstruya localmente; pero tampoco `git pull` del repositorio coordinador garantiza por si solo que el sistema pueda reconstruirse.** Son garantias distintas y ambas deben tener un contrato explicito.

## Lo que ocurre hoy

`DocuArchiCore.sln` contiene referencias relativas a seis repositorios hermanos. El grafo backend requerido es:

```text
GestorDocumental/
├─ DocuArchiCore/                 <- coordinador y solucion
├─ DocuArchi.Api/
├─ DocuArchiCore.Abstractions/
├─ MiApp.DTOs/
├─ MiApp.Models/
├─ MiApp.Repository/
└─ MiApp.Services/
```

El catalogo versionado declara esos siete repositorios como `requiredForBackendBuild=true`. No existe `.gitmodules`; por tanto, clonar o hacer `git pull` en `DocuArchiCore` no descarga, no fija ni actualiza los seis hermanos.

La herramienta `workspace-reconstruct.ps1` puede materializar esa topologia. Con un `build-manifest.json`, `multirepo-manifest.ps1` valida cada remote autorizado, obtiene cada SHA de 40 caracteres, lo hace checkout en modo detached y compara el HEAD materializado contra el SHA esperado.

El manifiesto de SCRUM-372 es la demostracion de ese mecanismo: fija el SHA del coordinador y los de los seis satelites. Es suficiente para recuperar el mismo grafo de fuentes mientras los commits sigan disponibles en GitHub y el operador tenga permiso de lectura.

## Dos garantias que no deben mezclarse

| Garantia | Pregunta que responde | Mecanismo minimo | Requiere GitHub Actions? |
|---|---|---|---|
| Reconstruibilidad local | "Puedo obtener las mismas fuentes que se integraron y compilar en mi equipo" | Manifest versionado + catalogo + SDK fijo + comando local de materializacion. | No. |
| Validacion independiente | "Un entorno limpio, sin mi cache, ramas locales o IDE, pudo restaurar y compilar esa integracion" | Ejecucion remota o runner limpio equivalente que consuma el mismo manifest. | No necesariamente GitHub-hosted, pero si un entorno independiente. |
| Calidad del cambio | "Las pruebas requeridas por este cambio pasaron" | Plan de validacion + pruebas locales/remotas segun riesgo. | No para toda prueba; si para una compuerta compartida cuando se requiera. |
| Aprobacion de merge | "El PR actual conserva evidencia suficiente para integrarse" | Gate que enlace el `head` con la atestacion del snapshot funcional. | Si se usa GitHub como plataforma de PR, normalmente si. |

Un resultado remoto verde prueba la segunda garantia, no sustituye la primera. A la inversa, una compilacion local positiva prueba que una maquina pudo compilar, pero no descarta dependencias que el desarrollador ya tenia preinstaladas, repositorios desactualizados o archivos no versionados.

## Diagnostico del contrato actual

| Aspecto | Estado actual | Efecto sobre reconstruccion local |
|---|---|---|
| SDK | `global.json` fija .NET SDK `10.0.302`, sin roll-forward. | Buen contrato de compilador. |
| Topologia | `repo-catalog.json` describe los siete repositorios hermanos. | Buen inventario, pero no se activa con `git pull` simple. |
| Fuentes satelite | Sin manifiesto, el reconstructor usa los clones locales y por defecto `SyncMode=none`. | No hay reproducibilidad de versiones. |
| Fuentes satelite con manifiesto | La materializacion hace fetch y checkout detached del SHA exacto. | Buena reproducibilidad del grafo de Git. |
| Coordinador | El manifiesto admite `snapshotKind=functional_commit`. | Es util para evidencia posterior, pero exige validar que el `head` no contenga cambios funcionales posteriores. |
| Dependencias NuGet | No hay `packages.lock.json` ni modo de restore bloqueado. | Las fuentes se fijan, pero la resolucion transitoria de paquetes puede variar con el tiempo. |
| Build local del reconstructor | Ejecuta `dotnet build --no-restore` sin `Release` explicito. | No reproduce exactamente el build remoto Release. |
| Pruebas | No forman parte del reconstructor; el workflow de PR tampoco las ejecuta siempre. | La reconstruccion no equivale a una validacion de calidad. |

Por tanto, la afirmacion correcta hoy es:

```text
Con un manifest valido, es posible materializar localmente las mismas fuentes.
No esta garantizado aun que esa materializacion ejecute el mismo restore,
build y conjunto de pruebas que CI.
```

## Que debe poder hacer un desarrollador al bajar Git

El contrato deseable no es “clone y ya”, porque el producto es multi-repo. Debe ser un comando explícito, reproducible y local:

```powershell
# Desde el checkout del coordinador que contiene el manifest
npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- `
  -WorkspaceRoot <carpeta-padre> `
  -ManifestPath openspec/changes/<cambio>/build-manifest.json `
  -SyncMode fetch `
  -SkipApiValidation

dotnet restore DocuArchiCore.sln
dotnet build DocuArchiCore.sln --configuration Release --no-restore -warnaserror:MSB9008
dotnet test DocuArchiCore.sln --configuration Release --no-build
```

Para que sea realmente un contrato único, la futura implementación debe encapsular esa secuencia en `opsxj:ci:validate` y hacer que CI invoque el mismo plan. El comando debe imprimir:

- SHA del coordinador y de cada repositorio hermano;
- digest del manifiesto;
- versión del SDK;
- perfil solicitado (`build`, `dotnet-tests`, `opsxj-tests`, `e2e-node`);
- resultados y duración, sin secretos.

El usuario puede ejecutar ese comando sin consumir GitHub Actions. Requiere únicamente acceso de lectura a los repositorios y acceso a las fuentes de paquetes.

## Es necesario conservar el workflow remoto?

No como mecanismo de reconstrucción cotidiana. Sí es recomendable conservar una validación independiente, pero limitada a momentos con información nueva.

| Situacion | Reconstructor local | CI independiente | Razon |
|---|---|---|---|
| Edicion durante desarrollo | Si, focal y frecuente. | No necesariamente. | Feedback rapido y sin consumo remoto. |
| Antes de publicar un snapshot funcional | Si, perfil completo correspondiente. | Opcional segun politica del equipo. | Detecta errores antes de gastar CI. |
| Primer PR de una unidad funcional nueva | Si. | Si, una vez. | Detecta diferencias de entorno, permisos, clones limpios y dependencias externas. |
| Commit solo de evidencia, `sync.md`, metricas o archive permitido | No debe repetir build completo. | Gate liviano que reutiliza atestacion. | No hay codigo nuevo que integrar. |
| Cambios en `.cs`, solucion, referencias, NuGet, manifest o workflow | Si. | Si, una vez por unidad funcional. | La integracion puede cambiar. |
| Cambio solo de `Tools/e2e-agent` | `node --test`. | Job Node determinista, una vez. | No exige reconstruccion .NET salvo cambio compartido. |
| Cambio solo OPSXJ | Suite OPSXJ pertinente. | Job de tooling, una vez. | No exigir build multi-repo si no afecta topologia/manifiesto. |

La recomendacion es **mantener el workflow remoto como control de integracion en entorno limpio**, no como repetidor de cada commit. Debe ejecutarse una vez por `validationUnitId`, no una vez por evento Git.

## Matriz de responsabilidades: local y remoto

La siguiente es la operacion objetivo de un ticket multi-repo. No describe una capacidad completamente automatizada hoy: el reconstructor actual materializa el catalogo y un manifiesto suministrado, pero todavia no detecta por ticket los PR de dependencias no fusionados. Esa deteccion automatica debe incorporarse en la preparacion local de desarrollo, antes de compilar el cambio propio.

| Etapa | Repositorios locales | Repositorios remotos Git |
|---|---|---|
| 1. Inicio SCRUM | Se identifica que repositorios locales cambiaran y cuales son dependencias. | Se consulta `main`, ramas y PR existentes del ticket; se crean ramas `scrum-XXX` solo en repos afectados. |
| 2. Preparacion y desarrollo | Antes de editar, el flujo detecta dependencias aprobadas, fusionadas o en PR del ticket y hace `fetch`/checkout de sus SHA o ramas en el workspace de desarrollo. Luego cada desarrollador modifica su copia local de DTOs, servicios, API u otro modulo. | Aun no cambia `main`. Los commits o PR de otros participantes sirven como fuente de las dependencias detectadas. |
| 3. Prueba focal | Se compila y prueba el modulo modificado contra las dependencias sincronizadas antes de publicar. | Sin responsabilidad de integracion completa. |
| 4. Publicacion | Se hace `push` explicito de la rama local solo del repositorio modificado. | Recibe la rama y crea o actualiza el PR del repositorio correspondiente. |
| 5. Revision y merge modular | Se actualizan las copias locales cuando se fusionan dependencias. | Revisa y fusiona PRs en orden de dependencia: DTOs/modelos, repositorio, servicios y API. |
| 6. Integracion | En una copia local dedicada de `DocuArchiCore`, el integrador obtiene los SHA finales de cada repositorio requerido. | Los commits fusionados estan disponibles y son inmutables. |
| 7. Manifiesto | Se crea `build-manifest.json` en la rama local `scrum-XXX` de `DocuArchiCore`; registra los SHA exactos de los siete repositorios. | El PR coordinador recibe manifiesto, OpenSpec, pruebas de integracion y documentacion. |
| 8. Reconstruccion limpia | En una carpeta dedicada, distinta de la copia activa de desarrollo, se clonan o actualizan los siete repositorios y se hace checkout de los SHA del manifiesto. | Git entrega exactamente esos commits a quien tenga permiso de lectura. |
| 9. Validacion local | Se ejecutan restore, build `Release` y las pruebas del perfil requerido sobre la copia limpia. | Sin cambios. |
| 10. CI independiente | No hay responsabilidad local adicional, salvo corregir una falla reportada. | GitHub Actions repite una vez la reconstruccion limpia del mismo manifiesto y publica una atestacion. |
| 11. Gate y merge final | Se corrige localmente solo si la validacion falla; un cambio funcional genera otro manifiesto. | El gate verifica la atestacion asociada al manifiesto y permite fusionar el PR coordinador. |
| 12. Archive | Se consolidan evidencia y documentacion sin cambiar codigo funcional. | El archive/documentacion usa validacion liviana y reutiliza la atestacion; no repite build completo. |

La etapa 2 elimina la sincronizacion manual repositorio por repositorio: el futuro resolver de dependencias consulta el estado remoto del ticket y actualiza solo las copias locales necesarias. La etapa 8 es distinta: siempre es una copia limpia de integracion y consume SHAs inmutables del manifiesto.

## Modelo de costo recomendado

```text
Desarrollador
  └─ reconstruye y valida localmente con manifest
          |
          v
publica snapshot funcional inmutable
          |
          v
CI independiente: una atestacion por validationUnitId
          |
          +-- exito --> commits de evidencia reutilizan la atestacion
          |
          +-- fallo/no capacidad --> gate bloquea; no se fabrica un verde
          |
          v
archive/documentacion: validacion liviana, sin build repetido
```

Esto conserva la ventaja real del CI: detectar que la instruccion de reconstruccion funciona desde cero y que todos los SHAs pueden obtenerse con credenciales de automatizacion. Elimina el gasto que no añade cobertura: volver a ejecutar el mismo build para cambios de texto u operación.

## Alternativas

| Opcion | Ventaja | Limite | Recomendacion |
|---|---|---|---|
| Eliminar GitHub Actions y confiar en local | Costo remoto minimo. | No hay control independiente, ni gate compartido, ni deteccion de entorno sucio. | No recomendada para cambios multi-repo. |
| Ejecutar CI completo en cada push | Deteccion simple. | Alto desgaste; cancela/repite el mismo snapshot; causa los falsos verdes estudiados si se clasifica mal. | No recomendada. |
| CI remoto una vez por snapshot funcional + gate de atestacion | Control independiente y costo acotado. | Requiere implementar plan, identidad de snapshot y gate. | Recomendada. |
| Runner autohospedado limpio una vez por snapshot | Reduce dependencia de cuota GitHub-hosted. | Exige administración, endurecimiento, parches y secretos. | Alternativa si el limite de Actions es persistente. |
| Agente local que publica evidencia sin runner independiente | Rapido y barato. | No es independiente; no debe habilitar merge por si solo. | Útil como preflight, no como unico control. |

## Condiciones para afirmar reconstruibilidad

Una futura implementación solo podrá afirmar “reconstruible desde Git” si verifica todas estas condiciones:

1. El PR funcional contiene un manifiesto versionado y no ambiguo.
2. El manifiesto fija coordinador y todos los repositorios requeridos por SHA y remote permitido.
3. Los SHAs se pueden obtener desde las credenciales que usará el desarrollador o la automatización.
4. `global.json`, fuentes NuGet y opciones de restore están disponibles; idealmente se agregan lock files para dependencias transitivas.
5. El comando local materializa los SHAs en topología hermana y ejecuta el perfil Release definido.
6. El informe local demuestra los HEAD materializados y el digest del manifiesto.
7. El gate remoto, si existe, verifica la misma unidad funcional y no sólo el último commit documental.

Sin el punto 2, una descarga es una colección de ramas actuales. Sin el punto 5, es una colección de fuentes que puede no compilar. Sin el punto 7, un check verde puede no representar esas fuentes.

## Decisiones propuestas para una implementación posterior

1. Conservar la reconstrucción multi-repo; no introducir submódulos como solución inmediata. El catálogo y el manifiesto ya expresan mejor los permisos y el grafo requerido.
2. Convertir el manifest en requisito para cambios multi-repo funcionales y versionarlo junto a su snapshot.
3. Crear un comando local canónico que use `Release`, el manifest y el plan de pruebas; evitar duplicar comandos manuales entre documentación y workflow.
4. Cambiar GitHub Actions de “por push” a “por unidad funcional no atestada”.
5. Usar gate liviano para evidencia/archive y requerir que reutilice, no reemplace, la atestación funcional.
6. Mantener pruebas E2E reales fuera de cada PR; conservar en CI pruebas Node deterministas del runner y ejecutar la E2E de infraestructura en una ventana autorizada.
7. Evaluar lock files NuGet antes de prometer reproducibilidad absoluta de restore.

## Cierre

El workflow remoto no es el mecanismo que permite reconstruir localmente. El manifiesto, catálogo, SDK y comando local son ese mecanismo. El workflow remoto aporta una segunda opinión, en un entorno limpio, sobre ese mismo contrato.

La arquitectura objetivo debe permitir que una persona clone el coordinador, indique el manifest y reconstruya sin gastar CI; y debe gastar CI solo una vez cuando aparece un nuevo snapshot funcional que necesita validación independiente.
