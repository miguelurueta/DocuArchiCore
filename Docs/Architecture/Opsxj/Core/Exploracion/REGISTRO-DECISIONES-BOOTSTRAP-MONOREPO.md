# Registro de decisiones del bootstrap monorepo

Fecha: 2026-09-16

## 1. Uso

Este documento elimina ambigüedades entre las guías. Las decisiones aprobadas deben trasladarse al `design.md` de `backend-monorepo-bootstrap`. Las decisiones pendientes bloquean únicamente la fase indicada.

## 2. Decisiones aprobadas

| ID | Decisión | Consecuencia |
|---|---|---|
| D-01 | El alcance contiene siete proyectos/repositories backend | Front, Web y `DocuarchiOrchest` quedan fuera |
| D-02 | `DocuArchiCore` será el repositorio destino | Conserva OpenSpec, OPSXJ y documentación |
| D-03 | Se preservan los siete `.csproj` productivos | No se fusionan assemblies ni namespaces durante el traslado |
| D-04 | Existen dos `buildHosts` | API y Core deben compilar |
| D-05 | `DocuArchi.Api` es el único `deployProject` comprobado | El paquete IIS no contiene `DocuArchiCore.dll` |
| D-06 | La unidad objetivo es un repositorio, un SHA, una rama y un PR por SCRUM | Se elimina coordinación funcional de PR satélite |
| D-07 | El comando público OPSXJ se conserva | Cambia implementación, no interfaz del usuario |
| D-08 | OPSXJ soportará temporalmente dos layouts | El modo legacy se retira en un cambio posterior |
| D-09 | El CI monorepo nace paralelo al multi-repo | No se reemplaza el gate hasta un run remoto verde |
| D-10 | La migración no cambia lógica funcional | Deuda técnica se registra para cambios posteriores |
| D-11 | `C:\AppData\DocuArchiApi` es estado persistente externo | Build, package y rollback no lo modifican |
| D-12 | El bootstrap usa Spec-Driven con rama y PR manuales | OPSXJ actual no migra su propia arquitectura |
| D-13 | La entrega técnica del bootstrap utiliza un único PR integral | Las fases se separan por commits verificables, no por seis PR parcialmente operativos |
| D-14 | El despliegue IIS queda fuera del PR de migración | El CI valida `publish`; no copia a `C:\inetpub` |

## 3. Estructura del PR integral

```text
PR único backend-monorepo-bootstrap
├── commit 1: evidencia, línea base y estructura
├── commit 2: importación de historiales
├── commit 3: solución y ProjectReference
├── commit 4: catálogo y Workspace Guard
├── commit 5: OPSXJ monorepo
├── commit 6: CI, atestación y pruebas
└── commit 7: documentación y evidencia final
```

Todos los commits viven en la misma rama. El PR no se mergea hasta que el estado final compile y el CI remoto sea verde. No se mergean commits intermedios a `main`.

## 4. Distribución raíz versus `src`

Permanecen en la raíz del monorepo:

```text
.github/
Docs/
openspec/
Tools/
global.json
Directory.Build.props
NuGet.config
DocuArchiBackend.sln
README.md
```

Proyectos productivos:

```text
src/DocuArchiCore/
src/DocuArchi.Api/
src/DocuArchiCore.Abstractions/
src/MiApp.DTOs/
src/MiApp.Models/
src/MiApp.Repository/
src/MiApp.Services/
```

Pruebas:

```text
tests/EmailRepository.Tests/
tests/TramiteDiasVencimiento.Tests/
```

La herramienta `Tools/MySqlToSqlServerMigration` permanece bajo `Tools`. `DtoJsDocGenerator` requiere una decisión durante el inventario de movimiento porque actualmente compila dentro de Core.

## 5. Movimiento de Core

No copiar el worktree completo. El agente debe construir una lista de archivos versionados usando `git ls-files` y clasificarlos:

```text
Proyecto Core y fuentes MVC       → src/DocuArchiCore
Infrastructure/Security de Core  → src/DocuArchiCore
Views y wwwroot de Core          → src/DocuArchiCore
Properties del host             → src/DocuArchiCore
Tests                            → tests
Docs, openspec y Tools           → raíz
.github                          → raíz
bin, obj, .tmp, resultados       → nunca mover
```

El movimiento se realiza con operaciones Git sobre archivos versionados. Debe conservarse un commit dedicado y verificarse con `git diff --summary`.

## 6. Estrategia de importación

Decisión prevista: importar historia completa bajo prefijos separados, sin `--squash`.

Estado: `BLOCKED` porque `git subtree` está roto en la máquina y `git filter-repo` no está instalado.

Opciones autorizables:

1. Reparar/reinstalar Git y validar `git subtree` en un clon descartable.
2. Instalar `git filter-repo`, reescribir cada copia temporal bajo su prefijo y hacer merge con `--allow-unrelated-histories`.
3. Usar `git fast-export`/`fast-import` mediante un script revisado y probado.

No cambiar de mecanismo durante la importación real. El diseño OpenSpec debe seleccionar una opción después de un ensayo desechable con los siete repositorios.

## 7. Contratos OPSXJ

Decisión aprobada:

```text
workspace.layout = sibling-repositories | monorepo
```

Pendiente antes de implementación:

- número definitivo de schema de estado;
- número definitivo de schema de manifest;
- compatibilidad de evidencias schema 2;
- tratamiento definitivo de `materializedHeads`;
- códigos de error nuevos;
- comportamiento de `-Resume` al cambiar de layout.

Estas decisiones deben resolverse leyendo productores, consumidores y pruebas, y quedar en el diseño OpenSpec.

## 8. CI

Decisiones aprobadas:

- nuevo workflow paralelo;
- checkout único;
- runner Windows inicial;
- restore bloqueado;
- build de solución y ambos hosts;
- publish/doctor de API sin despliegue;
- perfiles backend, OPSXJ, E2E y docs;
- atestación y gate inmutables;
- ningún `MULTIREPO_READ_TOKEN` en monorepo.

Pendiente antes del cutover:

- nombres exactos de checks requeridos;
- branch protection actual;
- versión final de schema;
- política ante múltiples manifests;
- retención definitiva del paquete;
- resolución del límite/facturación de GitHub Actions.

## 9. Despliegue

Decisión aprobada: el bootstrap no despliega. Solo valida que el paquete sea equivalente al contrato IIS observado.

Pendiente antes de un cutover productivo posterior:

- inventario de QA, staging y producción;
- confirmar si Core está desplegado en otro servidor;
- mecanismo oficial de secretos;
- health check operativo;
- rollback de paquete ensayado;
- tratamiento futuro de workers bajo `OnDemand`.

## 10. Criterio para iniciar implementación

Puede crearse y aprobarse OpenSpec ahora. `apply` que modifique código o importe historia comienza únicamente cuando:

1. `PRECHECK-EJECUTABLE-MIGRACION.md` esté en PASS.
2. Se seleccione y pruebe la herramienta de importación.
3. Se resuelvan schemas OPSXJ.
4. Se capture branch protection y CI remoto.
5. La línea base y los tags de corte estén aprobados.
