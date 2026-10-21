# PROMPT ARQUITECTONICO — OPSXJ PROMPT GOVERNANCE

# SCRUM-[ID] — CREAR COMANDO `opsxj:prompt-review` PARA VALIDAR PROMPTS ANTES DE JIRA

# (ENTERPRISE FINAL — Prompt Quality Gate + Skill Alignment + No Implementation Review + No Jira Mutation)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto Senior .NET / Backend Enterprise y responsable del tooling `opsxj`.

Tu responsabilidad es crear un comando seguro para validar prompts arquitectonicos antes de llevarlos a Jira.

El comando debe revisar si un prompt esta alineado con el estandar:

```text
Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
```

Este comando NO implementa codigo funcional.

Este comando NO revisa una implementacion.

Este comando NO modifica Jira.

Este comando NO publica PRs.

Este comando solo valida la calidad, completitud y alineacion arquitectonica del prompt antes de usarlo como insumo de Jira.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El equipo construye prompts enterprise para tickets SCRUM y luego los lleva a Jira.

Problema actual:

- prompts incompletos inducen implementaciones con deuda tecnica;
- agentes crean rutas incorrectas;
- se omite documentacion tecnica;
- se registra DI en `Program.cs`;
- se crean repositories sin `DapperCrudEngine + QueryOptions`;
- se omite Swagger;
- se omite manejo de errores catalogado;
- se omiten pruebas/E2E;
- despues se requieren SCRUM completos para corregir estructura.

Se requiere validar el prompt antes de llevarlo a Jira para reducir deuda desde el origen.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear el comando:

```powershell
opsxj:prompt-review
```

disponible desde:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- <promptPath> -NonInteractive
```

Tambien debe soportar, si es viable:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- SCRUM-000 -NonInteractive
```

El objetivo del comando es:

- leer un prompt markdown;
- validar su contenido contra el estandar arquitectonico;
- producir reporte legible;
- producir reporte JSON;
- fallar con exit code distinto de cero si hay blockers;
- no modificar Jira;
- no modificar codigo funcional;
- no requerir red;
- no ejecutar builds;
- no ejecutar E2E;
- no publicar PRs.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DIFERENCIA CON OTROS COMANDOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

`opsxj:prompt-review` valida prompts antes de Jira.

No confundir con:

```text
opsxj:orchestrate:new
```

que crea OpenSpec desde Jira.

No confundir con:

```text
opsxj:architecture-review
```

que revisaria codigo, docs y pruebas implementadas antes de publish.

No confundir con:

```text
workspace:guard
```

que valida estructura real del workspace.

Este comando trabaja sobre texto del prompt.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACION TECNICA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Modificar:

```text
Tools/jira-open/opsxj.ps1
Tools/jira-open/package.json
```

Agregar script npm:

```json
"opsxj:prompt-review": "powershell -NoProfile -ExecutionPolicy Bypass -File ./opsxj.ps1 prompt-review"
```

Agregar comando permitido en `opsxj.ps1`:

```powershell
[ValidateSet(..., "prompt-review")]
```

Crear funcion:

```powershell
Invoke-PromptReview
```

Crear helpers internos si es necesario:

```powershell
Resolve-PromptReviewInput
Read-PromptReviewText
Test-PromptReviewRule
New-PromptReviewFinding
Write-PromptReviewReport
```

PROHIBIDO:

- usar servicios externos;
- llamar Jira REST;
- llamar GitHub;
- ejecutar OpenSpec;
- ejecutar build/test;
- modificar archivos del prompt;
- modificar `.jira-open.env`;
- modificar repos satelite.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTRADAS SOPORTADAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Entrada Por Archivo

Ejemplo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- Docs/Architecture/Core/Prompts/PROMPT-X.md -NonInteractive
```

Debe aceptar:

```text
.md
.txt
```

Debe fallar si:

- la ruta no existe;
- la ruta apunta a directorio;
- el archivo esta vacio;
- la extension no es soportada.

### Entrada Por SCRUM

Ejemplo:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:prompt-review -- SCRUM-266 -NonInteractive
```

Si se implementa:

- buscar prompts relacionados en `Docs/Architecture/Core/Prompts`;
- buscar por `SCRUM-266`;
- si hay cero resultados, fallar indicando que se requiere ruta explicita;
- si hay mas de uno, fallar listando candidatos;
- no consultar Jira.

Si no se implementa en la primera version:

- fallar con mensaje claro:

```text
SCRUM input is not supported yet. Provide a prompt file path.
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FUENTE NORMATIVA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Leer:

```text
Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
```

Validar que exista.

Si no existe:

```text
FAIL prompt-review
BLOCKER: Skill draft not found.
```

No interpretar reglas externas no documentadas.

No inventar criterios nuevos.

Si una regla no puede evaluarse por texto:

```text
severity = INFO
result = manual_review_required
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MODELO DE SEVERIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Usar severidades:

```text
BLOCKER
MAJOR
MINOR
INFO
```

Reglas:

- `BLOCKER`: el prompt no debe ir a Jira.
- `MAJOR`: puede ir a Jira solo si el usuario acepta deuda explicita.
- `MINOR`: mejora recomendada.
- `INFO`: observacion o validacion manual.

Exit code:

```text
0 = sin BLOCKERS
1 = hay BLOCKERS
2 = error operativo del comando
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS OBLIGATORIAS DE VALIDACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### 1. Estructura Enterprise Del Prompt

Actualización SCRUM-425: los prompts de APIs nuevas o cambios explícitos al manejo de errores deben incorporar [la sección reutilizable](PLANTILLA-Contrato-Errores-Api.md) y aplicar [ERR-01 a ERR-08](../REGLA-DIAGNOSTICO-ERRORES-API.md). La aprobación del texto no certifica la implementación runtime; no se exige una migración general.

Debe contener secciones equivalentes a:

```text
ROL ESPERADO
CONTEXTO
OBJETIVO
RESTRICCIONES CRITICAS
ESTRUCTURA AFECTADA
RUTA ESPERADA
FLUJO OFICIAL
PRUEBAS OBLIGATORIAS
DOCUMENTACION TECNICA
CRITERIOS DE ACEPTACION
ENTREGABLE FINAL
```

BLOCKER si faltan:

- ROL ESPERADO;
- OBJETIVO;
- RESTRICCIONES CRITICAS;
- CRITERIOS DE ACEPTACION.

MAJOR si faltan:

- CONTEXTO;
- PRUEBAS OBLIGATORIAS;
- DOCUMENTACION TECNICA;
- ENTREGABLE FINAL.

### 2. Rutas Por Repo

El prompt debe indicar rutas esperadas cuando toque codigo.

Debe mencionar segun aplique:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

BLOCKER si el prompt pide crear componentes pero no define rutas.

BLOCKER si sugiere crear archivos en raiz del repo.

### 3. Documentacion Tecnica

Debe exigir:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Debe exigir:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
```

BLOCKER si no menciona documentacion tecnica.

BLOCKER si permite documentos en raiz.

MAJOR si no exige documentar funciones, parametros, retorno y errores.

### 4. FIX O Actualizacion

Si el prompt contiene:

```text
FIX
correccion
actualizacion
deuda tecnica
refactor
```

debe exigir:

- ubicar documentacion existente;
- actualizar documentacion existente;
- solicitar ruta al usuario si no se encuentra.

BLOCKER si es FIX/actualizacion y no incluye esta regla.

### 5. API Nueva O Proceso End To End

Si el prompt contiene:

```text
API nueva
endpoint nuevo
controller nuevo
end to end
E2E
flujo completo
```

debe exigir:

```text
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Debe exigir diagramas con Mermaid o representacion grafica renderizable.

BLOCKER si API/end-to-end no exige documentacion frontend.

BLOCKER si API/end-to-end no exige contratos API.

MAJOR si no exige diagramas.

### 6. Controllers

Si el prompt toca API/controller, debe exigir:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
```

Debe exigir:

- `[ApiController]`;
- `[Authorize]` salvo justificacion;
- ruta HTTP coherente con dominio;
- no SQL;
- no acceso directo a repositories;
- delegar a service/use case;
- devolver `AppResponses<T>`.

BLOCKER si permite controller en raiz.

BLOCKER si permite repository directo desde controller.

### 7. Swagger / OpenAPI

Si el prompt toca API, debe exigir:

- carpeta fisica, ruta HTTP y Swagger doc coherentes;
- no caer en `cross-cutting` por accidente;
- documentar request/response success/error;
- documentar codigos HTTP;
- documentar `AppResponses<T>`;
- `OperationFilter` si hay archivos, streams, octet-stream, multipart o headers especiales.

BLOCKER si API nueva no menciona Swagger/OpenAPI.

### 8. Manejo De Errores API

Si el prompt toca API critica, debe exigir patron:

```text
ErrorCatalog
ErrorDescriptor
ErrorResponseFactory
Tests de catalogo
Tests de controller
Sanitizacion
```

Debe bloquear:

- `ex.Message` crudo al frontend;
- strings de error sin catalogo;
- falta de `requestId`;
- falta de `Code` funcional;
- falta de `UserMessage`.

BLOCKER si API critica no define manejo de errores.

### 9. Repositories

Si el prompt toca repository, debe exigir:

```text
DapperCrudEngine + QueryOptions
```

BLOCKER si repository no menciona `DapperCrudEngine`.

BLOCKER si repository no menciona `QueryOptions`.

BLOCKER si permite SQL concatenado.

BLOCKER si introduce Entity Framework.

### 10. DI

Si el prompt toca DI, debe exigir:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

Debe exigir:

```text
builder.Services.Add<Modulo>(builder.Configuration)
```

Solo se permite tocar `Program.cs` para llamada de alto nivel.

BLOCKER si permite nuevos `AddScoped/AddTransient/AddSingleton/AddHostedService` directamente en `Program.cs`.

### 11. Pruebas

Debe exigir pruebas segun impacto:

- build;
- unit/focal;
- mapping si toca DTO/Model;
- contract si toca API/JSON;
- DI si toca composicion;
- repository si toca persistencia;
- E2E si es implementacion grande/end-to-end.

Si requiere E2E, debe usar:

```text
Tools/e2e-agent/
```

BLOCKER si implementacion grande/end-to-end no menciona E2E ni justificacion.

### 12. Observabilidad

Si toca API critica o flujo critico, debe exigir:

```text
requestId
usuarioId
fase/stage
durationMs
errorCode
metaStatus
```

Debe prohibir logs de:

```text
tokens
passwords
connection strings
contenido documental
SQL sensible
```

MAJOR si no menciona observabilidad en API critica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPORTE DE SALIDA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Salida consola:

```text
PASS prompt-review
Prompt: <path>
Skill: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
Findings: 0 blockers, 0 major, 0 minor
```

o:

```text
FAIL prompt-review
Prompt: <path>
Skill: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

BLOCKERS:
- [DOCS_REQUIRED] Falta documentacion tecnica en Docs/<Dominio>/<Componente>/Core/SCRUM-ID-asunto/.
- [REPOSITORY_PATTERN] Repository debe exigir DapperCrudEngine + QueryOptions.

MAJOR:
- [FRONTEND_DOC] Falta documento tecnico frontend para API nueva.
```

Reporte JSON:

```text
Tools/jira-open/.opsxj/reports/prompt-review-report.json
```

Formato:

```json
{
  "status": "fail",
  "promptPath": "...",
  "skillSource": "Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md",
  "reviewedAtUtc": "YYYY-MM-DDTHH:mm:ssZ",
  "summary": {
    "blockers": 0,
    "major": 0,
    "minor": 0,
    "info": 0
  },
  "findings": [
    {
      "severity": "BLOCKER",
      "code": "DOCS_REQUIRED",
      "message": "Falta documentacion tecnica obligatoria.",
      "expected": "Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/",
      "evidence": null
    }
  ]
}
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
Tools/jira-open/test-opsxj-prompt-review.ps1
```

Agregar script:

```json
"opsxj:test-prompt-review": "powershell -NoProfile -ExecutionPolicy Bypass -File ./test-opsxj-prompt-review.ps1"
```

Agregar a suite si aplica:

```text
Tools/jira-open/test-opsxj-orchestrated-suite.ps1
```

Casos minimos:

1. Prompt valido enterprise -> exit 0.
2. Prompt sin ROL/OBJETIVO -> exit 1.
3. Prompt API nueva sin Swagger -> exit 1.
4. Prompt API nueva sin documento frontend -> exit 1.
5. Prompt repository sin `DapperCrudEngine + QueryOptions` -> exit 1.
6. Prompt DI que permite `Program.cs` -> exit 1.
7. Prompt FIX sin actualizacion de documentacion existente -> exit 1.
8. Prompt implementacion grande sin E2E ni justificacion -> exit 1.
9. Ruta inexistente -> exit 2.
10. Archivo vacio -> exit 2.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## VALIDACIONES OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
```

Ejecutar suite si no es demasiado costosa:

```powershell
npm.cmd --prefix Tools/jira-open test
```

Validar que el comando no modifica Jira, GitHub ni archivos del prompt.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Debe cumplirse:

- Existe comando `opsxj:prompt-review`.
- El comando acepta ruta de prompt.
- El comando valida contra el skill draft.
- El comando produce salida consola clara.
- El comando produce JSON report.
- El comando falla con exit 1 si hay blockers.
- El comando falla con exit 2 si hay error operativo.
- No consulta Jira.
- No modifica Jira.
- No consulta GitHub.
- No ejecuta build/test/E2E.
- No modifica el prompt.
- Tiene pruebas automatizadas.
- Esta documentado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION TECNICA OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```text
Docs/Architecture/Core/Opsxj/SCRUM-[ID]-prompt-review-before-jira/
```

con:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Reglas-De-Validacion.md
04-Uso-Del-Comando.md
05-Pruebas.md
```

Debe documentar:

- objetivo del comando;
- diferencia con architecture-review;
- reglas evaluadas;
- severidades;
- exit codes;
- ejemplos de uso;
- ubicacion del reporte JSON;
- limitaciones.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entregar:

- archivos modificados;
- comando agregado;
- reglas implementadas;
- reporte JSON de ejemplo;
- pruebas agregadas;
- comandos ejecutados;
- resultado de pruebas;
- riesgos residuales;
- confirmacion de no mutacion de Jira/GitHub.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementa `opsxj:prompt-review` como un validador local, deterministico y no mutante para revisar prompts antes de llevarlos a Jira. Debe usar como fuente normativa `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`, producir hallazgos con severidad, bloquear prompts con deuda arquitectonica critica y generar evidencia JSON. No debe consultar Jira, no debe modificar Jira, no debe publicar PRs y no debe revisar codigo implementado.
