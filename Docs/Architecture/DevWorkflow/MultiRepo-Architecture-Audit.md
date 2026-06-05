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
**Evidencia:** `MiApp.Repository.csproj` enlaza archivos desde:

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

**Recomendacion:**

Mover esos builders a uno de estos destinos:

1. `MiApp.Repository`, si son parte real de persistencia/query composition.
2. `MiApp.Services`, si son logica de aplicacion y Repository no debe compilarlos.
3. Nuevo proyecto compartido interno, por ejemplo `MiApp.Radicacion.Shared`, solo si realmente son componentes compartidos y sin dependencias a capas superiores.

La opcion preferida debe salir de revisar responsabilidades reales de esos builders, pero lo que no debe continuar es el `Compile Include` cruzado.

### H4. Hay dependencia conceptual circular entre Services y Repository

**Severidad:** Alta  
**Categoria:** Capas de aplicacion  
**Evidencia:**

- `MiApp.Services.csproj` referencia `MiApp.Repository`.
- `MiApp.Repository.csproj` no referencia formalmente `MiApp.Services`, pero compila archivos de `MiApp.Services`.

**Impacto:**

- Aunque MSBuild no vea un ciclo formal de `ProjectReference`, existe un ciclo fisico/conceptual.
- La direccion de dependencia queda ambigua.
- Refactorizar o probar por capa se vuelve costoso.
- Aumenta el riesgo de introducir servicios dentro de repositorios o SQL dentro de servicios.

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

La recomendacion principal es adoptar la opcion C: backend consolidado o hibrido, salvo que exista una razon organizacional fuerte para mantener cada capa en repo separado.

Razon:

El estado actual ya obliga a tener todos los repos presentes para compilar. Eso significa que el equipo ya esta pagando el costo operativo del mono-repo, pero sin recibir sus beneficios de simplicidad.

Si se decide mantener multi-repo, debe hacerse una normalizacion obligatoria antes de crecer:

1. eliminar enlaces fisicos entre repos;
2. formalizar dependencias;
3. crear bootstrap/doctor;
4. asegurar CI equivalente a local;
5. separar secretos/configuracion local;
6. limpiar clones historicos.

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
- implementar `api:run`;
- mantener `DocuArchiCore.Web` fuera del build principal y bloquear regresiones de dependencia oculta;
- eliminar `Compile Include` cruzado Repository -> Services;
- agregar regla automatizada que detecte nuevos includes cruzados;
- documentar decision multi-repo vs hibrido.

Esta correccion no es cosmetica. Es una precondicion para que Codespaces, CI, nuevos desarrolladores, pruebas de API y despliegue local funcionen de forma repetible.
