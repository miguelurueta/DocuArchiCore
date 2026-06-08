# Auditoria Arquitectonica Multi-Repo DocuArchi

## Objetivo

Evaluar quirurgicamente la estructura actual de repositorios de DocuArchi para determinar si el modelo multi-repo sigue siendo sostenible, que deudas tecnicas bloquean el onboarding/local setup, por que un workspace nuevo no levanta igual que el workspace existente y que cambios deben hacerse antes de que el proyecto siga creciendo.

Esta auditoria se enfoca en:

- estructura fisica esperada por la solucion;
- dependencias entre proyectos;
- acoplamientos entre repositorios;
- arranque local de API y Swagger;
- impacto sobre Codespaces, CI, pruebas e IIS;
- estrategia recomendada de normalizacion.

## Resumen Ejecutivo

El problema actual no es solamente que haya varios repositorios. El problema es que los repositorios no son autonomos.

Hoy el backend opera como un sistema multi-repo en Git, pero como un mono-repo implicito en tiempo de compilacion. La solucion y varios `.csproj` esperan carpetas hermanas exactas, archivos enlazados entre repos y configuracion local especifica. Eso explica por que un clon nuevo pide vinculaciones, compila de forma distinta o no llega a inicializar Swagger.

La conclusion senior es:

1. No se debe seguir creciendo funcionalmente sin una fase de normalizacion.
2. El modelo multi-repo actual debe corregirse o consolidarse.
3. El primer objetivo no debe ser "clonar mejor"; debe ser hacer reproducible el workspace.
4. Los enlaces fisicos entre repos son deuda critica y deben eliminarse.
5. Si los repos siempre cambian juntos y no tienen independencia real, un mono-repo o backend consolidado seria mas simple y menos riesgoso.

## Estructura Local Real Observada

La solucion activa esta en:

```text
DocuArchiCore/DocuArchiCore.sln
```

La solucion referencia proyectos como rutas hermanas:

```text
..\DocuArchi.Api\DocuArchi.Api.csproj
..\DocuArchiCore.Abstractions\DocuArchiCore.Abstractions.csproj
..\MiApp.DTOs\MiApp.DTOs.csproj
..\MiApp.Models\MiApp.Models.csproj
..\MiApp.Repository\MiApp.Repository.csproj
..\MiApp.Services\MiApp.Services.csproj
DocuArchiCore.csproj
```

Por tanto, el workspace requerido no es un repo aislado:

```text
DocuArchiCore/
  DocuArchiCore/
  DocuArchi.Api/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
```

Este layout debe existir para que el build local principal se comporte igual que el workspace actual.

`DocuArchiCore.Web` ya no debe tratarse como dependencia requerida del build principal. Permanece como shell/UI legacy independiente y solo debe materializarse cuando un ticket lo declare explicitamente como impacto UI.

## Hallazgos Criticos

### H1. El sistema es multi-repo en Git, pero mono-repo implicito en build

**Severidad:** Critica  
**Categoria:** Arquitectura de repositorios  
**Evidencia:** `DocuArchiCore.sln` y los `.csproj` usan rutas relativas a repos hermanos.

`DocuArchiCore.csproj` depende de:

```text
..\DocuArchiCore.Abstractions
..\MiApp.DTOs
..\MiApp.Models
..\MiApp.Repository
..\MiApp.Services
```

`DocuArchi.Api.csproj` depende de:

```text
..\DocuArchiCore.Abstractions
..\MiApp.DTOs
..\MiApp.Models
..\MiApp.Repository
..\MiApp.Services
```

**Impacto:**

- Un clon aislado de `DocuArchiCore` no representa un workspace compilable.
- Un desarrollador nuevo necesita conocer manualmente el mapa completo.
- Codespaces necesita materializar repos aunque el ticket parezca pequeno.
- CI debe tener un paso de checkout multi-repo o no validara lo mismo que local.
- El flujo `opsxj` detecta impacto, pero no garantiza que el workspace exista.

**Decision requerida:**

Mantener multi-repo solo si se automatiza el workspace y se eliminan acoplamientos ilegales. Si no, consolidar backend.

### H2. `DocuArchiCore` conservaba dependencia fisica de `DocuArchiCore.Web`

**Severidad:** Alta  
**Categoria:** Acoplamiento oculto / incumplimiento de cambio archivado  
**Estado:** Corregido. No es dependencia activa del build principal.  
**Evidencia original:** `DocuArchiCore.csproj` incluia:

```xml
<None Include="..\DocuArchiCore.Web\_ViewImports.cshtml" Link="_ViewImports.cshtml" />
```

Este punto esta relacionado directamente con el cambio archivado:

```text
openspec/changes/archive/2026-06-05-scrum-256-desacople-docuarchicore-web/
```

El archivo archivado declara explicitamente:

- en `design.md`, resolver la dependencia cruzada a `_ViewImports.cshtml`;
- en `spec.md`, `DocuArchiCore.csproj` MUST NOT depender de Razor support files de `DocuArchiCore.Web`;
- en `tasks.md`, la tarea 2.3 figura como completada: revisar `DocuArchiCore.csproj` y eliminar cualquier link cruzado a `..\DocuArchiCore.Web\_ViewImports.cshtml`.

Sin embargo, al momento de esta auditoria `DocuArchiCore.csproj` conservaba el link cruzado. La revision del commit asociado al PR de SCRUM-256 muestra que el cambio efectivo removio `DocuArchiCore.Web` de `DocuArchiCore.sln`, pero no modifico `DocuArchiCore.csproj`.

Hotfix aplicado:

- se elimino el `ItemGroup` que enlazaba `..\DocuArchiCore.Web\_ViewImports.cshtml`;
- no se creo `_ViewImports.cshtml` local porque el archivo origen en `DocuArchiCore.Web` estaba vacio;
- `DocuArchiCore.Web` permanece fisicamente fuera de la solucion principal.

**Impacto original antes del hotfix:**

- Aunque `DocuArchiCore.Web` habia salido de la solucion, el proyecto seguia requiriendolo por el link cruzado.
- Un clon que no incluyera `DocuArchiCore.Web` podia fallar o quedar incompleto.
- La dependencia no aparecia como `ProjectReference`, por lo que era facil no verla.
- La separacion realizada en la solucion quedaba incompleta.
- El OpenSpec archivado indicaba una aceptacion que el codigo no cumplia en ese momento.

**Estado posterior al hotfix:**

- `DocuArchiCore.csproj` ya no enlaza `..\DocuArchiCore.Web\_ViewImports.cshtml`.
- `DocuArchiCore.Web` no debe incluirse en el bootstrap requerido del backend principal.
- La mencion restante a `DocuArchiCore.Web` en este documento es historica o de gobierno, no una dependencia actual.

**Recomendacion:**

Mantener una regla preventiva de doctor/CI:

1. ejecutar una busqueda que excluya `openspec/changes/archive/`, `bin/`, `obj/` y `.tmp/`;
2. fallar si aparece `Include="..\DocuArchiCore.Web\..."` en proyectos activos;
3. mantener `DocuArchiCore.Web` fuera del bootstrap backend salvo impacto UI explicito.

Si este enlace reaparece, `DocuArchiCore.Web` volveria a ser requerido por el bootstrap local aunque conceptualmente ya no deberia serlo.

### H3. `MiApp.Repository` compila archivos fuente ubicados en `MiApp.Services`

**Severidad:** Critica  
**Categoria:** Violacion de frontera entre capas/repos  
**Estado:** Corregido por SCRUM-257 con guardrail minimo.  
**Evidencia original:** `MiApp.Repository.csproj` enlazaba archivos desde:

```text
..\MiApp.Services\Service\Radicacion\Tramite\
```

Archivos enlazados:

```text
RegistroPlantillaBuilder.cs
RegistroGeneralBuilder.cs
RegistroEstadoIniciallBuilder.cs
RegistroLogRespuestalBuilder.cs
RegistroRadicacionPolicyService.cs
RegistroSolicitudRespuestaBuilder.cs
```

**Impacto:**

- `MiApp.Repository` no puede compilar autonomamente.
- `MiApp.Repository` depende del arbol fisico de `MiApp.Services`.
- Se rompe la frontera conceptual Repository -> Services.
- Los PRs por repo pueden quedar inconsistentes: un cambio en Services puede romper Repository sin tocar Repository.
- CI por repo individual queda incompleto si no trae ambos repos.

**Correccion aplicada en SCRUM-257:**

- los seis archivos fueron movidos fisicamente a `MiApp.Repository\Repositorio\Radicador\Tramite`;
- se eliminaron los `Compile Include` cruzados desde `MiApp.Repository.csproj`;
- se eliminaron de `MiApp.Services.csproj` los `Compile Remove` asociados a esos archivos;
- no se cambio namespace porque los archivos ya estaban en `MiApp.Repository.Repositorio.Radicador.Tramite`;
- se agrego `Tools/jira-open/test-repository-boundary.ps1` para bloquear regresion focalizada.

La matriz y justificacion estan documentadas en:

```text
Docs/Architecture/MultiRepo/SCRUM-257-Repository-Services-Boundary-Fix.md
```

**Deuda remanente:**

`RegistroRadicacionPolicyService` queda fisicamente en Repository por estar acoplado a la secuencia transaccional Q06/Q07/Q08/Q09. Debe reevaluarse si se crea una frontera de aplicacion para radicacion transaccional. No se crea `Shared` en SCRUM-257 porque no existe consumidor compartido ni contrato estable.

### H4. Hay dependencia conceptual circular entre Services y Repository

**Severidad:** Alta  
**Categoria:** Capas de aplicacion  
**Estado:** Parcialmente corregido por SCRUM-257.  
**Evidencia original:**

- `MiApp.Services.csproj` referencia `MiApp.Repository`.
- `MiApp.Repository.csproj` no referencia formalmente `MiApp.Services`, pero compilaba archivos de `MiApp.Services`.

**Impacto:**

- Aunque MSBuild no vea un ciclo formal de `ProjectReference`, existe un ciclo fisico/conceptual.
- La direccion de dependencia queda ambigua.
- Refactorizar o probar por capa se vuelve costoso.
- Aumenta el riesgo de introducir servicios dentro de repositorios o SQL dentro de servicios.

SCRUM-257 elimina el ciclo fisico por `Compile Include`. Permanece la necesidad de gobernar la direccion conceptual `Services -> Repository` para impedir que Repository absorba nuevos casos de uso o policies de aplicacion.

**Regla arquitectonica recomendada:**

```text
API/MVC -> Services -> Repository -> Models/DTOs/Abstractions
```

No debe existir:

```text
Repository -> Services
```

Ni por `ProjectReference`, ni por `Compile Include`, ni por archivos enlazados.

### H5. Swagger esta configurado, pero solo si arranca el proyecto correcto

**Severidad:** Media-Alta  
**Categoria:** Onboarding/runtime  
**Evidencia:**

`DocuArchi.Api` registra Swagger:

```text
AddSwaggerGen
UseSwagger
UseSwaggerUI
SwaggerEndpoint("/swagger/v1/swagger.json")
```

El `launchSettings.json` define:

```text
launchUrl: swagger
applicationUrl: http://localhost:5022
```

**Impacto:**

- Si el desarrollador arranca `DocuArchiCore` en lugar de `DocuArchi.Api`, no vera Swagger.
- Si faltan repos hermanos, la API no compila y Swagger nunca inicia.
- Si faltan configuraciones runtime, la API puede fallar antes de exponer Swagger.
- El problema se percibe como "Swagger no inicializa", pero la causa real suele estar antes: build, proyecto equivocado, puerto, config, MySQL o secretos.

**Recomendacion:**

Crear un comando explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

Ese comando debe:

1. validar workspace;
2. ejecutar `dotnet run --project ..\DocuArchi.Api\DocuArchi.Api.csproj --launch-profile http`;
3. probar `http://localhost:5022/swagger/v1/swagger.json`;
4. reportar causa concreta si falla.

### H6. Hay secretos y configuracion local sensible versionados

**Severidad:** Alta  
**Categoria:** Seguridad/configuracion  
**Evidencia:** `appsettings*.json` contiene cadenas de conexion locales, usuarios, passwords, DSN y secretos de prueba.

**Impacto:**

- Riesgo de exposicion de credenciales.
- El onboarding queda atado a valores locales de una maquina.
- Codespaces/CI no pueden distinguir entre config ejemplo y config real.
- Dificulta mover a Docker Compose o ambientes DEV controlados.

**Recomendacion:**

1. Crear `appsettings.Development.example.json` sin secretos.
2. Mover credenciales reales a User Secrets, variables de entorno o secretos de Codespaces.
3. El doctor debe validar presencia de claves requeridas sin imprimir valores.
4. Rotar cualquier secreto real que haya sido compartido fuera del entorno controlado.

### H7. La version objetivo `.NET` principal esta en `net10.0`

**Severidad:** Media  
**Categoria:** Compatibilidad SDK/runtime  
**Evidencia:**

- Proyectos backend principales: `net10.0`.
- `DocuArchiCore.Web` queda fuera del build principal y no debe condicionar el SDK requerido para backend.

**Impacto:**

- El workspace backend nuevo debe declarar explicitamente SDK `net10.0`.
- Codespaces/devcontainer debe instalar lo necesario explicitamente para backend.
- Si un ticket UI requiere `DocuArchiCore.Web`, ese flujo debe declarar su SDK separado.

**Recomendacion:**

Definir una politica:

- o todos los proyectos backend activos suben a `net10.0`;
- o se declara soporte dual `net9.0/net10.0` en devcontainer/CI.

`DocuArchiCore.Web` no debe volver a entrar al build principal sin decision arquitectonica explicita.

### H8. Hay clones/worktrees historicos al lado de repos activos

**Severidad:** Media  
**Categoria:** Higiene operacional  
**Evidencia:** En el workspace existen carpetas como:

```text
DocuArchi.Api.scrum110
DocuArchi.Api.scrum111
DocuArchi.Api.scrum112
DocuArchi.Api.scrum126-clean
DocuArchi.Api.scrum205-local
MiApp.DTOs.scrum126-clean
MiApp.Services.scrum126-clean
MiApp.Services.scrum87
.tmp/opsxj
```

**Impacto:**

- Puede confundirse el repo activo con un clon historico.
- Los diagnosticos por busqueda global mezclan codigo vigente con codigo viejo.
- El usuario puede abrir el folder equivocado en Visual Studio.
- Scripts sin catalogo estricto pueden resolver rutas incorrectas.

**Recomendacion:**

1. Definir carpeta unica para worktrees gestionados: `.tmp/opsxj` o `.opsxj/worktrees`.
2. No dejar clones historicos como hermanos permanentes.
3. `workspace:doctor` debe listar repos activos y advertir carpetas ambiguas.
4. Eliminar o archivar manualmente clones antiguos cuando no haya cambios pendientes.

### H9. `opsxj` conoce el catalogo de repos, pero no materializa el workspace base

**Severidad:** Alta  
**Categoria:** Plataforma interna  
**Evidencia:** `opsxj.ps1` tiene catalogo de impacto:

```text
DocuArchi.Api
DocuArchiCore.Abstractions
MiApp.DTOs
MiApp.Services
MiApp.Repository
MiApp.Models
```

Tambien detecta repos impactados por keywords y administra worktrees para flujo de tickets.

**Impacto:**

- El flujo Jira/OpenSpec puede funcionar aunque el workspace fisico no este completo.
- La herramienta ayuda a abrir tickets, pero no garantiza que la solucion pueda compilar.
- El desarrollador descubre tarde que le falta un repo o configuracion.

**Recomendacion:**

Agregar comandos separados:

```powershell
opsxj:workspace:bootstrap
opsxj:workspace:sync
opsxj:workspace:doctor
opsxj:api:run
```

`orchestrate:new` puede aceptar `-EnsureWorkspace`, pero no debe asumir por defecto que sincronizar todo es parte de iniciar un ticket.

## Matriz de Riesgos

| Riesgo | Severidad | Probabilidad | Impacto |
|---|---:|---:|---|
| Nuevo clon no compila por repos hermanos faltantes | Critica | Alta | Onboarding bloqueado |
| Swagger no inicia por proyecto equivocado/config/build | Alta | Alta | API no verificable |
| Cambio en Services rompe Repository sin PR en Repository | Critica | Media-Alta | CI/PR incompleto |
| Secretos locales versionados | Alta | Alta | Riesgo seguridad/config |
| Codespaces no reproduce local/IIS | Media-Alta | Media | Bugs por entorno |
| Crecimiento funcional sobre capas acopladas | Critica | Alta | Refactors mas costosos |
| Clones historicos generan diagnosticos falsos | Media | Alta | Perdida de tiempo |

## Opciones de Arquitectura

### Opcion A: Multi-repo normalizado

Mantener repos separados, pero corregir fronteras.

**Condiciones obligatorias:**

- cero `Compile Include` hacia otro repo;
- cero `None Include` hacia otro repo salvo assets formales empaquetados;
- catalogo de repos versionado;
- bootstrap automatico;
- doctor obligatorio;
- CI multi-repo o paquetes versionados;
- reglas claras de dependencia.

**Ventajas:**

- Mantiene independencia de PRs por repo.
- Compatible con `opsxj` actual.
- Permite evolucionar por capas.

**Desventajas:**

- Requiere disciplina alta.
- Requiere automatizacion seria.
- Sigue siendo mas complejo que un mono-repo para onboarding.

### Opcion B: Mono-repo backend

Consolidar backend en un solo repo:

```text
src/
  DocuArchi.Api/
  DocuArchiCore/
  DocuArchiCore.Abstractions/
  MiApp.DTOs/
  MiApp.Models/
  MiApp.Repository/
  MiApp.Services/
tests/
tools/
docs/
```

**Ventajas:**

- Onboarding mucho mas simple.
- CI mas directo.
- Una sola solucion coherente.
- Swagger y build reproducibles.
- Menor friccion para tickets grandes.

**Desventajas:**

- Requiere migracion Git.
- Cambia flujo de PRs.
- Puede requerir reorganizar permisos/protecciones.

### Opcion C: Hibrido recomendado

Consolidar backend acoplado y mantener separados solo los componentes realmente independientes.

Posible estructura:

```text
DocuArchiBackend/
  src/DocuArchi.Api
  src/DocuArchiCore
  src/DocuArchiCore.Abstractions
  src/MiApp.DTOs
  src/MiApp.Models
  src/MiApp.Repository
  src/MiApp.Services

DocuArchiFrontend/
DocuArchiOps/
```

**Ventajas:**

- Reduce el mayor dolor sin obligar a meter todo en un solo repo.
- El backend compila como unidad.
- Frontend puede seguir su ciclo.
- `opsxj` puede simplificar impacto backend.

**Desventajas:**

- Tambien requiere migracion.
- Hay que decidir que hacer con historiales Git.

## Recomendacion Arquitectonica

La recomendacion inicial era considerar la opcion C, backend consolidado o hibrido, por la cantidad de acoplamientos existentes. Sin embargo, si la decision del equipo es conservar multi-repo, el camino sostenible es multi-repo normalizado con CLI de gobierno obligatoria.

Razon:

El estado actual ya obliga a tener todos los repos presentes para compilar. Eso significa que el equipo ya esta pagando el costo operativo del mono-repo, pero sin recibir sus beneficios de simplicidad.

Para que multi-repo siga siendo viable, debe hacerse una normalizacion obligatoria antes de crecer:

1. eliminar enlaces fisicos entre repos;
2. formalizar dependencias;
3. crear bootstrap/doctor;
4. asegurar CI equivalente a local;
5. separar secretos/configuracion local;
6. limpiar clones historicos.

## Estrategia CLI para Sostener Multi-Repo

Si la decision del equipo es conservar multi-repo, la proteccion no puede depender de disciplina manual ni de revisiones visuales en PR. Debe existir una capa de CLI que haga cumplir las reglas de arquitectura antes de que la deuda entre al repositorio.

La estrategia recomendada es extender `opsxj` con un conjunto de comandos de plataforma:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:sync
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

Estos comandos no reemplazan `opsxj:orchestrate:new`. Lo complementan. `orchestrate:new` sigue siendo el flujo Jira/OpenSpec; `workspace:*` gobierna la salud fisica y arquitectonica del workspace multi-repo.

### Contrato de comandos

| Comando | Proposito | Cuando se ejecuta | Debe bloquear |
|---|---|---|---|
| `workspace:bootstrap` | Preparar workspace nuevo | Onboarding, Codespaces, maquina local nueva | Si falta catalogo, Git remoto o SDK base |
| `workspace:sync` | Sincronizar repos existentes | Responsable local/tester/release | Si hay cambios locales no commiteados |
| `workspace:doctor` | Diagnosticar salud del workspace | Antes de compilar, antes de publicar, soporte | Si faltan repos, configs o rutas requeridas |
| `workspace:guard` | Validar reglas arquitectonicas | Pre-commit, CI, `orchestrate:publish` | Si aparece deuda nueva prohibida |
| `api:run` | Levantar API correcta y probar Swagger | Desarrollo local/Codespaces | Si API no expone Swagger |

La separacion es importante:

- `doctor` responde: "este workspace puede trabajar".
- `guard` responde: "este cambio no rompe reglas multi-repo".
- `bootstrap` responde: "esta maquina puede reconstruir el layout esperado".
- `sync` responde: "mis repos locales estan alineados con remoto".
- `api:run` responde: "la API arranca en el proyecto correcto".

### Catalogo multi-repo obligatorio

El primer artefacto debe ser un catalogo versionado. El catalogo no debe vivir embebido solamente en codigo PowerShell porque debe poder ser consumido por `opsxj`, CI, docs y futuras herramientas.

Ruta recomendada:

```text
openspec/context/repo-catalog.json
```

Estructura conceptual:

```json
{
  "workspaceRootStrategy": "siblings",
  "coordinatorRepo": "DocuArchiCore",
  "repos": [
    {
      "name": "DocuArchiCore",
      "role": "coordinator",
      "path": "DocuArchiCore",
      "project": "DocuArchiCore/DocuArchiCore.csproj",
      "requiredForBackendBuild": true
    },
    {
      "name": "DocuArchi.Api",
      "role": "api",
      "path": "DocuArchi.Api",
      "project": "DocuArchi.Api/DocuArchi.Api.csproj",
      "requiredForBackendBuild": true,
      "swaggerUrl": "http://localhost:5022/swagger/v1/swagger.json"
    },
    {
      "name": "DocuArchiCore.Web",
      "role": "legacy-ui-shell",
      "path": "DocuArchiCore.Web",
      "project": "DocuArchiCore.Web/DocuArchiCore.Web.csproj",
      "requiredForBackendBuild": false,
      "materializeOnlyWhenImpacted": true
    }
  ]
}
```

El catalogo debe indicar:

- nombre canonico del repo;
- URL/remoto esperado;
- ruta relativa esperada;
- proyecto `.csproj` si aplica;
- si participa en build backend;
- si es opcional;
- ramas base permitidas;
- dependencias permitidas;
- comandos de validacion por repo.

`opsxj.ps1` puede seguir teniendo fallback interno, pero el catalogo versionado debe ser la fuente de verdad.

### Matriz de dependencias permitidas

El multi-repo solo es sostenible si las dependencias son explicitas. La CLI debe validar una matriz como esta:

| Proyecto | Puede referenciar |
|---|---|
| `DocuArchi.Api` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` |
| `DocuArchiCore` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository`, `MiApp.Services` |
| `MiApp.Services` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` |
| `MiApp.Repository` | `DocuArchiCore.Abstractions`, `MiApp.DTOs`, `MiApp.Models` |
| `MiApp.Models` | `MiApp.DTOs` |
| `MiApp.DTOs` | ninguno |
| `DocuArchiCore.Abstractions` | ninguno |
| `DocuArchiCore.Web` | fuera del build backend principal |

Regla critica:

```text
Repository -> Services esta prohibido.
```

Tambien esta prohibido simular esa dependencia con `Compile Include`, `None Include`, `Content Include`, `Link`, archivos compartidos por ruta fisica o copias manuales.

### Reglas bloqueantes de `workspace:guard`

`workspace:guard` debe fallar con exit code distinto de cero si detecta:

1. `ProjectReference` no permitido por la matriz.
2. `Compile Include="..\OtroRepo\..."`.
3. `None Include="..\OtroRepo\..."` sin allowlist explicita.
4. `Content Include="..\OtroRepo\..."` sin allowlist explicita.
5. `Link="..."` que traiga archivos desde otro repo.
6. Referencia a `DocuArchiCore.Web` desde proyectos backend activos.
7. Repos requeridos ausentes del workspace.
8. `.sln` apuntando a proyectos no existentes.
9. Proyecto activo fuera del `TargetFramework` aprobado.
10. Secretos versionados en `appsettings*.json`, `.env`, `.config` o archivos de tooling.
11. Copias de `Tools/jira-open` en repos satelite si el repo coordinador debe ser la unica fuente.
12. Clones ambiguos al lado de repos activos que coincidan con patron `*.scrum*`, salvo que esten declarados como worktrees gestionados.

La salida debe ser accionable:

```text
FAIL workspace:guard

Rule: no-cross-repo-compile-include
File: ..\MiApp.Repository\MiApp.Repository.csproj
Line: 25
Problem: MiApp.Repository compiles source from MiApp.Services.
Expected: move file to Repository, Services, or approved shared project.
```

### Modos de ejecucion

El guard debe soportar dos modos:

```powershell
opsxj:workspace:guard -- -Mode advisory
opsxj:workspace:guard -- -Mode strict
```

| Modo | Uso | Comportamiento |
|---|---|---|
| `advisory` | Diagnostico inicial mientras existe deuda historica | Reporta deuda existente, no bloquea todo |
| `strict` | CI y cambios nuevos | Bloquea deuda nueva y regresiones |

Para evitar bloquear al equipo por deuda historica, se debe introducir un baseline:

```text
openspec/context/workspace-guard-baseline.json
```

El baseline lista deudas conocidas aceptadas temporalmente. Cualquier nueva violacion fuera del baseline falla.

Ejemplo:

```json
{
  "acceptedUntil": "2026-07-31",
  "violations": [
    {
      "rule": "no-cross-repo-compile-include",
      "file": "../MiApp.Repository/MiApp.Repository.csproj",
      "reason": "Deuda existente pendiente de refactor Repository/Services"
    }
  ]
}
```

Regla de gobierno:

- el baseline solo puede reducirse;
- no se agregan nuevas excepciones sin OpenSpec;
- toda excepcion debe tener fecha objetivo y owner.

### Integracion con `opsxj`

`opsxj:orchestrate:new` no debe clonar todo ni validar todo siempre, pero si debe ejecutar controles ligeros.

Flujo recomendado:

```text
orchestrate:new
  -> cargar repo-catalog.json
  -> detectar repos impactados
  -> validar que repos impactados existen o materializarlos segun modo
  -> ejecutar workspace:guard en modo advisory sobre archivos del cambio
  -> generar sync.md con estado workspace
```

`opsxj:orchestrate:publish` debe ser mas estricto:

```text
orchestrate:publish
  -> workspace:guard --Mode strict --ChangedOnly
  -> dotnet build de proyectos impactados
  -> validar OpenSpec tasks
  -> publicar PRs
```

`opsxj:orchestrate:archive` debe validar que no se archiva deuda nueva:

```text
orchestrate:archive
  -> workspace:guard --Mode strict
  -> validar PRs mergeados
  -> archivar OpenSpec
```

### Integracion con CI

El PR no debe depender de que alguien recuerde correr el comando. CI debe ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor -- -Mode ci
dotnet build DocuArchiCore.sln --no-restore
```

Para multi-repo, CI necesita una de estas estrategias:

1. checkout multi-repo usando el catalogo;
2. paquetes versionados para repos satelite;
3. backend consolidado solo para CI.

Si se conserva multi-repo con `ProjectReference` a carpetas hermanas, CI debe hacer checkout multi-repo. De lo contrario validara un grafo distinto al local.

### Orden de implementacion de la CLI

Prioridad recomendada:

1. `repo-catalog.json`.
2. `workspace:guard --Mode advisory`.
3. Baseline de deuda existente.
4. `workspace:guard --Mode strict --ChangedOnly`.
5. Integracion en `orchestrate:publish`.
6. Integracion en CI.
7. `workspace:bootstrap`.
8. `workspace:doctor`.
9. `api:run`.
10. `workspace:sync`.

La razon del orden es pragmatica: primero se evita que la deuda aumente, luego se mejora onboarding y runtime.

## Plan de Correccion Propuesto

### Fase 0: Congelamiento de deuda nueva

Duracion recomendada: inmediata.

Reglas:

- No agregar nuevos `Compile Include` hacia otro repo.
- No agregar nuevos `None Include` hacia otro repo.
- No crear tickets que dependan de clones manuales sin actualizar bootstrap/doctor.
- Todo ticket multi-repo debe declarar impacto en `sync.md`.

### Fase 1: Reproducibilidad del workspace

Crear:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

El bootstrap debe:

- leer un catalogo de repos;
- clonar faltantes;
- validar rutas esperadas;
- validar ramas/remotos;
- no pisar cambios locales;
- preparar `.env`/config ejemplo;
- ejecutar restore/build minimo.

El doctor debe fallar temprano si:

- falta un repo;
- falta un archivo enlazado;
- falta SDK;
- hay secretos/config requerida ausente;
- puerto Swagger ocupado;
- API no expone `/swagger/v1/swagger.json`;
- hay clones ambiguos al lado de repos activos.

### Fase 2: Eliminar acoplamientos fisicos

Prioridad:

1. Mantener corregida la dependencia `DocuArchiCore -> DocuArchiCore.Web` y automatizar una regla que evite regresion.
2. Resolver `MiApp.Repository` compilando archivos desde `MiApp.Services`.
3. Revisar si esos builders pertenecen a Repository, Services o shared.
4. Agregar prueba/doctor que prohíba futuros `Include="..\OtroRepo\..."`.

### Fase 3: Seguridad/configuracion

Acciones:

- crear archivos `.example`;
- mover secretos a entorno;
- rotar secretos expuestos;
- documentar config local;
- hacer que Docker Compose o Codespaces Secrets alimenten la API.

### Fase 4: Decision estructural final

Despues de limpiar acoplamientos, decidir:

- continuar multi-repo normalizado;
- consolidar backend;
- migrar a mono-repo completo.

La decision debe basarse en metricas:

| Pregunta | Si la respuesta es "si" |
|---|---|
| Los repos cambian juntos en la mayoria de tickets | Consolidar |
| CI por repo no puede validar solo | Consolidar o CI multi-checkout |
| Onboarding exige todos los repos | Consolidar o bootstrap obligatorio |
| Hay ownership real por repo | Multi-repo puede sostenerse |
| Hay versionado independiente real | Multi-repo puede sostenerse |

## Criterios de Aceptacion para Considerar Sana la Arquitectura

El sistema se considera sano cuando:

1. Un workspace nuevo se prepara con un solo comando.
2. `workspace:doctor` explica cualquier falla antes del build.
3. `api:run` levanta Swagger sin pasos manuales fuera de configuracion documentada.
4. Ningun `.csproj` activo enlaza archivos fuente de otro repo.
5. Ningun proyecto activo depende de archivos ocultos de un repo no declarado.
6. Los secretos reales no estan versionados.
7. CI valida el mismo grafo que local.
8. Los clones historicos no conviven como si fueran repos activos.
9. `opsxj:orchestrate:new` puede iniciar tickets sin depender de conocimiento tribal del workspace.

## Decision Recomendada

Antes de seguir creciendo con APIs nuevas o tickets grandes, abrir un cambio tecnico formal:

```text
normalizar-workspace-backend-multirepo
```

Alcance minimo:

- crear catalogo de repos;
- implementar `workspace:doctor`;
- implementar `workspace:bootstrap`;
- implementar `workspace:guard` con modo `advisory`, modo `strict` y baseline de deuda existente;
- implementar `api:run`;
- mantener `DocuArchiCore.Web` fuera del build principal y bloquear regresiones de dependencia oculta;
- eliminar `Compile Include` cruzado Repository -> Services;
- agregar regla automatizada que detecte nuevos includes cruzados;
- documentar decision de conservar multi-repo con catalogo, matriz de dependencias y gates de CI.

Esta correccion no es cosmetica. Es una precondicion para que Codespaces, CI, nuevos desarrolladores, pruebas de API y despliegue local funcionen de forma repetible.

## Actualizacion SCRUM-262: Workspace Bootstrap Y Doctor

SCRUM-262 implementa la primera capa operativa de reproducibilidad del workspace backend multi-repo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:bootstrap
npm.cmd --prefix Tools/jira-open run opsxj:workspace:doctor
```

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `Tools/jira-open/workspace-bootstrap.ps1` | Materializa repos requeridos faltantes desde `repo-catalog.json`. |
| `Tools/jira-open/workspace-doctor.ps1` | Diagnostica el workspace sin modificar repos. |
| `Tools/jira-open/test-workspace-bootstrap.ps1` | Prueba bootstrap con repos y remotos locales temporales. |
| `Tools/jira-open/test-workspace-doctor.ps1` | Prueba doctor con fixtures controlados. |
| `Tools/jira-open/package.json` | Expone comandos npm de bootstrap, doctor y pruebas. |
| `Docs/Architecture/MultiRepo/SCRUM-262-Workspace-Bootstrap-Doctor.md` | Documentacion tecnica de implementacion. |
| `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-User-Guide.md` | Manual para desarrolladores, testers y responsables IIS. |
| `Docs/Architecture/MultiRepo/Workspace-Bootstrap-Doctor-Runbook.md` | Runbook de troubleshooting no destructivo. |

### Comportamiento Implementado

`workspace:bootstrap`:

- consume `openspec/context/repo-catalog.json`;
- clona solo repos requeridos por backend;
- omite `DocuArchiCore.Web` por defecto;
- no sobrescribe carpetas existentes no Git;
- no corrige remotos automaticamente;
- no hace pull/checkout sobre repos con cambios locales;
- soporta `-DryRun`, `-WorkspaceRoot`, `-Materialization`, `-IncludeOptionalRepos`, `-SkipRestore` y `-Output json`;
- genera `Tools/jira-open/.opsxj/reports/workspace-bootstrap-report.json`.

`workspace:doctor`:

- consume `repo-catalog.json`;
- detecta `FULL`, `PARTIAL` y `CATALOG_ONLY`;
- valida repos requeridos, `.csproj`, `DocuArchiCore.sln`, SDK y referencias de proyecto;
- reporta dependencia backend hacia `DocuArchiCore.Web`;
- detecta clones ambiguos basicos y marcadores de secretos sin imprimir valores;
- ejecuta `workspace:guard` en modo advisory;
- soporta `-Mode ci`, `-ValidateSwagger` liviano y `-Output json`;
- genera `Tools/jira-open/.opsxj/reports/workspace-doctor-report.json`.

### Decision De Alcance

SCRUM-262 no implementa `api:run`, `workspace:sync`, secret scanner enterprise, CI enforcement ni limpieza destructiva de clones historicos. La separacion es intencional:

- `workspace:bootstrap` responde si el layout fisico puede materializarse.
- `workspace:doctor` responde si el workspace actual es diagnosticable.
- `workspace:guard` responde si las reglas arquitectonicas se cumplen.
- `api:run` debe resolver lifecycle real de API y Swagger en un cambio separado.

### Estado Arquitectonico

Con SCRUM-262, el hallazgo H9 deja de estar sin mecanismo base. Aun quedan fases posteriores para sincronizacion avanzada, API run, secretos enterprise y CI/Codespaces, pero el onboarding ya no depende exclusivamente de instrucciones manuales.

## Actualizacion SCRUM-260: Workspace Guard Base

SCRUM-260 implementa el primer guard automatico para evitar que la deuda multi-repo siga creciendo sin deteccion temprana.

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `Tools/jira-open/workspace-guard.ps1` | Comando base de validacion arquitectonica multi-repo. |
| `Tools/jira-open/package.json` | Expone `opsxj:workspace:guard` y `opsxj:test-workspace-guard`. |
| `openspec/context/workspace-guard-baseline.json` | Baseline formal para deuda historica aceptada. |
| `Tools/jira-open/test-workspace-guard.ps1` | Pruebas focalizadas del contrato del guard. |
| `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Rules.md` | Documentacion tecnica de reglas, severidad, baseline y limites. |
| `Docs/Architecture/MultiRepo/SCRUM-260-Workspace-Guard-Implementation.md` | Documentacion tecnica detallada de implementacion, flujo interno, artefactos, pruebas y validaciones. |

### Alcance Implementado

El guard consume `openspec/context/repo-catalog.json` como fuente de verdad y valida:

- contrato minimo del catalogo;
- contrato formal del baseline;
- expiracion de baseline en modo `strict`;
- `ProjectReference` no permitido por `allowedProjectReferences`;
- `Compile`, `None`, `Content` y `Link` cruzados entre repos;
- referencias backend hacia `DocuArchiCore.Web`;
- proyectos inexistentes dentro de la solucion;
- repos requeridos ausentes;
- copias de `Tools/jira-open` en repos satelite;
- marcadores basicos de secretos como warning.

### Decision De Alcance

SCRUM-260 no modifica `orchestrate:new`, `orchestrate:publish` ni `orchestrate:archive`. Tampoco activa gates obligatorios en CI o Codespaces. Esta separacion es intencional: primero se crea el mecanismo verificable, luego se integra como bloqueo cuando el equipo confirme el baseline y el comportamiento esperado.

### ChangedOnly 2A

`-ChangedOnly` queda definido en SCRUM-260 como validacion local contra `HEAD` por cada repo materializado declarado en el catalogo:

```text
git diff --name-only HEAD
git ls-files --others --exclude-standard
```

No usa `merge-base`, branch remoto ni metadata de PR. Ese alcance pertenece al Prompt 2B.

### Pendiente Para Cerrar La Gobernanza

| Prompt | Pendiente |
|---|---|
| Prompt 2B | `ChangedOnly` avanzado con `merge-base`, PR base y output JSON orientado a CI. |
| Prompt 2C | Secret scanner enterprise con baseline especializado, exclusiones y alta confianza. |
| Prompt 2D | Enforcement obligatorio en CI/Codespaces. |
| Prompt 3 | Integracion del guard en `orchestrate:publish` y pipeline real de publicacion. |

## Actualizacion SCRUM-261: Workspace Guard Como Gate CLI

SCRUM-261 integra el guard base de SCRUM-260 en el flujo oficial `opsxj`.

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `Tools/jira-open/opsxj.ps1` | Invoca `workspace-guard.ps1` desde `orchestrate:new`, `orchestrate:publish` y `orchestrate:archive`. |
| `Tools/jira-open/test-opsxj-workspace-guard-cli-flow.ps1` | Prueba focal del bloqueo de publish cuando el guard falla. |
| `Docs/Architecture/MultiRepo/SCRUM-261-Workspace-Guard-CLI-Gates.md` | Documentacion tecnica de gates CLI, workspace modes, baseline, logging y limites. |

Comportamiento:

| Flujo | Modo guard | Bloquea |
|---|---|---|
| `orchestrate:new` | advisory | No |
| `orchestrate:publish` | strict + ChangedOnly | Si |
| `orchestrate:archive` | strict | Si |

Esta fase sigue sin activar enforcement obligatorio de CI ni Codespaces. Ese alcance permanece en Prompt 2D.

## Actualizacion SCRUM-263: Api Run Y Validacion Swagger

SCRUM-263 implementa el comando oficial para resolver, arrancar y validar la API correcta del backend:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run
```

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `Tools/jira-open/api-run.ps1` | Resuelve `DocuArchi.Api` desde `repo-catalog.json`, arranca la API y valida Swagger. |
| `Tools/jira-open/test-api-run.ps1` | Pruebas de catalogo, workspace modes, parametros, Swagger y limpieza de proceso. |
| `Tools/jira-open/package.json` | Expone `opsxj:api:run` y `opsxj:test-api-run`. |
| `Docs/Architecture/MultiRepo/SCRUM-263-ApiRun-Lifecycle.md` | Documentacion tecnica y troubleshooting del lifecycle API. |

### Comportamiento Implementado

`api:run`:

- consume `openspec/context/repo-catalog.json`;
- resuelve `DocuArchi.Api` por nombre canonico o rol `api-boundary`;
- rechaza `DocuArchiCore.csproj` como startup project;
- detecta `FULL`, `PARTIAL` y `CATALOG_ONLY`;
- ejecuta `workspace:doctor` como preflight advisory cuando esta disponible;
- valida `ProjectReference` requeridas antes de arrancar;
- soporta `-ValidateOnly`, `-NoBrowser`, `-KeepRunning`, `-Port`, `-Urls`, `-TimeoutSeconds`, `-LaunchProfile` y `-Output json`;
- valida `/swagger/v1/swagger.json` con HTTP 200, JSON valido, `openapi`, `info.version` y `paths` no vacio;
- genera `Tools/jira-open/.opsxj/reports/api-run-report.json`.

### Impacto Arquitectonico

SCRUM-263 cierra la recomendacion del hallazgo H5: Swagger solo es verificable si se arranca `DocuArchi.Api`, no el proyecto MVC `DocuArchiCore`. El comando elimina esa ambiguedad y convierte el arranque de API en una validacion repetible para local, Codespaces y CI.

El cambio no modifica codigo productivo ni proyectos `.csproj`; queda aislado en tooling, pruebas y documentacion. Si la API real falla por MySQL, secretos o datos locales, `api:run` debe reportar el fallo como runtime/configuracion, no como problema de descubrimiento del proyecto.

## Actualizacion SCRUM-264: Configuration Catalog Y Secret Governance

SCRUM-264 introduce gobernanza incremental de configuracion y secretos para conservar el multi-repo sin seguir acumulando credenciales/versionamiento local no gobernado.

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `openspec/context/config-catalog.json` | Fuente de verdad de claves, fuentes permitidas, owners y placeholders. |
| `openspec/context/workspace-secrets-baseline.json` | Baseline especializado para deuda historica o falsos positivos de secret scanning. |
| `appsettings.Development.example.json` | Example seguro para Development. |
| `appsettings.Local.example.json` | Example seguro para configuracion local. |
| `.env.local.template` | Template para variables locales/Codespaces sin secretos. |
| `Tools/jira-open/workspace-guard.ps1` | Bloquea secretos nuevos en `strict -ChangedOnly` y genera reporte. |
| `Tools/jira-open/workspace-doctor.ps1` | Valida catalogo/configuracion sin imprimir valores. |
| `Docs/Architecture/MultiRepo/SCRUM-264-Configuration-Catalog.md` | Documentacion tecnica y guia operativa. |

### Comportamiento Implementado

- `appsettings.json` queda sin connection strings reales versionadas.
- `.env.local`, `appsettings.Local.json`, `.jira-open.env` y configuracion local E2E quedan ignoradas.
- `workspace:guard strict -ChangedOnly` falla si se introduce un secreto nuevo de alta confianza.
- `workspace:doctor` genera `workspace-config-report.json` y reporta claves requeridas no resueltas sin valores.
- La deuda historica se separa de la deuda nueva mediante `workspace-secrets-baseline.json`.

### Impacto Arquitectonico

Este cambio reduce el riesgo del hallazgo H6: secretos y configuracion local sensible versionados. No activa enforcement obligatorio de CI/Codespaces; deja el mecanismo preparado para que Prompt 2D pueda usarlo como gate formal.

## Actualizacion SCRUM-265: Workspace Hygiene No Destructivo

SCRUM-265 introduce una auditoria no destructiva de clones y worktrees historicos para reducir ambiguedad del workspace multi-repo sin borrar ni mover carpetas automaticamente.

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `openspec/context/workspace-layout-policy.json` | Policy auxiliar para carpetas permitidas, worktrees gestionados y patrones ambiguos. |
| `Tools/jira-open/workspace-hygiene.ps1` | Comando standalone de auditoria no destructiva. |
| `Tools/jira-open/test-workspace-hygiene.ps1` | Pruebas PowerShell con repos temporales locales. |
| `Tools/jira-open/workspace-doctor.ps1` | Integra `-CheckAmbiguousClones` como resumen advisory. |
| `Docs/Architecture/MultiRepo/SCRUM-265-Workspace-Hygiene.md` | Documentacion tecnica y guia operativa. |

### Comportamiento Implementado

`workspace:hygiene`:

- consume `repo-catalog.json` para repos oficiales;
- consume `workspace-layout-policy.json` para layout auxiliar;
- detecta clones ambiguos como `*.scrum*`, `*.clean*` y `*.local*`;
- detecta origins duplicados;
- detecta repos Git no declarados;
- clasifica worktrees gestionados, no gestionados y huerfanos;
- genera `Tools/jira-open/.opsxj/reports/workspace-hygiene-report.json`;
- soporta salida humana y JSON;
- no requiere red por defecto;
- no elimina, mueve, renombra ni modifica repos.

### Impacto Arquitectonico

Este cambio atiende el hallazgo de deuda operacional por clones/worktrees historicos. Mantiene la decision de conservar multi-repo, pero agrega visibilidad para que bootstrap, doctor y onboarding no dependan de conocimiento tribal ni de busquedas contaminadas por carpetas historicas.

## Actualizacion SCRUM-266: Reconstruccion Completa Del Workspace

SCRUM-266 agrega una capa de orquestacion para reconstruir el workspace backend desde Git usando los comandos de gobernanza ya implementados.

Artefactos principales:

| Artefacto | Proposito |
|---|---|
| `Tools/jira-open/workspace-reconstruct.ps1` | Orquestador de reconstruccion del workspace. |
| `Tools/jira-open/test-workspace-reconstruct.ps1` | Pruebas focales con mocks/local fixtures, sin clonar GitHub real. |
| `Tools/jira-open/package.json` | Expone `opsxj:workspace:reconstruct` y `opsxj:test-workspace-reconstruct`. |
| `Docs/Architecture/MultiRepo/SCRUM-266-Workspace-Reconstruction.md` | Documentacion tecnica, manual operativo y troubleshooting. |

### Comportamiento Implementado

`workspace:reconstruct`:

- consume `openspec/context/repo-catalog.json`;
- mantiene `SyncMode=none` por defecto;
- protege repos dirty contra `pull`;
- falla en `-NonInteractive` si un remote no coincide con el catalogo;
- ejecuta `workspace:hygiene` en modo advisory;
- delega materializacion a `workspace:bootstrap`;
- ejecuta `workspace:guard` en modo advisory;
- ejecuta `workspace:doctor` fuera de `DryRun`;
- ejecuta build si no se omite y el workspace esta completo;
- ejecuta `api:run -ValidateOnly -NoBrowser` si no se omite y no es `DryRun`;
- genera `Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json`.

### Impacto Arquitectonico

Este cambio no altera la estructura multi-repo ni modifica repos satelite. Cierra el hueco operativo entre tener comandos separados y poder reconstruir el entorno en una maquina nueva con un flujo unico, auditable y seguro.

El comando no elimina deuda historica ni corrige automaticamente clones ambiguos. La deuda se reporta para revision manual mediante `workspace:hygiene`, `workspace:bootstrap` y `workspace:doctor`.
