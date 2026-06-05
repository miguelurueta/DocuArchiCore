## Context

- Jira issue key: SCRUM-257
- Jira summary: IMPLEMENTACION-ELIMINAR-ACOPLAMIENTO-REPOSITORY-SERVICE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-257

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

Prompt 6 - Eliminar acoplamiento MiApp.Repository compilando archivos de MiApp.Services Metadata Campo Valor Fuente Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md Documento base Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md Decision base Conservar multi-repo con guardrails de CLI, catalogo versionado y CI Fecha 2026-06-05 Tipo Deuda tecnica critica Prioridad Alta Impacto Arquitectura multi-repo / frontera Repository-Services Riesgo principal MiApp.Repository absorbiendo codigo fisico y potencial logica de MiApp.Services Prompt Actua como arquitecto senior .NET especializado en Clean Architecture, multi-repo governance, dependency boundaries, refactorizacion segura y caracterizacion de comportamiento legacy.

Necesito crear un cambio OpenSpec para eliminar el acoplamiento fisico donde `MiApp.Repository.csproj` compila archivos ubicados en `MiApp.Services`.

Este cambio debe corregir la frontera Repository/Services sin romper comportamiento funcional, especialmente en radicacion.

## Contexto

Actualmente `MiApp.Repository.csproj` incluye archivos fisicos desde `MiApp.Services` mediante `Compile Include`, por ejemplo:

```xml
<Compile Include="..\MiApp.Services\Service\Radicacion\Tramite\RegistroPlantillaBuilder.cs" Link="Repositorio\Radicador\Tramite\RegistroPlantillaBuilder.cs" />
```

Esto rompe la arquitectura multi-repo porque `MiApp.Repository` deja de ser autonomo y pasa a depender del arbol fisico de `MiApp.Services`.

Repository no debe:

- depender fisicamente de `MiApp.Services`;
- compilar codigo de `MiApp.Services`;
- reutilizar logica de aplicacion mediante `Compile Include`;
- absorber casos de uso, policies de aplicacion, orquestacion o reglas de workflow;
- simular una dependencia prohibida con archivos enlazados.

Regla base:

```text
MiApp.Services -> MiApp.Repository    permitido
MiApp.Repository -> MiApp.Services    prohibido
```

## Objetivo

Eliminar completamente todos los:

```xml
<Compile Include="..\MiApp.Services\...">
```

desde:

```text
MiApp.Repository.csproj
```

sin romper:

- contratos actuales;
- comportamiento funcional;
- radicacion;
- compilacion;
- pruebas existentes;
- arquitectura multi-repo;
- flujo OpenSpec/Jira/PR por repo.

## Alcance conocido

Archivos actualmente conocidos:

- `RegistroPlantillaBuilder.cs`
- `RegistroGeneralBuilder.cs`
- `RegistroEstadoIniciallBuilder.cs`
- `RegistroLogRespuestalBuilder.cs`
- `RegistroRadicacionPolicyService.cs`
- `RegistroSolicitudRespuestaBuilder.cs`

Importante:

No asumir que son los unicos. El cambio debe realizar descubrimiento completo sobre `MiApp.Repository.csproj` y, si aplica, sobre otros `.csproj` activos para detectar patrones similares.

## Fuera de alcance

Este cambio NO debe implementar el `workspace:guard` completo de plataforma.

El `workspace:guard` completo, con catalogo multi-repo, baseline, modo advisory/strict e integracion total con CI, debe quedar como evolucion posterior o ticket separado.

Este cambio SI debe incluir un guardrail minimo y focalizado para impedir que el patron corregido reaparezca.

## Analisis obligatorio previo

Antes de mover, copiar, borrar o renombrar cualquier archivo:

1. Inventariar todos los `Compile Include` que apunten desde `MiApp.Repository.csproj` hacia `..\\MiApp.Services\\`.
2. Inventariar cualquier `Compile Include`, `None Include`, `Content Include` o `Link` cruzado relacionado con estos archivos.
3. Localizar todos los usos de cada clase/metodo en:
   - `MiApp.Repository`;
   - `MiApp.Services`;
   - `DocuArchi.Api`;
   - `DocuArchiCore`;
   - tests existentes.
4. Generar matriz tecnica obligatoria:

| Archivo | Ubicacion actual | Incluido por | Clases/metodos | Responsabilidad | Dependencias | Consumidores | Destino propuesto | Riesgo |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |

5. Clasificar cada archivo antes de decidir destino.

## Clasificacion por responsabilidad

### Persistencia

Responsabilidad:

- SQL;
- query composition;
- mapeo DB;
- acceso a datos;
- transformaciones estrictamente necesarias para persistir/consultar;
- adaptadores de datos sin reglas de aplicacion.

Destino:

```text
MiApp.Repository
```

Condicion:

Solo mover a Repository si el archivo no contiene caso de uso, orquestacion, policy de aplicacion ni decision de negocio.

### Aplicacion

Responsabilidad:

- reglas de aplicacion;
- builders de requests/responses de caso de uso;
- policies de aplicacion;
- coordinacion de flujo;
- decisiones dependientes de radicacion/workflow;
- orquestacion entre repositorios.

Destino:

```text
MiApp.Services
```

Condicion:

Si Repository necesita el resultado de esta logica, Services debe invocar Repository con datos ya preparados. Repository no debe llamar ni compilar Services.

### Dominio

Responsabilidad:

- reglas de negocio puras;
- invariantes;
- validaciones puras;
- calculos deterministas sin dependencia a DB, HTTP, config, session, repository ni service concreto.

Destino:

```text
Shared.Domain
```

Condicion:

Solo si ya existe un proyecto shared/domain apropiado o si el OpenSpec justifica crear uno. Si no existe, no crear proyecto nuevo dentro de este cambio sin decision explicita en `design.md`.

### Helper puro

Responsabilidad:

- utilidades sin estado;
- funciones puras sin dependencias de capas;
- conversiones generales reutilizables.

Destino:

```text
Shared
```

Condicion:

Solo si ya existe un proyecto shared apropiado o si el diseño justifica que no pertenece ni a Repository ni a Services.

## Regla arquitectonica obligatoria

`MiApp.Repository` solo puede contener:

- persistencia;
- query composition;
- mapeo DB;
- acceso a datos;
- adaptadores de infraestructura de datos.

Prohibido en `MiApp.Repository`:

- casos de uso;
- policies de aplicacion;
- builders de aplicacion;
- orquestacion;
- logica workflow;
- logica radicacion;
- logica negocio no persistente;
- dependencias a Services;
- referencias fisicas a Services;
- duplicacion de clases que sigan vivas en Services sin plan de convergencia.

## Regla de no duplicacion

Prohibido:

```text
copiar archivo a Repository
y mantener original activo en Services
sin justificacion ni plan
```

Si se requiere duplicacion temporal por seguridad:

1. documentar motivo exacto;
2. documentar fecha objetivo de eliminacion;
3. documentar owner;
4. agregar tarea explicita en `tasks.md`;
5. dejar una nota en el documento tecnico;
6. validar que no hay doble fuente de verdad funcional.

La duplicacion temporal debe ser excepcional.

## Characterization tests obligatorios

Antes del refactor, agregar o identificar pruebas de caracterizacion para preservar comportamiento.

Minimo:

- `RegistroPlantillaBuilder`;
- `RegistroGeneralBuilder`;
- `RegistroSolicitudRespuestaBuilder`;

Si alguno de esos componentes no expone una interfaz facil de probar, documentar en `design.md`:

- por que no se puede probar directamente;
- que metodo publico o flujo superior se usara para caracterizarlo;
- que entradas/salidas se consideran contrato actual.

Las pruebas deben validar:

- misma salida observable;
- mismo contrato;
- mismos defaults;
- mismo tratamiento de nulos/campos vacios si aplica;
- mismo comportamiento ante datos minimos representativos;
- que el refactor no cambia semantica.

No mover codigo antes de tener caracterizacion suficiente o una justificacion tecnica documentada.

## Runtime validation obligatoria

Validar por cada archivo afectado:

- archivo existe en destino final;
- namespace correcto;
- usings correctos;
- visibilidad correcta;
- referencias validas;
- ausencia de dependencia circular;
- Repository no depende de Services;
- Services sigue compilando;
- Shared, si se usa, no introduce dependencia inversa;
- no quedan rutas enlazadas a `..\\MiApp.Services\\` desde `MiApp.Repository.csproj`.

Si una validacion falla:

1. detener refactor;
2. documentar causa;
3. reportar archivo afectado;
4. actualizar matriz;
5. no continuar con movimientos mecanicos hasta resolver el diseño.

## Guardrail minimo obligatorio

Este ticket debe crear un guardrail minimo, focalizado y automatizable.

Objetivo:

Detectar regresiones futuras del patron corregido sin obligar a implementar todavia el `workspace:guard` completo.

Debe fallar si encuentra en proyectos activos:

```xml
<Compile Include="..\MiApp.Services\
```

desde:

```text
MiApp.Repository.csproj
```

Tambien debe poder detectar cualquier:

```xml
<Compile Include="..\OtroProyecto\
```

cuando viole una frontera explicita del cambio.

Implementacion aceptable para este ticket:

- script PowerShell focalizado;
- prueba PowerShell focalizada;
- comando npm minimo;
- o validacion documentada que pueda integrarse luego a `workspace:guard`.

Nombre sugerido:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:guard:repository-boundary
```

o, si se prefiere no agregar comando nuevo todavia:

```powershell
Tools/jira-open/test-repository-boundary.ps1
```

El guardrail minimo debe:

1. inspeccionar `..\\MiApp.Repository\\MiApp.Repository.csproj`;
2. buscar `Compile Include` hacia `..\\MiApp.Services\\`;
3. devolver exit code distinto de cero si encuentra violacion;
4. imprimir archivo, linea y patron;
5. no modificar archivos;
6. no depender de red;
7. funcionar en Windows local y CI.

Nota:

El `workspace:guard` completo sigue siendo recomendado como ticket posterior. Este cambio solo debe dejar bloqueada la regresion especifica Repository -> Services.

## Validacion automatica obligatoria

Agregar una validacion que pueda ejecutarse en PR:

```powershell
rg -n 'Compile Include="..\\MiApp.Services' ..\MiApp.Repository\MiApp.Repository.csproj
```

Resultado esperado:

```text
0 resultados
```

Si se implementa script, el script debe envolver esta validacion y fallar de forma accionable.

## Builds obligatorios

Ejecutar y reportar:

```powershell
dotnet build ..\MiApp.Repository\MiApp.Repository.csproj --no-restore
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build DocuArchiCore.sln --no-restore
```

Reportar:

- passed/failed;
- warnings existentes;
- warnings nuevos;
- si algun build requiere restore;
- si algun fallo es previo/no relacionado.

## Documentacion tecnica obligatoria

Crear:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Repository-Services-Boundary-Fix.md
```

Debe incluir:

### Inventario

Lista completa de archivos afectados y todos los `Compile Include` eliminados.

### Matriz

Archivo -> responsabilidad -> destino.

### Justificacion

Por que se mueve, permanece o se extrae cada archivo.

### Dependencias

Antes y despues:

```text
Antes: MiApp.Repository compila archivos desde MiApp.Services
Despues: MiApp.Repository no depende fisicamente de MiApp.Services
```

### Riesgos

Arquitectonicos y funcionales.

### Validaciones

Builds, pruebas, busquedas y guardrail minimo ejecutados.

### Deuda remanente

Si queda alguna excepcion, documentar:

- motivo;
- owner;
- fecha objetivo;
- ticket/OpenSpec asociado.

## Actualizar documentacion existente

Actualizar:

```text
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Agregar o ajustar:

- hallazgo;
- causa raiz;
- solucion aplicada;
- estado posterior;
- guardrail minimo permanente;
- deuda remanente;
- relacion con futuro `workspace:guard`.

## OpenSpec obligatorio

Generar cambio OpenSpec antes de implementar:

### proposal.md

Debe explicar:

- problema arquitectonico;
- impacto multi-repo;
- por que Repository no debe compilar Services;
- objetivo de preservar comportamiento.

### design.md

Debe incluir:

- inventario completo;
- matriz archivo por archivo;
- clasificacion de responsabilidad;
- destino propuesto;
- decision sobre Shared/Domain si aplica;
- estrategia de caracterizacion;
- estrategia de guardrail minimo;
- riesgos y mitigaciones.

### tasks.md

Debe tener plan incremental:

1. inventario;
2. characterization tests;
3. decision por archivo;
4. movimiento/refactor;
5. eliminacion `Compile Include`;
6. ajuste namespaces/usings;
7. guardrail minimo;
8. builds;
9. docs;
10. validacion final.

### sync.md

Impacto esperado:

- `MiApp.Repository`: implementation_required;
- `MiApp.Services`: implementation_required si se mueven o ajustan archivos;
- `DocuArchiCore`: implementation_required si se agregan docs/OpenSpec/tooling;
- otros repos: traceability_only o no_code_change segun resultado del analisis.

## Specs obligatorias

Definir specs para:

### Repository Boundary

Repository no compila archivos desde Services.

### Services Integrity

Services sigue compilando y conserva sus contratos.

### Solution Integrity

La solucion principal compila.

### Guardrail minimo

El guardrail detecta regresion del patron `MiApp.Repository -> MiApp.Services`.

### Functional Preservation

Radicacion mantiene comportamiento observable actual.

## Entregables

Codigo:

- eliminacion de `Compile Include` cruzados;
- namespaces ajustados;
- referencias ajustadas;
- guardrail minimo;
- pruebas de caracterizacion.

Documentacion:

- OpenSpec completo;
- auditoria actualizada;
- documento tecnico `SCRUM-XXX-Repository-Services-Boundary-Fix.md`;
- matriz archivo -> destino;
- riesgos y mitigaciones.

Reporte final:

- archivos modificados;
- builds ejecutados;
- pruebas ejecutadas;
- warnings;
- deuda remanente;
- decision sobre `workspace:guard` completo.

## Criterios de aceptacion

- No existen `Compile Include` desde `MiApp.Repository` hacia `MiApp.Services`.
- `MiApp.Repository` no depende fisicamente de `MiApp.Services`.
- No se introduce `ProjectReference` `MiApp.Repository -> MiApp.Services`.
- `MiApp.Repository` compila.
- `MiApp.Services` compila.
- `DocuArchiCore.sln` compila.
- Guardrail minimo bloquea regresion.
- No se duplica logica sin justificacion documentada.
- Radicacion conserva contrato funcional.
- Characterization tests existen o hay justificacion tecnica documentada para cobertura alternativa.
- OpenSpec completo.
- Documentacion tecnica actualizada.

## Instruccion final

Eliminar completamente el acoplamiento fisico:

```text
MiApp.Repository -> MiApp.Services
```

manteniendo comportamiento funcional, respetando Clean Architecture, incorporando un guardrail minimo permanente y documentando exhaustivamente la decision arquitectonica y el destino final de cada archivo afectado.

No implementar el `workspace:guard` completo dentro de este mismo cambio salvo que el alcance sea explicitamente aprobado. El guard completo debe quedar como evolucion posterior basada en el resultado de este refactor.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-257-implementacion-eliminar-acoplamiento-rep.