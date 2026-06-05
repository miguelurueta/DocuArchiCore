# Estrategia Codespaces Multi-Repo para DocuArchi

## Objetivo

Definir una estrategia de desarrollo multi-repo donde los desarrolladores trabajen principalmente en GitHub Codespaces, sin tener que clonar todos los repositorios en sus equipos locales, manteniendo compatibilidad con el flujo actual basado en `opsxj`:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- <ISSUE-KEY> -NonInteractive
```

La estrategia tambien cubre el caso del responsable tecnico o de despliegue que si necesita trabajar localmente en Windows para compilar, validar integracion y publicar en IIS.

## Resumen Ejecutivo

El modelo recomendado es hibrido:

| Rol | Entorno principal | Proposito |
|---|---|---|
| Desarrollador | GitHub Codespaces | Implementar tickets, ejecutar pruebas, levantar API/frontend y abrir PRs |
| Orquestador tecnico | `DocuArchiCore` | Centralizar OpenSpec, Jira, `opsxj`, matriz multi-repo y PR principal |
| Release engineer / responsable IIS | Windows local | Compilar paquetes finales, validar runtime Windows/IIS y publicar |

La idea central es:

- `DocuArchiCore` se mantiene como repo orquestador.
- Los repos satelite se preparan bajo demanda dentro del Codespace.
- Los desarrolladores no instalan MySQL, .NET, Node ni repos satelite directamente en sus laptops.
- Los entornos de prueba se levantan con Docker Compose cuando aplique.
- La publicacion final a IIS sigue siendo responsabilidad de un entorno Windows controlado.

## Contexto Actual

El ecosistema opera con varios repositorios relacionados:

| Repo | Rol |
|---|---|
| `DocuArchiCore` | Orquestador principal, OpenSpec, documentacion, flujo `opsxj`, solucion .NET principal |
| `DocuArchi.Api` | API ASP.NET Core satelite |
| `MiApp.DTOs` | Contratos DTO compartidos |
| `MiApp.Services` | Capa de servicios/aplicacion |
| `MiApp.Repository` | Capa de acceso a datos |
| `MiApp.Models` | Modelos/entidades compartidas |
| `DocuArchiCore.Web` | Proyecto web separado o shell web legacy/externo, segun ticket |
| Frontend React | Cliente web cuando aplique, posiblemente en repo/carpeta separada |

El flujo operativo ya existe:

1. `opsxj:orchestrate:new`
2. Refinamiento de OpenSpec (`proposal`, `design`, `spec`, `tasks`, `sync`)
3. Implementacion multi-repo
4. `opsxj:orchestrate:publish`
5. PR principal y PRs satelite
6. Merge ordenado
7. `opsxj:orchestrate:archive`
8. Jira a `Finalizado`

## Problema a Resolver

Sin una estrategia clara, cada desarrollador podria terminar necesitando una estructura local completa:

```text
GestorDocumental/
  DocuArchiCore/
  DocuArchi.Api/
  MiApp.DTOs/
  MiApp.Services/
  MiApp.Repository/
  MiApp.Models/
  DocuArchiCore.Web/
```

Esto tiene varios costos:

- onboarding lento;
- peso en disco alto;
- configuracion local diferente por desarrollador;
- dependencia de instalaciones manuales de MySQL, Node, .NET y herramientas;
- dificultad para reproducir bugs;
- riesgo de secretos o datos sensibles en equipos personales;
- mas friccion para tickets pequenos que solo tocan uno o dos repos.

La estrategia debe permitir que un desarrollador empiece desde un solo punto de entrada, sin conocer todo el mapa fisico de repos:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

## Principios de Diseno

1. **Codespaces primero para desarrollo**

   El entorno de desarrollo comun debe vivir en GitHub Codespaces. Los repos quedan en el almacenamiento del Codespace, no en la laptop del desarrollador.

2. **Local solo para responsabilidades que lo justifican**

   El entorno local Windows se reserva para validacion de integracion, publicacion IIS, pruebas sobre rutas Windows, permisos de AppPool y compatibilidad con Hosting Bundle.

3. **Repo orquestador obligatorio**

   `DocuArchiCore` sigue siendo el punto de entrada para `opsxj`, OpenSpec y Jira.

4. **Repos satelite bajo demanda**

   Ningun desarrollador debe clonar todos los repos por defecto. El ticket define el conjunto minimo.

5. **Impacto explicito**

   Todo ticket multi-repo debe declarar el impacto por repo en `sync.md`.

6. **PR solo donde exista diff real**

   Un repo puede quedar como `traceability_only` sin abrir PR satelite.

7. **Entorno reproducible**

   Las dependencias de runtime, BD y storage deben levantarse con Docker Compose o conectarse a servicios DEV controlados.

8. **Datos seguros**

   No se deben versionar dumps reales de produccion, imagenes reales, documentos reales ni secretos.

9. **Compatibilidad con legado**

   Si la BD real es MySQL viejo, el entorno debe reflejar version, `sql_mode`, charset, collation y comportamiento del driver.

10. **Separacion dev vs release**

   Codespaces optimiza desarrollo. IIS local/Windows valida despliegue. No se debe forzar IIS dentro de Codespaces.

## Modelo de Entornos

### Entorno de desarrollo: GitHub Codespaces

Uso principal:

- abrir tickets;
- implementar codigo;
- ejecutar pruebas unitarias/integracion controlada;
- levantar API y frontend;
- abrir PRs;
- revisar OpenSpec.

Caracteristicas:

- Linux container;
- puertos expuestos por Codespaces;
- Docker Compose disponible;
- repos bajo demanda;
- variables y secretos via GitHub Codespaces Secrets;
- datasets DEV anonimizados o generados.

### Entorno local Windows: release y validacion IIS

Uso principal:

- compilar solucion completa;
- validar comportamiento Windows;
- ejecutar `dotnet publish`;
- generar paquete listo para IIS;
- validar `web.config`;
- copiar o preparar artefactos para IIS;
- probar permisos de carpetas operativas.

Estructura recomendada para el responsable IIS:

```text
D:\imagenesda\GestorDocumental\
  DocuArchiCore\
  DocuArchi.Api\
  MiApp.DTOs\
  MiApp.Services\
  MiApp.Repository\
  MiApp.Models\
  DocuArchiCore.Web\
```

Este workspace completo no debe ser obligatorio para todos los desarrolladores.

## Arquitectura Objetivo en Codespaces

### Opcion A: Codespace basado en `DocuArchiCore`

El desarrollador abre Codespace desde `DocuArchiCore`:

```text
/workspaces/DocuArchiCore/
  Tools/jira-open/
  openspec/
  Docs/
  .opsxj/
    repos/
      DocuArchi.Api/
      MiApp.DTOs/
      MiApp.Services/
      MiApp.Repository/
      MiApp.Models/
```

Ventaja:

- un solo repo inicial;
- `opsxj` controla repos satelite;
- menor friccion para tickets pequenos;
- el orquestador siempre esta presente.

Desventaja:

- requiere que `opsxj` soporte clonado/actualizacion de repos satelite bajo demanda.

### Opcion B: Codespace por workspace multi-root

El Codespace contiene varios repos al mismo nivel:

```text
/workspaces/GestorDocumental/
  DocuArchiCore/
  DocuArchi.Api/
  MiApp.DTOs/
  MiApp.Services/
  MiApp.Repository/
  MiApp.Models/
```

Ventaja:

- se parece al workspace Windows actual;
- facilita referencias relativas existentes;
- mas simple si la solucion/proyectos esperan rutas hermanas.

Desventaja:

- mas repos en disco del Codespace;
- requiere preparar el workspace multi-root;
- para tickets pequenos puede ser mas de lo necesario.

### Recomendacion

Usar un modelo incremental:

1. Fase inicial: Codespace multi-root para reducir friccion con rutas existentes.
2. Fase objetivo: `DocuArchiCore` como orquestador y repos satelite bajo `.opsxj/repos` o `.opsxj/workspaces/<ISSUE>`.

## Estrategia de Repos Bajo Demanda

`opsxj` debe manejar tres modos por repo:

| Modo | Significado | Accion esperada |
|---|---|---|
| `no_code_change` | El repo no participa en el ticket | No clonar, no PR |
| `traceability_only` | El repo se menciona por contexto, pero no hay diff | Registrar en `sync.md`, no PR |
| `read_only` | El repo se necesita para inspeccion/build | Clonar shallow/sparse si hace falta, no PR |
| `implementation_required` | El repo requiere codigo | Clonar/preparar branch, permitir commit y PR |

Ejemplo de ticket pequeno:

```text
SCRUM-XXX Ajustar DTO de almacenamiento
```

Matriz esperada:

| Repo | Impacto |
|---|---|
| `DocuArchiCore` | `implementation_required` por OpenSpec |
| `MiApp.DTOs` | `implementation_required` |
| `DocuArchi.Api` | `read_only` o `traceability_only` |
| `MiApp.Services` | `no_code_change` |
| `MiApp.Repository` | `no_code_change` |

Ejemplo de ticket grande:

```text
SCRUM-XXX Crear API completa de almacenamiento
```

Matriz esperada:

| Repo | Impacto |
|---|---|
| `DocuArchiCore` | `implementation_required` |
| `DocuArchi.Api` | `implementation_required` |
| `MiApp.DTOs` | `implementation_required` |
| `MiApp.Services` | `implementation_required` |
| `MiApp.Repository` | `implementation_required` |
| `MiApp.Models` | `read_only` o `implementation_required` |
| `DocuArchiCore.Web` | `no_code_change` o `implementation_required` si hay UI |

## Estrategia de Clonado en Codespaces

Aunque el desarrollador no clone repos en su laptop, los repos si deben existir en algun disco para compilar y editar. En Codespaces ese disco es remoto.

Opciones tecnicas:

### Clone completo

```powershell
git clone https://github.com/miguelurueta/MiApp.DTOs.git
```

Uso:

- repos pequenos;
- tickets grandes;
- cuando se necesita historial o ramas completas.

### Partial clone

```powershell
git clone --filter=blob:none https://github.com/miguelurueta/MiApp.DTOs.git
```

Uso:

- reducir descarga inicial;
- traer blobs bajo demanda.

### Sparse checkout

```powershell
git clone --filter=blob:none --sparse https://github.com/miguelurueta/MiApp.DTOs.git
git sparse-checkout set DTOs/GestorDocumental
```

Uso:

- inspeccion parcial;
- cambios en carpetas especificas;
- repos grandes.

### Worktree gestionado

Uso:

- aislar tickets;
- evitar ensuciar checkout principal;
- permitir reruns idempotentes de `opsxj`.

Ruta sugerida:

```text
.opsxj/workspaces/SCRUM-XXX/
  DocuArchi.Api/
  MiApp.DTOs/
  MiApp.Services/
```

## Flujo Recomendado para Desarrolladores

### 1. Abrir Codespace

El desarrollador abre Codespace desde `DocuArchiCore` o desde una plantilla multi-root.

### 2. Validar entorno

```powershell
dotnet --info
node --version
npm --version
docker --version
```

### 3. Iniciar ticket

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

Resultado esperado:

- branch del ticket;
- OpenSpec creado;
- matriz `sync.md`;
- PR principal si aplica;
- repos impactados clasificados.

### 4. Preparar dependencias del ticket

Para ticket pequeno:

```text
Solo se preparan repos necesarios.
```

Para API completa:

```text
Se prepara bundle multi-repo.
```

### 5. Levantar servicios

```powershell
docker compose up -d
```

### 6. Levantar API

```powershell
dotnet run --project ../DocuArchi.Api/DocuArchi.Api.csproj --urls http://0.0.0.0:5000
```

### 7. Levantar frontend React

Ejemplo:

```powershell
npm install
npm run dev -- --host 0.0.0.0
```

O con prefijo:

```powershell
npm.cmd --prefix <ruta-frontend> install
npm.cmd --prefix <ruta-frontend> run dev -- --host 0.0.0.0
```

### 8. Probar en navegador

Codespaces expone puertos:

| Servicio | Puerto sugerido | URL |
|---|---:|---|
| React/Vite | `5173` | `https://<codespace>-5173.app.github.dev` |
| API .NET | `5000` | `https://<codespace>-5000.app.github.dev` |
| Storage dev | `8081` | `https://<codespace>-8081.app.github.dev` |

Swagger, si esta habilitado:

```text
https://<codespace>-5000.app.github.dev/swagger
```

### 9. Publicar PRs

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
$env:OPSXJ_OPENSPEC_REVIEWED_BY='<nombre>'
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
```

### 10. Cerrar

Despues de mergear PRs:

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
$env:OPSXJ_OPENSPEC_REVIEWED_BY='<nombre>'
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XXX -NonInteractive
```

## Pruebas en Codespaces

### Pruebas unitarias .NET

```powershell
dotnet test
```

Para proyecto especifico:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
```

### Build focal

```powershell
dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj
dotnet build ../MiApp.Services/MiApp.Services.csproj
dotnet build ../MiApp.Repository/MiApp.Repository.csproj
dotnet build ../MiApp.DTOs/MiApp.DTOs.csproj
```

### Pruebas de API

Opciones:

- Swagger manual;
- HTTP files (`.http`);
- Postman/Newman;
- scripts PowerShell/curl;
- pruebas de integracion .NET.

Ejemplo:

```powershell
curl https://<codespace>-5000.app.github.dev/health
```

### Pruebas de React

```powershell
npm test
npm run lint
npm run build
npm run dev -- --host 0.0.0.0
```

### Integracion React + API

No usar `localhost:5000` dentro del navegador cuando la UI corre via Codespaces. El navegador esta fuera del contenedor.

Usar variable:

```env
VITE_API_BASE_URL=https://<codespace>-5000.app.github.dev
```

En codigo:

```typescript
const apiBaseUrl = import.meta.env.VITE_API_BASE_URL;
```

## Docker Compose

Para que Codespaces sea reproducible, las dependencias externas deben estar declaradas.

### Servicios candidatos

| Servicio | Proposito |
|---|---|
| `app` | Contenedor principal de desarrollo |
| `db` | MySQL legacy o compatible |
| `storage` | Servidor estatico para imagenes/documentos de prueba |
| `mailhog` | Pruebas de correo si aplica |
| `redis` | Cache/cola si aplica en el futuro |

### Ejemplo base

```yaml
services:
  app:
    image: mcr.microsoft.com/devcontainers/dotnet:10.0
    volumes:
      - ..:/workspaces/DocuArchiCore
    command: sleep infinity
    depends_on:
      - db
      - storage

  db:
    image: mysql:5.7
    command:
      - --character-set-server=utf8
      - --collation-server=utf8_general_ci
      - --sql-mode=NO_ENGINE_SUBSTITUTION
    environment:
      MYSQL_ROOT_PASSWORD: root
      MYSQL_DATABASE: docuarchi_dev
      MYSQL_USER: docuarchi
      MYSQL_PASSWORD: docuarchi
    ports:
      - "3306:3306"
    volumes:
      - db-data:/var/lib/mysql
      - ../Tools/db/init:/docker-entrypoint-initdb.d:ro

  storage:
    image: nginx:alpine
    ports:
      - "8081:80"
    volumes:
      - ../Tools/storage-seed:/usr/share/nginx/html:ro

volumes:
  db-data:
```

### Ejemplo `devcontainer.json`

```json
{
  "name": "DocuArchiCore Dev",
  "dockerComposeFile": "docker-compose.yml",
  "service": "app",
  "workspaceFolder": "/workspaces/DocuArchiCore",
  "forwardPorts": [5000, 5173, 8081],
  "portsAttributes": {
    "5000": {
      "label": "DocuArchi.Api",
      "visibility": "private"
    },
    "5173": {
      "label": "React",
      "visibility": "private"
    },
    "8081": {
      "label": "Storage dev",
      "visibility": "private"
    }
  },
  "features": {
    "ghcr.io/devcontainers/features/node:1": {
      "version": "lts"
    },
    "ghcr.io/devcontainers/features/docker-in-docker:2": {}
  }
}
```

## MySQL Legacy

La base de datos actual es un MySQL viejo. Esto cambia la estrategia.

No se debe usar automaticamente:

```yaml
image: mysql:latest
```

porque `latest` puede cambiar comportamiento de:

- autenticacion;
- charset/collation;
- `sql_mode`;
- `timestamp`;
- indices;
- funciones SQL;
- compatibilidad con driver .NET;
- manejo de `zero date`;
- comparaciones case-sensitive/case-insensitive.

### Informacion minima que debe documentarse

Ejecutar contra la BD actual:

```sql
SELECT VERSION();
SHOW VARIABLES LIKE 'version_comment';
SHOW VARIABLES LIKE 'sql_mode';
SHOW VARIABLES LIKE 'character_set_server';
SHOW VARIABLES LIKE 'collation_server';
SHOW VARIABLES LIKE 'lower_case_table_names';
SHOW VARIABLES LIKE 'time_zone';
```

Con esos valores se debe fijar el compose.

### Opcion 1: MySQL legacy en Docker

Usar si la version esta disponible y es estable en Docker.

Ejemplo:

```yaml
services:
  db:
    image: mysql:5.7
    command:
      - --character-set-server=utf8
      - --collation-server=utf8_general_ci
      - --sql-mode=NO_ENGINE_SUBSTITUTION
```

Ventajas:

- entorno aislado por Codespace;
- reproducible;
- evita que los devs compartan datos;
- facil reset.

Riesgos:

- si la version real es mas vieja, puede no reproducir bugs;
- algunas imagenes antiguas pueden estar obsoletas;
- dumps grandes ralentizan Codespaces;
- diferencias Linux vs Windows/servidor.

### Opcion 2: BD DEV centralizada

Codespaces se conecta a una BD DEV compartida o por usuario.

Ventajas:

- se parece mas al ambiente real;
- evita levantar MySQL viejo en cada Codespace;
- mejor para validacion integrada.

Riesgos:

- datos compartidos se ensucian;
- se requieren permisos/red/VPN;
- las pruebas pueden interferir entre desarrolladores;
- hay que controlar limpieza y seguridad.

### Recomendacion para MySQL legacy

Usar dos niveles:

| Nivel | Uso | BD |
|---|---|---|
| Dev rapido | Unit/integracion basica | MySQL Docker compatible |
| Validacion integrada | Flujo completo antes de merge/release | MySQL DEV centralizado |

El ticket debe indicar si requiere validacion contra BD central.

## Datos, Imagenes y Documentos de Prueba

No versionar:

- dumps completos de produccion;
- datos personales;
- documentos reales;
- imagenes reales de usuarios;
- tokens;
- certificados privados;
- archivos con informacion sensible.

Versionar solo:

- esquema minimo;
- seed anonimo;
- fixtures pequenos;
- documentos sinteticos;
- imagenes genericas;
- casos de borde controlados.

Estructura sugerida:

```text
Tools/
  db/
    init/
      001_schema.sql
      002_seed_dev.sql
      003_test_cases.sql
  storage-seed/
    imagenes/
    documentos/
```

Si los datasets son grandes:

- no ponerlos en Git;
- guardarlos en storage privado;
- descargarlos con script autenticado;
- registrar checksum;
- documentar version.

## Configuracion de Secretos

### Codespaces Secrets

Usar GitHub Codespaces Secrets para:

- `JIRA_BASE_URL`;
- `JIRA_EMAIL`;
- `JIRA_API_TOKEN`;
- `GITHUB_TOKEN` si no se usa el token integrado;
- connection strings de BD DEV;
- claves JWT DEV;
- secretos de servicios externos.

### Variables de entorno

Ejemplo:

```powershell
$env:ConnectionStrings__MySqlConnection_DA='Server=db;Port=3306;Database=docuarchi_dev;User=docuarchi;Password=docuarchi;'
$env:ASPNETCORE_ENVIRONMENT='Development'
```

### Archivos locales no versionados

Permitir archivos `.env.local` ignorados por Git:

```text
.env.local
appsettings.Development.local.json
```

## Publicacion Local a IIS

Codespaces no reemplaza el flujo IIS. Lo complementa.

Flujo local recomendado:

1. Pull de `main`:

   ```powershell
   git pull origin main
   ```

2. Build:

   ```powershell
   dotnet build DocuArchiCore.sln
   ```

3. Publicar API:

   ```powershell
   npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -OutputPath C:\Entrega\DocuArchiApi-ready
   ```

4. Validar paquete:

   ```powershell
   npm.cmd --prefix Tools/iis-deploy run opsxdeploy:doctor -- -PublishPath C:\Entrega\DocuArchiApi-ready
   ```

5. Copiar a IIS segun runbook vigente.

Referencias:

- `Docs/Publicacion/IIS-DocuArchiApi.md`
- `Docs/Publicacion/Runbook-opsxdeploy-publish-package-IIS.md`
- `Docs/Publicacion/Manual-tecnico-completo-opsxdeploy-publish-package.md`

## Relacion con `opsxj`

`opsxj` debe evolucionar para entender dos modos de entorno:

| Modo | Descripcion |
|---|---|
| `local-on-demand` | Clona/prepara repos necesarios en el equipo local |
| `remote-workspace` | Prepara repos necesarios dentro de Codespaces |

Variables propuestas:

```powershell
$env:OPSXJ_WORKSPACE_MODE='codespaces'
$env:OPSXJ_REPO_STRATEGY='on_demand'
$env:OPSXJ_REPOS_ROOT='.opsxj/repos'
$env:OPSXJ_CLONE_DEPTH='1'
$env:OPSXJ_CLONE_FILTER='blob:none'
```

Para forzar repos impactados:

```powershell
$env:OPSXJ_IMPACT_REPOS='DocuArchi.Api,MiApp.DTOs,MiApp.Services,MiApp.Repository'
$env:OPSXJ_IMPLEMENTATION_REPOS='DocuArchi.Api,MiApp.DTOs,MiApp.Services,MiApp.Repository'
$env:OPSXJ_TRACEABILITY_REPOS='MiApp.Models'
```

Comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

## Flujo para Ticket Pequeno

Ejemplo:

```text
SCRUM-XXX Ajustar contrato DTO
```

Secuencia:

1. Dev abre Codespace.
2. Ejecuta `opsxj:orchestrate:new`.
3. `opsxj` clasifica impacto.
4. Solo prepara `MiApp.DTOs` si requiere cambio real.
5. Dev implementa.
6. Ejecuta build/test focal.
7. Ejecuta `opsxj:orchestrate:publish`.
8. Se abre PR principal y PR satelite si hay diff.
9. Merge.
10. Archive.

Validaciones minimas:

```powershell
dotnet build ../MiApp.DTOs/MiApp.DTOs.csproj
dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj
```

## Flujo para Ticket Grande: API Completa

Ejemplo:

```text
SCRUM-XXX Crear API de almacenamiento documental
```

Repos probables:

| Repo | Rol |
|---|---|
| `DocuArchiCore` | OpenSpec, docs, PR coordinador |
| `MiApp.DTOs` | Requests/responses |
| `MiApp.Models` | Modelos si cambia dominio |
| `MiApp.Repository` | Queries/comandos BD |
| `MiApp.Services` | Reglas de aplicacion |
| `DocuArchi.Api` | Controller, endpoint, DI, Swagger |
| Frontend React | Si el ticket incluye UI |

Secuencia:

1. Ejecutar `opsxj:orchestrate:new`.
2. Preparar bundle multi-repo.
3. Levantar Docker Compose.
4. Implementar desde abajo hacia arriba:
   - DTOs;
   - Models;
   - Repository;
   - Services;
   - API;
   - Frontend si aplica.
5. Ejecutar builds focales.
6. Ejecutar pruebas unitarias/integracion.
7. Levantar API en puerto `5000`.
8. Probar Swagger o endpoints.
9. Levantar React en puerto `5173`.
10. Probar flujo navegador.
11. Publicar PRs con `opsxj:orchestrate:publish`.
12. Merge ordenado.
13. Archive.

Orden sugerido de merge:

```text
MiApp.DTOs
MiApp.Models
MiApp.Repository
MiApp.Services
DocuArchi.Api
DocuArchiCore
Frontend React, si es repo separado
```

## Ports y URLs en Codespaces

| Servicio | Puerto | Visibilidad recomendada |
|---|---:|---|
| API .NET | `5000` | private |
| React/Vite | `5173` | private |
| Storage dev | `8081` | private |
| MySQL | `3306` | private/no publicar salvo necesidad |

Regla:

- API y React pueden exponerse para pruebas manuales.
- MySQL no debe exponerse publicamente.
- Si se necesita conexion externa a MySQL, usar visibilidad privada y credenciales DEV.

## Seguridad

### No publicar puertos sensibles

Evitar visibilidad publica para:

- MySQL;
- Redis;
- storage con documentos;
- herramientas administrativas.

### No usar datos productivos

Los datos de prueba deben ser anonimos o sinteticos.

### No persistir secretos en repo

Nunca versionar:

- `.jira-open.env` con token real;
- `appsettings` con connection strings reales;
- dumps con datos sensibles;
- certificados.

### Revisar artefactos antes de PR

Antes de publicar:

```powershell
git status --short
git diff --stat
```

## Riesgos y Mitigaciones

| Riesgo | Impacto | Mitigacion |
|---|---|---|
| MySQL Docker no reproduce version real | Bugs pasan a QA/prod | Fijar version y validar contra BD DEV central |
| Datos compartidos se ensucian | Pruebas no deterministicas | Seeds por ticket o schema por dev |
| Repos satelite no preparados | Build falla | `opsxj` debe preparar bundle por impacto |
| Variables de API mal configuradas en React | Front no consume API | Usar `VITE_API_BASE_URL` por Codespace |
| Puertos expuestos de mas | Riesgo de seguridad | `visibility: private` por defecto |
| Ticket grande abre demasiados PRs | Merge complejo | Orden de merge y `sync.md` obligatorio |
| Codespace difiere de IIS | Error en release | Validacion local Windows antes de publicar |
| Dumps pesados hacen lento el Codespace | Onboarding lento | Seeds minimos y datasets externos |

## Decision Recomendada

Adoptar este modelo:

```text
Desarrollo diario:
  GitHub Codespaces + Docker Compose + opsxj

Repos:
  DocuArchiCore como orquestador
  Repos satelite bajo demanda segun impacto

BD:
  MySQL legacy en Docker para pruebas rapidas
  MySQL DEV centralizado para validacion integrada

Frontend/API:
  Puertos forward de Codespaces

Release:
  Windows local/IIS con paquetes generados por opsxdeploy
```

## Roadmap de Implementacion

### Fase 1: Documentar y estandarizar

- [ ] Aprobar esta estrategia con el equipo.
- [ ] Definir version real de MySQL.
- [ ] Registrar `sql_mode`, charset y collation.
- [ ] Identificar ubicacion real del frontend React.
- [ ] Definir puertos oficiales.
- [ ] Definir datasets DEV minimos.

### Fase 2: Devcontainer basico

- [ ] Crear `.devcontainer/devcontainer.json`.
- [ ] Crear `.devcontainer/docker-compose.yml`.
- [ ] Agregar servicio `db`.
- [ ] Agregar servicio `storage`.
- [ ] Configurar puertos `5000`, `5173`, `8081`.
- [ ] Documentar secretos requeridos.

### Fase 3: Seeds y fixtures

- [ ] Crear `Tools/db/init`.
- [ ] Crear seed minimo anonimo.
- [ ] Crear `Tools/storage-seed`.
- [ ] Agregar fixtures de documentos/imagenes sinteticos.
- [ ] Documentar reset de datos.

### Fase 4: Integracion con `opsxj`

- [ ] Agregar modo `OPSXJ_WORKSPACE_MODE=codespaces`.
- [ ] Agregar `OPSXJ_REPO_STRATEGY=on_demand`.
- [ ] Soportar repos bajo `.opsxj/repos`.
- [ ] Soportar clone parcial.
- [ ] Soportar bundle por ticket.
- [ ] Mantener `sync.md` como fuente de impacto.

### Fase 5: Pruebas y CI

- [ ] Definir test suite minima por ticket pequeno.
- [ ] Definir test suite para API completa.
- [ ] Agregar health checks para API.
- [ ] Validar React contra API por variable de entorno.
- [ ] Ejecutar validacion contra BD DEV central antes de merge de tickets grandes.

### Fase 6: Release local

- [ ] Mantener runbook IIS.
- [ ] Validar `opsxdeploy:publish-package`.
- [ ] Separar secretos de IIS.
- [ ] Documentar rollback.

## Comandos de Referencia

### Crear ticket orquestado

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive
```

### Publicar PRs

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
$env:OPSXJ_OPENSPEC_REVIEWED_BY='<nombre>'
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive
```

### Archivar

```powershell
$env:OPSXJ_OPENSPEC_REVIEW_CONFIRMED='1'
$env:OPSXJ_OPENSPEC_REVIEWED_BY='<nombre>'
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:archive -- SCRUM-XXX -NonInteractive
```

### Levantar dependencias

```powershell
docker compose up -d
```

### Levantar API

```powershell
dotnet run --project ../DocuArchi.Api/DocuArchi.Api.csproj --urls http://0.0.0.0:5000
```

### Levantar React

```powershell
npm run dev -- --host 0.0.0.0
```

### Publicar API para IIS

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:publish-package -- -ProjectPath D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -OutputPath C:\Entrega\DocuArchiApi-ready
```

## Decision sobre Comandos vs Configuracion

La estrategia recomendada no es crear un comando principal nuevo para Codespaces. El flujo principal ya existe y debe mantenerse estable:

```text
opsxj:orchestrate:new
opsxj:orchestrate:publish
opsxj:orchestrate:archive
```

La mejora correcta es extender la configuracion y el comportamiento interno de `opsxj`, porque el comando actual ya resuelve las responsabilidades centrales:

- consulta Jira;
- crea OpenSpec;
- detecta repos impactados;
- crea branch/PR coordinador;
- actualiza `sync.md`;
- publica PRs satelite cuando existe diff real;
- archiva y cierra Jira.

Crear un comando nuevo como `opsxj:orchestrate:codespaces` duplicaria reglas de negocio, validaciones y pasos de gobierno. Ese duplicado tenderia a desalinearse con el flujo principal.

### Switch de entorno recomendado

Agregar switches por configuracion, no por comando:

```env
OPSXJ_WORKSPACE_LOCATION=local|codespaces|remote
OPSXJ_REPO_MATERIALIZATION=existing|on_demand|none
OPSXJ_REPOS_ROOT=.opsxj/repos
OPSXJ_CLONE_FILTER=blob:none
OPSXJ_CLONE_DEPTH=1
```

Significado:

| Variable | Valor | Uso |
|---|---|---|
| `OPSXJ_WORKSPACE_LOCATION` | `local` | Workspace fisico del responsable IIS/tester |
| `OPSXJ_WORKSPACE_LOCATION` | `codespaces` | Workspace remoto de desarrollo en GitHub Codespaces |
| `OPSXJ_WORKSPACE_LOCATION` | `remote` | VM/servidor remoto administrado |
| `OPSXJ_REPO_MATERIALIZATION` | `existing` | Exige repos ya presentes |
| `OPSXJ_REPO_MATERIALIZATION` | `on_demand` | Prepara/clona repos necesarios en el workspace |
| `OPSXJ_REPO_MATERIALIZATION` | `none` | No materializa repos satelite; solo trazabilidad/planificacion |

Ejemplo para responsable local con todos los repos:

```env
OPSXJ_WORKSPACE_LOCATION=local
OPSXJ_REPO_MATERIALIZATION=existing
```

Ejemplo para desarrollador en Codespaces:

```env
OPSXJ_WORKSPACE_LOCATION=codespaces
OPSXJ_REPO_MATERIALIZATION=on_demand
OPSXJ_REPOS_ROOT=.opsxj/repos
```

Ejemplo para planificacion sin repos satelite:

```env
OPSXJ_WORKSPACE_LOCATION=codespaces
OPSXJ_REPO_MATERIALIZATION=none
```

### Materializacion de repos

Hoy `opsxj` asume que los repos satelite existen como carpetas hermanas del repo orquestador. La extension recomendada es introducir una capa previa:

```text
Ensure-OrchestratedRepoAvailable
```

Flujo esperado:

```text
Resolve-OrchestratedRepoExecutionContext
  -> Ensure-OrchestratedRepoAvailable
  -> Resolve-RepoRootForCatalogName
  -> primary checkout o worktree gestionado
```

Comportamiento:

| Estrategia | Si el repo existe | Si el repo no existe |
|---|---|---|
| `existing` | Lo usa | Falla con mensaje claro |
| `on_demand` | Lo actualiza o reutiliza | Lo clona/prepara en `OPSXJ_REPOS_ROOT` |
| `none` | No lo toca | Lo deja como trazabilidad o `requires_workspace` |

### Politica para deteccion ambigua

Actualmente, si `opsxj` no detecta repos por keywords, puede caer al catalogo completo. Eso es aceptable en un workspace local completo, pero no es deseable en Codespaces con materializacion bajo demanda.

Politica recomendada:

| Contexto | Fallback si no hay deteccion clara |
|---|---|
| `local + existing` | Puede usar catalogo completo |
| `codespaces + on_demand` | Debe exigir `OPSXJ_IMPACT_REPOS` |
| `codespaces + none` | Puede crear OpenSpec y dejar satelites sin materializar |

Mensaje esperado:

```text
No repo auto-detected for SCRUM-XXX in on-demand mode.
Set OPSXJ_IMPACT_REPOS or refine the ticket before materializing satellite repos.
```

## Comando de Sincronizacion para Responsable Local

El responsable del proyecto, tester o release engineer puede necesitar mantener repos locales sincronizados con remoto para compilar y publicar en IIS.

Esa responsabilidad no debe ejecutarse obligatoriamente dentro de `opsxj:orchestrate:new`, porque iniciar un ticket y sincronizar un workspace completo son operaciones distintas.

### Comando recomendado

Agregar un comando auxiliar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:sync
```

Alias posible:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:local:sync
```

### Responsabilidad

`workspace:sync` debe:

1. Recorrer el catalogo de repos.
2. Verificar si cada repo existe localmente.
3. Verificar remoto `origin`.
4. Verificar rama base (`main` por defecto).
5. Verificar si el repo esta limpio.
6. Si esta limpio:
   - `git fetch origin`;
   - `git switch main`;
   - `git pull --ff-only origin main`.
7. Si esta sucio:
   - no tocar;
   - reportar como bloqueado.
8. Si falta:
   - reportar como missing;
   - opcionalmente sugerir clone.

### Reglas de seguridad

El comando debe ser conservador:

- no ejecutar `git reset --hard`;
- no ejecutar `git clean -fd`;
- no borrar ramas;
- no crear merge commits;
- no tocar repos con cambios locales;
- solo fast-forward.

Salida esperada:

```text
Synced:
- DocuArchiCore
- DocuArchi.Api
- MiApp.DTOs

Skipped dirty:
- MiApp.Services

Missing:
- DocuArchiCore.Web
```

### Integracion opcional con `orchestrate:new`

No debe ser comportamiento default.

Se puede agregar un flag explicito:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:new -- SCRUM-XXX -NonInteractive -SyncWorkspace
```

Ese flag debe llamar internamente a la misma logica de `workspace:sync`.

## Validacion de Codigo Enviado a Git

Enviar codigo a Git solo demuestra que el codigo llego al remoto. No demuestra que este correcto.

La validacion debe hacerse con gates automaticos por PR y revision funcional.

### Niveles de validacion

| Nivel | Donde ocurre | Objetivo |
|---|---|---|
| CI por repo | GitHub Actions en cada repo | Build/test/lint del repo |
| CI orquestado | `DocuArchiCore` | Validar OpenSpec, `sync.md`, PRs satelite y flujo multi-repo |
| Revision de codigo | GitHub PR | Revisar diseno, riesgos y regresiones |
| Validacion funcional | Codespaces/local tester | Probar API, React, flujo negocio |
| Validacion release | Windows/IIS | Confirmar paquete, `web.config`, permisos y runtime |

### Gates minimos por PR

Para .NET:

```powershell
dotnet restore
dotnet build --no-restore
dotnet test --no-build
```

Para React:

```powershell
npm ci
npm run lint
npm run build
npm test
```

Para OpenSpec:

```powershell
openspec validate <change> --strict
```

Para multi-repo:

- `sync.md` no debe quedar con estados inconsistentes;
- repos `implementation_required` deben tener PR o diff explicito;
- repos `traceability_only` no deben exigir PR;
- PRs satelite deben estar linkeados antes de archive;
- `orchestrate:archive` debe validar PRs mergeados.

### Branch protection recomendada

En GitHub, `main` debe exigir:

- PR obligatorio;
- checks requeridos en verde;
- aprobacion de review;
- branch actualizada o merge queue;
- bloqueo de push directo;
- resolucion de conversaciones.

### Validacion del tester/dueno

El tester no deberia empezar desde cero. GitHub debe entregar una primera senal:

```text
Checks: passing
Review: approved
OpenSpec: valid
```

Luego el tester valida:

- API por Swagger/Postman/curl;
- React por navegador en Codespaces;
- flujos de negocio;
- casos de borde;
- integracion con BD DEV o MySQL Docker;
- release local si el cambio va a IIS.

## Decision Consolidada de Esta Exploracion

Conclusiones principales:

1. El modo remoto evita clonar repos en la laptop del desarrollador, no evita que los repos existan en algun workspace.
2. Para implementar, compilar y probar, los archivos deben materializarse en algun lugar: Codespace, VM, runner CI o local.
3. El comando principal debe seguir siendo `opsxj:orchestrate:new`.
4. La extension correcta es por configuracion y materializacion de repos, no por un comando principal nuevo.
5. `workspace:sync` si debe ser un comando separado, orientado al responsable local/tester/release.
6. `orchestrate:new` puede tener `-SyncWorkspace`, pero no debe sincronizar todo por defecto.
7. La deteccion automatica del tipo de ticket puede ayudar, pero la fuente de verdad debe ser deterministica: Jira, `OPSXJ_IMPACT_REPOS`, `sync.md` y configuracion del entorno.
8. La calidad del codigo enviado a Git debe validarse por CI, branch protection, OpenSpec y pruebas funcionales.

## Preguntas Abiertas

1. Cual es la version exacta de MySQL actual?
2. El frontend React vive en repo separado, carpeta temporal o dentro de algun repo existente?
3. Se requiere BD DEV centralizada o basta MySQL Docker para primera fase?
4. Que volumen de imagenes/documentos es necesario para pruebas representativas?
5. Quien administra los Codespaces Secrets?
6. Se requiere VPN o allowlist para conectarse a servicios DEV?
7. Que tickets deben considerarse "API completa" y activar bundle multi-repo?
8. El flujo de merge debe ser manual o `opsxj` debe ofrecer asistencia de ordenamiento?

## Criterios de Exito

La estrategia se considera exitosa si:

- un desarrollador puede empezar un ticket desde Codespaces sin clonar repos en su laptop;
- `opsxj:orchestrate:new` sigue siendo el punto de entrada;
- los repos satelite se preparan solo cuando el ticket lo requiere;
- React puede verse en navegador por forwarded port;
- la API puede probarse por forwarded port y Swagger si aplica;
- la BD legacy tiene una estrategia reproducible y segura;
- ningun secreto ni dato productivo entra al repo;
- el responsable IIS puede seguir compilando y publicando localmente;
- el cierre `publish -> merge -> archive` mantiene trazabilidad multi-repo.

## Referencias Relacionadas

- `Docs/Guia_Opsxj_MultiRepo.md`
- `Docs/Codex-Agent-Strategy.md`
- `Docs/Publicacion/IIS-DocuArchiApi.md`
- `Docs/Publicacion/Runbook-opsxdeploy-publish-package-IIS.md`
- `Docs/Publicacion/Manual-tecnico-completo-opsxdeploy-publish-package.md`
