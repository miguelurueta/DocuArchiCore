# Inventario AS-IS del backend .NET

Fecha de verificación: 2026-09-16

Estado: evidencia arquitectónica previa a la migración.

## 1. Alcance y exclusiones

Este inventario se obtuvo de los archivos compilados por MSBuild, los proyectos, la solución, los composition roots, Git y los workflows locales.

Repositorios incluidos:

1. `miguelurueta/DocuArchiCore`.
2. `miguelurueta/DocuArchi.Api`.
3. `miguelurueta/DocuArchiCore.Abstractions`.
4. `miguelurueta/MiApp.DTOs`.
5. `miguelurueta/MiApp.Models`.
6. `miguelurueta/MiApp.Repository`.
7. `miguelurueta/MiApp.Services`.

Quedan explícita y permanentemente fuera del alcance:

- `DocuArchiCore.Front`.
- `DocuArchiCore.Web`.
- `DocuArchi.Orchestrator.OperationalApi`.
- `DocuArchi.Orchestrator.Dashboard`.

La presencia física de un proyecto bajo el mismo workspace no autoriza su incorporación al monorepo backend.

## 2. Fuentes de evidencia

| Evidencia | Uso |
|---|---|
| `DocuArchiCore.sln` | Unidad de compilación actual |
| Siete archivos `.csproj` productivos | Frameworks, paquetes y referencias |
| `dotnet msbuild -getItem:Compile` | Archivos realmente compilados |
| `Program.cs` de Core y API | Hosts, middleware y composición DI |
| `.github/workflows/*.yml` | Unidad de validación remota |
| Git local | Repositorios, ramas y SHA inspeccionados |
| IIS mediante `appcmd` | Topología instalada en la máquina inspeccionada |
| `C:\inetpub\DocuArchiApi` | Artefacto realmente publicado |
| `C:\AppData\DocuArchiApi` | Estado mutable persistente |

## 3. Unidad de compilación

`DocuArchiCore.sln` integra los siete proyectos mediante `ProjectReference` a repositorios hermanos. Git está distribuido, pero MSBuild recibe una sola unidad de código fuente.

```text
DocuArchiCore.sln
├── DocuArchiCore
├── DocuArchi.Api
├── DocuArchiCore.Abstractions
├── MiApp.DTOs
├── MiApp.Models
├── MiApp.Repository
└── MiApp.Services
```

Grafo comprobado:

```text
Abstractions ──────────────────────────────────────────────┐
DTOs ───────────────┐                                      │
                    ▼                                      │
Models ───────────▶ DTOs                                   │
  │                                                        │
  └──────────────┐                                         │
                 ▼                                         │
Repository ───▶ Models + DTOs + Abstractions               │
                 │                                         │
                 ▼                                         │
Services ─────▶ Repository + Models + DTOs + Abstractions  │
                 │                                         │
        ┌────────┴─────────────────────────────────────────┘
        ▼
DocuArchi.Api y DocuArchiCore
```

No se detectaron ciclos de `ProjectReference`.

## 4. Inventario por proyecto

| Proyecto | Tipo real | TFM | Compile items | Dependencias internas | Paquetes directos relevantes |
|---|---|---|---:|---|---|
| `DocuArchiCore` | ASP.NET Core MVC ejecutable | `net10.0` | 14 | Abstractions, DTOs, Models, Repository, Services | Dapper, SqlClient, MySql.Data, Npgsql, Authorization |
| `DocuArchi.Api` | ASP.NET Core REST ejecutable | `net10.0` | 92 | Abstractions, DTOs, Models, Repository, Services | AutoMapper, EF6, JwtBearer, Swashbuckle |
| `DocuArchiCore.Abstractions` | Biblioteca de contratos | `net10.0` | 7 | Ninguna | Ninguno |
| `MiApp.DTOs` | Biblioteca de contratos | `net10.0` | 155 | Ninguna | Ninguno |
| `MiApp.Models` | Biblioteca de modelos | `net10.0` | 211 | DTOs | Ninguno |
| `MiApp.Repository` | Persistencia | `net10.0` | 186 | Abstractions, DTOs, Models | Dapper, tres proveedores SQL, Newtonsoft.Json |
| `MiApp.Services` | Aplicación y negocio | `net10.0` | 445 | Abstractions, DTOs, Models, Repository | AutoMapper, ClosedXML, iText, QuestPDF, Authorization |

### 4.1 `DocuArchiCore`

- Es técnicamente un host web, no solo un repositorio documental.
- Usa MVC, vistas, recursos estáticos y ASP.NET Session.
- Ejecuta `UseAuthorization()`, pero su `Program.cs` no registra ni ejecuta autenticación.
- Registra manualmente servicios y repositorios.
- Excluye del build `DTOsBck`, `ModelsBck`, `RepositorioBCK`, `tests` y herramientas seleccionadas.
- Aunque existen cientos de `.cs` físicos, MSBuild compila 14; el inventario debe basarse en MSBuild.
- No fue encontrado como aplicación publicada en el IIS inspeccionado.
- Aloja la solución, OpenSpec, OPSXJ, documentación y pruebas coordinadoras.

### 4.2 `DocuArchi.Api`

- Es el host REST operacional comprobado.
- Usa JWT Bearer, autorización, Session, Data Protection, CORS y Swagger.
- Expone Swagger por dominio: Legacy, Radicación, Workflow, Gestor Documental, Gestión de Correspondencia y Cross-cutting.
- Registra módulos de administración, almacenamiento, correo, radicación, workflow, expedientes, instrumentos archivísticos y procesamiento documental.
- Aloja workers OCR, Office y limpieza de uploads dentro del proceso web.
- Combina extensiones modulares de DI con registros manuales.
- Se detectaron registros repetidos de `IServiceFullSaveEditorDocument`; la migración no debe corregirlos.
- Es el único artefacto productivo comprobado para estos repositorios en la máquina inspeccionada.

### 4.3 `DocuArchiCore.Abstractions`

- Contiene contratos de sesión transversal.
- Es una biblioteca hoja.
- Tiene un `packages.lock.json` local no seguido.
- Contiene un repositorio Git anidado accidental con solo un `README`; debe resolverse antes de importar historial.

### 4.4 `MiApp.DTOs`

- Es biblioteca hoja.
- Define contratos consumidos por Models, Repository, Services y ambos hosts.
- No tiene proyecto de pruebas propio.
- Su posición explica por qué los cambios contractuales necesitan validación integrada.

### 4.5 `MiApp.Models`

- Depende directamente de DTOs.
- No tiene proyecto de pruebas propio.
- Tiene `packages.lock.json`.
- La relación Models → DTOs debe conservarse durante el traslado; invertirla sería otro cambio arquitectónico.

### 4.6 `MiApp.Repository`

- Implementa persistencia con SQL Server, MySQL y PostgreSQL.
- Depende de Abstractions, DTOs y Models.
- Sus pruebas se alojan en Core, no en una suite propia.
- Tiene `packages.lock.json`.

### 4.7 `MiApp.Services`

- Es la biblioteca de mayor tamaño y concentra lógica de aplicación.
- Depende directamente de Repository, además de contratos y modelos.
- Contiene generación de PDF/Excel, autorización, caché y coordinación documental.
- Tiene fuentes auxiliares denominadas `Test`, pero no un proyecto de pruebas propio.
- Tiene `packages.lock.json`.

## 5. Hosts y artefactos

| Host | Ejecutable | Uso en solución | Despliegue IIS comprobado |
|---|---|---|---|
| `DocuArchi.Api` | Sí | API REST y composition root | Sí |
| `DocuArchiCore` | Sí | MVC legacy, coordinador, OPSXJ, documentación y pruebas | No en la máquina inspeccionada |

No se autoriza eliminar el carácter ejecutable de Core. El hallazgo indica ausencia en este IIS, no inexistencia en todos los ambientes.

## 6. Proyectos no productivos

| Proyecto | Ubicación | Uso |
|---|---|---|
| `EmailRepository.Tests` | `DocuArchiCore/tests` | xUnit, Moq, Testcontainers MySQL, repositorio/servicio y contrato documental |
| `TramiteDiasVencimiento.Tests` | `DocuArchiCore/tests` | xUnit, Moq, Testcontainers MySQL/SQL Server; integra API y capas |
| `MySqlToSqlServerMigration` | `DocuArchiCore/Tools` | Herramienta auxiliar excluida del host Core |

## 7. Estado Git observado

| Repositorio | Rama local inspeccionada | SHA inspeccionado |
|---|---|---|
| Core | `main` | `487f930b455da6d96ec366b7eae13450e4054f40` |
| API | `scrum-406-api-autocomplete-consulta-previa` | `3c9645a5e449552f5518ae1fbfac625142c33104` |
| Abstractions | `main` | `1f032757a074304dde3df79adb9fbb81e278ad61` |
| DTOs | `scrum-406-api-autocomplete-consulta-previa` | `9fa4d5917400fc8183a92b7a4743905b81cd0fef` |
| Models | `scrum-406-api-autocomplete-consulta-previa` | `bd2850720f9c0655666431dbb8dabc48c194fdc5` |
| Repository | `scrum-406-api-autocomplete-consulta-previa` | `42fca0229596bc719b3a74646397961b89b4d746` |
| Services | `scrum-406-api-autocomplete-consulta-previa` | `a2f6921bd28d594bd9b0197b6552f11583e902b9` |

Estos SHA documentan la inspección; no son los SHA autorizados para el corte. La línea base debe capturarse desde `origin/main` después de cerrar o migrar PR activos.

## 8. CI actual

- Core contiene workflow principal, workflow reutilizable y pruebas OPSXJ.
- API, DTOs, Models, Repository y Services duplican workflows multi-repo y OPSXJ.
- El CI reconstruye el workspace desde SHA declarados y compila `DocuArchiCore.sln`.
- El checkout remoto necesita `MULTIREPO_READ_TOKEN` mientras exista el layout distribuido.
- El CI valida una unidad integrada, aunque el cambio esté distribuido en varios PR.
- Git no representa esa unidad como un commit atómico; esa contradicción es la causa estructural principal.

## 9. Hallazgos fuera del traslado

No deben corregirse durante la migración estructural:

- Duplicación de registros DI.
- Autenticación ausente en Core.
- Acoplamiento Models → DTOs.
- Acoplamiento Services → Repository.
- Workers alojados dentro del proceso IIS.
- Secretos y configuración ambiental.
- Código histórico excluido.
- Namespaces y unificación de hosts.

## 10. Conclusión

Los siete repositorios son una sola unidad de compilación y evolución, pero producen un único artefacto productivo comprobado: `DocuArchi.Api` con cinco bibliotecas y Abstractions. `DocuArchiCore` sigue siendo un host técnicamente ejecutable y el coordinador de ingeniería, pero no está desplegado en la máquina inspeccionada.

La separación Git actual no corresponde a independencia técnica. La migración recomendada unifica versionamiento e integración y preserva proyectos, assemblies y límites de despliegue.
